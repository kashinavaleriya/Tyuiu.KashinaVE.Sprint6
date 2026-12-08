namespace Tyuiu.KashinaVE.Sprint6.Task6.V30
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
            this.buttonOpenFile_KVE = new System.Windows.Forms.Button();
            this.buttonDone_KVE = new System.Windows.Forms.Button();
            this.buttonHelp_KVE = new System.Windows.Forms.Button();
            this.textBoxInputData_KVE = new System.Windows.Forms.TextBox();
            this.textBoxOut_KVE = new System.Windows.Forms.TextBox();
            this.openFileDialogTask_KVE = new System.Windows.Forms.OpenFileDialog();
            this.groupBoxInput_KVE = new System.Windows.Forms.GroupBox();
            this.groupBoxOutput_KVE = new System.Windows.Forms.GroupBox();
            this.groupBoxInput_KVE.SuspendLayout();
            this.groupBoxOutput_KVE.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonOpenFile_KVE
            // 
            this.buttonOpenFile_KVE.Location = new System.Drawing.Point(12, 12);
            this.buttonOpenFile_KVE.Name = "buttonOpenFile_KVE";
            this.buttonOpenFile_KVE.Size = new System.Drawing.Size(50, 50);
            this.buttonOpenFile_KVE.TabIndex = 0;
            this.buttonOpenFile_KVE.Text = "📂";
            this.buttonOpenFile_KVE.UseVisualStyleBackColor = true;
            this.buttonOpenFile_KVE.Click += new System.EventHandler(this.buttonOpenFile_KVE_Click);
            // 
            // buttonDone_KVE
            // 
            this.buttonDone_KVE.Enabled = false;
            this.buttonDone_KVE.Location = new System.Drawing.Point(68, 12);
            this.buttonDone_KVE.Name = "buttonDone_KVE";
            this.buttonDone_KVE.Size = new System.Drawing.Size(50, 50);
            this.buttonDone_KVE.TabIndex = 1;
            this.buttonDone_KVE.Text = "⚙️";
            this.buttonDone_KVE.UseVisualStyleBackColor = true;
            this.buttonDone_KVE.Click += new System.EventHandler(this.buttonDone_KVE_Click);
            // 
            // buttonHelp_KVE
            // 
            this.buttonHelp_KVE.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonHelp_KVE.Location = new System.Drawing.Point(738, 12);
            this.buttonHelp_KVE.Name = "buttonHelp_KVE";
            this.buttonHelp_KVE.Size = new System.Drawing.Size(50, 50);
            this.buttonHelp_KVE.TabIndex = 2;
            this.buttonHelp_KVE.Text = "?";
            this.buttonHelp_KVE.UseVisualStyleBackColor = true;
            this.buttonHelp_KVE.Click += new System.EventHandler(this.buttonHelp_KVE_Click);
            // 
            // textBoxInputData_KVE
            // 
            this.textBoxInputData_KVE.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxInputData_KVE.Location = new System.Drawing.Point(3, 23);
            this.textBoxInputData_KVE.Multiline = true;
            this.textBoxInputData_KVE.Name = "textBoxInputData_KVE";
            this.textBoxInputData_KVE.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxInputData_KVE.Size = new System.Drawing.Size(380, 280);
            this.textBoxInputData_KVE.TabIndex = 0;
            // 
            // textBoxOut_KVE
            // 
            this.textBoxOut_KVE.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxOut_KVE.Location = new System.Drawing.Point(3, 23);
            this.textBoxOut_KVE.Multiline = true;
            this.textBoxOut_KVE.Name = "textBoxOut_KVE";
            this.textBoxOut_KVE.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxOut_KVE.Size = new System.Drawing.Size(380, 280);
            this.textBoxOut_KVE.TabIndex = 0;
            // 
            // openFileDialogTask_KVE
            // 
            this.openFileDialogTask_KVE.FileName = "openFileDialog1";
            // 
            // groupBoxInput_KVE
            // 
            this.groupBoxInput_KVE.Controls.Add(this.textBoxInputData_KVE);
            this.groupBoxInput_KVE.Location = new System.Drawing.Point(12, 80);
            this.groupBoxInput_KVE.Name = "groupBoxInput_KVE";
            this.groupBoxInput_KVE.Size = new System.Drawing.Size(386, 306);
            this.groupBoxInput_KVE.TabIndex = 3;
            this.groupBoxInput_KVE.TabStop = false;
            this.groupBoxInput_KVE.Text = "Ввод";
            // 
            // groupBoxOutput_KVE
            // 
            this.groupBoxOutput_KVE.Controls.Add(this.textBoxOut_KVE);
            this.groupBoxOutput_KVE.Location = new System.Drawing.Point(404, 80);
            this.groupBoxOutput_KVE.Name = "groupBoxOutput_KVE";
            this.groupBoxOutput_KVE.Size = new System.Drawing.Size(386, 306);
            this.groupBoxOutput_KVE.TabIndex = 4;
            this.groupBoxOutput_KVE.TabStop = false;
            this.groupBoxOutput_KVE.Text = "Вывод";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(802, 450);
            this.Controls.Add(this.groupBoxOutput_KVE);
            this.Controls.Add(this.groupBoxInput_KVE);
            this.Controls.Add(this.buttonHelp_KVE);
            this.Controls.Add(this.buttonDone_KVE);
            this.Controls.Add(this.buttonOpenFile_KVE);
            this.Name = "FormMain";
            this.Text = "Спринт 6 | Таск 6 | Вариант 30 | Кашина В. Е.";
            this.groupBoxInput_KVE.ResumeLayout(false);
            this.groupBoxInput_KVE.PerformLayout();
            this.groupBoxOutput_KVE.ResumeLayout(false);
            this.groupBoxOutput_KVE.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button buttonOpenFile_KVE;
        private System.Windows.Forms.Button buttonDone_KVE;
        private System.Windows.Forms.Button buttonHelp_KVE;
        private System.Windows.Forms.TextBox textBoxInputData_KVE;
        private System.Windows.Forms.TextBox textBoxOut_KVE;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask_KVE;
        private System.Windows.Forms.GroupBox groupBoxInput_KVE;
        private System.Windows.Forms.GroupBox groupBoxOutput_KVE;
    }
}
