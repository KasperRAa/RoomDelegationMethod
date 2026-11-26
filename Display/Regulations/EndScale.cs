using Display.Chambers;
using RoomLibrary.Regulations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Display.Regulations
{
    internal class EndScale : Scale<ChamberBlueprint, ChamberPlacement, House>
    {
        private uint _pow;

        public EndScale(uint pow)
        {
            _pow = pow;
        }

        public override int CheckWeight(ChamberPlacement placement, House building)
        {
            var startPoint = building.GetStart().RoomSpace.Location;
            var endPoint = placement.RoomSpace.Location;

            float dx = startPoint.X - endPoint.X;
            float dy = startPoint.Y - endPoint.Y;
            float distance = MathF.Sqrt(dx * dx + dy * dy);

            return (int)MathF.Pow(distance, _pow);
        }
    }
}
