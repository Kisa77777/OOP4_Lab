using System;
using System.Drawing;

namespace OOP4_Lab.Figures
{
    public abstract class Figure
    {
        protected int x;
        protected int y;
        protected int width;
        protected int height;
        protected Color color;
        protected bool isSelected;

        public Figure(int x, int y, int width, int height)
        {
            this.x = x;
            this.y = y;
            this.width = width;
            this.height = height;
            color = Color.FromArgb(145, 201, 232);
            isSelected = false;
        }

        public abstract void Draw(Graphics graphics);

        public abstract bool Contains(Point point);

        public void SetSelected(bool selected)
        {
            isSelected = selected;
        }

        public bool IsSelected()
        {
            return isSelected;
        }

        public void SetColor(Color newColor)
        {
            color = newColor;
        }

        public bool CanMove(int dx, int dy, System.Drawing.Rectangle bounds)
        {
            int newX = x + dx;
            int newY = y + dy;

            return newX >= 0 && newY >= 0 &&
                   newX + width <= bounds.Width &&
                   newY + height <= bounds.Height;
        }

        public void Move(int dx, int dy, System.Drawing.Rectangle bounds)
        {
            if (CanMove(dx, dy, bounds))
            {
                x += dx;
                y += dy;
            }
        }

        public void ChangeSize(int change, System.Drawing.Rectangle bounds)
        {
            int newWidth = width + change;
            int newHeight = height + change;

            if (newWidth <= 0 || newHeight <= 0)
                return;

            if (x + newWidth <= bounds.Width &&
                y + newHeight <= bounds.Height)
            {
                width = newWidth;
                height = newHeight;
            }
        }

        public Color GetColor()
        {
            return color;
        }
    }
}
