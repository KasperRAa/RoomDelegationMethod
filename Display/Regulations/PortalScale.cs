using Display.Chambers;
using RoomLibrary.Regulations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Display.Regulations
{
    internal class PortalScale : Scale<ChamberBlueprint, ChamberPlacement, House>
    {
        private uint _pow;

        public PortalScale(uint pow)
        {
            _pow = pow;
        }

        public override int CheckWeight(ChamberPlacement placement, House building)
        {
            var startPoint = building.GetStart().RoomSpace.Location;
            Point endPoint;
            try
            {
                endPoint = building.GetEnd().RoomSpace.Location;
            }
            catch
            {
                return 0;
            }
            var portalPoints = building.GetPortals();
            var thisPoint = placement.RoomSpace.Location;

            float distance = MathF.Max(GetDistance(startPoint, thisPoint), GetDistance(endPoint, thisPoint));
            foreach (var portalPoint in portalPoints) distance = MathF.Max(distance, GetDistance(startPoint, portalPoint.RoomSpace.Location));

            return (int)MathF.Pow(distance, _pow);
        }

        private float GetDistance(Point start, Point end)
        {
            float dx = start.X - end.X;
            float dy = start.Y - end.Y;
            float distance = MathF.Sqrt(dx * dx + dy * dy);

            return distance;
        }
    }
}
