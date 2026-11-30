using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Segmenters
{
    /// <summary>
    /// The abstract class used for segmentation
    /// </summary>
    public abstract class Segmenter
    {
        /// <summary>
        /// Default constructor
        /// </summary>
        protected Segmenter() { }

        /// <summary>
        /// The function, which gives the SegmentationType
        /// </summary>
        /// <param name="space">The space within which the segmentation might occur
        /// <para>
        /// The space is not always the entire Building
        /// </para>
        /// </param>
        /// <param name="room">The position and size of the room being placed</param>
        /// <returns>The SegmentationType used</returns>
        public abstract SegmentationType GetSegmentationType(Rectangle space, Rectangle room);

        /// <summary>
        /// Overriden ToString
        /// </summary>
        /// <returns>Name of the Segmenter</returns>
        public override string ToString() => GetType().Name;
    }
}
