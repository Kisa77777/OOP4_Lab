using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace OOP4_Lab.Figures
{
    public class Group : Figure
    {
        private List<Figure> figures = new List<Figure>();

        public Group() : base(0, 0, 0, 0)
        {
        }

        public void Add(Figure figure)
        {
            figures.Add(figure);
        }

        public void Remove(Figure figure)
        {
            figures.Remove(figure);
        }

        public int GetCount()
        {
            return figures.Count;
        }

        public Figure GetFigure(int index)
        {
            return figures[index];
        }

        public override void Draw(Graphics graphics)
        {
            foreach (Figure figure in figures)
            {
                figure.Draw(graphics);
            }
        }

        public override bool Contains(Point point)
        {
            foreach (Figure figure in figures)
            {
                if (figure.Contains(point))
                    return true;
            }

            return false;
        }

        public override void SetSelected(bool selected)
        {
            base.SetSelected(selected);

            foreach (Figure figure in figures)
            {
                figure.SetSelected(selected);
            }
        }

        public override void SetColor(Color newColor)
        {
            base.SetColor(newColor);

            foreach (Figure figure in figures)
            {
                figure.SetColor(newColor);
            }
        }

        public override System.Drawing.Rectangle GetBounds()
        {
            if (figures.Count == 0)
                return new System.Drawing.Rectangle(0, 0, 0, 0);

            int left = int.MaxValue;
            int top = int.MaxValue;
            int right = int.MinValue;
            int bottom = int.MinValue;

            foreach (Figure figure in figures)
            {
                System.Drawing.Rectangle bounds = figure.GetBounds();

                left = System.Math.Min(left, bounds.Left);
                top = System.Math.Min(top, bounds.Top);
                right = System.Math.Max(right, bounds.Right);
                bottom = System.Math.Max(bottom, bounds.Bottom);
            }

            return new System.Drawing.Rectangle(
                left, top, right - left, bottom - top
            );
        }

        public override bool CanMove(int dx, int dy, System.Drawing.Rectangle bounds)
        {
            foreach (Figure figure in figures)
            {
                if (!figure.CanMove(dx, dy, bounds))
                    return false;
            }

            return true;
        }

        public override void Move(int dx, int dy, System.Drawing.Rectangle bounds)
        {
            if (CanMove(dx, dy, bounds))
            {
                foreach (Figure figure in figures)
                {
                    figure.Move(dx, dy, bounds);
                }
            }
        }
        // Проверка возможности изменения размера всей группы
        public override bool CanChangeSize(int change, System.Drawing.Rectangle bounds)
        {
            foreach (Figure figure in figures)
            {
                if (!figure.CanChangeSize(change, bounds))
                    return false;
            }

            return true;
        }

        // Изменение размера всех объектов группы
        public override void ChangeSize(int change, System.Drawing.Rectangle bounds)
        {
            if (CanChangeSize(change, bounds))
            {
                foreach (Figure figure in figures)
                {
                    figure.ChangeSize(change, bounds);
                }
            }
        }
        public override void Save(StreamWriter writer)
        {
            writer.WriteLine("Group");
            writer.WriteLine(figures.Count);

            foreach (Figure figure in figures)
            {
                figure.Save(writer);
            }
        }

        public override void Load(StreamReader reader)
        {
            int count = int.Parse(reader.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Figure figure = FigureFactory.LoadFigure(reader);
                figures.Add(figure);
            }
        }
    }
}
