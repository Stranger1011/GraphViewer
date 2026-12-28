namespace Gyro2
{
    partial class LVDgrid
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
            this.открытьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выводToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.показатьНаГрафикеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.времяToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.секундыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.минутыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.часыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lvdView = new Krypton.Toolkit.KryptonDataGridView();
            this.Column1 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column2 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column3 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column7 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column4 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column5 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column6 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.statusStrip1 = new Krypton.Toolkit.KryptonStatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.kryptonButton1 = new Krypton.Toolkit.KryptonButton();
            this.kryptonButton2 = new Krypton.Toolkit.KryptonButton();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lvdView)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.открытьToolStripMenuItem,
            this.выводToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(660, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // открытьToolStripMenuItem
            // 
            this.открытьToolStripMenuItem.Name = "открытьToolStripMenuItem";
            this.открытьToolStripMenuItem.Size = new System.Drawing.Size(66, 20);
            this.открытьToolStripMenuItem.Text = "Открыть";
            this.открытьToolStripMenuItem.Click += new System.EventHandler(this.открытьToolStripMenuItem_Click);
            // 
            // выводToolStripMenuItem
            // 
            this.выводToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.показатьНаГрафикеToolStripMenuItem,
            this.времяToolStripMenuItem});
            this.выводToolStripMenuItem.Name = "выводToolStripMenuItem";
            this.выводToolStripMenuItem.Size = new System.Drawing.Size(54, 20);
            this.выводToolStripMenuItem.Text = "Вывод";
            // 
            // показатьНаГрафикеToolStripMenuItem
            // 
            this.показатьНаГрафикеToolStripMenuItem.Name = "показатьНаГрафикеToolStripMenuItem";
            this.показатьНаГрафикеToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.показатьНаГрафикеToolStripMenuItem.Text = "Показать на графике";
            this.показатьНаГрафикеToolStripMenuItem.Click += new System.EventHandler(this.показатьНаГрафикеToolStripMenuItem_Click);
            // 
            // времяToolStripMenuItem
            // 
            this.времяToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.секундыToolStripMenuItem,
            this.минутыToolStripMenuItem,
            this.часыToolStripMenuItem});
            this.времяToolStripMenuItem.Name = "времяToolStripMenuItem";
            this.времяToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.времяToolStripMenuItem.Text = "Время оси";
            // 
            // секундыToolStripMenuItem
            // 
            this.секундыToolStripMenuItem.CheckOnClick = true;
            this.секундыToolStripMenuItem.Name = "секундыToolStripMenuItem";
            this.секундыToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.секундыToolStripMenuItem.Text = "Секунды";
            // 
            // минутыToolStripMenuItem
            // 
            this.минутыToolStripMenuItem.CheckOnClick = true;
            this.минутыToolStripMenuItem.Name = "минутыToolStripMenuItem";
            this.минутыToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.минутыToolStripMenuItem.Text = "Минуты";
            // 
            // часыToolStripMenuItem
            // 
            this.часыToolStripMenuItem.Checked = true;
            this.часыToolStripMenuItem.CheckOnClick = true;
            this.часыToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.часыToolStripMenuItem.Name = "часыToolStripMenuItem";
            this.часыToolStripMenuItem.Size = new System.Drawing.Size(122, 22);
            this.часыToolStripMenuItem.Text = "Часы";
            // 
            // lvdView
            // 
            this.lvdView.AllowUserToAddRows = false;
            this.lvdView.AllowUserToDeleteRows = false;
            this.lvdView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.lvdView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.lvdView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column7,
            this.Column4,
            this.Column5,
            this.Column6});
            this.lvdView.Location = new System.Drawing.Point(0, 59);
            this.lvdView.Name = "lvdView";
            this.lvdView.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.lvdView.ReadOnly = true;
            this.lvdView.RowHeadersVisible = false;
            this.lvdView.Size = new System.Drawing.Size(660, 254);
            this.lvdView.TabIndex = 1;
            // 
            // Column1
            // 
            this.Column1.FillWeight = 1.673969F;
            this.Column1.HeaderText = "№";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 49;
            // 
            // Column2
            // 
            this.Column2.FillWeight = 8.744637F;
            this.Column2.HeaderText = "Дата";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 61;
            // 
            // Column3
            // 
            this.Column3.FillWeight = 20.83868F;
            this.Column3.HeaderText = "Время";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 71;
            // 
            // Column7
            // 
            this.Column7.FillWeight = 109.1814F;
            this.Column7.HeaderText = "Время работы";
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            this.Column7.Width = 115;
            // 
            // Column4
            // 
            this.Column4.FillWeight = 25.58214F;
            this.Column4.HeaderText = "СС";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 52;
            // 
            // Column5
            // 
            this.Column5.FillWeight = 532.9949F;
            this.Column5.HeaderText = "Донесение/Команда";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 149;
            // 
            // Column6
            // 
            this.Column6.FillWeight = 0.9842935F;
            this.Column6.HeaderText = "Признак";
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            this.Column6.Width = 83;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel2,
            this.toolStripStatusLabel3});
            this.statusStrip1.Location = new System.Drawing.Point(0, 313);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.ProgressBars = null;
            this.statusStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.ManagerRenderMode;
            this.statusStrip1.Size = new System.Drawing.Size(660, 22);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(119, 17);
            this.toolStripStatusLabel1.Text = "Количество команд:";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(137, 17);
            this.toolStripStatusLabel2.Text = "Количество донесений:";
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(157, 17);
            this.toolStripStatusLabel3.Text = "Общее время работы КИА:";
            // 
            // kryptonButton1
            // 
            this.kryptonButton1.Location = new System.Drawing.Point(0, 27);
            this.kryptonButton1.Name = "kryptonButton1";
            this.kryptonButton1.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonButton1.Size = new System.Drawing.Size(90, 25);
            this.kryptonButton1.TabIndex = 3;
            this.kryptonButton1.Values.Text = "Открыть";
            this.kryptonButton1.Click += new System.EventHandler(this.открытьToolStripMenuItem_Click);
            // 
            // kryptonButton2
            // 
            this.kryptonButton2.Location = new System.Drawing.Point(96, 28);
            this.kryptonButton2.Name = "kryptonButton2";
            this.kryptonButton2.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonButton2.Size = new System.Drawing.Size(90, 25);
            this.kryptonButton2.TabIndex = 3;
            this.kryptonButton2.Values.Text = "На график";
            this.kryptonButton2.Click += new System.EventHandler(this.показатьНаГрафикеToolStripMenuItem_Click);
            // 
            // LVDgrid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(660, 335);
            this.Controls.Add(this.kryptonButton2);
            this.Controls.Add(this.kryptonButton1);
            this.Controls.Add(this.lvdView);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "LVDgrid";
            this.Text = "Просмотр ЛВД";
            this.Load += new System.EventHandler(this.LVDgrid_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lvdView)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem открытьToolStripMenuItem;
        public Krypton.Toolkit.KryptonDataGridView lvdView;
        private Krypton.Toolkit.KryptonStatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripMenuItem выводToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem показатьНаГрафикеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem времяToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem секундыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem минутыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem часыToolStripMenuItem;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column1;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column2;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column3;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column7;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column4;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column5;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column6;
        private Krypton.Toolkit.KryptonButton kryptonButton1;
        private Krypton.Toolkit.KryptonButton kryptonButton2;
    }
}