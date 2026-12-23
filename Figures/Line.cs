using System;
using System.Drawing;

namespace OOP4_Lab.Figures
{
    public class Line : Figure
    {
        public Line(int x, int y) : base(x, y, 80, 60)
        {
            color = Color.Black;
        }

        public override void Draw(Graphics graphics)
        {
            using (Pen pen = new Pen(isSelected ? Color.Red : color, 3))
            {
                graphics.DrawLine(pen, x, y, x + width, y + height);
            }
        }

        public override bool Contains(Point point)
        {
            float dx = point.X - x;
            float dy = point.Y - y;

            float lengthSquared = width * width + height * height;

            if (lengthSquared == 0)
                return false;

            float t = (dx * width + dy * height) / lengthSquared;
            t = Math.Max(0, Math.Min(1, t));

            float nearestX = x + t * width;
            float nearestY = y + t * height;

            float distanceX = point.X - nearestX;
            float distanceY = point.Y - nearestY;

            return distanceX * distanceX + distanceY * distanceY <= 25;
        }
    }
}
