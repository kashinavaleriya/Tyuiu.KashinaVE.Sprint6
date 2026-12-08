namespace Tyuiu.KashinaVE.Sprint6.Task3.V14
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBoxCondition_KVE = new GroupBox();
            labelTask_KVE = new Label();
            groupBoxOutput_KVE = new GroupBox();
            dataGridViewMatrix_KVE = new DataGridView();
            dataGridViewResult_KVE = new DataGridView();
            labelResult_KVE = new Label();
            buttonHelp_KVE = new Button();
            buttonResult_KVE = new Button();
            groupBoxCondition_KVE.SuspendLayout();
            groupBoxOutput_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_KVE).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KVE).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_KVE
            // 
            groupBoxCondition_KVE.Controls.Add(labelTask_KVE);
            groupBoxCondition_KVE.Location = new Point(35, 12);
            groupBoxCondition_KVE.Name = "groupBoxCondition_KVE";
            groupBoxCondition_KVE.Size = new Size(481, 357);
            groupBoxCondition_KVE.TabIndex = 0;
            groupBoxCondition_KVE.TabStop = false;
            groupBoxCondition_KVE.Text = "Условие";
            // 
            // labelTask_KVE
            // 
            labelTask_KVE.AutoSize = true;
            labelTask_KVE.Location = new Point(6, 23);
            labelTask_KVE.Name = "labelTask_KVE";
            labelTask_KVE.Size = new Size(365, 220);
            labelTask_KVE.TabIndex = 3;
            labelTask_KVE.Text = "Дан массив 5 на 5 элементов.\r\n Заменить четные значения во второй строке на 0.\r\n1   4  -5 -12  -8\r\n\r\n  -7 -20  11 -13   6\r\n\r\n   2 -12   1 -12   3\r\n\r\n  -1  -7 -20  -6  17\r\n\r\n  -3   3   2  13 -17";
            // 
            // groupBoxOutput_KVE
            // 
            groupBoxOutput_KVE.Controls.Add(dataGridViewMatrix_KVE);
            groupBoxOutput_KVE.Controls.Add(dataGridViewResult_KVE);
            groupBoxOutput_KVE.Controls.Add(labelResult_KVE);
            groupBoxOutput_KVE.Location = new Point(637, 12);
            groupBoxOutput_KVE.Name = "groupBoxOutput_KVE";
            groupBoxOutput_KVE.Size = new Size(457, 429);
            groupBoxOutput_KVE.TabIndex = 1;
            groupBoxOutput_KVE.TabStop = false;
            groupBoxOutput_KVE.Text = "Вывод данных";
            // 
            // dataGridViewMatrix_KVE
            // 
            dataGridViewMatrix_KVE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix_KVE.Location = new Point(6, 37);
            dataGridViewMatrix_KVE.Name = "dataGridViewMatrix_KVE";
            dataGridViewMatrix_KVE.RowHeadersWidth = 51;
            dataGridViewMatrix_KVE.Size = new Size(186, 159);
            dataGridViewMatrix_KVE.TabIndex = 4;
            // 
            // dataGridViewResult_KVE
            // 
            dataGridViewResult_KVE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_KVE.Location = new Point(225, 37);
            dataGridViewResult_KVE.Name = "dataGridViewResult_KVE";
            dataGridViewResult_KVE.RowHeadersWidth = 51;
            dataGridViewResult_KVE.Size = new Size(226, 159);
            dataGridViewResult_KVE.TabIndex = 4;
            // 
            // labelResult_KVE
            // 
            labelResult_KVE.AutoSize = true;
            labelResult_KVE.Location = new Point(217, 14);
            labelResult_KVE.Name = "labelResult_KVE";
            labelResult_KVE.Size = new Size(78, 20);
            labelResult_KVE.TabIndex = 2;
            labelResult_KVE.Text = "Результат:";
            // 
            // buttonHelp_KVE
            // 
            buttonHelp_KVE.Location = new Point(413, 447);
            buttonHelp_KVE.Name = "buttonHelp_KVE";
            buttonHelp_KVE.Size = new Size(94, 29);
            buttonHelp_KVE.TabIndex = 5;
            buttonHelp_KVE.Text = "Справка";
            buttonHelp_KVE.UseVisualStyleBackColor = true;
            // 
            // buttonResult_KVE
            // 
            buttonResult_KVE.Location = new Point(554, 447);
            buttonResult_KVE.Name = "buttonResult_KVE";
            buttonResult_KVE.Size = new Size(134, 38);
            buttonResult_KVE.TabIndex = 6;
            buttonResult_KVE.Text = "Выполнить";
            buttonResult_KVE.UseVisualStyleBackColor = true;
            buttonResult_KVE.Click += buttonResult_KVE_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1115, 515);
            Controls.Add(buttonResult_KVE);
            Controls.Add(buttonHelp_KVE);
            Controls.Add(groupBoxOutput_KVE);
            Controls.Add(groupBoxCondition_KVE);
            Name = "FormMain";
            Text = "Form1";
            Load += FormMain_Load;
            groupBoxCondition_KVE.ResumeLayout(false);
            groupBoxCondition_KVE.PerformLayout();
            groupBoxOutput_KVE.ResumeLayout(false);
            groupBoxOutput_KVE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_KVE).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KVE).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_KVE;
        private GroupBox groupBoxOutput_KVE;
        private Label labelResult_KVE;
        private Label labelTask_KVE;
        private DataGridView dataGridViewMatrix_KVE;
        private DataGridView dataGridViewResult_KVE;
        private Button buttonHelp_KVE;
        private Button buttonResult_KVE;
    }
}
