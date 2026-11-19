using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Segmenters
{
    public sealed class NoneSegmenter : Segmenter
    {
        public NoneSegmenter() : base() { }

        public override SegmentationType GetSegmentationType(Rectangle space, Rectangle room) => SegmentationType.None;
    }
}
