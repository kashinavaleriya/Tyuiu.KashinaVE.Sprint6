namespace Tyuiu.KashinaVE.Sprint6.Task5.V1
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            groupBoxCondition_KVE = new GroupBox();
            labelTask_KVE = new Label();
            buttonDone_KVE = new Button();
            buttonOpenFile_KVE = new Button();
            buttonHelp_KVE = new Button();
            groupBoxOutput_KVE = new GroupBox();
            pictureBoxDiag_KVE = new PictureBox();
            dataGridViewRes_KVE = new DataGridView();
            groupBoxCondition_KVE.SuspendLayout();
            groupBoxOutput_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDiag_KVE).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRes_KVE).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_KVE
            // 
            groupBoxCondition_KVE.Controls.Add(labelTask_KVE);
            groupBoxCondition_KVE.Controls.Add(buttonDone_KVE);
            groupBoxCondition_KVE.Controls.Add(buttonOpenFile_KVE);
            groupBoxCondition_KVE.Controls.Add(buttonHelp_KVE);
            groupBoxCondition_KVE.Dock = DockStyle.Top;
            groupBoxCondition_KVE.Location = new Point(0, 0);
            groupBoxCondition_KVE.Name = "groupBoxCondition_KVE";
            groupBoxCondition_KVE.Size = new Size(850, 80);
            groupBoxCondition_KVE.TabIndex = 0;
            groupBoxCondition_KVE.TabStop = false;
            groupBoxCondition_KVE.Text = "Условие";
            // 
            // labelTask_KVE
            // 
            labelTask_KVE.AutoSize = true;
            labelTask_KVE.Location = new Point(6, 23);
            labelTask_KVE.Name = "labelTask_KVE";
            labelTask_KVE.Size = new Size(431, 40);
            labelTask_KVE.TabIndex = 0;
            labelTask_KVE.Text = "Прочитать данные из файла InPutFileTask5V1.txt.\r\n Вывести положительные значения и построить диаграмму.";
            // 
            // buttonDone_KVE
            // 
            buttonDone_KVE.BackColor = Color.Green;
            buttonDone_KVE.ForeColor = Color.White;
            buttonDone_KVE.Location = new Point(560, 20);
            buttonDone_KVE.Name = "buttonDone_KVE";
            buttonDone_KVE.Size = new Size(103, 40);
            buttonDone_KVE.TabIndex = 1;
            buttonDone_KVE.Text = "Выполнить";
            buttonDone_KVE.UseVisualStyleBackColor = false;
            buttonDone_KVE.Click += buttonDone_KVE_Click;
            // 
            // buttonOpenFile_KVE
            // 
            buttonOpenFile_KVE.BackColor = Color.DodgerBlue;
            buttonOpenFile_KVE.ForeColor = Color.White;
            buttonOpenFile_KVE.Location = new Point(660, 20);
            buttonOpenFile_KVE.Name = "buttonOpenFile_KVE";
            buttonOpenFile_KVE.Size = new Size(100, 40);
            buttonOpenFile_KVE.TabIndex = 2;
            buttonOpenFile_KVE.Text = "Открыть файл";
            buttonOpenFile_KVE.UseVisualStyleBackColor = false;
            buttonOpenFile_KVE.Click += buttonOpenFile_KVE_Click;
            // 
            // buttonHelp_KVE
            // 
            buttonHelp_KVE.BackColor = Color.DodgerBlue;
            buttonHelp_KVE.ForeColor = Color.White;
            buttonHelp_KVE.Location = new Point(760, 20);
            buttonHelp_KVE.Name = "buttonHelp_KVE";
            buttonHelp_KVE.Size = new Size(80, 40);
            buttonHelp_KVE.TabIndex = 3;
            buttonHelp_KVE.Text = "Справка";
            buttonHelp_KVE.UseVisualStyleBackColor = false;
            buttonHelp_KVE.Click += buttonHelp_KVE_Click;
            // 
            // groupBoxOutput_KVE
            // 
            groupBoxOutput_KVE.Controls.Add(pictureBoxDiag_KVE);
            groupBoxOutput_KVE.Controls.Add(dataGridViewRes_KVE);
            groupBoxOutput_KVE.Dock = DockStyle.Fill;
            groupBoxOutput_KVE.Location = new Point(0, 80);
            groupBoxOutput_KVE.Name = "groupBoxOutput_KVE";
            groupBoxOutput_KVE.Size = new Size(850, 370);
            groupBoxOutput_KVE.TabIndex = 1;
            groupBoxOutput_KVE.TabStop = false;
            groupBoxOutput_KVE.Text = "Вывод данных:";
            // 
            // pictureBoxDiag_KVE
            // 
            pictureBoxDiag_KVE.BackColor = Color.White;
            pictureBoxDiag_KVE.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxDiag_KVE.Dock = DockStyle.Fill;
            pictureBoxDiag_KVE.Location = new Point(200, 23);
            pictureBoxDiag_KVE.Name = "pictureBoxDiag_KVE";
            pictureBoxDiag_KVE.Size = new Size(647, 344);
            pictureBoxDiag_KVE.TabIndex = 1;
            pictureBoxDiag_KVE.TabStop = false;
            // 
            // dataGridViewRes_KVE
            // 
            dataGridViewRes_KVE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRes_KVE.Dock = DockStyle.Left;
            dataGridViewRes_KVE.Location = new Point(3, 23);
            dataGridViewRes_KVE.Name = "dataGridViewRes_KVE";
            dataGridViewRes_KVE.RowHeadersVisible = false;
            dataGridViewRes_KVE.RowHeadersWidth = 51;
            dataGridViewRes_KVE.Size = new Size(197, 344);
            dataGridViewRes_KVE.TabIndex = 0;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(850, 450);
            Controls.Add(groupBoxOutput_KVE);
            Controls.Add(groupBoxCondition_KVE);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 5 | Вариант 1 | Кашина В. Е.";
            Load += FormMain_Load;
            groupBoxCondition_KVE.ResumeLayout(false);
            groupBoxCondition_KVE.PerformLayout();
            groupBoxOutput_KVE.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxDiag_KVE).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRes_KVE).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCondition_KVE;
        private System.Windows.Forms.Label labelTask_KVE;
        private System.Windows.Forms.GroupBox groupBoxOutput_KVE;
        private System.Windows.Forms.DataGridView dataGridViewRes_KVE;
        private System.Windows.Forms.Button buttonDone_KVE;
        private System.Windows.Forms.Button buttonOpenFile_KVE;
        private System.Windows.Forms.Button buttonHelp_KVE;
        private System.Windows.Forms.PictureBox pictureBoxDiag_KVE;
    }
}