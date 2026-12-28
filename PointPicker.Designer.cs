namespace Gyro2
{
    partial class PointPicker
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PointPicker));
            this.panel1 = new System.Windows.Forms.Panel();
            this.PointList = new System.Windows.Forms.ListBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.newAnnotationButton = new System.Windows.Forms.ToolStripMenuItem();
            this.DeletePointButton = new System.Windows.Forms.ToolStripMenuItem();
            this.EditPointButton = new System.Windows.Forms.ToolStripMenuItem();
            this.GetPointButton = new System.Windows.Forms.ToolStripMenuItem();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.XAxisKeyBox = new System.Windows.Forms.ComboBox();
            this.cbGraphList = new System.Windows.Forms.ComboBox();
            this.YAxisKeyBox = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tbTextMargin = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.bTextPointColor = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.tbPointText = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tbPointTag = new System.Windows.Forms.TextBox();
            this.cbTextPosition = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.VisiblePoint = new System.Windows.Forms.CheckBox();
            this.PointIndex = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.cbStrokeSize = new System.Windows.Forms.ComboBox();
            this.ColorStrokeButton = new System.Windows.Forms.Button();
            this.PositionYBox = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.PositionXBox = new System.Windows.Forms.TextBox();
            this.PointTypeBox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SizeBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ColorButton = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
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
            this.panel1.Controls.Add(this.PointList);
            this.panel1.Controls.Add(this.menuStrip1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(122, 534);
            this.panel1.TabIndex = 4;
            // 
            // PointList
            // 
            this.PointList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PointList.FormattingEnabled = true;
            this.PointList.Location = new System.Drawing.Point(0, 84);
            this.PointList.Name = "PointList";
            this.PointList.Size = new System.Drawing.Size(122, 450);
            this.PointList.TabIndex = 0;
            this.PointList.SelectedIndexChanged += new System.EventHandler(this.PointList_SelectedIndexChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newAnnotationButton,
            this.DeletePointButton,
            this.EditPointButton,
            this.GetPointButton});
            this.menuStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Table;
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.ShowItemToolTips = true;
            this.menuStrip1.Size = new System.Drawing.Size(122, 84);
            this.menuStrip1.TabIndex = 14;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // newAnnotationButton
            // 
            this.newAnnotationButton.Image = global::Gyro2.Properties.Resources.add_60px;
            this.newAnnotationButton.Name = "newAnnotationButton";
            this.newAnnotationButton.ShortcutKeyDisplayString = "";
            this.newAnnotationButton.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.newAnnotationButton.Size = new System.Drawing.Size(78, 20);
            this.newAnnotationButton.Text = "Создать";
            this.newAnnotationButton.ToolTipText = "Создать новую точку";
            this.newAnnotationButton.Click += new System.EventHandler(this.EditPointButton_Click);
            // 
            // DeletePointButton
            // 
            this.DeletePointButton.Enabled = false;
            this.DeletePointButton.Image = global::Gyro2.Properties.Resources.minus_60px;
            this.DeletePointButton.Name = "DeletePointButton";
            this.DeletePointButton.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D)));
            this.DeletePointButton.Size = new System.Drawing.Size(79, 20);
            this.DeletePointButton.Text = "Удалить";
            this.DeletePointButton.ToolTipText = "Удалить выбранную точку";
            this.DeletePointButton.Click += new System.EventHandler(this.DeletePointButton_Click);
            // 
            // EditPointButton
            // 
            this.EditPointButton.Enabled = false;
            this.EditPointButton.Image = global::Gyro2.Properties.Resources.checked_60px;
            this.EditPointButton.Name = "EditPointButton";
            this.EditPointButton.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.EditPointButton.Size = new System.Drawing.Size(82, 20);
            this.EditPointButton.Text = "Принять";
            this.EditPointButton.ToolTipText = "Изменить выбранную точку";
            this.EditPointButton.Click += new System.EventHandler(this.EditPointButton_Click);
            // 
            // GetPointButton
            // 
            this.GetPointButton.Image = global::Gyro2.Properties.Resources.icons8_select;
            this.GetPointButton.Name = "GetPointButton";
            this.GetPointButton.ShortcutKeys = System.Windows.Forms.Keys.F3;
            this.GetPointButton.Size = new System.Drawing.Size(103, 20);
            this.GetPointButton.Text = "Координаты";
            this.GetPointButton.ToolTipText = "Получить координаты";
            this.GetPointButton.Click += new System.EventHandler(this.GetPointButton_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.groupBox3);
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(122, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(293, 534);
            this.panel2.TabIndex = 6;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tableLayoutPanel3);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox3.Location = new System.Drawing.Point(6, 431);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(280, 98);
            this.groupBox3.TabIndex = 77;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Привязки";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel3.Controls.Add(this.label15, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.label16, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.label18, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.XAxisKeyBox, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.cbGraphList, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.YAxisKeyBox, 1, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 3;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(274, 79);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // label15
            // 
            this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label15.Location = new System.Drawing.Point(3, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(103, 25);
            this.label15.TabIndex = 25;
            this.label15.Text = "По оси X";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label16
            // 
            this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label16.Location = new System.Drawing.Point(3, 25);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(103, 25);
            this.label16.TabIndex = 26;
            this.label16.Text = "По оси Y";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label18
            // 
            this.label18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label18.Location = new System.Drawing.Point(3, 50);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(103, 29);
            this.label18.TabIndex = 70;
            this.label18.Text = "К графику";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // XAxisKeyBox
            // 
            this.XAxisKeyBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.XAxisKeyBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.XAxisKeyBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.XAxisKeyBox.FormattingEnabled = true;
            this.XAxisKeyBox.Location = new System.Drawing.Point(112, 3);
            this.XAxisKeyBox.Name = "XAxisKeyBox";
            this.XAxisKeyBox.Size = new System.Drawing.Size(159, 21);
            this.XAxisKeyBox.TabIndex = 6;
            // 
            // cbGraphList
            // 
            this.cbGraphList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbGraphList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbGraphList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbGraphList.FormattingEnabled = true;
            this.cbGraphList.Location = new System.Drawing.Point(112, 53);
            this.cbGraphList.Name = "cbGraphList";
            this.cbGraphList.Size = new System.Drawing.Size(159, 21);
            this.cbGraphList.TabIndex = 67;
            // 
            // YAxisKeyBox
            // 
            this.YAxisKeyBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.YAxisKeyBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.YAxisKeyBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.YAxisKeyBox.FormattingEnabled = true;
            this.YAxisKeyBox.Location = new System.Drawing.Point(112, 28);
            this.YAxisKeyBox.Name = "YAxisKeyBox";
            this.YAxisKeyBox.Size = new System.Drawing.Size(159, 21);
            this.YAxisKeyBox.TabIndex = 7;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel2);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox2.Location = new System.Drawing.Point(6, 202);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(280, 223);
            this.groupBox2.TabIndex = 76;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Основное";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel2.Controls.Add(this.tbTextMargin, 1, 4);
            this.tableLayoutPanel2.Controls.Add(this.label8, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.label17, 0, 5);
            this.tableLayoutPanel2.Controls.Add(this.bTextPointColor, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.label13, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.tbPointText, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.label12, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.label4, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.tbPointTag, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.cbTextPosition, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.label14, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.VisiblePoint, 1, 5);
            this.tableLayoutPanel2.Controls.Add(this.PointIndex, 1, 6);
            this.tableLayoutPanel2.Controls.Add(this.label5, 0, 6);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 7;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(274, 204);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // tbTextMargin
            // 
            this.tbTextMargin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbTextMargin.Location = new System.Drawing.Point(112, 128);
            this.tbTextMargin.Name = "tbTextMargin";
            this.tbTextMargin.Size = new System.Drawing.Size(159, 20);
            this.tbTextMargin.TabIndex = 29;
            this.tbTextMargin.Text = "0";
            // 
            // label8
            // 
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Location = new System.Drawing.Point(3, 125);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(103, 25);
            this.label8.TabIndex = 28;
            this.label8.Text = "Смещение";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label17
            // 
            this.label17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label17.Location = new System.Drawing.Point(3, 150);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(103, 25);
            this.label17.TabIndex = 72;
            this.label17.Text = "Отображение";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // bTextPointColor
            // 
            this.bTextPointColor.BackColor = System.Drawing.Color.Black;
            this.bTextPointColor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bTextPointColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bTextPointColor.Location = new System.Drawing.Point(112, 78);
            this.bTextPointColor.Name = "bTextPointColor";
            this.bTextPointColor.Size = new System.Drawing.Size(159, 19);
            this.bTextPointColor.TabIndex = 12;
            this.bTextPointColor.UseVisualStyleBackColor = false;
            this.bTextPointColor.Click += new System.EventHandler(this.bTextPointColor_Click);
            // 
            // label13
            // 
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Location = new System.Drawing.Point(3, 75);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(103, 25);
            this.label13.TabIndex = 11;
            this.label13.Text = "Цвет";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbPointText
            // 
            this.tbPointText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbPointText.Location = new System.Drawing.Point(112, 28);
            this.tbPointText.Multiline = true;
            this.tbPointText.Name = "tbPointText";
            this.tbPointText.Size = new System.Drawing.Size(159, 44);
            this.tbPointText.TabIndex = 10;
            this.tbPointText.Text = "НоваяТочка";
            // 
            // label12
            // 
            this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label12.Location = new System.Drawing.Point(3, 25);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(103, 50);
            this.label12.TabIndex = 9;
            this.label12.Text = "Наименование";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(3, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 25);
            this.label4.TabIndex = 8;
            this.label4.Text = "Обозначение";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbPointTag
            // 
            this.tbPointTag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbPointTag.Location = new System.Drawing.Point(112, 3);
            this.tbPointTag.Name = "tbPointTag";
            this.tbPointTag.Size = new System.Drawing.Size(159, 20);
            this.tbPointTag.TabIndex = 1;
            this.tbPointTag.Text = "НоваяТочка";
            // 
            // cbTextPosition
            // 
            this.cbTextPosition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbTextPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTextPosition.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbTextPosition.FormattingEnabled = true;
            this.cbTextPosition.Items.AddRange(new object[] {
            "ВверхуСлева",
            "ВверхуЦентр",
            "ВверхуСправа",
            "ЦентрСлева",
            "ЦентрСправа",
            "СнизуСлева",
            "СнизуЦентр",
            "СнизуСправа"});
            this.cbTextPosition.Location = new System.Drawing.Point(112, 103);
            this.cbTextPosition.Name = "cbTextPosition";
            this.cbTextPosition.Size = new System.Drawing.Size(159, 21);
            this.cbTextPosition.TabIndex = 27;
            // 
            // label14
            // 
            this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label14.Location = new System.Drawing.Point(3, 100);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(103, 25);
            this.label14.TabIndex = 26;
            this.label14.Text = "Расположение";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // VisiblePoint
            // 
            this.VisiblePoint.AutoSize = true;
            this.VisiblePoint.Checked = true;
            this.VisiblePoint.CheckState = System.Windows.Forms.CheckState.Checked;
            this.VisiblePoint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.VisiblePoint.Location = new System.Drawing.Point(112, 153);
            this.VisiblePoint.Name = "VisiblePoint";
            this.VisiblePoint.Size = new System.Drawing.Size(159, 19);
            this.VisiblePoint.TabIndex = 73;
            this.VisiblePoint.UseVisualStyleBackColor = true;
            // 
            // PointIndex
            // 
            this.PointIndex.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PointIndex.Location = new System.Drawing.Point(112, 175);
            this.PointIndex.Name = "PointIndex";
            this.PointIndex.Size = new System.Drawing.Size(159, 29);
            this.PointIndex.TabIndex = 19;
            this.PointIndex.Text = "Null";
            this.PointIndex.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(3, 175);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 29);
            this.label5.TabIndex = 18;
            this.label5.Text = "Индекс";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(6, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(280, 193);
            this.groupBox1.TabIndex = 75;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Графика";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.Controls.Add(this.cbStrokeSize, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.ColorStrokeButton, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.PositionYBox, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.label7, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.PositionXBox, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.PointTypeBox, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.SizeBox, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.ColorButton, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.label9, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.label10, 0, 4);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 7;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(274, 174);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // cbStrokeSize
            // 
            this.cbStrokeSize.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbStrokeSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStrokeSize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbStrokeSize.FormattingEnabled = true;
            this.cbStrokeSize.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7"});
            this.cbStrokeSize.Location = new System.Drawing.Point(112, 103);
            this.cbStrokeSize.Name = "cbStrokeSize";
            this.cbStrokeSize.Size = new System.Drawing.Size(159, 21);
            this.cbStrokeSize.TabIndex = 19;
            // 
            // ColorStrokeButton
            // 
            this.ColorStrokeButton.BackColor = System.Drawing.Color.Black;
            this.ColorStrokeButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ColorStrokeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ColorStrokeButton.Location = new System.Drawing.Point(112, 78);
            this.ColorStrokeButton.Name = "ColorStrokeButton";
            this.ColorStrokeButton.Size = new System.Drawing.Size(159, 19);
            this.ColorStrokeButton.TabIndex = 18;
            this.ColorStrokeButton.UseVisualStyleBackColor = false;
            this.ColorStrokeButton.Click += new System.EventHandler(this.ColorStrokeButton_Click);
            // 
            // PositionYBox
            // 
            this.PositionYBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PositionYBox.Location = new System.Drawing.Point(112, 153);
            this.PositionYBox.Name = "PositionYBox";
            this.PositionYBox.Size = new System.Drawing.Size(159, 20);
            this.PositionYBox.TabIndex = 5;
            this.PositionYBox.TextChanged += new System.EventHandler(this.PositionChecked);
            // 
            // label7
            // 
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Location = new System.Drawing.Point(3, 150);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(103, 25);
            this.label7.TabIndex = 15;
            this.label7.Text = "Положение Y";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(3, 125);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 25);
            this.label6.TabIndex = 13;
            this.label6.Text = "Положение X";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // PositionXBox
            // 
            this.PositionXBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PositionXBox.Location = new System.Drawing.Point(112, 128);
            this.PositionXBox.Name = "PositionXBox";
            this.PositionXBox.Size = new System.Drawing.Size(159, 20);
            this.PositionXBox.TabIndex = 4;
            this.PositionXBox.TextChanged += new System.EventHandler(this.PositionChecked);
            // 
            // PointTypeBox
            // 
            this.PointTypeBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PointTypeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.PointTypeBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PointTypeBox.FormattingEnabled = true;
            this.PointTypeBox.Items.AddRange(new object[] {
            "Круг",
            "Крест",
            "Алмаз",
            "Плюс",
            "Квадрат",
            "Звезда",
            "Треугольник"});
            this.PointTypeBox.Location = new System.Drawing.Point(112, 3);
            this.PointTypeBox.Name = "PointTypeBox";
            this.PointTypeBox.Size = new System.Drawing.Size(159, 21);
            this.PointTypeBox.TabIndex = 2;
            this.PointTypeBox.SelectedIndexChanged += new System.EventHandler(this.PointTypeBox_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Тип точки";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(3, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Размер";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // SizeBox
            // 
            this.SizeBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SizeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SizeBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SizeBox.FormattingEnabled = true;
            this.SizeBox.Items.AddRange(new object[] {
            "2",
            "3",
            "4",
            "5",
            "6",
            "7"});
            this.SizeBox.Location = new System.Drawing.Point(112, 28);
            this.SizeBox.Name = "SizeBox";
            this.SizeBox.Size = new System.Drawing.Size(159, 21);
            this.SizeBox.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Цвет заполнения";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ColorButton
            // 
            this.ColorButton.BackColor = System.Drawing.Color.Black;
            this.ColorButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ColorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ColorButton.Location = new System.Drawing.Point(112, 53);
            this.ColorButton.Name = "ColorButton";
            this.ColorButton.Size = new System.Drawing.Size(159, 19);
            this.ColorButton.TabIndex = 3;
            this.ColorButton.UseVisualStyleBackColor = false;
            this.ColorButton.Click += new System.EventHandler(this.ColorButton_Click);
            // 
            // label9
            // 
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Location = new System.Drawing.Point(3, 75);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(103, 25);
            this.label9.TabIndex = 16;
            this.label9.Text = "Цвет окантовки";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label10
            // 
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Location = new System.Drawing.Point(3, 100);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(103, 25);
            this.label10.TabIndex = 17;
            this.label10.Text = "Размер окантовки";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // PointPicker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(415, 534);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PointPicker";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Параметры точек";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.ListBox PointList;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.TextBox PositionXBox;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.TextBox tbPointTag;
        public System.Windows.Forms.ComboBox SizeBox;
        public System.Windows.Forms.ComboBox PointTypeBox;
        public System.Windows.Forms.Button ColorButton;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        public System.Windows.Forms.ToolStripMenuItem newAnnotationButton;
        public System.Windows.Forms.ToolStripMenuItem DeletePointButton;
        public System.Windows.Forms.TextBox PositionYBox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ToolStripMenuItem EditPointButton;
        private System.Windows.Forms.Label PointIndex;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.ComboBox YAxisKeyBox;
        public System.Windows.Forms.ComboBox XAxisKeyBox;
        private System.Windows.Forms.ToolStripMenuItem GetPointButton;
        public System.Windows.Forms.ComboBox cbGraphList;
        public System.Windows.Forms.CheckBox VisiblePoint;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        public System.Windows.Forms.TextBox tbPointText;
        private System.Windows.Forms.Label label12;
        public System.Windows.Forms.Button bTextPointColor;
        private System.Windows.Forms.Label label13;
        public System.Windows.Forms.ComboBox cbTextPosition;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        public System.Windows.Forms.TextBox tbTextMargin;
        private System.Windows.Forms.Label label8;
        public System.Windows.Forms.ComboBox cbStrokeSize;
        public System.Windows.Forms.Button ColorStrokeButton;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;

    }
}