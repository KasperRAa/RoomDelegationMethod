using Display.Chambers;
using Display.Regulations;
using Microsoft.VisualBasic;
using RoomLibrary;
using RoomLibrary.Enums;
using RoomLibrary.Segmenters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Display
{
    public partial class DisplayForm : Form
    {
        private const int RoomRows = 25;
        private const int RoomColumns = 25;
        private readonly int RoomSize;

        private Brush _emptyBrush = Brushes.White;
        private Brush _blueprintBrush = Brushes.Blue;
        private Brush _pathBrush = Brushes.Red;
        private Brush _roomBrush = Brushes.DarkRed;
        private Brush _backgroundBrush = Brushes.Black;

        private Pen _wallPen = Pens.Black;
        private Pen _doorPen = Pens.LightGreen;
        private Pen _pathPen = Pens.Red;

        private IReadOnlyList<Segmenter> _segmenters = new List<Segmenter>()
        {
            new FullSegmenter(),
            new PartialSegmenter(),
            new StarSegmenter(),
            new NoneSegmenter(),
            new AreaSegmenter((int)MathF.Sqrt(RoomRows * RoomColumns), SegmentationType.Star),
            new DimensionsSegmenter((int)MathF.Sqrt(MathF.Sqrt(RoomRows * RoomColumns)), SegmentationType.Star),
            new CyclingSegmenter()
        };
        private int _segmenterIndex = 0;
        private Segmenter _selectedSegmenter
        {
            get
            {
                return _segmenters[_segmenterIndex];
            }
        }

        private House? _house;

        private Point? _start;
        private Point? _end;

        private float? _loadingPercentage;

        public DisplayForm()
        {
            RoomSize = (int)(50 * Font.Size / 12);
            InitializeComponent();
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            DoubleBuffered = true;

            Font = new Font(Font.FontFamily, 7 * RoomSize / 50);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }

            if (keyData == Keys.Space) { TakeStep(); Invalidate(); Update(); return true; }

            if (keyData == Keys.Enter) { if (_house is null) NewHouse(); AnimateConstruction(); return true; }

            if (keyData == Keys.Back) { if (_house is null) NewHouse(); _house?.ConstructHouse(); Invalidate(); return true; }

            if (keyData == Keys.R) { _house = null; _start = null; _end = null; _loadingPercentage = null; Invalidate(); return true; }

            if (keyData == Keys.Left) { _segmenterIndex = (_segmenters.Count + _segmenterIndex - 1) % _segmenters.Count; Invalidate(); return true; }

            if (keyData == Keys.Right) { _segmenterIndex = (_segmenterIndex + 1) % _segmenters.Count; Invalidate(); return true; }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            Point point = new Point((e.X - 1) / (RoomSize + 1), (e.Y - 1) / (RoomSize + 1));

            if (_house is null || !_house.IsConstructed) TakeStep();
            else if (e.Button == MouseButtons.Left && _end != point) _start = point;
            else if (e.Button == MouseButtons.Right && _start != point) _end = point;
            else if (e.Button == MouseButtons.Middle) { _start = null; _end = null; }

            Invalidate();

            base.OnMouseClick(e);
        }

        private void TakeStep()
        {
            if (_house is null)
            {
                NewHouse();
                return;
            }

            if (_loadingPercentage is not null)
            {
                _loadingPercentage = null;
                return;
            }

            if (!_house.IsConstructed)
            {
                _house.PlaceAnyRoom();
                return;
            }

            if (_house.IsConstructed)
            {
                Random rng = new();

                if (_start is null)
                {
                    _start = new Point(rng.Next(_house.FloorSpace.Width), rng.Next(_house.FloorSpace.Height));
                    return;
                }
                _end = _start;

                while (_end == _start)
                {
                    _start = new Point(rng.Next(_house.FloorSpace.Width), rng.Next(_house.FloorSpace.Height));
                }

                return;
            }
        }

        private void NewHouse()
        {
            Settings settings = new Settings();
            _house = new House(RoomColumns, RoomRows, _selectedSegmenter, settings);
            FillLegalRooms();
        }

        private void AnimateConstruction()
        {
            ArgumentNullException.ThrowIfNull(_house);
            if (_house.IsConstructed) return;

            var sw = Stopwatch.StartNew();
            while (!_house.IsConstructed)
            {
                _house.PlaceAnyRoom();
                if (sw.Elapsed.TotalMilliseconds > 1000 / 60)
                {
                    _loadingPercentage = _house.ConstructionPercentage;
                    Invalidate();
                    Update();
                    sw.Restart();
                }
            }
            _loadingPercentage = 100;
            Invalidate();
            Update();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.FillRectangle(_emptyBrush, g.ClipBounds);

            if (_house is null)
            {
                string[] strings =
                {
                    "Info:",
                    $"\t{g.ClipBounds.Size}",
                    $"\t{{{RoomColumns} * {RoomRows} = {RoomColumns * RoomRows}}}",
                    "Press [SPACE] to take a step in the process",
                    "Press [ENTER] to complete the process",
                    "Press [BACK] to complete the process without percentage-update",
                    "Press [R] to return to start",
                    "Press [MOUSE] to modify the path, after construction",
                    "Press [LEFT] and [RIGHT] to change SegmentationTypes",
                    $"\t{{{string.Join(", ", _segmenters)}}}",
                    $"\t\t{_selectedSegmenter}"
                };
                
                DrawText(g, strings);
                return;
            }

            if (_loadingPercentage is not null)
            {
                g.FillRectangle(_backgroundBrush, g.ClipBounds);
                DrawCenterTextBlock(g, $"{_loadingPercentage:0.00}%");
                return;
            }

            DrawDots(g);
            DrawWalls(g);
            DrawSpace(g);

            if (_house.IsConstructed)
            {
                List<Point> path = _start.HasValue && _end.HasValue ? _house.GetPath(_start.Value, _end.Value) : new();

                DrawPath_Rooms(g, path);
                DrawPath_Chambers(g, path);
            }
            else
            {
                DrawCenterTextBlock(g, $"{_house.ConstructionPercentage:0.00}%");
            }
        }

        private void DrawText(Graphics g, IReadOnlyList<string> strings)
        {
            for (int i = 0; i < strings.Count; i++)
            {
                g.DrawString(strings[i], Font, _blueprintBrush, new Point(0, Font.Height * i));
            }
        }
        private void DrawDots(Graphics g)
        {
            float radius = RoomSize * 0.1f;
            for (int x = 0; x <= RoomColumns; x++)
            {
                for (int y = 0; y <= RoomRows; y++)
                {
                    g.FillEllipse(_blueprintBrush,
                        new RectangleF(
                            x * RoomSize - radius / 2 + x,
                            y * RoomSize - radius / 2 + y,
                            radius, radius
                            )
                        );
                }
            }
        }
        private void DrawWalls(Graphics g)
        {
            if (_house is null) return;

            for (int x = 0; x < RoomColumns; x++)
            {
                for (int y = 0; y <= RoomRows; y++)
                {
                    DrawWall(g, _house.GetHorizontalWall(x, y), new Point(x * RoomSize + x, y * RoomSize + y), new Point((x + 1) * RoomSize + x + 1, y * RoomSize + y));
                }
            }


            for (int x = 0; x <= RoomColumns; x++)
            {
                for (int y = 0; y < RoomRows; y++)
                {
                    DrawWall(g, _house.GetVerticalWall(x, y), new Point(x * RoomSize + x, y * RoomSize + y), new Point(x * RoomSize + x, (y + 1) * RoomSize + y + 1));
                }
            }
        }
        private void DrawWall(Graphics g, WallType wallType, Point start, Point end)
        {
            switch (wallType)
            {
                case WallType.Wall:
                    g.DrawLine(_wallPen, start, end);
                    break;
                case WallType.Door:
                    float dx = (end.X - start.X);
                    float dy = (end.Y - start.Y);

                    PointF point1 = start;
                    PointF point2 = new PointF(point1.X + dx / 4, point1.Y + dy / 4);
                    PointF point3 = new PointF(point2.X + dx / 2, point2.Y + dy / 2); ;
                    PointF point4 = end;
                    g.DrawLine(_wallPen, point1, point2);
                    g.DrawLine(_doorPen, point2, point3);
                    g.DrawLine(_wallPen, point3, point4);
                    break;
                default:
                    break;
            }
        }
        private void DrawSpace(Graphics g)
        {
            if (_house is null) return;

            var rooms = _house.GetAllPlacedRooms();

            foreach (var room in rooms)
            {
                Size size = room.RoomSpace.Size;
                Rectangle rect = new Rectangle(
                    room.RoomSpace.X * RoomSize + room.RoomSpace.X + 1,
                    room.RoomSpace.Y * RoomSize + room.RoomSpace.Y + 1,
                    size.Width * RoomSize + size.Width - 1,
                    size.Height * RoomSize + size.Height - 1
                    );

                g.FillRectangle(new SolidBrush(room.Color), rect);

                var point = rect.Location;
                g.DrawString(room.Text, Font, new SolidBrush(room.InverseColor), point);
            }
        }
        private void DrawPath_Chambers(Graphics g, List<Point> path)
        {
            if (_house is null) return;

            if (_start.HasValue) g.FillEllipse(_pathBrush, _start.Value.X * (RoomSize + 1) + 1 + RoomSize / 4, _start.Value.Y * (RoomSize + 1) + 1 + RoomSize / 4, RoomSize / 2, RoomSize / 2);
            if (_end.HasValue) g.FillEllipse(_pathBrush, _end.Value.X * (RoomSize + 1) + 1 + RoomSize / 4, _end.Value.Y * (RoomSize + 1) + 1 + RoomSize / 4, RoomSize / 2, RoomSize / 2);

            for (int i = 1; i < path.Count; i++)
                g.DrawLine(
                    _pathPen, path[i - 1].X * (RoomSize + 1) + RoomSize / 2,
                    path[i - 1].Y * (RoomSize + 1) + RoomSize / 2,
                    path[i].X * (RoomSize + 1) + RoomSize / 2,
                    path[i].Y * (RoomSize + 1) + RoomSize / 2
                    );
        }
        private void DrawPath_Rooms(Graphics g, List<Point> path)
        {
            if (_house is null) return;

            var rooms = _house.GetAllPlacedRooms().ToHashSet();
            rooms.Clear();

            foreach (var point in path) rooms.Add(_house.GetRoomAt(point));

            foreach (var room in rooms)
            {
                var space = room.RoomSpace;
                g.FillRectangle(_roomBrush, new Rectangle(
                    space.X * (RoomSize + 1) + 1,
                    space.Y * (RoomSize + 1) + 1,
                    space.Width * (RoomSize + 1) - 1,
                    space.Height * (RoomSize + 1) - 1
                    ));
            }

            if (_start.HasValue) g.FillEllipse(_pathBrush, _start.Value.X * (RoomSize + 1) + 1 + RoomSize / 4, _start.Value.Y * (RoomSize + 1) + 1 + RoomSize / 4, RoomSize / 2, RoomSize / 2);
            if (_end.HasValue) g.FillEllipse(_pathBrush, _end.Value.X * (RoomSize + 1) + 1 + RoomSize / 4, _end.Value.Y * (RoomSize + 1) + 1 + RoomSize / 4, RoomSize / 2, RoomSize / 2);
        }
        private void DrawCenterTextBlock(Graphics g, string text)
        {
            var textSize = g.MeasureString(text, Font);
            var corner = new PointF((int)(g.ClipBounds.Width / 2 - textSize.Width / 2), (int)(g.ClipBounds.Height / 2 - textSize.Height / 2));
            g.FillRectangle(Brushes.White, new RectangleF(corner, textSize));
            g.DrawString(text, Font, Brushes.Black, corner);
        }


        private void FillLegalRooms()
        {
            ArgumentNullException.ThrowIfNull(_house);
            const byte a = 64;
            const byte b = byte.MaxValue - a;

            ChamberBlueprint r0 = new(1, 1, Color.FromArgb(0, 0, 0), "Rock");
            _house.AddDefaultBlueprint(r0);

            ChamberBlueprint r1 = new(1, 1, Color.FromArgb(a, a, a), "Blind");
            r1.SetWall(Direction.South, 0, true);
            _house.AddDefaultBlueprint(r1);

            ChamberBlueprint r2 = new(1, 1, Color.FromArgb(a, a, b), "Hall");
            r2.SetWall(Direction.South, 0, true);
            r2.SetWall(Direction.North, 0, true);
            _house.AddDefaultBlueprint(r2);

            //ChamberBlueprint longHall = new(1, 3, Color.FromArgb(a, a, b), "Hallll");
            //longHall.SetWall(Direction.South, 0, true);
            //longHall.SetWall(Direction.North, 0, true);
            //_house.AddStandardBlueprint(longHall, new());

            ChamberBlueprint r3 = new(1, 1, Color.FromArgb(a, b, a), "Joint");
            r3.SetWall(Direction.South, 0, true);
            r3.SetWall(Direction.East, 0, true);
            r3.SetWall(Direction.North, 0, true);
            _house.AddDefaultBlueprint(r3);

            ChamberBlueprint r4 = new(1, 1, Color.FromArgb(a, b, b), "Cross");
            r4.SetWall(Direction.South, 0, true);
            r4.SetWall(Direction.East, 0, true);
            r4.SetWall(Direction.North, 0, true);
            r4.SetWall(Direction.West, 0, true);
            _house.AddDefaultBlueprint(r4);

            ChamberBlueprint r5 = new(1, 1, Color.FromArgb(b, a, a), "Corner");
            r5.SetWall(Direction.South, 0, true);
            r5.SetWall(Direction.East, 0, true);
            _house.AddDefaultBlueprint(r5);

            int priority = (int)MathF.Ceiling(MathF.Sqrt(RoomRows * RoomColumns));

            ChamberBlueprint r6 = new(1, 2, Color.FromArgb(b, a, b), "T-Box");
            r6.SetWall(Direction.West, 0, true);
            r6.SetWall(Direction.East, 0, true);
            r6.SetWall(Direction.South, 0, true);
            _house.AddImportantBlueprint(r6, new(), priority / 4);

            ChamberBlueprint r7 = new(2, 2, Color.FromArgb(b, b, a), "Square");
            r7.SetWall(Direction.South, 0, true);
            r7.SetWall(Direction.East, 0, true);
            r7.SetWall(Direction.North, 1, true);
            r7.SetWall(Direction.West, 1, true);
            _house.AddImportantBlueprint(r7, new(), priority / 6);

            ChamberBlueprint r8 = new(3, 3, Color.FromArgb(b, b, b), "Hub");
            r8.SetWall(Direction.South, 1, true);
            r8.SetWall(Direction.East, 1, true);
            r8.SetWall(Direction.North, 1, true);
            r8.SetWall(Direction.West, 1, true);
            _house.AddImportantBlueprint(r8, new(), priority / 8);

            ChamberBlueprint r9 = new(4, 4, Color.FromArgb(32, 96, 159, 223), "MegaHub");
            r9.SetWall(Direction.North, 0, true);
            r9.SetWall(Direction.East, 1, true);
            r9.SetWall(Direction.South, 2, true);
            r9.SetWall(Direction.West, 3, true);
            _house.AddImportantBlueprint(r9, new(), Math.Min(1, priority / 10));

            ChamberBlueprint start = new(1, 1, Color.Black, "Start");
            start.SetWall(Direction.South, 0, true);
            _house.AddCriticalBlueprint(start, new(), 1);
            ChamberBlueprint end = new(1, 1, Color.Black, "End");
            end.SetWall(Direction.South, 0, true);
            _house.AddCriticalBlueprint(end, new EndRegulation(2), 1);

            int teleporterCount = (int)MathF.Ceiling(MathF.Sqrt(priority)) * 2;
            PortalRegulation portalRegulation = new(4, 5);
            for (int i = 0; i < teleporterCount; i++)
            {
                ChamberBlueprint teleporter = new(1, 1, Color.White, "Portal " + i);
                teleporter.SetWall(Direction.South, 0, true);
                _house.AddCriticalBlueprint(teleporter, portalRegulation, 1);
            }
        }
    }
}
