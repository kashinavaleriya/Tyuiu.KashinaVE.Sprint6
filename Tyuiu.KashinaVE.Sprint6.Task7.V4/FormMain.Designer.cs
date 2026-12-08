namespace Tyuiu.KashinaVE.Sprint6.Task7.V4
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            panelTop_KVE = new Panel();
            buttonHelp_KVE = new Button();
            buttonSaveFile_KVE = new Button();
            buttonDone_KVE = new Button();
            buttonOpenFile_KVE = new Button();
            groupBoxCondition_KVE = new GroupBox();
            labelTask_KVE = new Label();
            panelInput_KVE = new Panel();
            groupBoxIn_KVE = new GroupBox();
            dataGridViewInPut_KVE = new DataGridView();
            panelOutput_KVE = new Panel();
            groupBoxOut_KVE = new GroupBox();
            dataGridViewOutPut_KVE = new DataGridView();
            openFileDialogTask_KVE = new OpenFileDialog();
            saveFileDialogMatrix_KVE = new SaveFileDialog();
            toolTipButton_KVE = new ToolTip(components);
            panelTop_KVE.SuspendLayout();
            groupBoxCondition_KVE.SuspendLayout();
            panelInput_KVE.SuspendLayout();
            groupBoxIn_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInPut_KVE).BeginInit();
            panelOutput_KVE.SuspendLayout();
            groupBoxOut_KVE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutPut_KVE).BeginInit();
            SuspendLayout();
            // 
            // panelTop_KVE
            // 
            panelTop_KVE.Controls.Add(buttonHelp_KVE);
            panelTop_KVE.Controls.Add(buttonSaveFile_KVE);
            panelTop_KVE.Controls.Add(buttonDone_KVE);
            panelTop_KVE.Controls.Add(buttonOpenFile_KVE);
            panelTop_KVE.Dock = DockStyle.Top;
            panelTop_KVE.Location = new Point(0, 0);
            panelTop_KVE.Name = "panelTop_KVE";
            panelTop_KVE.Size = new Size(900, 70);
            panelTop_KVE.TabIndex = 0;
            // 
            // buttonHelp_KVE
            // 
            buttonHelp_KVE.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp_KVE.Font = new Font("Segoe UI", 10F);
            buttonHelp_KVE.Location = new Point(780, 10);
            buttonHelp_KVE.Name = "buttonHelp_KVE";
            buttonHelp_KVE.Size = new Size(110, 50);
            buttonHelp_KVE.TabIndex = 3;
            buttonHelp_KVE.Text = "? Справка";
            buttonHelp_KVE.UseVisualStyleBackColor = true;
            buttonHelp_KVE.Click += buttonHelp_KVE_Click;
            buttonHelp_KVE.MouseEnter += buttonHelp_KVE_MouseEnter;
            // 
            // buttonSaveFile_KVE
            // 
            buttonSaveFile_KVE.Enabled = false;
            buttonSaveFile_KVE.Font = new Font("Segoe UI", 10F);
            buttonSaveFile_KVE.Location = new Point(252, 12);
            buttonSaveFile_KVE.Name = "buttonSaveFile_KVE";
            buttonSaveFile_KVE.Size = new Size(120, 50);
            buttonSaveFile_KVE.TabIndex = 2;
            buttonSaveFile_KVE.Text = "💾 Сохранить";
            buttonSaveFile_KVE.UseVisualStyleBackColor = true;
            buttonSaveFile_KVE.Click += buttonSaveFile_KVE_Click;
            buttonSaveFile_KVE.MouseEnter += buttonSaveFile_KVE_MouseEnter;
            // 
            // buttonDone_KVE
            // 
            buttonDone_KVE.Enabled = false;
            buttonDone_KVE.Font = new Font("Segoe UI", 10F);
            buttonDone_KVE.Location = new Point(136, 12);
            buttonDone_KVE.Name = "buttonDone_KVE";
            buttonDone_KVE.Size = new Size(110, 50);
            buttonDone_KVE.TabIndex = 1;
            buttonDone_KVE.Text = "⚙ Выполнить";
            buttonDone_KVE.UseVisualStyleBackColor = true;
            buttonDone_KVE.Click += buttonDone_KVE_Click;
            buttonDone_KVE.MouseEnter += buttonDone_KVE_MouseEnter;
            // 
            // buttonOpenFile_KVE
            // 
            buttonOpenFile_KVE.Font = new Font("Segoe UI", 10F);
            buttonOpenFile_KVE.Location = new Point(10, 10);
            buttonOpenFile_KVE.Name = "buttonOpenFile_KVE";
            buttonOpenFile_KVE.Size = new Size(120, 50);
            buttonOpenFile_KVE.TabIndex = 0;
            buttonOpenFile_KVE.Text = "📂 Открыть";
            buttonOpenFile_KVE.UseVisualStyleBackColor = true;
            buttonOpenFile_KVE.Click += buttonOpenFile_KVE_Click;
            buttonOpenFile_KVE.MouseEnter += buttonOpenFile_KVE_MouseEnter;
            // 
            // groupBoxCondition_KVE
            // 
            groupBoxCondition_KVE.Controls.Add(labelTask_KVE);
            groupBoxCondition_KVE.Dock = DockStyle.Top;
            groupBoxCondition_KVE.Location = new Point(0, 70);
            groupBoxCondition_KVE.Name = "groupBoxCondition_KVE";
            groupBoxCondition_KVE.Size = new Size(900, 80);
            groupBoxCondition_KVE.TabIndex = 1;
            groupBoxCondition_KVE.TabStop = false;
            groupBoxCondition_KVE.Text = "Условие:";
            // 
            // labelTask_KVE
            // 
            labelTask_KVE.AutoSize = true;
            labelTask_KVE.Font = new Font("Segoe UI", 9F);
            labelTask_KVE.Location = new Point(10, 25);
            labelTask_KVE.Name = "labelTask_KVE";
            labelTask_KVE.Size = new Size(868, 40);
            labelTask_KVE.TabIndex = 0;
            labelTask_KVE.Text = resources.GetString("labelTask_KVE.Text");
            // 
            // panelInput_KVE
            // 
            panelInput_KVE.Controls.Add(groupBoxIn_KVE);
            panelInput_KVE.Dock = DockStyle.Left;
            panelInput_KVE.Location = new Point(0, 150);
            panelInput_KVE.Name = "panelInput_KVE";
            panelInput_KVE.Size = new Size(440, 400);
            panelInput_KVE.TabIndex = 2;
            // 
            // groupBoxIn_KVE
            // 
            groupBoxIn_KVE.Controls.Add(dataGridViewInPut_KVE);
            groupBoxIn_KVE.Dock = DockStyle.Fill;
            groupBoxIn_KVE.Location = new Point(0, 0);
            groupBoxIn_KVE.Name = "groupBoxIn_KVE";
            groupBoxIn_KVE.Size = new Size(440, 400);
            groupBoxIn_KVE.TabIndex = 0;
            groupBoxIn_KVE.TabStop = false;
            groupBoxIn_KVE.Text = "Ввод:";
            // 
            // dataGridViewInPut_KVE
            // 
            dataGridViewInPut_KVE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInPut_KVE.Dock = DockStyle.Fill;
            dataGridViewInPut_KVE.Location = new Point(3, 23);
            dataGridViewInPut_KVE.Name = "dataGridViewInPut_KVE";
            dataGridViewInPut_KVE.RowHeadersWidth = 51;
            dataGridViewInPut_KVE.Size = new Size(434, 374);
            dataGridViewInPut_KVE.TabIndex = 0;
            // 
            // panelOutput_KVE
            // 
            panelOutput_KVE.Controls.Add(groupBoxOut_KVE);
            panelOutput_KVE.Dock = DockStyle.Fill;
            panelOutput_KVE.Location = new Point(440, 150);
            panelOutput_KVE.Name = "panelOutput_KVE";
            panelOutput_KVE.Size = new Size(460, 400);
            panelOutput_KVE.TabIndex = 3;
            // 
            // groupBoxOut_KVE
            // 
            groupBoxOut_KVE.Controls.Add(dataGridViewOutPut_KVE);
            groupBoxOut_KVE.Dock = DockStyle.Fill;
            groupBoxOut_KVE.Location = new Point(0, 0);
            groupBoxOut_KVE.Name = "groupBoxOut_KVE";
            groupBoxOut_KVE.Size = new Size(460, 400);
            groupBoxOut_KVE.TabIndex = 0;
            groupBoxOut_KVE.TabStop = false;
            groupBoxOut_KVE.Text = "Вывод:";
            // 
            // dataGridViewOutPut_KVE
            // 
            dataGridViewOutPut_KVE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOutPut_KVE.Dock = DockStyle.Fill;
            dataGridViewOutPut_KVE.Location = new Point(3, 23);
            dataGridViewOutPut_KVE.Name = "dataGridViewOutPut_KVE";
            dataGridViewOutPut_KVE.RowHeadersWidth = 51;
            dataGridViewOutPut_KVE.Size = new Size(454, 374);
            dataGridViewOutPut_KVE.TabIndex = 0;
            // 
            // openFileDialogTask_KVE
            // 
            openFileDialogTask_KVE.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 550);
            Controls.Add(panelOutput_KVE);
            Controls.Add(panelInput_KVE);
            Controls.Add(groupBoxCondition_KVE);
            Controls.Add(panelTop_KVE);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 7 | Вариант 4 | Кашина В. Е.";
            Load += FormMain_Load;
            panelTop_KVE.ResumeLayout(false);
            groupBoxCondition_KVE.ResumeLayout(false);
            groupBoxCondition_KVE.PerformLayout();
            panelInput_KVE.ResumeLayout(false);
            groupBoxIn_KVE.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewInPut_KVE).EndInit();
            panelOutput_KVE.ResumeLayout(false);
            groupBoxOut_KVE.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutPut_KVE).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop_KVE;
        private System.Windows.Forms.Button buttonOpenFile_KVE;
        private System.Windows.Forms.Button buttonDone_KVE;
        private System.Windows.Forms.Button buttonSaveFile_KVE;
        private System.Windows.Forms.Button buttonHelp_KVE;
        private System.Windows.Forms.GroupBox groupBoxCondition_KVE;
        private System.Windows.Forms.Label labelTask_KVE;
        private System.Windows.Forms.Panel panelInput_KVE;
        private System.Windows.Forms.GroupBox groupBoxIn_KVE;
        private System.Windows.Forms.DataGridView dataGridViewInPut_KVE;
        private System.Windows.Forms.Panel panelOutput_KVE;
        private System.Windows.Forms.GroupBox groupBoxOut_KVE;
        private System.Windows.Forms.DataGridView dataGridViewOutPut_KVE;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask_KVE;
        private System.Windows.Forms.SaveFileDialog saveFileDialogMatrix_KVE;
        private System.Windows.Forms.ToolTip toolTipButton_KVE;
    }
}
