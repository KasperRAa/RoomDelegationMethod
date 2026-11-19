using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Segmenters
{
    public sealed class AreaSegmenter : Segmenter
    {
        private int _area;
        private SegmentationType _segmentationType;

        public AreaSegmenter(int area, SegmentationType segmentationType) : base()
        {
            if (segmentationType == SegmentationType.None) throw new ArgumentException($"{GetType().Name} cannot use {SegmentationType.None}, consider using {typeof(NoneSegmenter).Name} instead");

            _area = area;
            _segmentationType = segmentationType;
        }

        public override SegmentationType GetSegmentationType(Rectangle space, Rectangle room) => _area < space.Width * space.Height ? _segmentationType : SegmentationType.None;
    }
}
