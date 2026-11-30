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
    /// <summary>
    /// The class that constructs the building
    /// </summary>
    /// <typeparam name="Blueprint">The class of RoomBlueprint used in the Floor</typeparam>
    /// <typeparam name="Placement">The class of Placement used in the Floor</typeparam>
    /// <typeparam name="Building">The class of Floor this class is</typeparam>
    public partial class Floor<Blueprint, Placement, Building>
        where Blueprint : RoomBlueprint
        where Placement : RoomPlacement<Blueprint>
        where Building : Floor<Blueprint, Placement, Building>
    {
        /// <summary>
        /// The dimensions of the building
        /// </summary>
        public Rectangle FloorSpace { get; }
        /// <summary>
        /// Whether or not the building has been constructed
        /// </summary>
        public bool IsConstructed { get => _placedRooms.Keys.Count == FloorSpace.Width * FloorSpace.Height; }
        /// <summary>
        /// How far the construction has gotten
        /// </summary>
        public float ConstructionPercentage { get => IsConstructed ? 100f : 100f * _placedRooms.Keys.Count / (FloorSpace.Width * FloorSpace.Height); }
        /// <summary>
        /// Whether or not all required default room have been provided
        /// </summary>
        public bool DefaultRequirementsMet { get => _defaultRequirementsMet.Values.All(value => value); }
        /// <summary>
        /// The Random used for RNG
        /// </summary>
        protected readonly Random Random = new();

        /// <summary>
        /// The constructor for Floor
        /// </summary>
        /// <param name="width">The width of the building</param>
        /// <param name="height">The height of the building</param>
        /// <param name="segmenter">The class of segmentator used for this building</param>
        /// <param name="placementFactory">The Factory used for turning Blueprints into Placements</param>
        /// <param name="settings">The settings used for determining how certain aspects of the building is constructed</param>
        /// <exception cref="ArgumentException"></exception>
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

        /// <summary>
        /// Gets the WallType of the vertical wall at the coordinates
        /// </summary>
        /// <param name="x">The x-coordinate of the vertical wall</param>
        /// <param name="y">The y-coordinate of the vertical wall</param>
        /// <returns>The WallType of the selected vertical wall</returns>
        public WallType GetVerticalWall(int x, int y) => _verticalWalls[x, y];
        /// <summary>
        /// Gets the WallType of the horizontal wall at the coordinates
        /// </summary>
        /// <param name="x">The x-coordinate of the horizontal wall</param>
        /// <param name="y">The y-coordinate of the horizontal wall</param>
        /// <returns>The WallType of the selected horizontal wall</returns>
        public WallType GetHorizontalWall(int x, int y) => _horizontalWalls[x, y];
        /// <summary>
        /// Gets the WallType at the coordinates
        /// </summary>
        /// <param name="point">The coordinates</param>
        /// <param name="direction">The side of which the WallType is returned from</param>
        /// <returns>The WallType from the direction given at the point given</returns>
        public WallType GetWall(Point point, Direction direction)
        {
            switch (direction)
            {
                case Direction.North:
                    return GetHorizontalWall(point.X, point.Y);
                case Direction.East:
                    return GetVerticalWall(point.X + 1, point.Y);
                case Direction.South:
                    return GetHorizontalWall(point.X, point.Y + 1);
                case Direction.West:
                    return GetVerticalWall(point.X, point.Y);
                default:
                    throw new Exception();
            }
        }

        /// <summary>
        /// Get the room placed at the given coordinates
        /// </summary>
        /// <param name="x">The x-coordinates</param>
        /// <param name="y">The y-coordinates</param>
        /// <returns>The Placement</returns>
        public Placement GetRoomAt(int x, int y) => GetRoomAt(new Point(x, y));
        /// <summary>
        /// Get the room placed at the given coordinates
        /// </summary>
        /// <param name="point">The coordinates</param>
        /// <returns>The Placement</returns>
        public Placement GetRoomAt(Point point) => _placedRooms[point];
        /// <summary>
        /// A function for getting all the placed rooms
        /// </summary>
        /// <returns>All placed room</returns>
        public IEnumerable<Placement> GetAllPlacedRooms() => _placedRooms.Values;

        /// <summary>
        /// Fully constructs the building
        /// </summary>
        public void ConstructHouse()
        {
            if (!DefaultRequirementsMet) throw new InsufficientDefaultRoomsException(_defaultRequirementsMet);

            while (!IsConstructed)
            {
                PlaceAnyRoom();
            }
        }
        /// <summary>
        /// Place 1 random room
        /// </summary>
        /// <exception cref="InsufficientDefaultRoomsException">Exception thrown if construction starts with the base default rooms</exception>
        /// <exception cref="CriticalRoomNotPlacedException">Construction finished without putting down all critical rooms</exception>
        protected void PlaceAnyRoom()
        {
            if (!DefaultRequirementsMet) throw new InsufficientDefaultRoomsException(_defaultRequirementsMet);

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
        /// <summary>
        /// Put down a specific Placement
        /// </summary>
        /// <param name="roomPlacement">The Placement to be put down</param>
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

        /// <summary>
        /// Add a critical Blueprint, which will be placed before any important Blueprints
        /// <para>
        /// Critical Blueprints must be placed, else an exception will be thrown
        /// </para>
        /// </summary>
        /// <param name="blueprint">The Blueprint added</param>
        /// <param name="regulation">The Regulations for this Blueprint</param>
        /// <param name="max">The amount of Placements, which can be made with this Blueprint</param>
        public void AddCriticalBlueprint(Blueprint blueprint, Regulation<Blueprint, Placement, Building> regulation, int max) => _criticalBlueprints.Add(new(blueprint, regulation, max));
        /// <summary>
        /// Add an important Blueprint, which will be placed before any standard Blueprints
        /// </summary>
        /// <param name="blueprint">The Blueprint added</param>
        /// <param name="regulation">The Regulations for this Blueprint</param>
        /// <param name="max">The amount of Placements, which can be made with this Blueprint</param>
        public void AddImportantBlueprint(Blueprint blueprint, Regulation<Blueprint, Placement, Building> regulation, int max) => _prioritisedBlueprints.Add(new(blueprint, regulation, max));
        /// <summary>
        /// Add a standard Blueprint, which will be placed before any default Blueprints
        /// </summary>
        /// <param name="blueprint">The Blueprint added</param>
        /// <param name="regulation">The Regulations for this Blueprint</param>
        public void AddStandardBlueprint(Blueprint blueprint, Regulation<Blueprint, Placement, Building> regulation) => _standardBlueprints.Add(new (blueprint, regulation));
        /// <summary>
        /// Add a default Blueprint
        /// </summary>
        /// <param name="blueprint">The Blueprint added</param>
        public void AddDefaultBlueprint(Blueprint blueprint)
        {
            CheckRoomForDefault(blueprint);

            _defaultBlueprints.Add(new RegulatedBlueprint<Blueprint, Placement, Building>(blueprint, new()));
        }

        /// <summary>
        /// A function used to determine mobility from a given point in a given direction
        /// </summary>
        /// <param name="point">The point crossed from</param>
        /// <param name="direction">The direction crossed in</param>
        /// <returns>True, if it is possible to cross in the given direction from the point</returns>
        /// <exception cref="Exception">Thrown if the given point is outside the floorspace</exception>
        public bool CanCross(Point point, Direction direction)
        {
            if (!FloorSpace.Contains(point)) throw new Exception("Trying to access a point, which doesn't exist within the floorspace");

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
        /// <summary>
        /// A virtual function meant to be overridden in inheriting classes, so as to log certain Placements for use elsewhere
        /// </summary>
        /// <param name="placement">The newly added room</param>
        protected virtual void RoomAdded(Placement placement)
        {

        }

    }
}
