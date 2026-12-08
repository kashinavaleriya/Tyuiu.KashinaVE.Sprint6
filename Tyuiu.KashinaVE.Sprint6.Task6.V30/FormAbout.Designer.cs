namespace Tyuiu.KashinaVE.Sprint6.Task6.V30
{
    partial class FormAbout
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
            this.labelInfo_KVE = new System.Windows.Forms.Label();
            this.buttonOk_KVE = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelInfo_KVE
            // 
            this.labelInfo_KVE.AutoSize = true;
            this.labelInfo_KVE.Location = new System.Drawing.Point(20, 20);
            this.labelInfo_KVE.Name = "labelInfo_KVE";
            this.labelInfo_KVE.Size = new System.Drawing.Size(350, 100);
            this.labelInfo_KVE.TabIndex = 0;
            this.labelInfo_KVE.Text = "Разработчик: Кашина В. Е.\r\nГруппа: ИБКСб-26-1\r\n\r\nПрограмма разработана в рамках учебной практики\r\nТюменский индустриальный университет";
            // 
            // buttonOk_KVE
            // 
            this.buttonOk_KVE.Location = new System.Drawing.Point(150, 150);
            this.buttonOk_KVE.Name = "buttonOk_KVE";
            this.buttonOk_KVE.Size = new System.Drawing.Size(100, 30);
            this.buttonOk_KVE.TabIndex = 1;
            this.buttonOk_KVE.Text = "ОК";
            this.buttonOk_KVE.UseVisualStyleBackColor = true;
            this.buttonOk_KVE.Click += new System.EventHandler(this.buttonOk_KVE_Click);
            // 
            // FormAbout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 200);
            this.Controls.Add(this.buttonOk_KVE);
            this.Controls.Add(this.labelInfo_KVE);
            this.Name = "FormAbout";
            this.Text = "О программе";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelInfo_KVE;
        private System.Windows.Forms.Button buttonOk_KVE;
    }
}