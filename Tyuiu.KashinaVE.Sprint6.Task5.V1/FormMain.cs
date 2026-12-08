using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.KashinaVE.Sprint6.Task5.V1.Lib;

namespace Tyuiu.KashinaVE.Sprint6.Task5.V1
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string path = @"C:\DataSprint6\InPutDataFileTask5V1.txt";

        private void FormMain_Load(object sender, EventArgs e)
        {
            dataGridViewRes_KVE.ColumnCount = 2;
            dataGridViewRes_KVE.Columns[0].Width = 30;
            dataGridViewRes_KVE.Columns[1].Width = 70;
        }

        private void buttonDone_KVE_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewRes_KVE.Rows.Clear();

                double[] numsMass = ds.LoadFromDataFile(path);

                for (int i = 0; i < numsMass.Length; i++)
                {
                    dataGridViewRes_KVE.Rows.Add(Convert.ToString(i + 1), Convert.ToString(numsMass[i]));
                }

                DrawDiagram(numsMass);
            }
            catch
            {
                MessageBox.Show("Ошибка при чтении файла или построении графика", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawDiagram(double[] values)
        {
            if (values.Length == 0) return;

            Bitmap bmp = new Bitmap(pictureBoxDiag_KVE.Width, pictureBoxDiag_KVE.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Pen axisPen = new Pen(Color.Black, 2);
            Pen gridPen = new Pen(Color.LightGray, 1);
            Brush barBrush = Brushes.Green; 

            int margin = 40;
            int width = bmp.Width - 2 * margin;
            int height = bmp.Height - 2 * margin;


            double maxVal = 0;
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] > maxVal) maxVal = values[i];
            }
            if (maxVal == 0) maxVal = 1;

            for (int i = 0; i <= 5; i++)
            {
                int y = margin + height - (i * height / 5);
                g.DrawLine(gridPen, margin, y, margin + width, y);

                g.DrawString((maxVal * i / 5).ToString("F0"), new Font("Arial", 8), Brushes.Black, margin - 35, y - 10);
            }


            g.DrawLine(axisPen, margin, margin + height, margin + width, margin + height);
            g.DrawLine(axisPen, margin, margin, margin, margin + height);

            float barWidth = (float)width / (values.Length + 1);

            for (int i = 0; i < values.Length; i++)
            {
                float x = margin + (i + 1) * barWidth;
                float barHeight = (float)(values[i] / maxVal * height);
                float y = margin + height - barHeight;


                g.FillRectangle(barBrush, x - barWidth / 2, y, barWidth, barHeight);

                g.DrawRectangle(Pens.Black, x - barWidth / 2, y, barWidth, barHeight);


                g.DrawString((i + 1).ToString(), new Font("Arial", 8), Brushes.Black, x - 5, margin + height + 5);
            }

            pictureBoxDiag_KVE.Image = bmp;
        }

        private void buttonOpenFile_KVE_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }

        private void buttonHelp_KVE_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнила студентка группы ИБКСб-26-1 Кашина В. Е.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
