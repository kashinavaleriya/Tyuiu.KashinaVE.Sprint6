
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KashinaVE.Sprint6.Task7.V4.Lib
{
    public class DataService : ISprint6Task7V4
    {
        public int[,] GetMatrix(string path)
        {
            string fileData = File.ReadAllText(path);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            int rows = lines.Length;
            int columns = lines[0].Split(';').Length;

            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                string[] line_i = lines[i].Split(';');
                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = Convert.ToInt32(line_i[j]);
                }
            }

            // Задание: во второй строке (индекс 1) числа кратные 4 заменить на 4
            for (int j = 0; j < columns; j++)
            {
                if (matrix[1, j] % 4 == 0)
                {
                    matrix[1, j] = 4;
                }
            }
            return matrix;
        }
    }
}
