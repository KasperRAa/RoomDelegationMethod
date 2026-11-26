using Display.Chambers;
using RoomLibrary.Regulations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Display.Regulations
{
    internal class EndRegulation : Regulation<ChamberBlueprint, ChamberPlacement, House>
    {
        public EndRegulation(uint pow)
        {
            AddRule(new EndRule());
            AddScale(new EndScale(pow));
        }
    }
}
