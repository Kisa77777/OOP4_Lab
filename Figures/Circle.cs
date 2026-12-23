using System.Drawing;
namespace OOP4_Lab.Figures
{
    public class Circle : Figure
    {
        public Circle(int x, int y)
            : base(x, y, 50, 50)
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
            int centerX = x + width / 2;
            int centerY = y + height / 2;
            int radius = width / 2;

            int dx = point.X - centerX;
            int dy = point.Y - centerY;

            return dx * dx + dy * dy <= radius * radius;
        }
    }
}
