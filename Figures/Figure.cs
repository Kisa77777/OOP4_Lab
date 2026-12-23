using System;
using System.Drawing;
using System.IO;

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
            color = Color.White;
            isSelected = false;
        }

        public abstract void Draw(Graphics graphics);

        public abstract bool Contains(Point point);

        public virtual void SetSelected(bool selected)
        {
            isSelected = selected;
        }

        public bool IsSelected()
        {
            return isSelected;
        }

        public virtual void SetColor(Color newColor)
        {
            color = newColor;
        }

        public Color GetColor()
        {
            return color;
        }
        public virtual void Save(StreamWriter writer)
        {
            writer.WriteLine(GetType().Name);
            writer.WriteLine(x);
            writer.WriteLine(y);
            writer.WriteLine(width);
            writer.WriteLine(height);
            writer.WriteLine(color.ToArgb());
        }

        public virtual void Load(StreamReader reader)
        {
            x = int.Parse(reader.ReadLine());
            y = int.Parse(reader.ReadLine());
            width = int.Parse(reader.ReadLine());
            height = int.Parse(reader.ReadLine());
            color = Color.FromArgb(int.Parse(reader.ReadLine()));
        }
        public virtual System.Drawing.Rectangle GetBounds()
        {
            return new System.Drawing.Rectangle(x, y, width, height);
        }

        public virtual bool CanMove(int dx, int dy, System.Drawing.Rectangle bounds)
        {
            System.Drawing.Rectangle current = GetBounds();

            int newX = current.X + dx;
            int newY = current.Y + dy;

            return newX >= 0 && newY >= 0 &&
                   newX + current.Width <= bounds.Width &&
                   newY + current.Height <= bounds.Height;
        }

        public virtual void Move(int dx, int dy, System.Drawing.Rectangle bounds)
        {
            if (CanMove(dx, dy, bounds))
            {
                x += dx;
                y += dy;
            }
        }

        public virtual bool CanChangeSize(int change, System.Drawing.Rectangle bounds)
        {
            int newWidth = width + change;
            int newHeight = height + change;

            if (newWidth <= 0 || newHeight <= 0)
                return false;

            if (change < 0)
                return true;

            int newX = x - change / 2;
            int newY = y - change / 2;

            return newX >= 0 && newY >= 0 &&
                   newX + newWidth <= bounds.Width &&
                   newY + newHeight <= bounds.Height;
        }

        public virtual void ChangeSize(int change, System.Drawing.Rectangle bounds)
        {
            if (CanChangeSize(change, bounds))
            {
                x -= change / 2;
                y -= change / 2;
                width += change;
                height += change;
            }
        }
    }
}
