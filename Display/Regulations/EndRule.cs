using Display.Chambers;
using RoomLibrary.Regulations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Display.Regulations
{
    internal class EndRule : Rule<ChamberBlueprint, ChamberPlacement, House>
    {
        public override bool CheckLegality(ChamberPlacement placement, House building)
        {
            var houseSize = building.FloorSpace.Size;
            var startPoint = building.GetStart().RoomSpace.Location;
            var endPoint = placement.RoomSpace.Location;

            int halfWidth = houseSize.Width / 2;
            int halfHeight = houseSize.Height / 2;

            bool startIsLeft, startIsTop;
            startIsLeft = halfWidth > startPoint.X;
            startIsTop = halfHeight > startPoint.Y;

            bool endIsLeft, endIsTop;
            endIsLeft = halfWidth > endPoint.X;
            endIsTop = halfHeight > endPoint.Y;

            return startIsLeft != endIsLeft && startIsTop != endIsTop;
        }
    }
}
