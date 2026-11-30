using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Enums
{
    /// <summary>
    /// Enum for the types of walls
    /// </summary>
    public enum WallType
    {
        /// <summary>
        /// No wall, passable
        /// </summary>
        None,
        /// <summary>
        /// A wall, impassable
        /// </summary>
        Wall,
        /// <summary>
        /// A door, passable
        /// </summary>
        Door
    }
}
