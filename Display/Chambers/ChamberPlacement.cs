using RoomLibrary;
using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Display.Chambers
{
    internal class ChamberPlacement : RoomPlacement<ChamberBlueprint>
    {

        public Color Color { get; private set; }
        public Color InverseColor { get; private set; }
        public string Text { get; private set; }

        public ChamberPlacement(ChamberBlueprint blueprint, Point location, Direction rotation) : base(blueprint, location, rotation)
        {
            Color = Blueprint.Color;
            InverseColor = Blueprint.InverseColor;
            Text = IsTraversable ? Blueprint.Text + $"\n{Rotation}" : string.Empty;
        }

    }
}
