namespace Tyuiu.KashinaVE.Sprint6.Task2.V12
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
            groupBoxInput_KVE = new GroupBox();
            groupBoxOutput_KVE = new GroupBox();
            labelStart_KVE = new Label();
            labelStop_KVE = new Label();
            labelResult_KVE = new Label();
            label4 = new Label();
            textBoxStartStep_KVE = new TextBox();
            textBoxStopStep_KVE = new TextBox();
            buttonHelp_KVE = new Button();
            buttonResult_KVE = new Button();
            dataGridViewResult_KVE = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            pictureBoxGraph_KVE = new PictureBox();
            groupBoxCondition_KVE.SuspendLayout();
            groupBoxInput_KVE.SuspendLayout();
            groupBoxOutput_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KVE).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGraph_KVE).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_KVE
            // 
            groupBoxCondition_KVE.Controls.Add(label4);
            groupBoxCondition_KVE.Location = new Point(63, 29);
            groupBoxCondition_KVE.Name = "groupBoxCondition_KVE";
            groupBoxCondition_KVE.Size = new Size(661, 278);
            groupBoxCondition_KVE.TabIndex = 0;
            groupBoxCondition_KVE.TabStop = false;
            groupBoxCondition_KVE.Text = "Условие";
            // 
            // groupBoxInput_KVE
            // 
            groupBoxInput_KVE.Controls.Add(labelStart_KVE);
            groupBoxInput_KVE.Controls.Add(labelStop_KVE);
            groupBoxInput_KVE.Controls.Add(textBoxStartStep_KVE);
            groupBoxInput_KVE.Controls.Add(textBoxStopStep_KVE);
            groupBoxInput_KVE.Location = new Point(63, 313);
            groupBoxInput_KVE.Name = "groupBoxInput_KVE";
            groupBoxInput_KVE.Size = new Size(355, 136);
            groupBoxInput_KVE.TabIndex = 1;
            groupBoxInput_KVE.TabStop = false;
            groupBoxInput_KVE.Text = "Ввод данных";
            // 
            // groupBoxOutput_KVE
            // 
            groupBoxOutput_KVE.Controls.Add(dataGridViewResult_KVE);
            groupBoxOutput_KVE.Controls.Add(pictureBoxGraph_KVE);
            groupBoxOutput_KVE.Controls.Add(labelResult_KVE);
            groupBoxOutput_KVE.Location = new Point(730, 12);
            groupBoxOutput_KVE.Name = "groupBoxOutput_KVE";
            groupBoxOutput_KVE.Size = new Size(646, 426);
            groupBoxOutput_KVE.TabIndex = 2;
            groupBoxOutput_KVE.TabStop = false;
            groupBoxOutput_KVE.Text = "Вывод данных";
            // 
            // labelStart_KVE
            // 
            labelStart_KVE.AutoSize = true;
            labelStart_KVE.Location = new Point(25, 42);
            labelStart_KVE.Name = "labelStart_KVE";
            labelStart_KVE.Size = new Size(88, 20);
            labelStart_KVE.TabIndex = 3;
            labelStart_KVE.Text = "Старт шага:";
            // 
            // labelStop_KVE
            // 
            labelStop_KVE.AutoSize = true;
            labelStop_KVE.Location = new Point(211, 42);
            labelStop_KVE.Name = "labelStop_KVE";
            labelStop_KVE.Size = new Size(94, 20);
            labelStop_KVE.TabIndex = 4;
            labelStop_KVE.Text = "Конец шага:";
            // 
            // labelResult_KVE
            // 
            labelResult_KVE.AutoSize = true;
            labelResult_KVE.Location = new Point(21, 45);
            labelResult_KVE.Name = "labelResult_KVE";
            labelResult_KVE.Size = new Size(78, 20);
            labelResult_KVE.TabIndex = 5;
            labelResult_KVE.Text = "Результат:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 60);
            label4.Name = "label4";
            label4.Size = new Size(240, 20);
            label4.TabIndex = 6;
            label4.Text = "Значение функции на диапазоне";
            // 
            // textBoxStartStep_KVE
            // 
            textBoxStartStep_KVE.Location = new Point(25, 80);
            textBoxStartStep_KVE.Name = "textBoxStartStep_KVE";
            textBoxStartStep_KVE.Size = new Size(125, 27);
            textBoxStartStep_KVE.TabIndex = 7;
            textBoxStartStep_KVE.Text = "-5";
            // 
            // textBoxStopStep_KVE
            // 
            textBoxStopStep_KVE.Location = new Point(211, 80);
            textBoxStopStep_KVE.Name = "textBoxStopStep_KVE";
            textBoxStopStep_KVE.Size = new Size(125, 27);
            textBoxStopStep_KVE.TabIndex = 8;
            textBoxStopStep_KVE.Text = "5";
            // 
            // buttonHelp_KVE
            // 
            buttonHelp_KVE.BackColor = Color.DodgerBlue;
            buttonHelp_KVE.Location = new Point(483, 393);
            buttonHelp_KVE.Name = "buttonHelp_KVE";
            buttonHelp_KVE.Size = new Size(94, 29);
            buttonHelp_KVE.TabIndex = 9;
            buttonHelp_KVE.Text = "Справка";
            buttonHelp_KVE.UseVisualStyleBackColor = false;
            // 
            // buttonResult_KVE
            // 
            buttonResult_KVE.BackColor = Color.Green;
            buttonResult_KVE.Location = new Point(592, 393);
            buttonResult_KVE.Name = "buttonResult_KVE";
            buttonResult_KVE.Size = new Size(116, 30);
            buttonResult_KVE.TabIndex = 10;
            buttonResult_KVE.Text = "Выполнить";
            buttonResult_KVE.UseVisualStyleBackColor = false;
            buttonResult_KVE.Click += this.buttonResult_KVE_Click;
            // 
            // dataGridViewResult_KVE
            // 
            dataGridViewResult_KVE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_KVE.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
            dataGridViewResult_KVE.Location = new Point(21, 99);
            dataGridViewResult_KVE.Name = "dataGridViewResult_KVE";
            dataGridViewResult_KVE.RowHeadersWidth = 51;
            dataGridViewResult_KVE.Size = new Size(308, 309);
            dataGridViewResult_KVE.TabIndex = 11;
            // 
            // Column1
            // 
            Column1.HeaderText = "X";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "F(X)";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // pictureBoxGraph_KVE
            // 
            pictureBoxGraph_KVE.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxGraph_KVE.Location = new Point(368, 142);
            pictureBoxGraph_KVE.Name = "pictureBoxGraph_KVE";
            pictureBoxGraph_KVE.Size = new Size(250, 230);
            pictureBoxGraph_KVE.TabIndex = 12;
            pictureBoxGraph_KVE.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1402, 450);
            Controls.Add(groupBoxInput_KVE);
            Controls.Add(buttonResult_KVE);
            Controls.Add(buttonHelp_KVE);
            Controls.Add(groupBoxOutput_KVE);
            Controls.Add(groupBoxCondition_KVE);
            Name = "FormMain";
            Text = "Form1";
            groupBoxCondition_KVE.ResumeLayout(false);
            groupBoxCondition_KVE.PerformLayout();
            groupBoxInput_KVE.ResumeLayout(false);
            groupBoxInput_KVE.PerformLayout();
            groupBoxOutput_KVE.ResumeLayout(false);
            groupBoxOutput_KVE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KVE).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGraph_KVE).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_KVE;
        private GroupBox groupBoxInput_KVE;
        private GroupBox groupBoxOutput_KVE;
        private Label labelStart_KVE;
        private Label labelStop_KVE;
        private Label labelResult_KVE;
        private Label label4;
        private TextBox textBoxStartStep_KVE;
        private TextBox textBoxStopStep_KVE;
        private Button buttonHelp_KVE;
        private Button buttonResult_KVE;
        private DataGridView dataGridViewResult_KVE;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private PictureBox pictureBoxGraph_KVE;
    }
}
