
using Tyuiu.KashinaVE.Sprint6.Task6.V30.Lib;

namespace Tyuiu.KashinaVE.Sprint6.Task6.V30
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        string openFilePath;
        DataService ds = new DataService();

        private void buttonOpenFile_KVE_Click(object sender, EventArgs e)
        {
            openFileDialogTask_KVE.ShowDialog();
            openFilePath = openFileDialogTask_KVE.FileName;

            if (openFilePath != "")
            {
                textBoxInputData_KVE.Text = File.ReadAllText(openFilePath);
                buttonDone_KVE.Enabled = true; 
            }
        }

        private void buttonDone_KVE_Click(object sender, EventArgs e)
        {
            if (openFilePath != null)
            {

                textBoxOut_KVE.Text = ds.CollectTextFromFile(openFilePath);
            }
            else
            {
                MessageBox.Show("Сначала выберите файл!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonHelp_KVE_Click(object sender, EventArgs e)
        {

            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}
