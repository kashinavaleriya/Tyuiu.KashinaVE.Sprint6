

using Tyuiu.KashinaVE.Sprint6.Task0.V26.Lib;

namespace Tyuiu.KashinaVE.Sprint6.Task0.V26
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_KVE_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                int x = Convert.ToInt32(textBoxVarx_KVE.Text);
                double res = ds.Calculate(x);
                textBoxResult_KVE.Text = res.ToString("F3");
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void textBoxVarX_KVE_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != ',') && (e.KeyChar != 8) && (e.KeyChar != '-'))
            {
                e.Handled = true;
            }
        }

        private void buttonHelp_KVE_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание выполнила студентка группы ИБКСб-26-1 Кашина Валерия Евгеньевна", "Сообщение");
        }


        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }
    }
}