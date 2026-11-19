using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Segmenters
{
    public sealed class DimensionsSegmenter : Segmenter
    {
        private int _dimensions;
        private SegmentationType _segmentationType;

        public DimensionsSegmenter(int dimensions, SegmentationType segmentationType) : base()
        {
            if (segmentationType == SegmentationType.None) throw new ArgumentException($"{GetType().Name} cannot use {SegmentationType.None}, consider using {typeof(NoneSegmenter).Name} instead");

            _dimensions = dimensions;
            _segmentationType = segmentationType;
        }

        public override SegmentationType GetSegmentationType(Rectangle space, Rectangle room) => _dimensions < space.Width && _dimensions < space.Height ? _segmentationType : SegmentationType.None;
    }
}
