using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.InternalOnly
{
    internal sealed class RectangleClippings
    {
        public bool WestClip;
        public bool NorthClip;
        public bool EastClip;
        public bool SouthClip;

        public bool NorthWestClip;
        public bool NorthEastClip;
        public bool SouthWestClip;
        public bool SouthEastClip;

        public RectangleClippings(Rectangle rect1, Rectangle rect2)
        {
            WestClip = rect1.Left == rect2.Left;
            NorthClip = rect1.Top == rect2.Top;
            EastClip = rect1.Right == rect2.Right;
            SouthClip = rect1.Bottom == rect2.Bottom;

            NorthWestClip = WestClip && NorthClip;
            NorthEastClip = EastClip && NorthClip;
            SouthWestClip = WestClip && SouthClip;
            SouthEastClip = EastClip && SouthClip;
        }
    }
}
