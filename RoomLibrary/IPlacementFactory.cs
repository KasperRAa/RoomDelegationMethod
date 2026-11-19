using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary
{
    public interface IPlacementFactory<Blueprint, Placement>
        where Blueprint : RoomBlueprint
        where Placement : RoomPlacement<Blueprint>
    {
        public Placement CreatePlacement(Blueprint r, Point location, Direction rotation);
    }
}
