
using Tyuiu.KashinaVE.Sprint6.Task1.V28.Lib;

namespace Tyuiu.KashinaVE.Sprint6.Task1.V28
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            this.AcceptButton = buttonResult_KVE;
        }

        DataService ds = new DataService();

        private void FormMain_Load(object sender, EventArgs e)
        {
        }

        private void buttonResult_KVE_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_KVE.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_KVE.Text);

                double[] res = ds.GetMassFunction(startStep, stopStep);

                textBoxResult_KVE.Text = "";


                textBoxResult_KVE.AppendText("+-------+--------+" + Environment.NewLine);
                textBoxResult_KVE.AppendText("|   x   |  f(x)  |" + Environment.NewLine);
                textBoxResult_KVE.AppendText("+-------+--------+" + Environment.NewLine);

                for (int i = 0; i < res.Length; i++)
                {

                    string line = String.Format("|{0,5}  | {1,6:f2} |", startStep + i, res[i]);
                    textBoxResult_KVE.AppendText(line + Environment.NewLine);
                }


                textBoxResult_KVE.AppendText("+-------+--------+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введите корректные числовые значения!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KVE_Click(object sender, EventArgs e)
        {

            MessageBox.Show("Выполнил студент группы ИБКСб-24-1 Кашина В. Е.", "Сообщение");
        }
    }
}