namespace Gyro2
{
    partial class AxisPicker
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AxisPicker));
            this.panel1 = new System.Windows.Forms.Panel();
            this.AxisList = new System.Windows.Forms.ListBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.newAxisButton = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteAxisButton = new System.Windows.Forms.ToolStripMenuItem();
            this.EditAxisButton = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.label15 = new System.Windows.Forms.Label();
            this.MinAxe = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.MaxAxe = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.Major = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.Devide = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.Minor = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label4 = new System.Windows.Forms.Label();
            this.PanAxe = new System.Windows.Forms.CheckBox();
            this.AxisName = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.AxisKey = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.ZoomAxe = new System.Windows.Forms.CheckBox();
            this.TitleSizeBox = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.AxeSizeBox = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.VisibleAxe = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label16 = new System.Windows.Forms.Label();
            this.cbAxisType = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.TypeLineAxe = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.PositionAxe = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.ColorButton = new System.Windows.Forms.Button();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panel1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.AxisList);
            this.panel1.Controls.Add(this.menuStrip1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(122, 479);
            this.panel1.TabIndex = 5;
            // 
            // AxisList
            // 
            this.AxisList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AxisList.FormattingEnabled = true;
            this.AxisList.Location = new System.Drawing.Point(0, 84);
            this.AxisList.Name = "AxisList";
            this.AxisList.Size = new System.Drawing.Size(122, 395);
            this.AxisList.TabIndex = 0;
            this.AxisList.SelectedIndexChanged += new System.EventHandler(this.AxisList_SelectedIndexChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newAxisButton,
            this.DeleteAxisButton,
            this.EditAxisButton,
            this.toolStripMenuItem1});
            this.menuStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow;
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.ShowItemToolTips = true;
            this.menuStrip1.Size = new System.Drawing.Size(122, 84);
            this.menuStrip1.TabIndex = 14;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // newAxisButton
            // 
            this.newAxisButton.Image = global::Gyro2.Properties.Resources.add_60px;
            this.newAxisButton.Name = "newAxisButton";
            this.newAxisButton.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.newAxisButton.Size = new System.Drawing.Size(78, 20);
            this.newAxisButton.Text = "Создать";
            this.newAxisButton.ToolTipText = "Добавить новую ось";
            this.newAxisButton.Click += new System.EventHandler(this.EditAxisButton_Click);
            // 
            // DeleteAxisButton
            // 
            this.DeleteAxisButton.Enabled = false;
            this.DeleteAxisButton.Image = global::Gyro2.Properties.Resources.minus_60px;
            this.DeleteAxisButton.Name = "DeleteAxisButton";
            this.DeleteAxisButton.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D)));
            this.DeleteAxisButton.Size = new System.Drawing.Size(79, 20);
            this.DeleteAxisButton.Text = "Удалить";
            this.DeleteAxisButton.ToolTipText = "Удалить выбранную ось";
            this.DeleteAxisButton.Click += new System.EventHandler(this.DeleteAxisButton_Click);
            // 
            // EditAxisButton
            // 
            this.EditAxisButton.Image = global::Gyro2.Properties.Resources.checked_60px;
            this.EditAxisButton.Name = "EditAxisButton";
            this.EditAxisButton.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.EditAxisButton.Size = new System.Drawing.Size(82, 20);
            this.EditAxisButton.Text = "Принять";
            this.EditAxisButton.ToolTipText = "Принять изменения";
            this.EditAxisButton.Click += new System.EventHandler(this.EditAxisButton_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Image = global::Gyro2.Properties.Resources.reset_48px;
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.ShortcutKeys = System.Windows.Forms.Keys.F3;
            this.toolStripMenuItem1.Size = new System.Drawing.Size(88, 20);
            this.toolStripMenuItem1.Text = "Сбросить";
            this.toolStripMenuItem1.ToolTipText = "Сброс выбранной оси";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.groupBox3);
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(122, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(288, 479);
            this.panel2.TabIndex = 7;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tableLayoutPanel3);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox3.Location = new System.Drawing.Point(6, 328);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(275, 144);
            this.groupBox3.TabIndex = 45;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Параметры";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel3.Controls.Add(this.label15, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.MinAxe, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.label14, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.MaxAxe, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.label8, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.Major, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.label9, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.Devide, 1, 4);
            this.tableLayoutPanel3.Controls.Add(this.label6, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.Minor, 1, 3);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 5;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(269, 125);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // label15
            // 
            this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label15.Location = new System.Drawing.Point(3, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(101, 25);
            this.label15.TabIndex = 31;
            this.label15.Text = "От";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // MinAxe
            // 
            this.MinAxe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MinAxe.Location = new System.Drawing.Point(110, 3);
            this.MinAxe.Name = "MinAxe";
            this.MinAxe.Size = new System.Drawing.Size(156, 20);
            this.MinAxe.TabIndex = 6;
            this.MinAxe.Text = "NaN";
            this.MinAxe.Leave += new System.EventHandler(this.CheckText);
            // 
            // label14
            // 
            this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label14.Location = new System.Drawing.Point(3, 25);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(101, 25);
            this.label14.TabIndex = 32;
            this.label14.Text = "До";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // MaxAxe
            // 
            this.MaxAxe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MaxAxe.Location = new System.Drawing.Point(110, 28);
            this.MaxAxe.Name = "MaxAxe";
            this.MaxAxe.Size = new System.Drawing.Size(156, 20);
            this.MaxAxe.TabIndex = 7;
            this.MaxAxe.Text = "NaN";
            this.MaxAxe.Leave += new System.EventHandler(this.CheckText);
            // 
            // label8
            // 
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Location = new System.Drawing.Point(3, 50);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(101, 25);
            this.label8.TabIndex = 19;
            this.label8.Text = "Старшее";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Major
            // 
            this.Major.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Major.Location = new System.Drawing.Point(110, 53);
            this.Major.Name = "Major";
            this.Major.Size = new System.Drawing.Size(156, 20);
            this.Major.TabIndex = 8;
            this.Major.Text = "NaN";
            this.Major.TextChanged += new System.EventHandler(this.Major_TextChanged);
            this.Major.Leave += new System.EventHandler(this.CheckText);
            // 
            // label9
            // 
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Location = new System.Drawing.Point(3, 75);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(101, 25);
            this.label9.TabIndex = 20;
            this.label9.Text = "Младшее";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Devide
            // 
            this.Devide.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Devide.Location = new System.Drawing.Point(110, 103);
            this.Devide.Name = "Devide";
            this.Devide.Size = new System.Drawing.Size(156, 20);
            this.Devide.TabIndex = 14;
            this.Devide.Text = "5";
            this.Devide.Leave += new System.EventHandler(this.CheckText);
            // 
            // label6
            // 
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(3, 100);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(101, 25);
            this.label6.TabIndex = 35;
            this.label6.Text = "Делитель";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Minor
            // 
            this.Minor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Minor.Location = new System.Drawing.Point(110, 78);
            this.Minor.Name = "Minor";
            this.Minor.Size = new System.Drawing.Size(156, 20);
            this.Minor.TabIndex = 9;
            this.Minor.Text = "NaN";
            this.Minor.Leave += new System.EventHandler(this.CheckText);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel2);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox2.Location = new System.Drawing.Point(6, 126);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(275, 196);
            this.groupBox2.TabIndex = 44;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Основное";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel2.Controls.Add(this.label4, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.PanAxe, 1, 6);
            this.tableLayoutPanel2.Controls.Add(this.AxisName, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.label12, 0, 6);
            this.tableLayoutPanel2.Controls.Add(this.AxisKey, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.label17, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.label7, 0, 5);
            this.tableLayoutPanel2.Controls.Add(this.ZoomAxe, 1, 5);
            this.tableLayoutPanel2.Controls.Add(this.TitleSizeBox, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.label3, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.AxeSizeBox, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.label11, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.VisibleAxe, 1, 4);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 7;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(269, 177);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(3, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 25);
            this.label4.TabIndex = 8;
            this.label4.Text = "Наименование";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // PanAxe
            // 
            this.PanAxe.AutoSize = true;
            this.PanAxe.Location = new System.Drawing.Point(110, 153);
            this.PanAxe.Name = "PanAxe";
            this.PanAxe.Size = new System.Drawing.Size(15, 14);
            this.PanAxe.TabIndex = 13;
            this.PanAxe.UseVisualStyleBackColor = true;
            // 
            // AxisName
            // 
            this.AxisName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AxisName.Location = new System.Drawing.Point(110, 3);
            this.AxisName.Name = "AxisName";
            this.AxisName.Size = new System.Drawing.Size(156, 20);
            this.AxisName.TabIndex = 1;
            this.AxisName.Text = "НоваяОсь";
            this.toolTip1.SetToolTip(this.AxisName, "Наименование оси");
            // 
            // label12
            // 
            this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label12.Location = new System.Drawing.Point(3, 150);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(101, 27);
            this.label12.TabIndex = 38;
            this.label12.Text = "Перемещение";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // AxisKey
            // 
            this.AxisKey.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AxisKey.Location = new System.Drawing.Point(110, 28);
            this.AxisKey.Name = "AxisKey";
            this.AxisKey.Size = new System.Drawing.Size(156, 20);
            this.AxisKey.TabIndex = 41;
            this.AxisKey.Text = "НоваяОсь";
            this.toolTip1.SetToolTip(this.AxisKey, "Обозначение оси в списке");
            // 
            // label17
            // 
            this.label17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label17.Location = new System.Drawing.Point(3, 25);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(101, 25);
            this.label17.TabIndex = 42;
            this.label17.Text = "Обозначение";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(3, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Размер подписи";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Location = new System.Drawing.Point(3, 125);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(101, 25);
            this.label7.TabIndex = 36;
            this.label7.Text = "Масштабирование";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ZoomAxe
            // 
            this.ZoomAxe.AutoSize = true;
            this.ZoomAxe.Location = new System.Drawing.Point(110, 128);
            this.ZoomAxe.Name = "ZoomAxe";
            this.ZoomAxe.Size = new System.Drawing.Size(15, 14);
            this.ZoomAxe.TabIndex = 12;
            this.ZoomAxe.UseVisualStyleBackColor = true;
            // 
            // TitleSizeBox
            // 
            this.TitleSizeBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TitleSizeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TitleSizeBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TitleSizeBox.FormattingEnabled = true;
            this.TitleSizeBox.Items.AddRange(new object[] {
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "29",
            "30"});
            this.TitleSizeBox.Location = new System.Drawing.Point(110, 53);
            this.TitleSizeBox.Name = "TitleSizeBox";
            this.TitleSizeBox.Size = new System.Drawing.Size(156, 21);
            this.TitleSizeBox.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(3, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Размер шкалы";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // AxeSizeBox
            // 
            this.AxeSizeBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AxeSizeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.AxeSizeBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AxeSizeBox.FormattingEnabled = true;
            this.AxeSizeBox.Items.AddRange(new object[] {
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "29",
            "30"});
            this.AxeSizeBox.Location = new System.Drawing.Point(110, 78);
            this.AxeSizeBox.Name = "AxeSizeBox";
            this.AxeSizeBox.Size = new System.Drawing.Size(156, 21);
            this.AxeSizeBox.TabIndex = 3;
            // 
            // label11
            // 
            this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label11.Location = new System.Drawing.Point(3, 100);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(101, 25);
            this.label11.TabIndex = 24;
            this.label11.Text = "Отображение";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // VisibleAxe
            // 
            this.VisibleAxe.AutoSize = true;
            this.VisibleAxe.Location = new System.Drawing.Point(110, 103);
            this.VisibleAxe.Name = "VisibleAxe";
            this.VisibleAxe.Size = new System.Drawing.Size(15, 14);
            this.VisibleAxe.TabIndex = 11;
            this.VisibleAxe.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(6, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(275, 120);
            this.groupBox1.TabIndex = 43;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Графика";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.Controls.Add(this.label16, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.cbAxisType, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label5, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.TypeLineAxe, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label13, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.PositionAxe, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.label10, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.ColorButton, 1, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(269, 101);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // label16
            // 
            this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label16.Location = new System.Drawing.Point(3, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(101, 25);
            this.label16.TabIndex = 40;
            this.label16.Text = "Тип оси";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cbAxisType
            // 
            this.cbAxisType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbAxisType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAxisType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbAxisType.FormattingEnabled = true;
            this.cbAxisType.Items.AddRange(new object[] {
            "Числовой"});
            this.cbAxisType.Location = new System.Drawing.Point(110, 3);
            this.cbAxisType.Name = "cbAxisType";
            this.cbAxisType.Size = new System.Drawing.Size(156, 21);
            this.cbAxisType.TabIndex = 39;
            // 
            // label5
            // 
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(3, 25);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 25);
            this.label5.TabIndex = 17;
            this.label5.Text = "Тип линии";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TypeLineAxe
            // 
            this.TypeLineAxe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TypeLineAxe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TypeLineAxe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TypeLineAxe.FormattingEnabled = true;
            this.TypeLineAxe.Items.AddRange(new object[] {
            "(――――)",
            "(– – – – – –)",
            "(••••••••••)",
            "(–•–•–•–•–)",
            "None"});
            this.TypeLineAxe.Location = new System.Drawing.Point(110, 28);
            this.TypeLineAxe.Name = "TypeLineAxe";
            this.TypeLineAxe.Size = new System.Drawing.Size(156, 21);
            this.TypeLineAxe.TabIndex = 4;
            // 
            // label13
            // 
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Location = new System.Drawing.Point(3, 50);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(101, 25);
            this.label13.TabIndex = 28;
            this.label13.Text = "Положение";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // PositionAxe
            // 
            this.PositionAxe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PositionAxe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.PositionAxe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PositionAxe.FormattingEnabled = true;
            this.PositionAxe.Items.AddRange(new object[] {
            "Снизу",
            "Слева",
            "Справа",
            "Сверху"});
            this.PositionAxe.Location = new System.Drawing.Point(110, 53);
            this.PositionAxe.Name = "PositionAxe";
            this.PositionAxe.Size = new System.Drawing.Size(156, 21);
            this.PositionAxe.TabIndex = 5;
            this.PositionAxe.SelectedIndexChanged += new System.EventHandler(this.PositionAxe_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Location = new System.Drawing.Point(3, 75);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(101, 26);
            this.label10.TabIndex = 23;
            this.label10.Text = "Цвет оси";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ColorButton
            // 
            this.ColorButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ColorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ColorButton.Location = new System.Drawing.Point(110, 78);
            this.ColorButton.Name = "ColorButton";
            this.ColorButton.Size = new System.Drawing.Size(156, 20);
            this.ColorButton.TabIndex = 10;
            this.ColorButton.UseVisualStyleBackColor = true;
            this.ColorButton.Click += new System.EventHandler(this.ColorButton_Click);
            // 
            // AxisPicker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(410, 479);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AxisPicker";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Параметры осей";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.ListBox AxisList;
        private System.Windows.Forms.Panel panel2;
        public System.Windows.Forms.TextBox Minor;
        public System.Windows.Forms.TextBox Major;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.TextBox AxisName;
        public System.Windows.Forms.ComboBox AxeSizeBox;
        public System.Windows.Forms.ComboBox TitleSizeBox;
        public System.Windows.Forms.Button ColorButton;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MenuStrip menuStrip1;
        public System.Windows.Forms.ToolStripMenuItem newAxisButton;
        public System.Windows.Forms.ToolStripMenuItem DeleteAxisButton;
        private System.Windows.Forms.ColorDialog colorDialog1;
        public System.Windows.Forms.ComboBox TypeLineAxe;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        public System.Windows.Forms.CheckBox VisibleAxe;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        public System.Windows.Forms.ComboBox PositionAxe;
        private System.Windows.Forms.Label label13;
        public System.Windows.Forms.ToolStripMenuItem EditAxisButton;
        private System.Windows.Forms.ToolTip toolTip1;
        public System.Windows.Forms.TextBox MaxAxe;
        public System.Windows.Forms.TextBox MinAxe;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.TextBox Devide;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        public System.Windows.Forms.CheckBox ZoomAxe;
        private System.Windows.Forms.Label label7;
        public System.Windows.Forms.CheckBox PanAxe;
        private System.Windows.Forms.Label label12;
        public System.Windows.Forms.ComboBox cbAxisType;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        public System.Windows.Forms.TextBox AxisKey;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
    }
}