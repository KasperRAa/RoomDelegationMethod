using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.InternalOnly
{
    internal class SegmentationDirections
    {
        public bool NW_Up;
        public bool NW_Left;
        public bool NE_Up;
        public bool NE_Right;
        public bool SW_Down;
        public bool SW_Left;
        public bool SE_Down;
        public bool SE_Right;

        public SegmentationDirections(SegmentationType segmentationType, Random random)
        {
            if (segmentationType == SegmentationType.Full)
            {
                NW_Up = true;
                NW_Left = true;
                NE_Up = true;
                NE_Right = true;
                SW_Down = true;
                SW_Left = true;
                SE_Down = true;
                SE_Right = true;
            }
            else if (segmentationType == SegmentationType.Partial)
            {
                NW_Up = random.Next(2) == 1;
                NW_Left = !NW_Up;
                NE_Up = random.Next(2) == 1;
                NE_Right = !NE_Up;
                SW_Down = random.Next(2) == 1;
                SW_Left = !SW_Down;
                SE_Down = random.Next(2) == 1;
                SE_Right = !SE_Down;
            }
            else if (segmentationType == SegmentationType.Star)
            {
                bool isClockwise = random.Next(2) == 1;
                NW_Up = isClockwise;
                NW_Left = !NW_Up;
                NE_Up = !isClockwise;
                NE_Right = !NE_Up;
                SW_Down = !isClockwise;
                SW_Left = !SW_Down;
                SE_Down = isClockwise;
                SE_Right = !SE_Down;
            }
            else throw new NotImplementedException($"SegmentationType \"{segmentationType}\" is not supported here");
        }
    }
}
