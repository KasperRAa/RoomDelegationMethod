using Display.Chambers;
using RoomLibrary.Regulations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Display.Regulations
{
    internal class PortalRegulation : Regulation<ChamberBlueprint, ChamberPlacement, House>
    {
        public PortalRegulation(uint pow, uint minDistance)
        {
            AddRule(new PortalRule(minDistance));
            AddScale(new PortalScale(pow));
        }
    }
}
