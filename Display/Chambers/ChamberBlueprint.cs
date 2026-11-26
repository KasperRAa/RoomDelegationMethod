using RoomLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Display.Chambers
{
    internal class ChamberBlueprint : RoomBlueprint
    {
        public ChamberBlueprint(int width, int height, Color color, string text) : base(width, height)
        {
            Color = color;
            InverseColor = Color.FromArgb(255 - color.R, 255 - color.G, 255 - color.B);
            Text = text;
        }

        public Color Color { get; }
        public Color InverseColor { get; }
        public string Text { get; }
    }
}
