using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OOP4_Lab.Figures;
namespace OOP4_Lab
{
    public partial class Form1 : Form
    {
        private MyStorage storage = new MyStorage();
        private string selectedFigure = "Circle";
        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;

            figureComboBox.Items.AddRange(new string[]
        {
            "Circle",
            "Square",
            "Rectangle",
            "Ellipse",
            "Triangle",
            "Line"
        });

        figureComboBox.SelectedIndex = 0;
        figureComboBox.SelectedIndexChanged += FigureComboBox_SelectedIndexChanged;

        drawingPanel.Paint += DrawingPanel_Paint;
        drawingPanel.MouseClick += DrawingPanel_MouseClick;
        }
        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {
            for (int i = 0; i < storage.GetCount(); i++)
            {
                storage.GetObject(i).Draw(e.Graphics);
            }
        }

        private void DrawingPanel_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            Figure figure = null;

            switch (selectedFigure)
            {
                case "Circle":
                    figure = new Circle(e.X, e.Y);
                    break;

                case "Square":
                    figure = new Square(e.X, e.Y);
                    break;

                case "Rectangle":
                    figure = new OOP4_Lab.Figures.Rectangle(e.X, e.Y);
                    break;

                case "Ellipse":
                    figure = new Ellipse(e.X, e.Y);
                    break;

                case "Triangle":
                    figure = new Triangle(e.X, e.Y);
                    break;

                case "Line":
                    figure = new Line(e.X, e.Y);
                    break;
            }

            if (figure != null &&
                e.X + 80 <= drawingPanel.ClientSize.Width &&
                e.Y + 60 <= drawingPanel.ClientSize.Height)
            {
                storage.Add(figure);
                drawingPanel.Invalidate();
            }
        }
        private void FigureComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedFigure = figureComboBox.SelectedItem.ToString();
        }
    }
}
