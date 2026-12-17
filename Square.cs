gitgпusing System.Drawing;

namespace OOP4_Lab.Figures
{
    class Square : Figure
    {
        public Square(int x, int y)
            : base(x, y, 60, 60)
        {
        }

        public override void Draw(Graphics graphics)
        {
            using (Brush brush = new SolidBrush(color))
            using (Pen pen = new Pen(isSelected ? Color.Red : Color.Black, 2))
            {
                graphics.FillRectangle(brush, x, y, width, height);
                graphics.DrawRectangle(pen, x, y, width, height);
            }
        }

        public override bool Contains(Point point)
        {
            return point.X >= x && point.X <= x + width &&
                   point.Y >= y && point.Y <= y + height;
        }
    }
}
