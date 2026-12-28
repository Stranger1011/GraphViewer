namespace Gyro2
{
    partial class GetPoints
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView1 = new Krypton.Toolkit.KryptonDataGridView();
            this.Column1 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Column2 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column3 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column6 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column5 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column4 = new Krypton.Toolkit.KryptonDataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.bEditAnn = new System.Windows.Forms.ToolStripMenuItem();
            this.bAnnVisible = new System.Windows.Forms.ToolStripMenuItem();
            this.отобразитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.отобразитьВсеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.скрытьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.скрытьВсеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.вБуферToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сформироватьБуферToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bDeleteAnn = new System.Windows.Forms.ToolStripMenuItem();
            this.удалитьТипToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.точкиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.линииToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.текстToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.областьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column8,
            this.Column2,
            this.Column3,
            this.Column6,
            this.Column5,
            this.Column4,
            this.Column7});
            this.dataGridView1.ContextMenuStrip = this.contextMenuStrip1;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.LightGray;
            this.dataGridView1.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridView1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.ShowCellErrors = false;
            this.dataGridView1.ShowEditingIcon = false;
            this.dataGridView1.Size = new System.Drawing.Size(888, 243);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellEndEdit);
            this.dataGridView1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.dataGridView1_MouseDown);
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column1.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column1.FillWeight = 87.05584F;
            this.Column1.HeaderText = "Наименование";
            this.Column1.Name = "Column1";
            this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // Column8
            // 
            this.Column8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Column8.HeaderText = "Цвет";
            this.Column8.Name = "Column8";
            this.Column8.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column2.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column2.FillWeight = 87.05584F;
            this.Column2.HeaderText = "X";
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column3.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column3.FillWeight = 87.05584F;
            this.Column3.HeaderText = "Y";
            this.Column3.Name = "Column3";
            // 
            // Column6
            // 
            this.Column6.FillWeight = 87.05584F;
            this.Column6.HeaderText = "Привязка графика";
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            this.Column6.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column5
            // 
            this.Column5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column5.FillWeight = 87.05584F;
            this.Column5.HeaderText = "Индекс";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column4.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column4.FillWeight = 87.05584F;
            this.Column4.HeaderText = "Тип аннотации";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // Column7
            // 
            this.Column7.FillWeight = 70F;
            this.Column7.HeaderText = "Отображение";
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bEditAnn,
            this.bAnnVisible,
            this.toolStripSeparator3,
            this.вБуферToolStripMenuItem,
            this.toolStripSeparator1,
            this.bDeleteAnn,
            this.удалитьТипToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(141, 126);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // bEditAnn
            // 
            this.bEditAnn.Name = "bEditAnn";
            this.bEditAnn.Size = new System.Drawing.Size(140, 22);
            this.bEditAnn.Text = "Изменить";
            this.bEditAnn.Click += new System.EventHandler(this.bEditAnn_Click);
            // 
            // bAnnVisible
            // 
            this.bAnnVisible.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.отобразитьToolStripMenuItem,
            this.отобразитьВсеToolStripMenuItem,
            this.toolStripSeparator2,
            this.скрытьToolStripMenuItem,
            this.скрытьВсеToolStripMenuItem});
            this.bAnnVisible.Name = "bAnnVisible";
            this.bAnnVisible.Size = new System.Drawing.Size(140, 22);
            this.bAnnVisible.Text = "Видимость";
            // 
            // отобразитьToolStripMenuItem
            // 
            this.отобразитьToolStripMenuItem.Name = "отобразитьToolStripMenuItem";
            this.отобразитьToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.отобразитьToolStripMenuItem.Text = "Отобразить";
            this.отобразитьToolStripMenuItem.Click += new System.EventHandler(this.отобразитьToolStripMenuItem_Click);
            // 
            // отобразитьВсеToolStripMenuItem
            // 
            this.отобразитьВсеToolStripMenuItem.Name = "отобразитьВсеToolStripMenuItem";
            this.отобразитьВсеToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.отобразитьВсеToolStripMenuItem.Text = "Отобразить все";
            this.отобразитьВсеToolStripMenuItem.Click += new System.EventHandler(this.отобразитьВсеToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(156, 6);
            // 
            // скрытьToolStripMenuItem
            // 
            this.скрытьToolStripMenuItem.Name = "скрытьToolStripMenuItem";
            this.скрытьToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.скрытьToolStripMenuItem.Text = "Скрыть";
            this.скрытьToolStripMenuItem.Click += new System.EventHandler(this.скрытьToolStripMenuItem_Click);
            // 
            // скрытьВсеToolStripMenuItem
            // 
            this.скрытьВсеToolStripMenuItem.Name = "скрытьВсеToolStripMenuItem";
            this.скрытьВсеToolStripMenuItem.Size = new System.Drawing.Size(159, 22);
            this.скрытьВсеToolStripMenuItem.Text = "Скрыть все";
            this.скрытьВсеToolStripMenuItem.Click += new System.EventHandler(this.скрытьВсеToolStripMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(137, 6);
            // 
            // вБуферToolStripMenuItem
            // 
            this.вБуферToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.сформироватьБуферToolStripMenuItem});
            this.вБуферToolStripMenuItem.Name = "вБуферToolStripMenuItem";
            this.вБуферToolStripMenuItem.Size = new System.Drawing.Size(140, 22);
            this.вБуферToolStripMenuItem.Text = "2С.База";
            // 
            // сформироватьБуферToolStripMenuItem
            // 
            this.сформироватьБуферToolStripMenuItem.Name = "сформироватьБуферToolStripMenuItem";
            this.сформироватьБуферToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.сформироватьБуферToolStripMenuItem.Text = "Сформировать буфер";
            this.сформироватьБуферToolStripMenuItem.Click += new System.EventHandler(this.вБуферToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(137, 6);
            // 
            // bDeleteAnn
            // 
            this.bDeleteAnn.Name = "bDeleteAnn";
            this.bDeleteAnn.Size = new System.Drawing.Size(140, 22);
            this.bDeleteAnn.Text = "Удалить";
            this.bDeleteAnn.Click += new System.EventHandler(this.bDeleteAnn_Click);
            // 
            // удалитьТипToolStripMenuItem
            // 
            this.удалитьТипToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.точкиToolStripMenuItem,
            this.линииToolStripMenuItem,
            this.текстToolStripMenuItem,
            this.областьToolStripMenuItem});
            this.удалитьТипToolStripMenuItem.Name = "удалитьТипToolStripMenuItem";
            this.удалитьТипToolStripMenuItem.Size = new System.Drawing.Size(140, 22);
            this.удалитьТипToolStripMenuItem.Text = "Удалить тип";
            // 
            // точкиToolStripMenuItem
            // 
            this.точкиToolStripMenuItem.Name = "точкиToolStripMenuItem";
            this.точкиToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
            this.точкиToolStripMenuItem.Text = "Точка";
            this.точкиToolStripMenuItem.Click += new System.EventHandler(this.точкиToolStripMenuItem_Click);
            // 
            // линииToolStripMenuItem
            // 
            this.линииToolStripMenuItem.Name = "линииToolStripMenuItem";
            this.линииToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
            this.линииToolStripMenuItem.Text = "Линия";
            this.линииToolStripMenuItem.Click += new System.EventHandler(this.точкиToolStripMenuItem_Click);
            // 
            // текстToolStripMenuItem
            // 
            this.текстToolStripMenuItem.Name = "текстToolStripMenuItem";
            this.текстToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
            this.текстToolStripMenuItem.Text = "Текст";
            this.текстToolStripMenuItem.Click += new System.EventHandler(this.точкиToolStripMenuItem_Click);
            // 
            // областьToolStripMenuItem
            // 
            this.областьToolStripMenuItem.Name = "областьToolStripMenuItem";
            this.областьToolStripMenuItem.Size = new System.Drawing.Size(120, 22);
            this.областьToolStripMenuItem.Text = "Область";
            this.областьToolStripMenuItem.Click += new System.EventHandler(this.точкиToolStripMenuItem_Click);
            // 
            // GetPoints
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(888, 243);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "GetPoints";
            this.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.Text = "Таблица координат аннотаций";
            this.Load += new System.EventHandler(this.GetPoints_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem bEditAnn;
        private System.Windows.Forms.ToolStripMenuItem bDeleteAnn;
        private System.Windows.Forms.ToolStripMenuItem bAnnVisible;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem удалитьТипToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem точкиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem линииToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem текстToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem областьToolStripMenuItem;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewButtonColumn Column8;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column2;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column3;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column6;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column5;
        private Krypton.Toolkit.KryptonDataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column7;
        private System.Windows.Forms.ToolStripMenuItem отобразитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem отобразитьВсеToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem скрытьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem скрытьВсеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem вБуферToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сформироватьБуферToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        public Krypton.Toolkit.KryptonDataGridView dataGridView1;
    }
}