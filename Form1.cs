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
        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;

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

            Circle circle = new Circle(e.X, e.Y);

            if (e.X + 50 <= drawingPanel.ClientSize.Width &&
                e.Y + 50 <= drawingPanel.ClientSize.Height)
            {
                storage.Add(circle);
                drawingPanel.Invalidate();
            }
        }
    }
}
