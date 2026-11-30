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
    /// Segmenter, which always gives SegmentationType.None
    /// </summary>
    public sealed class NoneSegmenter : Segmenter
    {
        /// <summary>
        /// Default constructor
        /// </summary>
        public NoneSegmenter() : base() { }

        /// <summary>
        /// Function responsible for getting the SegmentationType
        /// </summary>
        /// <param name="space">The space within which the segmentation might occur
        /// <para>
        /// The space is not always the entire Building
        /// </para>
        /// </param>
        /// <param name="room">The position and size of the room being placed</param>
        /// <returns>SegmentationType.None</returns>
        public override SegmentationType GetSegmentationType(Rectangle space, Rectangle room) => SegmentationType.None;
    }
}
