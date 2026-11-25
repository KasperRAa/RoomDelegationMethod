using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary
{
    public abstract class RoomPlacement<T> where T : RoomBlueprint
    {

        public Rectangle RoomSpace { get; private set; }
        public Direction Rotation { get; private set; }

        protected T Blueprint { get; }
        public bool IsTraversable { get => Blueprint.IsTraversable; }

        public bool IsLegal { get; set; }
        public int Weight { get; set; }

        public RoomPlacement(T blueprint, Point location, Direction rotation)
        {
            Blueprint = blueprint;

            Rotation = rotation;

            RoomSpace = new Rectangle(location, blueprint.GetSize(rotation));

            IsLegal = true;
            Weight = 1;
        }

        public WallType GetWall(Direction direction, int segment)
        {
            switch (direction)
            {
                case Direction.North:
                    return Blueprint.GetWall_North(Rotation, segment);
                case Direction.East:
                    return Blueprint.GetWall_East(Rotation, segment);
                case Direction.South:
                    return Blueprint.GetWall_South(Rotation, segment);
                case Direction.West:
                    return Blueprint.GetWall_West(Rotation, segment);
                default:
                    throw new Exception();
            }
        }

        public override int GetHashCode() => RoomSpace.Location.GetHashCode();
    }
}
