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
    /// A segmenter, which returns a SegmentationType based on the dimensions of the space
    /// </summary>
    public sealed class AreaSegmenter : Segmenter
    {
        private int _area;
        private SegmentationType _segmentationType;

        /// <summary>
        /// AreaSegmenter constructor
        /// </summary>
        /// <param name="area">The value, which the area must be greater than for the given SegmentationType to be used</param>
        /// <param name="segmentationType">The SegmentationType given if the room's area is more than thresshold</param>
        /// <exception cref="ArgumentException">Exception thrown if SegmentationType.None is given</exception>
        public AreaSegmenter(int area, SegmentationType segmentationType) : base()
        {
            if (segmentationType == SegmentationType.None) throw new ArgumentException($"{GetType().Name} cannot use {SegmentationType.None}, consider using {typeof(NoneSegmenter).Name} instead");

            _area = area;
            _segmentationType = segmentationType;
        }

        /// <summary>
        /// Function responsible for getting the SegmentationType, depending on the area of the space
        /// </summary>
        /// <param name="space">The space within which the segmentation might occur
        /// <para>
        /// The space is not always the entire Building
        /// </para>
        /// </param>
        /// <param name="room">The position and size of the room being placed</param>
        /// <returns>Either no segmentation or the class's segmentaion</returns>
        public override SegmentationType GetSegmentationType(Rectangle space, Rectangle room) => _area < space.Width * space.Height ? _segmentationType : SegmentationType.None;
    }
}
