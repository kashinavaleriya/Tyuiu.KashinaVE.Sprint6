namespace Tyuiu.KashinaVE.Sprint6.Task0.V27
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
            pictureBox_KVE = new PictureBox();
            labelTaskInfo_KVE = new Label();
            groupBoxInput_KVE = new GroupBox();
            textBoxVarx_KVE = new TextBox();
            labelVarx_KVE = new Label();
            groupBoxOutput_KVE = new GroupBox();
            textBoxResult_KVE = new TextBox();
            labelResult_KVE = new Label();
            buttonDone_KVE = new Button();
            buttonHelp_KVE = new Button();
            groupBoxCondition_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_KVE).BeginInit();
            groupBoxInput_KVE.SuspendLayout();
            groupBoxOutput_KVE.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition_KVE
            // 
            groupBoxCondition_KVE.Controls.Add(pictureBox_KVE);
            groupBoxCondition_KVE.Controls.Add(labelTaskInfo_KVE);
            groupBoxCondition_KVE.Location = new Point(25, 12);
            groupBoxCondition_KVE.Name = "groupBoxCondition_KVE";
            groupBoxCondition_KVE.Size = new Size(531, 264);
            groupBoxCondition_KVE.TabIndex = 0;
            groupBoxCondition_KVE.TabStop = false;
            groupBoxCondition_KVE.Text = "Условие";
            // 
            // pictureBox_KVE
            // 
            pictureBox_KVE.Image = Properties.Resources.Screenshot_2026_12_07_183609;
            pictureBox_KVE.Location = new Point(39, 66);
            pictureBox_KVE.Name = "pictureBox_KVE";
            pictureBox_KVE.Size = new Size(211, 39);
            pictureBox_KVE.TabIndex = 1;
            pictureBox_KVE.TabStop = false;
            // 
            // labelTaskInfo_KVE
            // 
            labelTaskInfo_KVE.AutoSize = true;
            labelTaskInfo_KVE.Location = new Point(24, 33);
            labelTaskInfo_KVE.Name = "labelTaskInfo_KVE";
            labelTaskInfo_KVE.Size = new Size(239, 20);
            labelTaskInfo_KVE.TabIndex = 0;
            labelTaskInfo_KVE.Text = "Вычислить значение выражения";
            // 
            // groupBoxInput_KVE
            // 
            groupBoxInput_KVE.Controls.Add(textBoxVarx_KVE);
            groupBoxInput_KVE.Controls.Add(labelVarx_KVE);
            groupBoxInput_KVE.Location = new Point(25, 282);
            groupBoxInput_KVE.Name = "groupBoxInput_KVE";
            groupBoxInput_KVE.Size = new Size(250, 125);
            groupBoxInput_KVE.TabIndex = 1;
            groupBoxInput_KVE.TabStop = false;
            groupBoxInput_KVE.Text = "Ввод данных";
            // 
            // textBoxVarx_KVE
            // 
            textBoxVarx_KVE.Location = new Point(24, 63);
            textBoxVarx_KVE.Name = "textBoxVarx_KVE";
            textBoxVarx_KVE.Size = new Size(125, 27);
            textBoxVarx_KVE.TabIndex = 2;
            // 
            // labelVarx_KVE
            // 
            labelVarx_KVE.AutoSize = true;
            labelVarx_KVE.Location = new Point(6, 23);
            labelVarx_KVE.Name = "labelVarx_KVE";
            labelVarx_KVE.Size = new Size(172, 20);
            labelVarx_KVE.TabIndex = 1;
            labelVarx_KVE.Text = "Значение переменной:";
            // 
            // groupBoxOutput_KVE
            // 
            groupBoxOutput_KVE.Controls.Add(textBoxResult_KVE);
            groupBoxOutput_KVE.Controls.Add(labelResult_KVE);
            groupBoxOutput_KVE.Location = new Point(306, 282);
            groupBoxOutput_KVE.Name = "groupBoxOutput_KVE";
            groupBoxOutput_KVE.Size = new Size(250, 125);
            groupBoxOutput_KVE.TabIndex = 2;
            groupBoxOutput_KVE.TabStop = false;
            groupBoxOutput_KVE.Text = "Вывод данных";
            // 
            // textBoxResult_KVE
            // 
            textBoxResult_KVE.Location = new Point(30, 63);
            textBoxResult_KVE.Name = "textBoxResult_KVE";
            textBoxResult_KVE.ReadOnly = true;
            textBoxResult_KVE.Size = new Size(125, 27);
            textBoxResult_KVE.TabIndex = 3;
            // 
            // labelResult_KVE
            // 
            labelResult_KVE.AutoSize = true;
            labelResult_KVE.Location = new Point(16, 23);
            labelResult_KVE.Name = "labelResult_KVE";
            labelResult_KVE.Size = new Size(78, 20);
            labelResult_KVE.TabIndex = 2;
            labelResult_KVE.Text = "Результат:";
            // 
            // buttonDone_KVE
            // 
            buttonDone_KVE.BackColor = SystemColors.ActiveBorder;
            buttonDone_KVE.FlatStyle = FlatStyle.Popup;
            buttonDone_KVE.ForeColor = SystemColors.ActiveCaptionText;
            buttonDone_KVE.Location = new Point(667, 378);
            buttonDone_KVE.Name = "buttonDone_KVE";
            buttonDone_KVE.Size = new Size(121, 29);
            buttonDone_KVE.TabIndex = 3;
            buttonDone_KVE.Text = "Вычислить";
            buttonDone_KVE.UseVisualStyleBackColor = false;
            buttonDone_KVE.Click += buttonDone_KVE_Click;
            // 
            // buttonHelp_KVE
            // 
            buttonHelp_KVE.FlatStyle = FlatStyle.Popup;
            buttonHelp_KVE.Location = new Point(623, 378);
            buttonHelp_KVE.Name = "buttonHelp_KVE";
            buttonHelp_KVE.Size = new Size(38, 29);
            buttonHelp_KVE.TabIndex = 4;
            buttonHelp_KVE.Text = "?";
            buttonHelp_KVE.UseVisualStyleBackColor = true;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonHelp_KVE);
            Controls.Add(buttonDone_KVE);
            Controls.Add(groupBoxOutput_KVE);
            Controls.Add(groupBoxInput_KVE);
            Controls.Add(groupBoxCondition_KVE);
            Name = "FormMain";
            Text = "Form1";
            Load += FormMain_Load;
            groupBoxCondition_KVE.ResumeLayout(false);
            groupBoxCondition_KVE.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_KVE).EndInit();
            groupBoxInput_KVE.ResumeLayout(false);
            groupBoxInput_KVE.PerformLayout();
            groupBoxOutput_KVE.ResumeLayout(false);
            groupBoxOutput_KVE.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_KVE;
        private GroupBox groupBoxInput_KVE;
        private GroupBox groupBoxOutput_KVE;
        private Label labelResult_KVE;
        private Label labelVarx_KVE;
        private Label labelTaskInfo_KVE;
        private TextBox textBoxVarx_KVE;
        private TextBox textBoxResult_KVE;
        private Button buttonDone_KVE;
        private Button buttonHelp_KVE;
        private PictureBox pictureBox_KVE;
    }
}
