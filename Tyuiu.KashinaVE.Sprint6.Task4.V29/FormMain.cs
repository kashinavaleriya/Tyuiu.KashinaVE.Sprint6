using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Tyuiu.KashinaVE.Sprint6.Task4.V29.Lib;

namespace Tyuiu.KashinaVE.Sprint6.Task4.V29
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string path = @"OutPutFileTask4V29.txt";

        private void FormMain_Load(object sender, EventArgs e) { }

        private void buttonResult_KVE_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_KVE.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_KVE.Text);
                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxResult_KVE.Text = "";
                textBoxResult_KVE.AppendText("+-------+--------+" + Environment.NewLine);
                textBoxResult_KVE.AppendText("|   x   |  f(x)  |" + Environment.NewLine);
                textBoxResult_KVE.AppendText("+-------+--------+" + Environment.NewLine);

                int currentX = startStep;
                for (int i = 0; i < valueArray.Length; i++)
                {
                    textBoxResult_KVE.AppendText(String.Format("|{0,5}  | {1,6:f2} |", currentX, valueArray[i]) + Environment.NewLine);
                    currentX++;
                }
                textBoxResult_KVE.AppendText("+-------+--------+" + Environment.NewLine);
                DrawGraph(valueArray);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawGraph(double[] values)
        {
            if (values.Length == 0) return;
            Bitmap bmp = new Bitmap(pictureBoxGraph_KVE.Width, pictureBoxGraph_KVE.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Pen gridPen = new Pen(Color.LightGray, 1);
            Pen axisPen = new Pen(Color.Black, 2);
            Pen graphPen = new Pen(Color.Blue, 2);
            int margin = 30;
            int width = bmp.Width - 2 * margin;
            int height = bmp.Height - 2 * margin;
            double minY = values[0], maxY = values[0];
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] < minY) minY = values[i];
                if (values[i] > maxY) maxY = values[i];
            }
            if (maxY == minY) { maxY = 1; minY = -1; }
            for (int i = 0; i <= 10; i++)
            {
                int x = margin + i * width / 10;
                g.DrawLine(gridPen, x, margin, x, margin + height);
                int y = margin + i * height / 10;
                g.DrawLine(gridPen, margin, y, margin + width, y);
            }
            g.DrawLine(axisPen, margin, margin + height, margin + width, margin + height);
            g.DrawLine(axisPen, margin, margin, margin, margin + height);
            for (int i = 0; i < values.Length - 1; i++)
            {
                int x1 = margin + (i * width) / (values.Length - 1);
                int y1 = margin + height - (int)((values[i] - minY) / (maxY - minY) * height);
                int x2 = margin + ((i + 1) * width) / (values.Length - 1);
                int y2 = margin + height - (int)((values[i + 1] - minY) / (maxY - minY) * height);
                g.DrawLine(graphPen, x1, y1, x2, y2);
            }
            pictureBoxGraph_KVE.Image = bmp;
        }

        private void buttonSave_KVE_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_KVE.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_KVE.Text);
                double[] valueArray = ds.GetMassFunction(startStep, stopStep);
                using (StreamWriter writer = new StreamWriter(path))
                {
                    int currentX = startStep;
                    for (int i = 0; i < valueArray.Length; i++)
                    {
                        writer.WriteLine($"{currentX}\t{valueArray[i]:f2}");
                        currentX++;
                    }
                }
                MessageBox.Show($"Файл сохранен: {Path.GetFullPath(path)}", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KVE_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнила студентка группы ИБКСб-26-1 Кашина В. Е.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void pictureBoxGraph_KVE_Click(object sender, EventArgs e)
        {

        }
    }
}
