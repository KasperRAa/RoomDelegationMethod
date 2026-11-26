using RoomLibrary;
using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Display.Chambers
{
    internal class ChamberPlacementFactory : IPlacementFactory<ChamberBlueprint, ChamberPlacement>
    {
        public ChamberPlacement CreatePlacement(ChamberBlueprint r, Point location, Direction rotation) => new ChamberPlacement(r, location, rotation);
    }
}
