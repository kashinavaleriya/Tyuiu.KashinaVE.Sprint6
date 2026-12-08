namespace Tyuiu.KashinaVE.Sprint6.Task4.V29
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
            groupBoxInput_KVE = new GroupBox();
            buttonResult_KVE = new Button();
            buttonSave_KVE = new Button();
            buttonHelp_KVE = new Button();
            textBoxStopStep_KVE = new TextBox();
            textBoxStartStep_KVE = new TextBox();
            labelStop_KVE = new Label();
            labelStart_KVE = new Label();
            textBoxResult_KVE = new TextBox();
            pictureBoxGraph_KVE = new PictureBox();
            groupBoxCondition_KVE.SuspendLayout();
            groupBoxInput_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGraph_KVE).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_KVE
            // 
            groupBoxCondition_KVE.Controls.Add(labelTask_KVE);
            groupBoxCondition_KVE.Dock = DockStyle.Top;
            groupBoxCondition_KVE.Location = new Point(0, 0);
            groupBoxCondition_KVE.Name = "groupBoxCondition_KVE";
            groupBoxCondition_KVE.Size = new Size(800, 80);
            groupBoxCondition_KVE.TabIndex = 0;
            groupBoxCondition_KVE.TabStop = false;
            groupBoxCondition_KVE.Text = "Условие";
            // 
            // labelTask_KVE
            // 
            labelTask_KVE.AutoSize = true;
            labelTask_KVE.Location = new Point(6, 23);
            labelTask_KVE.Name = "labelTask_KVE";
            labelTask_KVE.Size = new Size(695, 20);
            labelTask_KVE.TabIndex = 0;
            labelTask_KVE.Text = "Написать программу, которая выводит таблицу значений функции F(x) = (2x-3)/(cos(x)-2x) + 5x - 6";
            // 
            // groupBoxInput_KVE
            // 
            groupBoxInput_KVE.Controls.Add(buttonResult_KVE);
            groupBoxInput_KVE.Controls.Add(buttonSave_KVE);
            groupBoxInput_KVE.Controls.Add(buttonHelp_KVE);
            groupBoxInput_KVE.Controls.Add(textBoxStopStep_KVE);
            groupBoxInput_KVE.Controls.Add(textBoxStartStep_KVE);
            groupBoxInput_KVE.Controls.Add(labelStop_KVE);
            groupBoxInput_KVE.Controls.Add(labelStart_KVE);
            groupBoxInput_KVE.Dock = DockStyle.Top;
            groupBoxInput_KVE.Location = new Point(0, 80);
            groupBoxInput_KVE.Name = "groupBoxInput_KVE";
            groupBoxInput_KVE.Size = new Size(800, 60);
            groupBoxInput_KVE.TabIndex = 1;
            groupBoxInput_KVE.TabStop = false;
            groupBoxInput_KVE.Text = "Ввод данных";
            // 
            // buttonResult_KVE
            // 
            buttonResult_KVE.BackColor = Color.Green;
            buttonResult_KVE.ForeColor = Color.White;
            buttonResult_KVE.Location = new Point(400, 20);
            buttonResult_KVE.Name = "buttonResult_KVE";
            buttonResult_KVE.Size = new Size(100, 30);
            buttonResult_KVE.TabIndex = 6;
            buttonResult_KVE.Text = "Выполнить";
            buttonResult_KVE.UseVisualStyleBackColor = false;
            buttonResult_KVE.Click += buttonResult_KVE_Click;
            // 
            // buttonSave_KVE
            // 
            buttonSave_KVE.BackColor = Color.DodgerBlue;
            buttonSave_KVE.ForeColor = Color.White;
            buttonSave_KVE.Location = new Point(510, 20);
            buttonSave_KVE.Name = "buttonSave_KVE";
            buttonSave_KVE.Size = new Size(100, 30);
            buttonSave_KVE.TabIndex = 5;
            buttonSave_KVE.Text = "Сохранить";
            buttonSave_KVE.UseVisualStyleBackColor = false;
            buttonSave_KVE.Click += buttonSave_KVE_Click;
            // 
            // buttonHelp_KVE
            // 
            buttonHelp_KVE.BackColor = Color.DodgerBlue;
            buttonHelp_KVE.ForeColor = Color.White;
            buttonHelp_KVE.Location = new Point(620, 20);
            buttonHelp_KVE.Name = "buttonHelp_KVE";
            buttonHelp_KVE.Size = new Size(100, 30);
            buttonHelp_KVE.TabIndex = 4;
            buttonHelp_KVE.Text = "Справка";
            buttonHelp_KVE.UseVisualStyleBackColor = false;
            buttonHelp_KVE.Click += buttonHelp_KVE_Click;
            // 
            // textBoxStopStep_KVE
            // 
            textBoxStopStep_KVE.Location = new Point(260, 23);
            textBoxStopStep_KVE.Name = "textBoxStopStep_KVE";
            textBoxStopStep_KVE.Size = new Size(100, 27);
            textBoxStopStep_KVE.TabIndex = 3;
            textBoxStopStep_KVE.Text = "5";
            // 
            // textBoxStartStep_KVE
            // 
            textBoxStartStep_KVE.Location = new Point(100, 23);
            textBoxStartStep_KVE.Name = "textBoxStartStep_KVE";
            textBoxStartStep_KVE.Size = new Size(100, 27);
            textBoxStartStep_KVE.TabIndex = 2;
            textBoxStartStep_KVE.Text = "-5";
            // 
            // labelStop_KVE
            // 
            labelStop_KVE.AutoSize = true;
            labelStop_KVE.Location = new Point(206, 26);
            labelStop_KVE.Name = "labelStop_KVE";
            labelStop_KVE.Size = new Size(56, 20);
            labelStop_KVE.TabIndex = 1;
            labelStop_KVE.Text = "Конец:";
            // 
            // labelStart_KVE
            // 
            labelStart_KVE.AutoSize = true;
            labelStart_KVE.Location = new Point(6, 26);
            labelStart_KVE.Name = "labelStart_KVE";
            labelStart_KVE.Size = new Size(88, 20);
            labelStart_KVE.TabIndex = 0;
            labelStart_KVE.Text = "Старт шага:";
            // 
            // textBoxResult_KVE
            // 
            textBoxResult_KVE.Dock = DockStyle.Left;
            textBoxResult_KVE.Font = new Font("Consolas", 9F);
            textBoxResult_KVE.Location = new Point(0, 140);
            textBoxResult_KVE.Multiline = true;
            textBoxResult_KVE.Name = "textBoxResult_KVE";
            textBoxResult_KVE.ReadOnly = true;
            textBoxResult_KVE.ScrollBars = ScrollBars.Vertical;
            textBoxResult_KVE.Size = new Size(250, 310);
            textBoxResult_KVE.TabIndex = 2;
            // 
            // pictureBoxGraph_KVE
            // 
            pictureBoxGraph_KVE.BackColor = Color.White;
            pictureBoxGraph_KVE.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxGraph_KVE.Dock = DockStyle.Fill;
            pictureBoxGraph_KVE.Location = new Point(250, 140);
            pictureBoxGraph_KVE.Name = "pictureBoxGraph_KVE";
            pictureBoxGraph_KVE.Size = new Size(550, 310);
            pictureBoxGraph_KVE.TabIndex = 3;
            pictureBoxGraph_KVE.TabStop = false;
            pictureBoxGraph_KVE.Click += pictureBoxGraph_KVE_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBoxGraph_KVE);
            Controls.Add(textBoxResult_KVE);
            Controls.Add(groupBoxInput_KVE);
            Controls.Add(groupBoxCondition_KVE);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 4 | Вариант 29 | Кашина В. Е.";
            Load += FormMain_Load;
            groupBoxCondition_KVE.ResumeLayout(false);
            groupBoxCondition_KVE.PerformLayout();
            groupBoxInput_KVE.ResumeLayout(false);
            groupBoxInput_KVE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGraph_KVE).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCondition_KVE;
        private System.Windows.Forms.Label labelTask_KVE;
        private System.Windows.Forms.GroupBox groupBoxInput_KVE;
        private System.Windows.Forms.Button buttonResult_KVE;
        private System.Windows.Forms.Button buttonSave_KVE;
        private System.Windows.Forms.Button buttonHelp_KVE;
        private System.Windows.Forms.TextBox textBoxStopStep_KVE;
        private System.Windows.Forms.TextBox textBoxStartStep_KVE;
        private System.Windows.Forms.Label labelStop_KVE;
        private System.Windows.Forms.Label labelStart_KVE;
        private System.Windows.Forms.TextBox textBoxResult_KVE;
        private System.Windows.Forms.PictureBox pictureBoxGraph_KVE;
    }
}