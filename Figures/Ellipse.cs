using System.Drawing;

namespace OOP4_Lab.Figures
{
    public class Ellipse : Figure
    {
        public Ellipse(int x, int y)
            : base(x, y, 80, 50)
        {
        }

        public override void Draw(Graphics graphics)
        {
            using (Brush brush = new SolidBrush(color))
            using (Pen pen = new Pen(isSelected ? Color.Red : Color.Black, 2))
            {
                graphics.FillEllipse(brush, x, y, width, height);
                graphics.DrawEllipse(pen, x, y, width, height);
            }
        }

        public override bool Contains(Point point)
        {
            double dx = (point.X - (x + width / 2.0)) / (width / 2.0);
            double dy = (point.Y - (y + height / 2.0)) / (height / 2.0);

            return dx * dx + dy * dy <= 1;
        }
    }
}

