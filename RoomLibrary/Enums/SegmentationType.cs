using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Enums
{
    /// <summary>
    /// Enum for the 4 types of segmentation
    /// </summary>
    public enum SegmentationType
    {
        /// <summary>
        /// Segmentation in every direction from every corner
        /// </summary>
        Full,
        /// <summary>
        /// Segmentation in 1 random direction from every corner
        /// </summary>
        Partial,
        /// <summary>
        /// Segmentation in 1 direction from every corner, rotating either clockwise or counter-clockwise
        /// </summary>
        Star,
        /// <summary>
        /// No segmentation
        /// </summary>
        None
    }
}
