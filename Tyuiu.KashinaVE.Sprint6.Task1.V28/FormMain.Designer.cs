namespace Tyuiu.KashinaVE.Sprint6.Task1.V28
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
            textBoxStartStep_KVE = new TextBox();
            textBoxStopStep_KVE = new TextBox();
            textBoxResult_KVE = new TextBox();
            buttonHelp_KVE = new Button();
            buttonResult_KVE = new Button();
            labelCondition_KVE = new Label();
            pictureBox1 = new PictureBox();
            groupBoxCondition_KVE.SuspendLayout();
            groupBoxInput_KVE.SuspendLayout();
            groupBoxOutput_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_KVE
            // 
            groupBoxCondition_KVE.Controls.Add(pictureBox1);
            groupBoxCondition_KVE.Controls.Add(labelCondition_KVE);
            groupBoxCondition_KVE.Location = new Point(26, 12);
            groupBoxCondition_KVE.Name = "groupBoxCondition_KVE";
            groupBoxCondition_KVE.Size = new Size(505, 324);
            groupBoxCondition_KVE.TabIndex = 0;
            groupBoxCondition_KVE.TabStop = false;
            groupBoxCondition_KVE.Text = "Условие";
            // 
            // groupBoxInput_KVE
            // 
            groupBoxInput_KVE.Controls.Add(textBoxStartStep_KVE);
            groupBoxInput_KVE.Controls.Add(labelStart_KVE);
            groupBoxInput_KVE.Controls.Add(labelStop_KVE);
            groupBoxInput_KVE.Controls.Add(textBoxStopStep_KVE);
            groupBoxInput_KVE.Location = new Point(26, 342);
            groupBoxInput_KVE.Name = "groupBoxInput_KVE";
            groupBoxInput_KVE.Size = new Size(303, 96);
            groupBoxInput_KVE.TabIndex = 1;
            groupBoxInput_KVE.TabStop = false;
            groupBoxInput_KVE.Text = "Ввод данных";
            // 
            // groupBoxOutput_KVE
            // 
            groupBoxOutput_KVE.Controls.Add(labelResult_KVE);
            groupBoxOutput_KVE.Controls.Add(textBoxResult_KVE);
            groupBoxOutput_KVE.Location = new Point(547, 29);
            groupBoxOutput_KVE.Name = "groupBoxOutput_KVE";
            groupBoxOutput_KVE.Size = new Size(259, 409);
            groupBoxOutput_KVE.TabIndex = 2;
            groupBoxOutput_KVE.TabStop = false;
            groupBoxOutput_KVE.Text = "Вывод данных";
            // 
            // labelStart_KVE
            // 
            labelStart_KVE.AutoSize = true;
            labelStart_KVE.Location = new Point(6, 32);
            labelStart_KVE.Name = "labelStart_KVE";
            labelStart_KVE.Size = new Size(88, 20);
            labelStart_KVE.TabIndex = 2;
            labelStart_KVE.Text = "Старт шага:";
            // 
            // labelStop_KVE
            // 
            labelStop_KVE.AutoSize = true;
            labelStop_KVE.Location = new Point(139, 32);
            labelStop_KVE.Name = "labelStop_KVE";
            labelStop_KVE.Size = new Size(94, 20);
            labelStop_KVE.TabIndex = 3;
            labelStop_KVE.Text = "Конец шага:";
            // 
            // labelResult_KVE
            // 
            labelResult_KVE.AutoSize = true;
            labelResult_KVE.Location = new Point(17, 23);
            labelResult_KVE.Name = "labelResult_KVE";
            labelResult_KVE.Size = new Size(78, 20);
            labelResult_KVE.TabIndex = 4;
            labelResult_KVE.Text = "Результат:";
            // 
            // textBoxStartStep_KVE
            // 
            textBoxStartStep_KVE.Location = new Point(6, 63);
            textBoxStartStep_KVE.Name = "textBoxStartStep_KVE";
            textBoxStartStep_KVE.Size = new Size(113, 27);
            textBoxStartStep_KVE.TabIndex = 5;
            textBoxStartStep_KVE.Text = "-5";
            // 
            // textBoxStopStep_KVE
            // 
            textBoxStopStep_KVE.Location = new Point(139, 63);
            textBoxStopStep_KVE.Name = "textBoxStopStep_KVE";
            textBoxStopStep_KVE.Size = new Size(125, 27);
            textBoxStopStep_KVE.TabIndex = 6;
            textBoxStopStep_KVE.Text = "5";
            // 
            // textBoxResult_KVE
            // 
            textBoxResult_KVE.Location = new Point(28, 46);
            textBoxResult_KVE.Multiline = true;
            textBoxResult_KVE.Name = "textBoxResult_KVE";
            textBoxResult_KVE.ReadOnly = true;
            textBoxResult_KVE.ScrollBars = ScrollBars.Vertical;
            textBoxResult_KVE.Size = new Size(213, 363);
            textBoxResult_KVE.TabIndex = 7;
            // 
            // buttonHelp_KVE
            // 
            buttonHelp_KVE.Location = new Point(335, 403);
            buttonHelp_KVE.Name = "buttonHelp_KVE";
            buttonHelp_KVE.Size = new Size(94, 29);
            buttonHelp_KVE.TabIndex = 8;
            buttonHelp_KVE.Text = "?";
            buttonHelp_KVE.UseVisualStyleBackColor = true;
            // 
            // buttonResult_KVE
            // 
            buttonResult_KVE.Location = new Point(435, 404);
            buttonResult_KVE.Name = "buttonResult_KVE";
            buttonResult_KVE.Size = new Size(112, 29);
            buttonResult_KVE.TabIndex = 9;
            buttonResult_KVE.Text = "Выполнить";
            buttonResult_KVE.UseVisualStyleBackColor = true;
            buttonResult_KVE.Click += this.buttonResult_KVE_Click;
            // 
            // labelCondition_KVE
            // 
            labelCondition_KVE.AutoSize = true;
            labelCondition_KVE.Location = new Point(6, 40);
            labelCondition_KVE.Name = "labelCondition_KVE";
            labelCondition_KVE.Size = new Size(482, 20);
            labelCondition_KVE.TabIndex = 0;
            labelCondition_KVE.Text = "Написать программу, которая выводит таблицу значений функции:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Screenshot_2026_12_08_014948;
            pictureBox1.Location = new Point(72, 84);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(310, 34);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonResult_KVE);
            Controls.Add(groupBoxInput_KVE);
            Controls.Add(groupBoxOutput_KVE);
            Controls.Add(buttonHelp_KVE);
            Controls.Add(groupBoxCondition_KVE);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 1 | Вариант 28 | Кашина В.Е.";
            groupBoxCondition_KVE.ResumeLayout(false);
            groupBoxCondition_KVE.PerformLayout();
            groupBoxInput_KVE.ResumeLayout(false);
            groupBoxInput_KVE.PerformLayout();
            groupBoxOutput_KVE.ResumeLayout(false);
            groupBoxOutput_KVE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_KVE;
        private GroupBox groupBoxInput_KVE;
        private GroupBox groupBoxOutput_KVE;
        private Label labelStart_KVE;
        private Label labelStop_KVE;
        private Label labelResult_KVE;
        private TextBox textBoxStartStep_KVE;
        private TextBox textBoxStopStep_KVE;
        private TextBox textBoxResult_KVE;
        private Button buttonHelp_KVE;
        private Button buttonResult_KVE;
        private Label labelCondition_KVE;
        private PictureBox pictureBox1;
    }
}
