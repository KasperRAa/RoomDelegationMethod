using RoomLibrary.Enums;
using RoomLibrary.Exceptions;
using RoomLibrary.InternalOnly;
using RoomLibrary.Regulations;
using RoomLibrary.Segmenters;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary
{
    public partial class Floor<Blueprint, Placement, Building>
        where Blueprint : RoomBlueprint
        where Placement : RoomPlacement<Blueprint>
        where Building : Floor<Blueprint, Placement, Building>
    {
        public Rectangle FloorSpace { get; }
        public bool IsConstructed { get => _placedRooms.Keys.Count == FloorSpace.Width * FloorSpace.Height; }
        public float ConstructionPercentage { get => IsConstructed ? 100f : 100f * _placedRooms.Keys.Count / (FloorSpace.Width * FloorSpace.Height); }

        public bool DefaultRequirementsMet { get => _defaultRequirementsMet.Values.All(value => value); }

        protected Random Random = new();
        
        public Floor(int width, int height, Segmenter segmenter, IPlacementFactory<Blueprint, Placement> placementFactory, Settings? settings = null)
        {
            if (typeof(Building) != this.GetType()) throw new ArgumentException($"The Type of \"Building\" must match the class ({this.GetType().Name})");
            if (width < 1 || height < 1) throw new ArgumentException($"Both width ({width}) and height ({height}) must be greater than 0");
            _settings = settings ?? new Settings();

                _segmenter = segmenter;
            _factory = placementFactory;

            _verticalWalls = new WallType[width + 1, height];
            _horizontalWalls = new WallType[width, height + 1];

            for (int x = 0; x < width; x++)
            {
                _horizontalWalls[x, 0] = WallType.Wall;
                _horizontalWalls[x, height] = WallType.Wall;
            }
            for (int y = 0; y < height; y++)
            {
                _verticalWalls[0, y] = WallType.Wall;
                _verticalWalls[width, y] = WallType.Wall;
            }

            FloorSpace = new Rectangle(0, 0, width, height);
            _freeSpaces.Enqueue(FloorSpace);
            _emptySpaces.Add(FloorSpace);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    _freePoints.Add(new Point(x, y));
                }
            }
            
        }

        public WallType GetVerticalWall(int x, int y) => _verticalWalls[x, y];
        public WallType GetHorizontalWall(int x, int y) => _horizontalWalls[x, y];

        public Placement GetRoomAt(int x, int y) => GetRoomAt(new Point(x, y));
        public Placement GetRoomAt(Point point) => _placedRooms[point];
        public IEnumerable<Placement> GetAllPlacedRooms() => _placedRooms.Values;

        public void ConstructHouse()
        {
            if (!DefaultRequirementsMet) throw new InsufficientDefaultRoomsException(_defaultRequirementsMet);

            while (!IsConstructed)
            {
                PlaceAnyRoom();
            }
        }

        protected void PlaceAnyRoom()
        {
            var freeSpace = _freeSpaces.Dequeue();

            while (_freePoints.All(point => !freeSpace.Contains(point)))
            {
                _emptySpaces.Remove(freeSpace);
                freeSpace = _freeSpaces.Dequeue();
            }

            List<Placement> legalPlacements = GetLegalRoomPlacements(freeSpace);

            Placement roomPlacement = GetRoomPlacement(legalPlacements);

            PlaceSpecificRoom(roomPlacement);

            SegmentationType segmentationType = _emptySpaces.Contains(freeSpace) ? _segmenter.GetSegmentationType(freeSpace, roomPlacement.RoomSpace) : SegmentationType.None;
            if (segmentationType != SegmentationType.None)
            {
                var spaces = DivideFreeSpace(freeSpace, roomPlacement.RoomSpace, segmentationType);
                foreach (var space in spaces)
                {
                    _freeSpaces.Enqueue(space);
                    _emptySpaces.Add(space);
                }
            }
            else
            {
                _freeSpaces.Enqueue(freeSpace);
                _emptySpaces.Remove(freeSpace);
            }

            if (IsConstructed && _criticalBlueprints.Any(blueprint => blueprint.Count > 0)) throw new CriticalRoomNotPlacedException();
        }

        protected void PlaceSpecificRoom(Placement roomPlacement)
        {
            var roomSpace = roomPlacement.RoomSpace;

            for (int i = 0; i < roomSpace.Width; i++)
            {
                _horizontalWalls[roomSpace.Left + i, roomSpace.Top] = roomPlacement.GetWall(Direction.North, i);
                _horizontalWalls[roomSpace.Left + i, roomSpace.Bottom] = roomPlacement.GetWall(Direction.South, i);
            }
            for (int i = 0; i < roomSpace.Height; i++)
            {
                _verticalWalls[roomSpace.Left, roomSpace.Top + i] = roomPlacement.GetWall(Direction.West, i);
                _verticalWalls[roomSpace.Right, roomSpace.Top + i] = roomPlacement.GetWall(Direction.East, i);
            }

            for (int rx = roomSpace.Left; rx < roomSpace.Right; rx++)
            {
                for (int ry = roomSpace.Top; ry < roomSpace.Bottom; ry++)
                {
                    Point point = new Point(rx, ry);
                    _placedRooms.Add(point, roomPlacement);
                    _freePoints.Remove(point);
                }
            }

            RoomAdded(roomPlacement);
        }

        public void AddCriticalBlueprint(Blueprint blueprint, Regulation<Blueprint, Placement, Building> regulation, int max) => _criticalBlueprints.Add(new(blueprint, regulation, max));
        public void AddImportantBlueprint(Blueprint blueprint, Regulation<Blueprint, Placement, Building> regulation, int max) => _prioritisedBlueprints.Add(new(blueprint, regulation, max));
        public void AddStandardBlueprint(Blueprint blueprint, Regulation<Blueprint, Placement, Building> regulation) => _standardBlueprints.Add(new (blueprint, regulation));
        public void AddDefaultBlueprint(Blueprint blueprint)
        {
            CheckRoomForDefault(blueprint);

            _defaultBlueprints.Add(new RegulatedBlueprint<Blueprint, Placement, Building>(blueprint, new()));
        }

        public bool CanCross(Point point, Direction direction)
        {
            switch (direction)
            {
                case Direction.North:
                    return GetHorizontalWall(point.X + 0, point.Y + 0) != WallType.Wall;
                case Direction.East:
                    return GetVerticalWall(point.X + 1, point.Y + 0) != WallType.Wall;
                case Direction.South:
                    return GetHorizontalWall(point.X + 0, point.Y + 1) != WallType.Wall;
                case Direction.West:
                    return GetVerticalWall(point.X + 0, point.Y + 0) != WallType.Wall;
                default:
                    throw new Exception();
            }
        }

        protected virtual void RoomAdded(Placement placement)
        {

        }

    }
}
