
using System.Drawing;

using Tyuiu.KashinaVE.Sprint6.Task2.V12.Lib;

namespace Tyuiu.KashinaVE.Sprint6.Task2.V12
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        private void buttonResult_KVE_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_KVE.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_KVE.Text);

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);


                dataGridViewResult_KVE.Rows.Clear();
                int currentX = startStep;
                for (int i = 0; i < valueArray.Length; i++)
                {
                    dataGridViewResult_KVE.Rows.Add(currentX, valueArray[i]);
                    currentX++;
                }


                int width = pictureBoxGraph_KVE.Width;
                int height = pictureBoxGraph_KVE.Height;

                if (width <= 0) width = 400;
                if (height <= 0) height = 300;

                Bitmap bmp = new Bitmap(width, height);
                Graphics g = Graphics.FromImage(bmp);

                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                Pen gridPen = new Pen(Color.LightGray, 1);
                Pen axisPen = new Pen(Color.Black, 2);
                Pen graphPen = new Pen(Color.Blue, 2);
                Font font = new Font("Arial", 8);

                int margin = 30;
                int graphWidth = width - 2 * margin;
                int graphHeight = height - 2 * margin;

                double minY = valueArray[0];
                double maxY = valueArray[0];
                for (int i = 1; i < valueArray.Length; i++)
                {
                    if (valueArray[i] < minY) minY = valueArray[i];
                    if (valueArray[i] > maxY) maxY = valueArray[i];
                }
                if (maxY == minY) { maxY = 1; minY = -1; }


                for (int i = 0; i <= 10; i++)
                {
                    int x = margin + i * graphWidth / 10;
                    g.DrawLine(gridPen, x, margin, x, margin + graphHeight);
                    int y = margin + i * graphHeight / 10;
                    g.DrawLine(gridPen, margin, y, margin + graphWidth, y);
                }


                g.DrawLine(axisPen, margin, margin + graphHeight, margin + graphWidth, margin + graphHeight); // X
                g.DrawLine(axisPen, margin, margin, margin, margin + graphHeight); // Y


                for (int i = 0; i < valueArray.Length - 1; i++)
                {

                    int x1 = margin + (i * graphWidth) / (valueArray.Length - 1);
                    int y1 = margin + graphHeight - (int)((valueArray[i] - minY) / (maxY - minY) * graphHeight);

                    int x2 = margin + ((i + 1) * graphWidth) / (valueArray.Length - 1);
                    int y2 = margin + graphHeight - (int)((valueArray[i + 1] - minY) / (maxY - minY) * graphHeight);

                    g.DrawLine(graphPen, x1, y1, x2, y2);
                }

                g.DrawString("Ось X", font, Brushes.Black, margin + graphWidth - 30, margin + graphHeight + 5);
                g.DrawString("Ось Y", font, Brushes.Black, margin - 25, margin - 15);

                pictureBoxGraph_KVE.Image = bmp;
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KVE_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнила студентка группы ИБКСб-24-1 Кашина В. Е.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
