namespace Gyro2
{
    partial class TextPicker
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TextPicker));
            this.PositionYBox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.TextList = new System.Windows.Forms.ListBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.newAnnotationButton = new System.Windows.Forms.ToolStripMenuItem();
            this.DeletePointButton = new System.Windows.Forms.ToolStripMenuItem();
            this.EditPointButton = new System.Windows.Forms.ToolStripMenuItem();
            this.GetPointButton = new System.Windows.Forms.ToolStripMenuItem();
            this.PositionXBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.label10 = new System.Windows.Forms.Label();
            this.XAxisKeyBox = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.VisibleRect = new System.Windows.Forms.CheckBox();
            this.cbGraphList = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.YAxisKeyBox = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label8 = new System.Windows.Forms.Label();
            this.cbFontSize = new System.Windows.Forms.ComboBox();
            this.TextTag = new System.Windows.Forms.TextBox();
            this.rbText = new System.Windows.Forms.RichTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbFonts = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.bColorText = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.bColorBack = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.bColorStroke = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.cbStrokeThickness = new System.Windows.Forms.ComboBox();
            this.tbRotationText = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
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
            // PositionYBox
            // 
            this.PositionYBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PositionYBox.Location = new System.Drawing.Point(106, 128);
            this.PositionYBox.Name = "PositionYBox";
            this.PositionYBox.Size = new System.Drawing.Size(150, 20);
            this.PositionYBox.TabIndex = 7;
            this.PositionYBox.TextChanged += new System.EventHandler(this.PositionChecked);
            // 
            // label6
            // 
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(3, 100);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(97, 25);
            this.label6.TabIndex = 13;
            this.label6.Text = "Положение X";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Location = new System.Drawing.Point(3, 125);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 25);
            this.label7.TabIndex = 15;
            this.label7.Text = "Положение Y";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.TextList);
            this.panel1.Controls.Add(this.menuStrip1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(122, 477);
            this.panel1.TabIndex = 7;
            // 
            // TextList
            // 
            this.TextList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TextList.FormattingEnabled = true;
            this.TextList.Location = new System.Drawing.Point(0, 84);
            this.TextList.Name = "TextList";
            this.TextList.Size = new System.Drawing.Size(122, 393);
            this.TextList.TabIndex = 0;
            this.TextList.SelectedIndexChanged += new System.EventHandler(this.TextList_SelectedIndexChanged);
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
            this.newAnnotationButton.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.newAnnotationButton.Size = new System.Drawing.Size(78, 20);
            this.newAnnotationButton.Text = "Создать";
            this.newAnnotationButton.ToolTipText = "Создать новую заметку";
            this.newAnnotationButton.Click += new System.EventHandler(this.newAnnotationButton_Click);
            // 
            // DeletePointButton
            // 
            this.DeletePointButton.Enabled = false;
            this.DeletePointButton.Image = global::Gyro2.Properties.Resources.minus_60px;
            this.DeletePointButton.Name = "DeletePointButton";
            this.DeletePointButton.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D)));
            this.DeletePointButton.Size = new System.Drawing.Size(79, 20);
            this.DeletePointButton.Text = "Удалить";
            this.DeletePointButton.ToolTipText = "Удалить выбранную заметку";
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
            this.EditPointButton.ToolTipText = "Изменить выбранную заметку";
            this.EditPointButton.Click += new System.EventHandler(this.newAnnotationButton_Click);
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
            // PositionXBox
            // 
            this.PositionXBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PositionXBox.Location = new System.Drawing.Point(106, 103);
            this.PositionXBox.Name = "PositionXBox";
            this.PositionXBox.Size = new System.Drawing.Size(150, 20);
            this.PositionXBox.TabIndex = 6;
            this.PositionXBox.TextChanged += new System.EventHandler(this.PositionChecked);
            // 
            // label4
            // 
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(3, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 50);
            this.label4.TabIndex = 8;
            this.label4.Text = "Наименование";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.groupBox3);
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(122, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(279, 477);
            this.panel2.TabIndex = 8;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tableLayoutPanel3);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox3.Location = new System.Drawing.Point(6, 376);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(265, 95);
            this.groupBox3.TabIndex = 84;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Привязки";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel3.Controls.Add(this.label10, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.XAxisKeyBox, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.label9, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.cbGraphList, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.YAxisKeyBox, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.label15, 0, 2);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 3;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(259, 76);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // label10
            // 
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Location = new System.Drawing.Point(3, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(97, 25);
            this.label10.TabIndex = 21;
            this.label10.Text = "По оси X";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // XAxisKeyBox
            // 
            this.XAxisKeyBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.XAxisKeyBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.XAxisKeyBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.XAxisKeyBox.FormattingEnabled = true;
            this.XAxisKeyBox.Location = new System.Drawing.Point(106, 3);
            this.XAxisKeyBox.Name = "XAxisKeyBox";
            this.XAxisKeyBox.Size = new System.Drawing.Size(150, 21);
            this.XAxisKeyBox.TabIndex = 8;
            // 
            // label9
            // 
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Location = new System.Drawing.Point(3, 25);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(97, 25);
            this.label9.TabIndex = 22;
            this.label9.Text = "По оси Y";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // VisibleRect
            // 
            this.VisibleRect.AutoSize = true;
            this.VisibleRect.Checked = true;
            this.VisibleRect.CheckState = System.Windows.Forms.CheckState.Checked;
            this.VisibleRect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.VisibleRect.Location = new System.Drawing.Point(106, 128);
            this.VisibleRect.Name = "VisibleRect";
            this.VisibleRect.Size = new System.Drawing.Size(150, 18);
            this.VisibleRect.TabIndex = 77;
            this.VisibleRect.UseVisualStyleBackColor = true;
            // 
            // cbGraphList
            // 
            this.cbGraphList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbGraphList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbGraphList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbGraphList.FormattingEnabled = true;
            this.cbGraphList.Location = new System.Drawing.Point(106, 53);
            this.cbGraphList.Name = "cbGraphList";
            this.cbGraphList.Size = new System.Drawing.Size(150, 21);
            this.cbGraphList.TabIndex = 79;
            // 
            // label5
            // 
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(3, 125);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 24);
            this.label5.TabIndex = 78;
            this.label5.Text = "Отображение";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // YAxisKeyBox
            // 
            this.YAxisKeyBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.YAxisKeyBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.YAxisKeyBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.YAxisKeyBox.FormattingEnabled = true;
            this.YAxisKeyBox.Location = new System.Drawing.Point(106, 28);
            this.YAxisKeyBox.Name = "YAxisKeyBox";
            this.YAxisKeyBox.Size = new System.Drawing.Size(150, 21);
            this.YAxisKeyBox.TabIndex = 9;
            // 
            // label15
            // 
            this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label15.Location = new System.Drawing.Point(3, 50);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(97, 26);
            this.label15.TabIndex = 80;
            this.label15.Text = "К графику";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel2);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox2.Location = new System.Drawing.Point(6, 205);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(265, 168);
            this.groupBox2.TabIndex = 83;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Основное";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel2.Controls.Add(this.label4, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.label8, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.cbFontSize, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.VisibleRect, 1, 4);
            this.tableLayoutPanel2.Controls.Add(this.TextTag, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.rbText, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.label5, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.cbFonts, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.label3, 0, 3);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 5;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(259, 149);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // label8
            // 
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Location = new System.Drawing.Point(3, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(97, 25);
            this.label8.TabIndex = 0;
            this.label8.Text = "Обозначение";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cbFontSize
            // 
            this.cbFontSize.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbFontSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFontSize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbFontSize.FormattingEnabled = true;
            this.cbFontSize.Items.AddRange(new object[] {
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
            this.cbFontSize.Location = new System.Drawing.Point(106, 103);
            this.cbFontSize.Name = "cbFontSize";
            this.cbFontSize.Size = new System.Drawing.Size(150, 21);
            this.cbFontSize.TabIndex = 81;
            // 
            // TextTag
            // 
            this.TextTag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TextTag.Location = new System.Drawing.Point(106, 3);
            this.TextTag.Name = "TextTag";
            this.TextTag.Size = new System.Drawing.Size(150, 20);
            this.TextTag.TabIndex = 1;
            this.TextTag.Text = "Заметка1";
            // 
            // rbText
            // 
            this.rbText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rbText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rbText.Location = new System.Drawing.Point(106, 28);
            this.rbText.Name = "rbText";
            this.rbText.Size = new System.Drawing.Size(150, 44);
            this.rbText.TabIndex = 2;
            this.rbText.Text = "";
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(3, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 25);
            this.label2.TabIndex = 33;
            this.label2.Text = "Шрифт";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cbFonts
            // 
            this.cbFonts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbFonts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFonts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbFonts.FormattingEnabled = true;
            this.cbFonts.Location = new System.Drawing.Point(106, 78);
            this.cbFonts.Name = "cbFonts";
            this.cbFonts.Size = new System.Drawing.Size(150, 21);
            this.cbFonts.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(3, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 25);
            this.label3.TabIndex = 35;
            this.label3.Text = "Размер шрифта";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(6, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(265, 196);
            this.groupBox1.TabIndex = 82;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Графика";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.bColorText, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label12, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.bColorBack, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label13, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.bColorStroke, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.label14, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.cbStrokeThickness, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.PositionXBox, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.tbRotationText, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.label7, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.label11, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.PositionYBox, 1, 5);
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
            this.tableLayoutPanel1.Size = new System.Drawing.Size(259, 177);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Цвет текста";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // bColorText
            // 
            this.bColorText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bColorText.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bColorText.Location = new System.Drawing.Point(106, 3);
            this.bColorText.Name = "bColorText";
            this.bColorText.Size = new System.Drawing.Size(150, 19);
            this.bColorText.TabIndex = 3;
            this.bColorText.UseVisualStyleBackColor = true;
            this.bColorText.Click += new System.EventHandler(this.bColorClick);
            // 
            // label12
            // 
            this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label12.Location = new System.Drawing.Point(3, 25);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(97, 25);
            this.label12.TabIndex = 27;
            this.label12.Text = "Цвет фона";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // bColorBack
            // 
            this.bColorBack.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bColorBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bColorBack.Location = new System.Drawing.Point(106, 28);
            this.bColorBack.Name = "bColorBack";
            this.bColorBack.Size = new System.Drawing.Size(150, 19);
            this.bColorBack.TabIndex = 28;
            this.bColorBack.UseVisualStyleBackColor = true;
            this.bColorBack.Click += new System.EventHandler(this.bColorClick);
            // 
            // label13
            // 
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Location = new System.Drawing.Point(3, 50);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(97, 25);
            this.label13.TabIndex = 29;
            this.label13.Text = "Цвет рамки";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // bColorStroke
            // 
            this.bColorStroke.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bColorStroke.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bColorStroke.Location = new System.Drawing.Point(106, 53);
            this.bColorStroke.Name = "bColorStroke";
            this.bColorStroke.Size = new System.Drawing.Size(150, 19);
            this.bColorStroke.TabIndex = 30;
            this.bColorStroke.UseVisualStyleBackColor = true;
            this.bColorStroke.Click += new System.EventHandler(this.bColorClick);
            // 
            // label14
            // 
            this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label14.Location = new System.Drawing.Point(3, 75);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(97, 25);
            this.label14.TabIndex = 31;
            this.label14.Text = "Толщина рамки";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cbStrokeThickness
            // 
            this.cbStrokeThickness.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbStrokeThickness.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStrokeThickness.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbStrokeThickness.FormattingEnabled = true;
            this.cbStrokeThickness.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.cbStrokeThickness.Location = new System.Drawing.Point(106, 78);
            this.cbStrokeThickness.Name = "cbStrokeThickness";
            this.cbStrokeThickness.Size = new System.Drawing.Size(150, 21);
            this.cbStrokeThickness.TabIndex = 5;
            // 
            // tbRotationText
            // 
            this.tbRotationText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbRotationText.Location = new System.Drawing.Point(106, 153);
            this.tbRotationText.Name = "tbRotationText";
            this.tbRotationText.Size = new System.Drawing.Size(150, 20);
            this.tbRotationText.TabIndex = 10;
            this.tbRotationText.Text = "0";
            // 
            // label11
            // 
            this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label11.Location = new System.Drawing.Point(3, 150);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(97, 27);
            this.label11.TabIndex = 25;
            this.label11.Text = "Поворот текста";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TextPicker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            this.ClientSize = new System.Drawing.Size(401, 477);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TextPicker";
            this.ShowInTaskbar = false;
            this.Text = "Параметры заметок";
            this.Load += new System.EventHandler(this.TextPicker_Load);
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

        public System.Windows.Forms.TextBox PositionYBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.ListBox TextList;
        public System.Windows.Forms.ToolStripMenuItem newAnnotationButton;
        public System.Windows.Forms.TextBox PositionXBox;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.ToolStripMenuItem DeletePointButton;
        private System.Windows.Forms.Panel panel2;
        public System.Windows.Forms.TextBox TextTag;
        public System.Windows.Forms.Button bColorText;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem EditPointButton;
        private System.Windows.Forms.ColorDialog colorDialog1;
        public System.Windows.Forms.TextBox tbRotationText;
        private System.Windows.Forms.Label label11;
        public System.Windows.Forms.ComboBox YAxisKeyBox;
        public System.Windows.Forms.ComboBox XAxisKeyBox;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        public System.Windows.Forms.ComboBox cbStrokeThickness;
        private System.Windows.Forms.Label label14;
        public System.Windows.Forms.Button bColorStroke;
        private System.Windows.Forms.Label label13;
        public System.Windows.Forms.Button bColorBack;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.ComboBox cbFonts;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox rbText;
        private System.Windows.Forms.ToolStripMenuItem GetPointButton;
        public System.Windows.Forms.CheckBox VisibleRect;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.ComboBox cbGraphList;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ToolTip toolTip1;
        public System.Windows.Forms.ComboBox cbFontSize;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;

    }
}