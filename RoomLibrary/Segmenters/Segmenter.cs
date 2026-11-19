using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.Segmenters
{
    public abstract class Segmenter
    {

        protected Segmenter() { }

        public abstract SegmentationType GetSegmentationType(Rectangle space, Rectangle room);

        public override string ToString() => GetType().Name;
    }
}
