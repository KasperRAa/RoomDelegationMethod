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
        private Size _size { get; }

        private WallType[] _northWall;
        private WallType[] _eastWall;
        private WallType[] _southWall;
        private WallType[] _westWall;

        public RoomBlueprint(int width, int height)
        {
            _size = new Size(width, height);

            _northWall = new WallType[width];
            _southWall = new WallType[width];
            for (int i = 0; i < width; i++)
            {
                _northWall[i] = WallType.Wall;
                _southWall[i] = WallType.Wall;
            }

            _westWall = new WallType[height];
            _eastWall = new WallType[height];
            for (int i = 0; i < height; i++)
            {
                _eastWall[i] = WallType.Wall;
                _westWall[i] = WallType.Wall;
            }
        }

        public Size GetSize(Direction rotation)
        {
            if (rotation == Direction.North || rotation == Direction.South) return _size;
            else return new Size(_size.Height, _size.Width);
        }
        public void SetWall(Direction direction, int wallSegment, WallType wall)
        {
            switch (direction)
            {
                case Direction.North:
                    _northWall[wallSegment] = wall;
                    return;
                case Direction.South:
                    _southWall[wallSegment] = wall;
                    return;
                case Direction.West:
                    _westWall[wallSegment] = wall;
                    return;
                case Direction.East:
                    _eastWall[wallSegment] = wall;
                    return;
                default:
                    return;
            }
        }

        public WallType GetWall_North(Direction rotation, int wallSegment)
        {
            switch (rotation)
            {
                case Direction.North:
                    return GetWall(Direction.North, wallSegment, false);
                case Direction.East:
                    return GetWall(Direction.West, wallSegment, true);
                case Direction.South:
                    return GetWall(Direction.South, wallSegment, true);
                case Direction.West:
                    return GetWall(Direction.East, wallSegment, false);
                default:
                    throw new Exception();
            }
        }
        public WallType GetWall_East(Direction rotation, int wallSegment)
        {
            switch (rotation)
            {
                case Direction.North:
                    return GetWall(Direction.East, wallSegment, false);
                case Direction.East:
                    return GetWall(Direction.North, wallSegment, false);
                case Direction.South:
                    return GetWall(Direction.West, wallSegment, true);
                case Direction.West:
                    return GetWall(Direction.South, wallSegment, true);
                default:
                    throw new Exception();
            }
        }
        public WallType GetWall_South(Direction rotation, int wallSegment)
        {
            switch (rotation)
            {
                case Direction.North:
                    return GetWall(Direction.South, wallSegment, false);
                case Direction.East:
                    return GetWall(Direction.East, wallSegment, true);
                case Direction.South:
                    return GetWall(Direction.North, wallSegment, true);
                case Direction.West:
                    return GetWall(Direction.West, wallSegment, false);
                default:
                    throw new Exception();
            }
        }
        public WallType GetWall_West(Direction rotation, int wallSegment)
        {
            switch (rotation)
            {
                case Direction.North:
                    return GetWall(Direction.West, wallSegment, false);
                case Direction.East:
                    return GetWall(Direction.South, wallSegment, false);
                case Direction.South:
                    return GetWall(Direction.East, wallSegment, true);
                case Direction.West:
                    return GetWall(Direction.North, wallSegment, true);
                default:
                    throw new Exception();
            }
        }

        private WallType GetWall(Direction side, int wallSegment, bool isMirrored)
        {
            int dimension;
            if (side == Direction.North || side == Direction.South) dimension = _size.Width;
            else dimension = _size.Height;

            int pos = isMirrored ? dimension - wallSegment - 1 : wallSegment;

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
