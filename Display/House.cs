using Display.Chambers;
using RoomLibrary;
using RoomLibrary.Enums;
using RoomLibrary.Segmenters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Display
{
    internal class House : Floor<ChamberBlueprint, ChamberPlacement, House>
    {
        protected ChamberPlacement? StartPlacement;
        protected ChamberPlacement? EndPlacement;
        protected List<ChamberPlacement> Portals = new();

        public House(int width, int height, Segmenter segmenter, Settings? settings = null) : base(width, height, segmenter, new ChamberPlacementFactory(), settings) { }


        public List<Point> GetPath(Point start, Point end)
        {
            if (!IsConstructed) throw new Exception("Cannot path through a house under contruction");
            if (!GetRoomAt(start).IsTraversable || !GetRoomAt(end).IsTraversable) return new();

            Dictionary<Point, Point> paths = new();
            HashSet<Point> spaces = new();
            Queue<Point> edges = new();
            addPoint(start);

            while (!spaces.Contains(end))
            {
                Point p = edges.Dequeue();

                Point np = new Point(p.X, p.Y - 1);
                if (FloorSpace.Contains(np) && CanCross(p, Direction.North) && !spaces.Contains(np))
                {
                    addPoint(np);
                    paths.Add(np, p);
                }
                Point ep = new Point(p.X + 1, p.Y);
                if (FloorSpace.Contains(ep) && CanCross(p, Direction.East) && !spaces.Contains(ep))
                {
                    addPoint(ep);
                    paths.Add(ep, p);
                }
                Point sp = new Point(p.X, p.Y + 1);
                if (FloorSpace.Contains(sp) && CanCross(p, Direction.South) && !spaces.Contains(sp))
                {
                    addPoint(sp);
                    paths.Add(sp, p);
                }
                Point wp = new Point(p.X - 1, p.Y);
                if (FloorSpace.Contains(wp) && CanCross(p, Direction.West) && !spaces.Contains(wp))
                {
                    addPoint(wp);
                    paths.Add(wp, p);
                }
            }

            List<Point> path = new();
            path.Add(end);
            Point pp = end;
            do
            {
                pp = paths[pp];
                path.Add(pp);
            }
            while (pp != start);

            return path;

            void addPoint(Point point)
            {
                spaces.Add(point);
                edges.Enqueue(point);
            }
        }

        public new void PlaceAnyRoom() => base.PlaceAnyRoom();

        protected override void RoomAdded(ChamberPlacement placement)
        {
            switch (placement.Text.Split('\n').First().Split(' ').First())
            {
                case "Start":
                    StartPlacement = placement;
                    break;
                case "End":
                    EndPlacement = placement;
                    break;
                case "Portal":
                    Portals.Add(placement);
                    break;
            }
        }
        public ChamberPlacement GetStart() => StartPlacement ?? throw new Exception("Start hasn't been placed");
        public ChamberPlacement GetEnd() => EndPlacement ?? throw new Exception("End hasn't been placed");
        public List<ChamberPlacement> GetPortals() => Portals;
    }
}
