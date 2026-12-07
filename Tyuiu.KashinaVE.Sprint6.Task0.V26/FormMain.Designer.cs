namespace Tyuiu.KashinaVE.Sprint6.Task0.V26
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            buttonDone_KVE = new Button();
            buttonHelp_KVE = new Button();
            textBoxResult_KVE = new TextBox();
            textBoxVarx_KVE = new TextBox();
            groupBoxCondition_KVE = new GroupBox();
            labelTaskInfo_KVE = new Label();
            pictureBox_KVE = new PictureBox();
            groupBoxInput_KVE = new GroupBox();
            labelVarX_KVE = new Label();
            groupBoxOutput_KVE = new GroupBox();
            labelResult_KVE = new Label();
            groupBoxCondition_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_KVE).BeginInit();
            groupBoxInput_KVE.SuspendLayout();
            groupBoxOutput_KVE.SuspendLayout();
            SuspendLayout();
            // 
            // buttonDone_KVE
            // 
            buttonDone_KVE.FlatStyle = FlatStyle.System;
            buttonDone_KVE.Location = new Point(668, 384);
            buttonDone_KVE.Name = "buttonDone_KVE";
            buttonDone_KVE.Size = new Size(120, 33);
            buttonDone_KVE.TabIndex = 0;
            buttonDone_KVE.Text = "вычислить";
            buttonDone_KVE.UseVisualStyleBackColor = true;
            buttonDone_KVE.Click += buttonDone_KVE_Click;
            // 
            // buttonHelp_KVE
            // 
            buttonHelp_KVE.FlatStyle = FlatStyle.Popup;
            buttonHelp_KVE.Location = new Point(619, 384);
            buttonHelp_KVE.Name = "buttonHelp_KVE";
            buttonHelp_KVE.Size = new Size(43, 33);
            buttonHelp_KVE.TabIndex = 1;
            buttonHelp_KVE.Text = "?";
            buttonHelp_KVE.UseVisualStyleBackColor = true;
            // 
            // textBoxResult_KVE
            // 
            textBoxResult_KVE.Location = new Point(23, 76);
            textBoxResult_KVE.Name = "textBoxResult_KVE";
            textBoxResult_KVE.ReadOnly = true;
            textBoxResult_KVE.Size = new Size(224, 27);
            textBoxResult_KVE.TabIndex = 3;
            // 
            // textBoxVarx_KVE
            // 
            textBoxVarx_KVE.Location = new Point(6, 76);
            textBoxVarx_KVE.Name = "textBoxVarx_KVE";
            textBoxVarx_KVE.Size = new Size(125, 27);
            textBoxVarx_KVE.TabIndex = 4;
            // 
            // groupBoxCondition_KVE
            // 
            groupBoxCondition_KVE.Controls.Add(labelTaskInfo_KVE);
            groupBoxCondition_KVE.Controls.Add(pictureBox_KVE);
            groupBoxCondition_KVE.Location = new Point(12, 12);
            groupBoxCondition_KVE.Name = "groupBoxCondition_KVE";
            groupBoxCondition_KVE.Size = new Size(601, 253);
            groupBoxCondition_KVE.TabIndex = 5;
            groupBoxCondition_KVE.TabStop = false;
            groupBoxCondition_KVE.Text = "Условие";
            // 
            // labelTaskInfo_KVE
            // 
            labelTaskInfo_KVE.AutoSize = true;
            labelTaskInfo_KVE.Location = new Point(17, 37);
            labelTaskInfo_KVE.Name = "labelTaskInfo_KVE";
            labelTaskInfo_KVE.Size = new Size(169, 20);
            labelTaskInfo_KVE.TabIndex = 8;
            labelTaskInfo_KVE.Text = "Вычислить выражение";
            labelTaskInfo_KVE.Click += label1_Click;
            // 
            // pictureBox_KVE
            // 
            pictureBox_KVE.ErrorImage = null;
            pictureBox_KVE.Image = (Image)resources.GetObject("pictureBox_KVE.Image");
            pictureBox_KVE.InitialImage = null;
            pictureBox_KVE.Location = new Point(17, 74);
            pictureBox_KVE.Name = "pictureBox_KVE";
            pictureBox_KVE.Size = new Size(210, 42);
            pictureBox_KVE.TabIndex = 12;
            pictureBox_KVE.TabStop = false;
            // 
            // groupBoxInput_KVE
            // 
            groupBoxInput_KVE.Controls.Add(textBoxVarx_KVE);
            groupBoxInput_KVE.Controls.Add(labelVarX_KVE);
            groupBoxInput_KVE.Location = new Point(29, 271);
            groupBoxInput_KVE.Name = "groupBoxInput_KVE";
            groupBoxInput_KVE.Size = new Size(279, 146);
            groupBoxInput_KVE.TabIndex = 6;
            groupBoxInput_KVE.TabStop = false;
            groupBoxInput_KVE.Text = "Ввод данных";
            // 
            // labelVarX_KVE
            // 
            labelVarX_KVE.AutoSize = true;
            labelVarX_KVE.Location = new Point(6, 49);
            labelVarX_KVE.Name = "labelVarX_KVE";
            labelVarX_KVE.Size = new Size(101, 20);
            labelVarX_KVE.TabIndex = 9;
            labelVarX_KVE.Text = "Переменная:";
            // 
            // groupBoxOutput_KVE
            // 
            groupBoxOutput_KVE.Controls.Add(textBoxResult_KVE);
            groupBoxOutput_KVE.Controls.Add(labelResult_KVE);
            groupBoxOutput_KVE.Location = new Point(339, 271);
            groupBoxOutput_KVE.Name = "groupBoxOutput_KVE";
            groupBoxOutput_KVE.Size = new Size(274, 146);
            groupBoxOutput_KVE.TabIndex = 7;
            groupBoxOutput_KVE.TabStop = false;
            groupBoxOutput_KVE.Text = "Вывод";
            // 
            // labelResult_KVE
            // 
            labelResult_KVE.AutoSize = true;
            labelResult_KVE.Location = new Point(23, 49);
            labelResult_KVE.Name = "labelResult_KVE";
            labelResult_KVE.Size = new Size(78, 20);
            labelResult_KVE.TabIndex = 10;
            labelResult_KVE.Text = "Результат:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxOutput_KVE);
            Controls.Add(groupBoxInput_KVE);
            Controls.Add(groupBoxCondition_KVE);
            Controls.Add(buttonHelp_KVE);
            Controls.Add(buttonDone_KVE);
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

        private Button buttonDone_KVE;
        private Button buttonHelp_KVE;
        private TextBox textBoxResult_KVE;
        private TextBox textBoxVarx_KVE;
        private GroupBox groupBoxCondition_KVE;
        private GroupBox groupBoxInput_KVE;
        private GroupBox groupBoxOutput_KVE;
        private Label labelTaskInfo_KVE;
        private Label labelVarX_KVE;
        private Label labelResult_KVE;
        private PictureBox pictureBox_KVE;
    }
}
