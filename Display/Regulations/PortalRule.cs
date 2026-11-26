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
    internal class PortalRule : Rule<ChamberBlueprint, ChamberPlacement, House>
    {
        private uint _minDistance;

        public PortalRule(uint minDistance)
        {
            _minDistance = minDistance;
        }
        public override bool CheckLegality(ChamberPlacement placement, House building)
        {
            var startPoint = building.GetStart().RoomSpace.Location;
            Point endPoint;
            try
            {
                endPoint = building.GetEnd().RoomSpace.Location;
            }
            catch
            {
                return false;
            }
            var portalPoints = building.GetPortals();
            var thisPoint = placement.RoomSpace.Location;

            if (AreTooClose(thisPoint, startPoint)) return false;
            if (AreTooClose(thisPoint, endPoint)) return false;

            foreach (var portalPoint in portalPoints) if (AreTooClose(thisPoint, portalPoint.RoomSpace.Location)) return false;

            return true;
        }

        private bool AreTooClose(Point p1, Point p2)
        {
            float dx = p1.X - p2.X;
            float dy = p1.Y - p2.Y;
            float distance = MathF.Sqrt(dx * dx + dy * dy);

            return distance < _minDistance;
        }
    }
}
