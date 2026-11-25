using RoomLibrary.Regulations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.InternalOnly
{
    internal class RegulatedBlueprint<Blueprint, Placement, Building>
        where Blueprint : RoomBlueprint
        where Placement : RoomPlacement<Blueprint>
        where Building : Floor<Blueprint, Placement, Building>
    {
        public Regulation<Blueprint, Placement, Building> Regulation { get; private set; }
        public Blueprint RoomBlueprint { get; private set; }
        public int Count;

        public RegulatedBlueprint(Blueprint roomBlueprint, Regulation<Blueprint, Placement, Building> regulation, int count = int.MaxValue)
        {
            RoomBlueprint = roomBlueprint;
            Regulation = regulation;
            Count = count;
        }
    }
}
