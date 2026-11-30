using RoomLibrary.Enums;
using RoomLibrary.Exceptions;
using RoomLibrary.InternalOnly;
using RoomLibrary.Segmenters;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary
{
    public partial class Floor<Blueprint, Placement, Building>
        where Blueprint : RoomBlueprint
        where Placement : RoomPlacement<Blueprint>
        where Building : Floor<Blueprint, Placement, Building>
    {
        private const string DeadEnd = "Dead End";
        private const string Hallway = "Halway";
        private const string Corner = "Corner";
        private const string Cross = "Cross";
        private const string TCross = "T-Cross";

        private Segmenter _segmenter;

        private WallType[,] _verticalWalls;
        private WallType[,] _horizontalWalls;

        private Queue<Rectangle> _freeSpaces = new();
        private HashSet<Rectangle> _emptySpaces = new();

        private List<RegulatedBlueprint<Blueprint, Placement, Building>> _criticalBlueprints = new();
        private List<RegulatedBlueprint<Blueprint, Placement, Building>> _prioritisedBlueprints = new();
        private List<RegulatedBlueprint<Blueprint, Placement, Building>> _standardBlueprints = new();
        private List<RegulatedBlueprint<Blueprint, Placement, Building>> _defaultBlueprints = new();

        private Dictionary<string, bool> _defaultRequirementsMet = new()
        {
            { DeadEnd, false },
            { Hallway, false },
            { Corner, false },
            { Cross, false },
            { TCross, false }
        };

        private Dictionary<Point, Placement> _placedRooms = new();

        private HashSet<Point> _freePoints = new();

        private IPlacementFactory<Blueprint, Placement> _factory;

        private Settings _settings;

        private List<Placement> GetLegalRoomPlacements(Rectangle freeSpace)
        {
            List<Placement> legalPlacements = new();

            //Try to get a critical room
            if (_criticalBlueprints.Any(blueprint => blueprint.Count > 0))
            {
                foreach (var blueprint in _criticalBlueprints.Where(obj => obj.Count > 0))
                {
                    TryBlueprint(freeSpace, blueprint, legalPlacements);

                    if (legalPlacements.Count > 0)
                    {
                        blueprint.Count--;
                        return legalPlacements;
                    }
                }
            }

            //Try to get an important room
            if (_prioritisedBlueprints.Any(priorityBlueprint => priorityBlueprint.Count > 0))
            {
                foreach (var blueprint in _prioritisedBlueprints.Where(obj => obj.Count > 0))
                {
                    TryBlueprint(freeSpace, blueprint, legalPlacements);

                    if (legalPlacements.Count > 0)
                    {
                        blueprint.Count--;
                        return legalPlacements;
                    }
                }
            }

            //Get the possible default blueprint placements
            IEnumerable<Point> validPoints = _freePoints.Where(point => freeSpace.Contains(point));
            int pointsLeft = validPoints.Count();
            foreach (var point in validPoints)
            {
                if (!_settings.TryAllPossiblePlacementsForStandardBlueprints && Random.Next(pointsLeft) != 0)
                {
                    pointsLeft--;
                    continue;
                }

                foreach (var blueprint in _standardBlueprints)
                {
                    TryBlueprintAtPoint(freeSpace, blueprint, legalPlacements, point);
                }
            }
            if(legalPlacements.Count > 0) return legalPlacements;

            //Get the possible default blueprint placements
            pointsLeft = validPoints.Count();
            foreach (var point in validPoints)
            {
                if (Random.Next(pointsLeft) != 0)
                {
                    pointsLeft--;
                    continue;
                }

                foreach (var blueprint in _defaultBlueprints)
                {
                    TryBlueprintAtPoint(freeSpace, blueprint, legalPlacements, point);
                }
                if (legalPlacements.Count > 0) return legalPlacements;
            }

            throw new NoLegalPlacementsException();
        }
        private void TryBlueprint(Rectangle freeSpace, RegulatedBlueprint<Blueprint, Placement, Building> blueprint, List<Placement> legalPlacements)
        {
            foreach (var point in _freePoints)
            {
                if (!freeSpace.Contains(point)) continue;

                TryBlueprintAtPoint(freeSpace, blueprint, legalPlacements, point);
            }
        }
        private void TryBlueprintAtPoint(Rectangle freeSpace, RegulatedBlueprint<Blueprint, Placement, Building> blueprint, List<Placement> legalPlacements, Point point)
        {
            foreach (Direction rotation in Enum.GetValues(typeof(Direction)))
            {
                Placement placement = _factory.CreatePlacement(blueprint.RoomBlueprint, point, rotation);
                if (IsRoomPlacementLegal(freeSpace, placement))
                {
                    blueprint.Regulation.Regulate(placement, (Building)this, _settings);
                    if (placement.IsLegal) legalPlacements.Add(placement);
                }
            }
        }

        private Placement GetRoomPlacement(List<Placement> legalPlacements)
        {
            if (legalPlacements.Count == 0) throw new NoLegalPlacementsException();

            int totalWeight = legalPlacements.Sum(legalPlacement => legalPlacement.Weight);

            int weight = Random.Next(totalWeight);

            int i = 0;
            while (true)
            {
                weight -= legalPlacements[i].Weight;

                if (weight < 0) break;
                else i++;
            }

            return legalPlacements[i];
        }

        private bool IsRoomPlacementLegal(Rectangle space, Placement roomPlacement)
        {
            Rectangle roomSpace = roomPlacement.RoomSpace;

            //Can't place room outside of space
            if (roomSpace.Left < space.Left || roomSpace.Top < space.Top) return false;
            if (roomSpace.Right > space.Right || roomSpace.Bottom > space.Bottom) return false;

            if (!_emptySpaces.Contains(space))
            {
                List<Point> points = new();

                for (int x = roomSpace.Left; x < roomSpace.Right; x++) for (int y = roomSpace.Top; y < roomSpace.Bottom; y++) points.Add(new Point(x, y));

                foreach (Point point in points) if (_placedRooms.ContainsKey(point)) return false;
            }
            else if (roomSpace.Left > space.Left && roomSpace.Top > space.Top && roomSpace.Right < space.Right && roomSpace.Bottom < space.Bottom) return true;//Can always place room, if the room's walls don't touch the space's walls

            for (int i = 0; i < roomSpace.Width; i++)
            {
                if (WallsCollide(GetHorizontalWall(roomSpace.Left + i, roomSpace.Top), roomPlacement.GetWall(Direction.North, i))) return false;
                if (WallsCollide(GetHorizontalWall(roomSpace.Left + i, roomSpace.Bottom), roomPlacement.GetWall(Direction.South, i))) return false;
            }
            for (int i = 0; i < roomSpace.Height; i++)
            {
                if (WallsCollide(GetVerticalWall(roomSpace.Left, roomSpace.Top + i), roomPlacement.GetWall(Direction.West, i))) return false;
                if (WallsCollide(GetVerticalWall(roomSpace.Right, roomSpace.Top + i), roomPlacement.GetWall(Direction.East, i))) return false;
            }

            return DoesSpaceFill(space, roomPlacement);
        }

        private bool DoesSpaceFill(Rectangle space, Placement roomPlacement)
        {
            int area = space.Width * space.Height;
            Rectangle roomSpace = roomPlacement.RoomSpace;

            HashSet<Point> spaces = new();
            MinStack<Point> edges = new(p => MathF.Sqrt(MathF.Pow(MathF.Max(MathF.Max(roomSpace.Left - p.X, p.X - roomSpace.Right), 0), 2) + MathF.Pow(MathF.Max(MathF.Max(roomSpace.Top - p.Y, p.Y - roomSpace.Bottom), 0), 2)));

            HashSet<Point> border = new();
            for (int i = roomSpace.Left; i < roomSpace.Right; i++)
            {
                var p1 = new Point(i, roomSpace.Top - 1);
                var p2 = new Point(i, roomSpace.Bottom);

                if (space.Contains(p1) && CanCross(new Point(i, roomSpace.Top), Direction.North)) border.Add(p1);
                if (space.Contains(p2) && CanCross(new Point(i, roomSpace.Bottom - 1), Direction.South)) border.Add(p2);
            }
            for (int i = roomSpace.Top; i < roomSpace.Bottom; i++)
            {
                var p1 = new Point(roomSpace.Left - 1, i);
                var p2 = new Point(roomSpace.Right, i);

                if (space.Contains(p1) && CanCross(new Point(roomSpace.Left, i), Direction.West)) border.Add(p1);
                if (space.Contains(p2) && CanCross(new Point(roomSpace.Right - 1, i), Direction.East)) border.Add(p2);
            }

            if (!roomPlacement.IsTraversable && border.Count == 0) return true;

            Point point = roomPlacement.IsTraversable ? roomSpace.Location : border.First();

            spaces.Add(point);
            edges.Push(point);

            while (!edges.IsEmpty && !border.IsSubsetOf(spaces))
            {
                var p = edges.Pop();
                bool pointInRoomSpace = roomSpace.Contains(p);

                int roomY = p.Y - roomSpace.Top;
                bool yOutsideRoom = (p.Y < roomSpace.Top || p.Y >= roomSpace.Bottom);
                if (p.X - 1 >= space.Left)
                {
                    if (yOutsideRoom || (roomSpace.Contains(p.X - 1, p.Y) == pointInRoomSpace) ||
                        (roomSpace.Left == p.X && roomPlacement.GetWall(Direction.West, roomY) != WallType.Wall) ||
                        (roomSpace.Right == p.X && roomPlacement.GetWall(Direction.East, roomY) != WallType.Wall))
                    {
                        if (_emptySpaces.Contains(space) || CanCross(p, Direction.West))
                        {
                            var np = new Point(p.X - 1, p.Y);
                            addPoint(np);
                        }
                    }
                }
                if (p.X + 1 < space.Right)
                {
                    if (yOutsideRoom || (roomSpace.Contains(p.X + 1, p.Y) == pointInRoomSpace) ||
                        (roomSpace.Left - 1 == p.X && roomPlacement.GetWall(Direction.West, roomY) != WallType.Wall) ||
                        (roomSpace.Right - 1 == p.X && roomPlacement.GetWall(Direction.East, roomY) != WallType.Wall))
                    {
                        if (_emptySpaces.Contains(space) ||CanCross(p, Direction.East))
                        {
                            var np = new Point(p.X + 1, p.Y);
                            addPoint(np);
                        }
                    }
                }

                int roomX = p.X - roomSpace.Left;
                bool xOutsideRoom = (p.X < roomSpace.Left || p.X >= roomSpace.Right);
                if (p.Y - 1 >= space.Top)
                {
                    if (xOutsideRoom || (roomSpace.Contains(p.X, p.Y - 1) == pointInRoomSpace) ||
                        (roomSpace.Top == p.Y && roomPlacement.GetWall(Direction.North, roomX) != WallType.Wall) ||
                        (roomSpace.Bottom == p.Y && roomPlacement.GetWall(Direction.South, roomX) != WallType.Wall))
                    {
                        if (_emptySpaces.Contains(space) || CanCross(p, Direction.North))
                        {
                            var np = new Point(p.X, p.Y - 1);
                            addPoint(np);
                        }
                    }
                }
                if (p.Y + 1 < space.Bottom)
                {
                    if (xOutsideRoom || (roomSpace.Contains(p.X, p.Y + 1) == pointInRoomSpace) ||
                        (roomSpace.Top - 1 == p.Y && roomPlacement.GetWall(Direction.North, roomX) != WallType.Wall) ||
                        (roomSpace.Bottom - 1 == p.Y && roomPlacement.GetWall(Direction.South, roomX) != WallType.Wall))
                    {
                        if (_emptySpaces.Contains(space) || CanCross(p, Direction.South))
                        {
                            var np = new Point(p.X, p.Y + 1);
                            addPoint(np);
                        }
                    }
                }
            }

            return border.IsSubsetOf(spaces);

            void addPoint(Point np)
            {
                if (!spaces.Contains(np))
                {
                    spaces.Add(np);
                    edges.Push(np);
                }
            }
        }

        private bool WallsCollide(WallType houseWall, WallType roomWall)
        {
            if (houseWall == WallType.None || roomWall == WallType.None) return false;
            if (roomWall == WallType.Wall && houseWall == WallType.Wall) return false;
            if (roomWall == WallType.Door && houseWall == WallType.Door) return false;
            return true;
        }

        private IEnumerable<Rectangle> DivideFreeSpace(Rectangle freeSpace, Rectangle roomSpace, SegmentationType segmentationType)
        {
            List<Rectangle> result = new();

            if (freeSpace == roomSpace) return result;

            var corners = GetCorners(freeSpace, roomSpace, segmentationType);

            while (corners.Count >= 4)
            {
                var rect = GetRectangle(corners);
                if (rect != roomSpace) result.Add(rect);
            }
            return result;
        }

        private HashSet<Point> GetCorners(Rectangle freeSpace, Rectangle room, SegmentationType segmentationType)
        {
            RectangleClippings clippings = new RectangleClippings(freeSpace, room);
            SegmentationDirections directions = new SegmentationDirections(segmentationType, Random);

            //Get either 1 or 2 segmentations per corner, depending on SegmentaionType
            if (!clippings.NorthClip && !clippings.WestClip)
            {
                if (directions.NW_Up)
                {
                    Point start = new Point(room.Left, room.Top);
                    start.Offset(0, -1);
                    ErectDivisions(start, Direction.North, room.Top - freeSpace.Top);
                }
                if (directions.NW_Left)
                {
                    Point start = new Point(room.Left, room.Top);
                    start.Offset(-1, 0);
                    ErectDivisions(start, Direction.West, room.Left - freeSpace.Left);
                }
            }
            if (!clippings.NorthClip && !clippings.EastClip)
            {
                if (directions.NE_Up)
                {
                    Point start = new Point(room.Right, room.Top);
                    start.Offset(0, -1);
                    ErectDivisions(start, Direction.North, room.Top - freeSpace.Top);
                }
                if (directions.NE_Right)
                {
                    Point start = new Point(room.Right, room.Top);
                    ErectDivisions(start, Direction.East, freeSpace.Right - room.Right);
                }
            }
            if (!clippings.SouthClip && !clippings.WestClip)
            {
                if (directions.SW_Down)
                {
                    Point start = new Point(room.Left, room.Bottom);
                    ErectDivisions(start, Direction.South, freeSpace.Bottom - room.Bottom);
                }
                if (directions.SW_Left)
                {
                    Point start = new Point(room.Left, room.Bottom);
                    start.Offset(-1, 0);
                    ErectDivisions(start, Direction.West, room.Left - freeSpace.Left);
                }
            }
            if (!clippings.SouthClip && !clippings.EastClip)
            {
                if (directions.SE_Down)
                {
                    Point start = new Point(room.Right, room.Bottom);
                    ErectDivisions(start, Direction.South, freeSpace.Bottom - room.Bottom);
                }
                if (directions.SE_Right)
                {
                    Point start = new Point(room.Right, room.Bottom);
                    ErectDivisions(start, Direction.East, freeSpace.Right - room.Right);
                }
            }

            HashSet<Point> points = new();

            //Get points from the freespace
            //Don't get points if the corners of room and freespace clip
            if (!clippings.NorthWestClip)
            {
                points.Add(freeSpace.Location);
                points.Add(room.Location);
            }
            if (!clippings.NorthEastClip)
            {
                points.Add(new Point(freeSpace.Right, freeSpace.Top));
                points.Add(new Point(room.Right, room.Top));
            }
            if (!clippings.SouthWestClip)
            {
                points.Add(new Point(freeSpace.Left, freeSpace.Bottom));
                points.Add(new Point(room.Left, room.Bottom));
            }
            if (!clippings.SouthEastClip)
            {
                points.Add(freeSpace.Location + freeSpace.Size);
                points.Add(room.Location + room.Size);
            }

            //Get points from the room's intersections
            if (!clippings.NorthClip && !clippings.WestClip)
            {
                if (directions.NW_Up) points.Add(new Point(room.Left, freeSpace.Top));
                if (directions.NW_Left) points.Add(new Point(freeSpace.Left, room.Top));
            }

            if (!clippings.NorthClip && !clippings.EastClip)
            {
                if (directions.NE_Up) points.Add(new Point(room.Right, freeSpace.Top));
                if (directions.NE_Right) points.Add(new Point(freeSpace.Right, room.Top));
            }

            if (!clippings.SouthClip && !clippings.WestClip)
            {
                if (directions.SW_Down) points.Add(new Point(room.Left, freeSpace.Bottom));
                if (directions.SW_Left) points.Add(new Point(freeSpace.Left, room.Bottom));
            }

            if (!clippings.SouthClip && !clippings.EastClip)
            {
                if (directions.SE_Down) points.Add(new Point(room.Right, freeSpace.Bottom));
                if (directions.SE_Right) points.Add(new Point(freeSpace.Right, room.Bottom));
            }

            return points;
        }

        private void ErectDivisions(Point start, Direction direction, int length)
        {
            int door = Random.Next(length);

            for (int i = 0; i < length; i++)
            {
                WallType wallType = door == i ? WallType.Door : WallType.Wall;
                if (direction == Direction.North || direction == Direction.South)
                {
                    _verticalWalls[start.X, start.Y] = wallType;

                    start.Offset(0, direction == Direction.South ? 1 : -1);
                }
                else
                {
                    _horizontalWalls[start.X, start.Y] = wallType;

                    start.Offset(direction == Direction.East ? 1 : -1, 0);
                }
            }
        }

        private Rectangle GetRectangle(HashSet<Point> corners)
        {
            int minX = corners.Min(p => p.X);
            Point NW_Corner = corners.Where(p => p.X == minX).MinBy(p => p.Y);
            corners.Remove(NW_Corner);

            Point NE_Corner = corners.Where(p => p.Y == NW_Corner.Y).MinBy(p => p.X);
            Point SW_Corner = corners.Where(p => p.X == minX).MinBy(p => p.Y);

            Point SE_Corner_Option = corners.FirstOrDefault(p => p.X == NE_Corner.X && p.Y == SW_Corner.Y, new Point(-1, -1));
            Point SE_Corner;
            if (SE_Corner_Option.X != -1)
            {
                SE_Corner = SE_Corner_Option;
            }
            else
            {
                try
                {
                    SW_Corner = corners.Where(p => p.X == NW_Corner.X).MinBy(p => p.Y);
                    SE_Corner = corners.Where(p => p.Y == SW_Corner.Y && p != SW_Corner).MinBy(p => p.X);
                    NE_Corner = corners.First(p => p.X == SE_Corner.X && p.Y == NW_Corner.Y);
                }
                catch
                {
                    NE_Corner = corners.Where(p => p.Y == NW_Corner.Y).MinBy(p => p.X);
                    SE_Corner = corners.Where(p => p.X == NE_Corner.X && p != NE_Corner).MinBy(p => p.Y);
                    SW_Corner = corners.First(p => p.X == SE_Corner.X && p.Y == NE_Corner.Y);
                }
            }

            if (corners.Count(p => p.Y == NE_Corner.Y) == 1) corners.Remove(NE_Corner);
            if (corners.Count(p => p.X == SW_Corner.X) == 1) corners.Remove(SW_Corner);
            if (corners.Count(p => p.X == SE_Corner.X) == 1 || corners.Count(p => p.Y == SE_Corner.Y) == 1) corners.Remove(SE_Corner);

            return new Rectangle(NW_Corner.X, NW_Corner.Y, NE_Corner.X - NW_Corner.X, SW_Corner.Y - NW_Corner.Y);
        }


        private void CheckRoomForDefault(Blueprint blueprint)
        {
            if (DefaultRequirementsMet) return;

            var space = blueprint.GetSize(Direction.North);
            if (space.Width * space.Height != 1) return;

            List<Placement> placements = Enum.GetValues<Direction>().ToList().ConvertAll(direction => _factory.CreatePlacement(blueprint, Point.Empty, direction));
            foreach (var placement in placements)
            {
                CheckDeadEnd(placement);
                CheckHallway(placement);
                CheckCorner(placement);
                CheckCross(placement);
                CheckTCross(placement);
            }
        }
        private void CheckDeadEnd(Placement placement)
        {
            if (_defaultRequirementsMet[DeadEnd]) return;
            if (
                placement.GetWall(Direction.North, 0) == WallType.Door &&
                placement.GetWall(Direction.East, 0) == WallType.Wall &&
                placement.GetWall(Direction.South, 0) == WallType.Wall &&
                placement.GetWall(Direction.West, 0) == WallType.Wall
                ) _defaultRequirementsMet[DeadEnd] = true;
        }
        private void CheckHallway(Placement placement)
        {
            if (_defaultRequirementsMet[Hallway]) return;
            if (
                placement.GetWall(Direction.North, 0) == WallType.Door &&
                placement.GetWall(Direction.East, 0) == WallType.Wall &&
                placement.GetWall(Direction.South, 0) == WallType.Door &&
                placement.GetWall(Direction.West, 0) == WallType.Wall
                ) _defaultRequirementsMet[Hallway] = true;
        }
        private void CheckCorner(Placement placement)
        {
            if (_defaultRequirementsMet[Corner]) return;
            if (
                placement.GetWall(Direction.North, 0) == WallType.Door &&
                placement.GetWall(Direction.East, 0) == WallType.Door &&
                placement.GetWall(Direction.South, 0) == WallType.Wall &&
                placement.GetWall(Direction.West, 0) == WallType.Wall
                ) _defaultRequirementsMet[Corner] = true;
        }
        private void CheckTCross(Placement placement)
        {
            if (_defaultRequirementsMet[TCross]) return;
            if (
                placement.GetWall(Direction.North, 0) == WallType.Door &&
                placement.GetWall(Direction.East, 0) == WallType.Door &&
                placement.GetWall(Direction.South, 0) == WallType.Door &&
                placement.GetWall(Direction.West, 0) == WallType.Wall
                ) _defaultRequirementsMet[TCross] = true;
        }
        private void CheckCross(Placement placement)
        {
            if (_defaultRequirementsMet[Cross]) return;
            if (
                placement.GetWall(Direction.North, 0) == WallType.Door &&
                placement.GetWall(Direction.East, 0) == WallType.Door &&
                placement.GetWall(Direction.South, 0) == WallType.Door &&
                placement.GetWall(Direction.West, 0) == WallType.Door
                ) _defaultRequirementsMet[Cross] = true;
        }
    }
}
