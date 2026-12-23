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

        // Группировка выделенных объектов
        public Group GroupSelected(List<Figure> selectedObjects)
        {
            if (selectedObjects.Count < 2)
                return null;

            Group group = new Group();

            int insertIndex = figures.Count;

            for (int i = 0; i < figures.Count; i++)
            {
                if (selectedObjects.Contains(figures[i]))
                {
                    if (i < insertIndex)
                        insertIndex = i;

                    group.Add(figures[i]);
                }
            }

            if (group.GetCount() < 2)
                return null;

            figures.RemoveAll(figure => selectedObjects.Contains(figure));

            figures.Insert(insertIndex, group);

            return group;
        }

        // Разгруппировка объектов
        public void Ungroup(Group group)
        {
            int index = figures.IndexOf(group);

            if (index == -1)
                return;

            figures.RemoveAt(index);

            for (int i = 0; i < group.GetCount(); i++)
            {
                figures.Insert(index + i, group.GetFigure(i));
            }
        }
    }
}

