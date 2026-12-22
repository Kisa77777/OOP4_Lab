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
        private List<Figure> selectedObjects = new List<Figure>();
        private bool isDragging = false;
        private Point lastMousePosition;
        private void ChangeColor()
        {
            if (selectedObjects.Count == 0)
                return;

            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.Color = selectedObjects[0].GetColor();

                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    foreach (Figure figure in selectedObjects)
                    {
                        figure.SetColor(colorDialog.Color);
                    }

                    drawingPanel.Invalidate();
                }
            }
        }
        public Form1()
        {   
            InitializeComponent();
            KeyPreview = true;
            KeyDown += Form1_KeyDown;
            typeof(Control).GetProperty(
                "DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance
            ).SetValue(drawingPanel, true, null);
            DoubleBuffered = true;

            figureComboBox.Items.AddRange(new string[]
        {
            "Выделение",
            "Circle",
            "Square",
            "Rectangle",
            "Ellipse",
            "Triangle",
            "Line"
        });

        figureComboBox.SelectedIndexChanged += FigureComboBox_SelectedIndexChanged;
        figureComboBox.SelectedIndex = 0;
        selectedFigure = "Выделение";

        drawingPanel.Paint += DrawingPanel_Paint;
        drawingPanel.MouseClick += DrawingPanel_MouseClick;
        drawingPanel.MouseDown += DrawingPanel_MouseDown;
        drawingPanel.MouseMove += DrawingPanel_MouseMove;
        drawingPanel.MouseUp += DrawingPanel_MouseUp;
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
            if (selectedFigure == "Выделение")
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

        private void DrawingPanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            if (selectedFigure != "Выделение")
                return;

            Figure clickedFigure = null;

            // Ищем фигуру под курсором
            for (int i = storage.GetCount() - 1; i >= 0; i--)
            {
                if (storage.GetObject(i).Contains(e.Location))
                {
                    clickedFigure = storage.GetObject(i);
                    break;
                }
            }

            bool ctrlPressed = (Control.ModifierKeys & Keys.Control) != 0;

            if (clickedFigure == null)
            {
                if (!ctrlPressed)
                {
                    foreach (Figure figure in selectedObjects)
                        figure.SetSelected(false);

                    selectedObjects.Clear();
                }

                isDragging = false;
            }
            else if (selectedObjects.Contains(clickedFigure))
            {
                if (ctrlPressed)
                {
                    selectedObjects.Remove(clickedFigure);
                    clickedFigure.SetSelected(false);
                    isDragging = false;
                }
                else
                {
                    // Начинаем перемещать всю группу
                    isDragging = true;
                    lastMousePosition = e.Location;
                }
            }
            else
            {
                if (!ctrlPressed)
                {
                    foreach (Figure figure in selectedObjects)
                        figure.SetSelected(false);

                    selectedObjects.Clear();
                }

                selectedObjects.Add(clickedFigure);
                clickedFigure.SetSelected(true);

                isDragging = true;
                lastMousePosition = e.Location;
            }

            drawingPanel.Invalidate();
        }

        private void DrawingPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDragging || selectedObjects.Count == 0)
                return;

            int dx = e.X - lastMousePosition.X;
            int dy = e.Y - lastMousePosition.Y;

            System.Drawing.Rectangle bounds = new System.Drawing.Rectangle(
                0, 0,
                drawingPanel.ClientSize.Width,
                drawingPanel.ClientSize.Height
            );

            bool canMoveAll = true;

            // Проверяем возможность перемещения всех фигур
            foreach (Figure figure in selectedObjects)
            {
                if (!figure.CanMove(dx, dy, bounds))
                {
                    canMoveAll = false;
                    break;
                }
            }

            // Перемещаем группу только если все фигуры могут двигаться
            if (canMoveAll)
            {
                foreach (Figure figure in selectedObjects)
                {
                    figure.Move(dx, dy, bounds);
                }
            }

            lastMousePosition = e.Location;
            drawingPanel.Invalidate();
        }
        private void DrawingPanel_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Удаление выделенных фигур
            if (e.KeyCode == Keys.Delete)
            {
                for (int i = storage.GetCount() - 1; i >= 0; i--)
                {
                    Figure figure = storage.GetObject(i);

                    if (selectedObjects.Contains(figure))
                    {
                        storage.RemoveAt(i);
                    }
                }

                selectedObjects.Clear();
                isDragging = false;

                drawingPanel.Invalidate();
            }

            // Изменение цвета
            if (e.Control && e.Shift && e.KeyCode == Keys.C)
            {
                ChangeColor();
            }
            // Увеличение и уменьшение размера
            if (e.KeyCode == Keys.Add || e.KeyCode == Keys.Oemplus)
            {
                foreach (Figure figure in selectedObjects)
                {
                    figure.ChangeSize(10, new System.Drawing.Rectangle(
                        0, 0,
                        drawingPanel.ClientSize.Width,
                        drawingPanel.ClientSize.Height
                    ));
                }

                drawingPanel.Invalidate();
            }

            if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus)
            {
                foreach (Figure figure in selectedObjects)
                {
                    figure.ChangeSize(-10, new System.Drawing.Rectangle(
                        0, 0,
                        drawingPanel.ClientSize.Width,
                        drawingPanel.ClientSize.Height
                    ));
                }

                drawingPanel.Invalidate();
            }
            // Перемещение стрелками клавиатуры
            int dx = 0;
            int dy = 0;

            if (e.KeyCode == Keys.Left)
                dx = -5;
            else if (e.KeyCode == Keys.Right)
                dx = 5;
            else if (e.KeyCode == Keys.Up)
                dy = -5;
            else if (e.KeyCode == Keys.Down)
                dy = 5;

            if (dx != 0 || dy != 0)
            {
                foreach (Figure figure in selectedObjects)
                {
                    figure.Move(
                        dx,
                        dy,
                        new System.Drawing.Rectangle(
                            0, 0,
                            drawingPanel.ClientSize.Width,
                            drawingPanel.ClientSize.Height
                        )
                    );
                }

                drawingPanel.Invalidate();
            }
            if (e.KeyCode == Keys.Left ||
                e.KeyCode == Keys.Right ||
                e.KeyCode == Keys.Up ||
                e.KeyCode == Keys.Down)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void выделениеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectedFigure = "Выделение";
            figureComboBox.SelectedItem = "Выделение";
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1_KeyDown(this, new KeyEventArgs(Keys.Delete));
        }

        private void изменитьЦветToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangeColor();
        }

        private void кругToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectedFigure = "Circle";
            figureComboBox.SelectedItem = "Circle";
        }

        private void квадратToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectedFigure = "Square";
            figureComboBox.SelectedItem = "Square";
        }

        private void прямоугольникToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectedFigure = "Rectangle";
            figureComboBox.SelectedItem = "Rectangle";
        }

        private void эллипсToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectedFigure = "Ellipse";
            figureComboBox.SelectedItem = "Ellipse";
        }

        private void треугольникToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectedFigure = "Triangle";
            figureComboBox.SelectedItem = "Triangle";
        }

        private void отрезокToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectedFigure = "Line";
            figureComboBox.SelectedItem = "Line";
        }

        private void squareToolStripButton_Click(object sender, EventArgs e)
        {
            selectedFigure = "Square";
            figureComboBox.SelectedItem = "Square";
        }

        private void selectToolStripButton_Click(object sender, EventArgs e)
        {
            selectedFigure = "Выделение";
            figureComboBox.SelectedItem = "Выделение";
        }

        private void circleToolStripButton_Click(object sender, EventArgs e)
        {
            selectedFigure = "Circle";
            figureComboBox.SelectedItem = "Circle";
        }

        private void rectangleToolStripButton_Click(object sender, EventArgs e)
        {
            selectedFigure = "Rectangle";
            figureComboBox.SelectedItem = "Rectangle";
        }

        private void ellipseToolStripButton_Click(object sender, EventArgs e)
        {
            selectedFigure = "Ellipse";
            figureComboBox.SelectedItem = "Ellipse";
        }

        private void triangleToolStripButton_Click(object sender, EventArgs e)
        {
            selectedFigure = "Triangle";
            figureComboBox.SelectedItem = "Triangle";
        }

        private void lineToolStripButton_Click(object sender, EventArgs e)
        {
            selectedFigure = "Line";
            figureComboBox.SelectedItem = "Line";
        }
    }
}
