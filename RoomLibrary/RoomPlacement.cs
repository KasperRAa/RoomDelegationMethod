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
    /// <summary>
    /// The placement of a Blueprint, with position and rotation
    /// </summary>
    /// <typeparam name="T">The class of RoomBlueprint used</typeparam>
    public abstract class RoomPlacement<T> where T : RoomBlueprint
    {
        /// <summary>
        /// The position and size of the Placement
        /// </summary>
        public Rectangle RoomSpace { get; private set; }
        /// <summary>
        /// The rotation of the Placement
        /// </summary>
        public Direction Rotation { get; private set; }

        /// <summary>
        /// The Blueprint
        /// </summary>
        protected T Blueprint { get; }
        /// <summary>
        /// Whether or not the Blueprint is traversable
        /// </summary>
        public bool IsTraversable { get => Blueprint.IsTraversable; }

        /// <summary>
        /// Whether or not the Placement is legal
        /// </summary>
        public bool IsLegal { get; set; }
        /// <summary>
        /// The weight of the Placement, for a weighted-random-selection
        /// </summary>
        public int Weight { get; set; }

        /// <summary>
        /// RoomPlacement constructor
        /// </summary>
        /// <param name="blueprint">The Blueprint</param>
        /// <param name="location">The location</param>
        /// <param name="rotation">The rotation</param>
        public RoomPlacement(T blueprint, Point location, Direction rotation)
        {
            Blueprint = blueprint;

            Rotation = rotation;

            RoomSpace = new Rectangle(location, blueprint.GetSize(rotation));

            IsLegal = true;
            Weight = 1;
        }

        /// <summary>
        /// Get the WallType at 'segment' on 'direction'
        /// </summary>
        /// <param name="direction">The side of the Placement</param>
        /// <param name="segment">The segment of the wall</param>
        /// <returns>The WallType at the segment on the side</returns>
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

        /// <summary>
        /// Get the HashCode based on the location of the Placement
        /// </summary>
        /// <returns>A hash</returns>
        public override int GetHashCode() => RoomSpace.Location.GetHashCode();
    }
}
