namespace Gyro2
{
    partial class GridPicker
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GridPicker));
            this.panel1 = new System.Windows.Forms.Panel();
            this.AxisGridList = new System.Windows.Forms.ListBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.EditGridButton = new System.Windows.Forms.ToolStripMenuItem();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.MinorType = new System.Windows.Forms.ComboBox();
            this.MinorSize = new System.Windows.Forms.ComboBox();
            this.MinorColor = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.MajorType = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.MajorSize = new System.Windows.Forms.ComboBox();
            this.MajorColor = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.panel1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.AxisGridList);
            this.panel1.Controls.Add(this.menuStrip1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(122, 206);
            this.panel1.TabIndex = 6;
            // 
            // AxisGridList
            // 
            this.AxisGridList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AxisGridList.FormattingEnabled = true;
            this.AxisGridList.Location = new System.Drawing.Point(0, 43);
            this.AxisGridList.Name = "AxisGridList";
            this.AxisGridList.Size = new System.Drawing.Size(122, 163);
            this.AxisGridList.TabIndex = 0;
            this.AxisGridList.SelectedIndexChanged += new System.EventHandler(this.AxisGridList_SelectedIndexChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.EditGridButton});
            this.menuStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Table;
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.ShowItemToolTips = true;
            this.menuStrip1.Size = new System.Drawing.Size(122, 43);
            this.menuStrip1.TabIndex = 14;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // EditGridButton
            // 
            this.EditGridButton.Image = global::Gyro2.Properties.Resources.checked_60px;
            this.EditGridButton.Name = "EditGridButton";
            this.EditGridButton.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.EditGridButton.Size = new System.Drawing.Size(82, 20);
            this.EditGridButton.Text = "Принять";
            this.EditGridButton.ToolTipText = "Принять изменения";
            this.EditGridButton.Click += new System.EventHandler(this.EditGridButton_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(122, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(277, 206);
            this.panel2.TabIndex = 8;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel2);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox2.Location = new System.Drawing.Point(6, 104);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(265, 95);
            this.groupBox2.TabIndex = 35;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Дополнительная линия";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel2.Controls.Add(this.MinorType, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.MinorSize, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.MinorColor, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.label5, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.label13, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(259, 76);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // MinorType
            // 
            this.MinorType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MinorType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.MinorType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MinorType.FormattingEnabled = true;
            this.MinorType.Items.AddRange(new object[] {
            "(――――)",
            "(– – – – – –)",
            "(••••••••••)",
            "(–•–•–•–•–)",
            "None"});
            this.MinorType.Location = new System.Drawing.Point(106, 3);
            this.MinorType.Name = "MinorType";
            this.MinorType.Size = new System.Drawing.Size(150, 21);
            this.MinorType.TabIndex = 18;
            // 
            // MinorSize
            // 
            this.MinorSize.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MinorSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.MinorSize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MinorSize.FormattingEnabled = true;
            this.MinorSize.Items.AddRange(new object[] {
            "0,2",
            "0,5",
            "1",
            "1,5",
            "2",
            "3",
            "4",
            "5"});
            this.MinorSize.Location = new System.Drawing.Point(106, 28);
            this.MinorSize.Name = "MinorSize";
            this.MinorSize.Size = new System.Drawing.Size(150, 21);
            this.MinorSize.TabIndex = 29;
            // 
            // MinorColor
            // 
            this.MinorColor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MinorColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MinorColor.Location = new System.Drawing.Point(106, 53);
            this.MinorColor.Name = "MinorColor";
            this.MinorColor.Size = new System.Drawing.Size(150, 20);
            this.MinorColor.TabIndex = 30;
            this.MinorColor.UseVisualStyleBackColor = true;
            this.MinorColor.Click += new System.EventHandler(this.MinorColor_Click);
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 26);
            this.label1.TabIndex = 31;
            this.label1.Text = "Цвет";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(3, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 25);
            this.label5.TabIndex = 17;
            this.label5.Text = "Тип";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label13
            // 
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Location = new System.Drawing.Point(3, 25);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(97, 25);
            this.label13.TabIndex = 28;
            this.label13.Text = "Толщина";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(6, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(265, 95);
            this.groupBox1.TabIndex = 34;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Основная линия";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.Controls.Add(this.MajorType, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.MajorSize, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.MajorColor, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label10, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(259, 76);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // MajorType
            // 
            this.MajorType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MajorType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.MajorType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MajorType.FormattingEnabled = true;
            this.MajorType.Items.AddRange(new object[] {
            "(――――)",
            "(– – – – – –)",
            "(••••••••••)",
            "(–•–•–•–•–)",
            "None"});
            this.MajorType.Location = new System.Drawing.Point(106, 3);
            this.MajorType.Name = "MajorType";
            this.MajorType.Size = new System.Drawing.Size(150, 21);
            this.MajorType.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Тип";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // MajorSize
            // 
            this.MajorSize.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MajorSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.MajorSize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MajorSize.FormattingEnabled = true;
            this.MajorSize.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.MajorSize.Location = new System.Drawing.Point(106, 28);
            this.MajorSize.Name = "MajorSize";
            this.MajorSize.Size = new System.Drawing.Size(150, 21);
            this.MajorSize.TabIndex = 6;
            // 
            // MajorColor
            // 
            this.MajorColor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MajorColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MajorColor.Location = new System.Drawing.Point(106, 53);
            this.MajorColor.Name = "MajorColor";
            this.MajorColor.Size = new System.Drawing.Size(150, 20);
            this.MajorColor.TabIndex = 3;
            this.MajorColor.UseVisualStyleBackColor = true;
            this.MajorColor.Click += new System.EventHandler(this.MajorColor_Click);
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(3, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Толщина";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label10
            // 
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Location = new System.Drawing.Point(3, 50);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(97, 26);
            this.label10.TabIndex = 23;
            this.label10.Text = "Цвет";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // GridPicker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(399, 206);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GridPicker";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Параметры сетки";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.ListBox AxisGridList;
        private System.Windows.Forms.Panel panel2;
        public System.Windows.Forms.ComboBox MinorSize;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label10;
        public System.Windows.Forms.ComboBox MinorType;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.ComboBox MajorSize;
        public System.Windows.Forms.ComboBox MajorType;
        public System.Windows.Forms.Button MajorColor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MenuStrip menuStrip1;
        public System.Windows.Forms.ToolStripMenuItem EditGridButton;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.Button MinorColor;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}