
using Tyuiu.KashinaVE.Sprint6.Task3.V14.Lib;

namespace Tyuiu.KashinaVE.Sprint6.Task3.V14
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();


        int[,] mtrx = new int[5, 5]
        {
            {  1,   4,  -5, -12,  -8 },
            { -7, -20,  11, -13,   6 },
            {  2, -12,   1, -12,   3 },
            { -1,  -7, -20,  -6,  17 },
            { -3,   3,   2,  13, -17 }
        };

        private void FormMain_Load(object sender, EventArgs e)
        {
 
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;

            dataGridViewMatrix_KVE.ColumnCount = columns;
            dataGridViewMatrix_KVE.RowCount = rows;
            dataGridViewMatrix_KVE.RowHeadersVisible = false; 
            dataGridViewMatrix_KVE.ColumnHeadersVisible = false; 

            for (int i = 0; i < columns; i++)
            {
                dataGridViewMatrix_KVE.Columns[i].Width = 35; 
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrix_KVE.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonResult_KVE_Click(object sender, EventArgs e)
        {
            int[,] resMatrix = ds.Calculate((int[,])mtrx.Clone());
            int rows = resMatrix.GetUpperBound(0) + 1;
            int columns = resMatrix.Length / rows;

            dataGridViewResult_KVE.ColumnCount = columns;
            dataGridViewResult_KVE.RowCount = rows;
            dataGridViewResult_KVE.RowHeadersVisible = false;
            dataGridViewResult_KVE.ColumnHeadersVisible = false;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewResult_KVE.Columns[i].Width = 35;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewResult_KVE.Rows[i].Cells[j].Value = Convert.ToString(resMatrix[i, j]);
                }
            }
        }

        private void buttonHelp_KVE_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнила студентка группы ИБКСб-24-1 Кашина В. Е.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
