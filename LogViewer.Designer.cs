namespace Gyro2
{
    partial class LogViewer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.ClearLogBtn = new System.Windows.Forms.ToolStripMenuItem();
            this.RefreshLogBtn = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
            this.richTextBox1 = new Krypton.Toolkit.KryptonRichTextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.rtbInfo = new Krypton.Toolkit.KryptonRichTextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.rtbWarn = new Krypton.Toolkit.KryptonRichTextBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.rtbErr = new Krypton.Toolkit.KryptonRichTextBox();
            this.dataGridView1 = new Krypton.Toolkit.KryptonDataGridView();
            this.Column3 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column1 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column2 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column4 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column5 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.menuStrip1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ClearLogBtn,
            this.RefreshLogBtn,
            this.toolStripTextBox1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1078, 27);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // ClearLogBtn
            // 
            this.ClearLogBtn.Image = global::Gyro2.Properties.Resources.icons8_broom;
            this.ClearLogBtn.Name = "ClearLogBtn";
            this.ClearLogBtn.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.ClearLogBtn.Size = new System.Drawing.Size(28, 23);
            this.ClearLogBtn.ToolTipText = "Очистить";
            this.ClearLogBtn.Click += new System.EventHandler(this.ClearLogBtn_Click);
            // 
            // RefreshLogBtn
            // 
            this.RefreshLogBtn.Image = global::Gyro2.Properties.Resources.refresh_52px;
            this.RefreshLogBtn.Name = "RefreshLogBtn";
            this.RefreshLogBtn.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.RefreshLogBtn.Size = new System.Drawing.Size(28, 23);
            this.RefreshLogBtn.Click += new System.EventHandler(this.RefreshLogBtn_Click);
            // 
            // toolStripTextBox1
            // 
            this.toolStripTextBox1.Name = "toolStripTextBox1";
            this.toolStripTextBox1.Size = new System.Drawing.Size(100, 23);
            this.toolStripTextBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.toolStripTextBox1_KeyDown);
            // 
            // richTextBox1
            // 
            this.richTextBox1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.richTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.richTextBox1.Location = new System.Drawing.Point(51, 16);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.ReadOnly = true;
            this.richTextBox1.Size = new System.Drawing.Size(109, 44);
            this.richTextBox1.TabIndex = 1;
            this.richTextBox1.Text = "";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(27, 429);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(468, 113);
            this.tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.rtbInfo);
            this.tabPage1.Controls.Add(this.richTextBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(460, 87);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Информация";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // rtbInfo
            // 
            this.rtbInfo.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.rtbInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rtbInfo.Location = new System.Drawing.Point(3, 3);
            this.rtbInfo.Name = "rtbInfo";
            this.rtbInfo.ReadOnly = true;
            this.rtbInfo.Size = new System.Drawing.Size(454, 81);
            this.rtbInfo.TabIndex = 2;
            this.rtbInfo.Text = "";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.rtbWarn);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(460, 87);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Предупреждения";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // rtbWarn
            // 
            this.rtbWarn.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.rtbWarn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbWarn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rtbWarn.Location = new System.Drawing.Point(3, 3);
            this.rtbWarn.Name = "rtbWarn";
            this.rtbWarn.ReadOnly = true;
            this.rtbWarn.Size = new System.Drawing.Size(454, 81);
            this.rtbWarn.TabIndex = 2;
            this.rtbWarn.Text = "";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.rtbErr);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(460, 87);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Ошибки";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // rtbErr
            // 
            this.rtbErr.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.rtbErr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbErr.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rtbErr.Location = new System.Drawing.Point(3, 3);
            this.rtbErr.Name = "rtbErr";
            this.rtbErr.ReadOnly = true;
            this.rtbErr.Size = new System.Drawing.Size(454, 81);
            this.rtbErr.TabIndex = 2;
            this.rtbErr.Text = "";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column3,
            this.Column1,
            this.Column2,
            this.Column4,
            this.Column5});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 27);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1078, 515);
            this.dataGridView1.TabIndex = 7;
            this.dataGridView1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dataGridView1_MouseDoubleClick);
            // 
            // Column3
            // 
            this.Column3.FillWeight = 80F;
            this.Column3.HeaderText = "Тип";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 86;
            // 
            // Column1
            // 
            this.Column1.FillWeight = 90F;
            this.Column1.HeaderText = "Дата";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 98;
            // 
            // Column2
            // 
            this.Column2.FillWeight = 90F;
            this.Column2.HeaderText = "Время";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 99;
            // 
            // Column4
            // 
            this.Column4.FillWeight = 620F;
            this.Column4.HeaderText = "Лог";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 561;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Пользователь";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 209;
            // 
            // LogViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 542);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "LogViewer";
            this.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "LogViewer";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LogViewer_FormClosing);
            this.Load += new System.EventHandler(this.LogViewer_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ClearLogBtn;
        public Krypton.Toolkit.KryptonRichTextBox richTextBox1;
        private System.Windows.Forms.ToolStripMenuItem RefreshLogBtn;
        private System.Windows.Forms.ToolStripTextBox toolStripTextBox1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        public Krypton.Toolkit.KryptonRichTextBox rtbInfo;
        private System.Windows.Forms.TabPage tabPage2;
        public Krypton.Toolkit.KryptonRichTextBox rtbWarn;
        private System.Windows.Forms.TabPage tabPage3;
        public Krypton.Toolkit.KryptonRichTextBox rtbErr;
        private Krypton.Toolkit.KryptonDataGridView dataGridView1;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column3;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column1;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column2;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column4;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column5;

    }
}