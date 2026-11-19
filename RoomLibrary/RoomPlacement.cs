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

        protected T Blueprint { get; set; }

        public RoomPlacement(T blueprint, Point location, Direction rotation)
        {
            Blueprint = blueprint;

            Rotation = rotation;

            RoomSpace = new Rectangle(location, blueprint.GetSize(rotation));
        }

        public WallType GetWall(Direction direction, int pos)
        {
            switch (direction)
            {
                case Direction.North:
                    return Blueprint.GetWall_North(Rotation, pos);
                case Direction.East:
                    return Blueprint.GetWall_East(Rotation, pos);
                case Direction.South:
                    return Blueprint.GetWall_South(Rotation, pos);
                case Direction.West:
                    return Blueprint.GetWall_West(Rotation, pos);
                default:
                    throw new Exception();
            }
        }

        public override int GetHashCode() => RoomSpace.Location.GetHashCode();
    }
}
