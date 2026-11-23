using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary
{
    public class RoomBlueprint
    {
        public bool IsTraversable { get; private set; }

        private Size _size { get; }

        private WallType[] _northWall;
        private WallType[] _eastWall;
        private WallType[] _southWall;
        private WallType[] _westWall;

        private int _doorCount;

        public RoomBlueprint(int width, int height)
        {
            _size = new Size(width, height);

            _northWall = new WallType[width];
            _southWall = new WallType[width];
            for (int i = 0; i < width; i++)
            {
                SetWall(Direction.North, i, false);
                SetWall(Direction.South, i, false);
            }

            _westWall = new WallType[height];
            _eastWall = new WallType[height];
            for (int i = 0; i < height; i++)
            {
                SetWall(Direction.East, i, false);
                SetWall(Direction.West, i, false);
            }
        }

        public Size GetSize(Direction rotation)
        {
            if (rotation == Direction.North || rotation == Direction.South) return _size;
            else return new Size(_size.Height, _size.Width);
        }
        public void SetWall(Direction direction, int segment, bool isDoor)
        {
            WallType type = isDoor ? WallType.Door : WallType.Wall;
            WallType[] side;
            switch (direction)
            {
                case Direction.North:
                    side = _northWall;
                    break;
                case Direction.South:
                    side = _southWall;
                    break;
                case Direction.West:
                    side = _westWall;
                    break;
                case Direction.East:
                    side = _eastWall;
                    break;
                default:
                    throw new Exception();
            }

            if (side[segment] == WallType.Wall && type == WallType.Door) _doorCount++;
            if (side[segment] == WallType.Door && type == WallType.Wall) _doorCount--;
            IsTraversable = _doorCount != 0;

            side[segment] = type;

            return;
        }

        public WallType GetWall_North(Direction rotation, int segment)
        {
            switch (rotation)
            {
                case Direction.North:
                    return GetWall(Direction.North, segment, false);
                case Direction.East:
                    return GetWall(Direction.West, segment, true);
                case Direction.South:
                    return GetWall(Direction.South, segment, true);
                case Direction.West:
                    return GetWall(Direction.East, segment, false);
                default:
                    throw new Exception();
            }
        }
        public WallType GetWall_East(Direction rotation, int segment)
        {
            switch (rotation)
            {
                case Direction.North:
                    return GetWall(Direction.East, segment, false);
                case Direction.East:
                    return GetWall(Direction.North, segment, false);
                case Direction.South:
                    return GetWall(Direction.West, segment, true);
                case Direction.West:
                    return GetWall(Direction.South, segment, true);
                default:
                    throw new Exception();
            }
        }
        public WallType GetWall_South(Direction rotation, int segment)
        {
            switch (rotation)
            {
                case Direction.North:
                    return GetWall(Direction.South, segment, false);
                case Direction.East:
                    return GetWall(Direction.East, segment, true);
                case Direction.South:
                    return GetWall(Direction.North, segment, true);
                case Direction.West:
                    return GetWall(Direction.West, segment, false);
                default:
                    throw new Exception();
            }
        }
        public WallType GetWall_West(Direction rotation, int segment)
        {
            switch (rotation)
            {
                case Direction.North:
                    return GetWall(Direction.West, segment, false);
                case Direction.East:
                    return GetWall(Direction.South, segment, false);
                case Direction.South:
                    return GetWall(Direction.East, segment, true);
                case Direction.West:
                    return GetWall(Direction.North, segment, true);
                default:
                    throw new Exception();
            }
        }

        private WallType GetWall(Direction side, int segment, bool isMirrored)
        {
            int dimension;
            if (side == Direction.North || side == Direction.South) dimension = _size.Width;
            else dimension = _size.Height;

            int pos = isMirrored ? dimension - segment - 1 : segment;

            switch (side)
            {
                case Direction.North:
                    return _northWall[pos];
                case Direction.East:
                    return _eastWall[pos];
                case Direction.South:
                    return _southWall[pos];
                case Direction.West:
                    return _westWall[pos];
                default:
                    throw new Exception();
            }
        }
    }
}
