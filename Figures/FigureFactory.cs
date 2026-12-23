using System.IO;

namespace OOP4_Lab.Figures
{
    public abstract class FigureFactory
    {
        public static Figure LoadFigure(StreamReader reader)
        {
            FigureFactory factory = new DefaultFigureFactory();
            return factory.Load(reader);
        }

        public Figure Load(StreamReader reader)
        {
            string type = reader.ReadLine();

            Figure figure = CreateFigure(type);
            figure.Load(reader);

            return figure;
        }

        protected abstract Figure CreateFigure(string type);
    }

    public class DefaultFigureFactory : FigureFactory
    {
        protected override Figure CreateFigure(string type)
        {
            switch (type)
            {
                case "Circle":
                    return new Circle(0, 0);

                case "Ellipse":
                    return new Ellipse(0, 0);

                case "Line":
                    return new Line(0, 0);

                case "Rectangle":
                    return new Rectangle(0, 0);

                case "Square":
                    return new Square(0, 0);

                case "Triangle":
                    return new Triangle(0, 0);

                case "Group":
                    return new Group();

                default:
                    throw new System.Exception("Неизвестный тип фигуры: " + type);
            }
        }
    }
}
