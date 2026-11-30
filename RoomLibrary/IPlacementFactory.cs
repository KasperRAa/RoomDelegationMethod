using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary
{
    /// <summary>
    /// An interface for making Placements out of Blueprints
    /// </summary>
    /// <typeparam name="Blueprint">The class of RoomBlueprint used</typeparam>
    /// <typeparam name="Placement">The class of Placement used</typeparam>
    public interface IPlacementFactory<Blueprint, Placement>
        where Blueprint : RoomBlueprint
        where Placement : RoomPlacement<Blueprint>
    {
        /// <summary>
        /// Creates a Placement at a location, with a rotation, out of a Blueprint
        /// </summary>
        /// <param name="blueprint">The Blueprint used for the Placement</param>
        /// <param name="location">The location of the Placement</param>
        /// <param name="rotation">The rotation of the Placement</param>
        /// <returns>The Placement</returns>
        public Placement CreatePlacement(Blueprint blueprint, Point location, Direction rotation);
    }
}
