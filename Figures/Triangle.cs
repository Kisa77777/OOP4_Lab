using System.Drawing;

namespace OOP4_Lab.Figures
{
    public class Triangle : Figure
    {
        public Triangle(int x, int y) : base(x, y, 70, 60)
        {
        }

        public override void Draw(Graphics graphics)
        {
            Point[] points =
            {
                new Point(x + width / 2, y),
                new Point(x, y + height),
                new Point(x + width, y + height)
            };

            using (Brush brush = new SolidBrush(color))
            using (Pen pen = new Pen(isSelected ? Color.Red : Color.Black, 2))
            {
                graphics.FillPolygon(brush, points);
                graphics.DrawPolygon(pen, points);
            }
        }

        public override bool Contains(Point point)
        {
            Point a = new Point(x + width / 2, y);
            Point b = new Point(x, y + height);
            Point c = new Point(x + width, y + height);

            float d1 = (point.X - b.X) * (a.Y - b.Y) -
                       (a.X - b.X) * (point.Y - b.Y);

            float d2 = (point.X - c.X) * (b.Y - c.Y) -
                       (b.X - c.X) * (point.Y - c.Y);

            float d3 = (point.X - a.X) * (c.Y - a.Y) -
                       (c.X - a.X) * (point.Y - a.Y);

            bool hasNegative = d1 < 0 || d2 < 0 || d3 < 0;
            bool hasPositive = d1 > 0 || d2 > 0 || d3 > 0;

            return !(hasNegative && hasPositive);
        }
    }
}