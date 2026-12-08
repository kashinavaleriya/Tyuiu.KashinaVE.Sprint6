using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.KashinaVE.Sprint6.Task7.V4.Lib;

namespace Tyuiu.KashinaVE.Sprint6.Task7.V4
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            openFileDialogTask_KVE.Filter = "Значения, разделённые запятыми (*.csv)|*.csv|Все файлы(*.*)|*.*";
            saveFileDialogMatrix_KVE.Filter = "Значения, разделённые запятыми (*.csv)|*.csv|Все файлы(*.*)|*.*";
        }

        static int rows;
        static int columns;
        static string openFilePath;

        DataService ds = new DataService();

        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            columns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, columns];
            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(line_r[c]);
                }
            }
            return arrayValues;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            dataGridViewInPut_KVE.ColumnCount = 50;
            dataGridViewOutPut_KVE.ColumnCount = 50;

            dataGridViewInPut_KVE.RowCount = 50;
            dataGridViewOutPut_KVE.RowCount = 50;

            for (int i = 0; i < 50; i++)
            {
                dataGridViewInPut_KVE.Columns[i].Width = 25;
                dataGridViewOutPut_KVE.Columns[i].Width = 25;
            }
        }

        private void buttonOpenFile_KVE_Click(object sender, EventArgs e)
        {
            openFileDialogTask_KVE.ShowDialog();
            openFilePath = openFileDialogTask_KVE.FileName;

            if (openFilePath == "") return;

            int[,] arrayValues = LoadFromFileData(openFilePath);

            dataGridViewInPut_KVE.ColumnCount = columns;
            dataGridViewInPut_KVE.RowCount = rows;
            dataGridViewOutPut_KVE.ColumnCount = columns;
            dataGridViewOutPut_KVE.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewInPut_KVE.Columns[i].Width = 40;
                dataGridViewOutPut_KVE.Columns[i].Width = 40;
            }

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewInPut_KVE.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }

            buttonDone_KVE.Enabled = true;
        }

        private void buttonDone_KVE_Click(object sender, EventArgs e)
        {
            int[,] arrayValues = ds.GetMatrix(openFilePath);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewOutPut_KVE.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }
            buttonSaveFile_KVE.Enabled = true;
        }

        private void buttonSaveFile_KVE_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix_KVE.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix_KVE.InitialDirectory = Directory.GetCurrentDirectory();
            saveFileDialogMatrix_KVE.ShowDialog();

            string path = saveFileDialogMatrix_KVE.FileName;
            if (path == "") return;

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;

            if (fileExists)
            {
                File.Delete(path);
            }

            int rows = dataGridViewOutPut_KVE.RowCount;
            int columns = dataGridViewOutPut_KVE.ColumnCount;

            string str = "";

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (j != columns - 1)
                    {
                        str = str + dataGridViewOutPut_KVE.Rows[i].Cells[j].Value + ";";
                    }
                    else
                    {
                        str = str + dataGridViewOutPut_KVE.Rows[i].Cells[j].Value;
                    }
                }
                File.AppendAllText(path, str + Environment.NewLine);
                str = "";
            }
        }

        private void buttonHelp_KVE_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        // --- ToolTips ---
        private void buttonOpenFile_KVE_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_KVE.ToolTipTitle = "Открыть файл";
            toolTipButton_KVE.SetToolTip(buttonOpenFile_KVE, "Загрузить матрицу из CSV-файла");
        }

        private void buttonDone_KVE_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_KVE.ToolTipTitle = "Выполнить";
            toolTipButton_KVE.SetToolTip(buttonDone_KVE, "Заменить числа кратные 4 во 2-й строке на 4");
        }

        private void buttonSaveFile_KVE_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_KVE.ToolTipTitle = "Сохранить";
            toolTipButton_KVE.SetToolTip(buttonSaveFile_KVE, "Сохранить результат в CSV-файл");
        }

        private void buttonHelp_KVE_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_KVE.ToolTipTitle = "Справка";
            toolTipButton_KVE.SetToolTip(buttonHelp_KVE, "Информация о программе");
        }
    }
}
