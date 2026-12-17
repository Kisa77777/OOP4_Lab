using System.Collections.Generic;
using OOP4_Lab.Figures;

namespace OOP4_Lab
{
    class MyStorage
    {
        private List<Figure> figures = new List<Figure>();

        public int GetCount()
        {
            return figures.Count;
        }

        public void Add(Figure figure)
        {
            figures.Add(figure);
        }

        public Figure GetObject(int index)
        {
            return figures[index];
        }

        public void RemoveAt(int index)
        {
            figures.RemoveAt(index);
        }
    }
}
