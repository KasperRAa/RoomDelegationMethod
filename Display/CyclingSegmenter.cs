using RoomLibrary.Enums;
using RoomLibrary.Segmenters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Display
{
    internal sealed class CyclingSegmenter : Segmenter
    {
        private int _index = 0;
        private SegmentationType[] _segmentationTypes = Enum.GetValues<SegmentationType>();

        public CyclingSegmenter() : base() { }

        public override SegmentationType GetSegmentationType(Rectangle space, Rectangle room)
        {
            int len = _segmentationTypes.Length;
            _index = _index % len;
            return _segmentationTypes[_index++];
        }
    }
}
