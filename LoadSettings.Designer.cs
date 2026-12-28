namespace Gyro2
{
    partial class LoadSettings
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
            this.exitTimeFormat = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.GraphSplitterBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.TimeFormatBox = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.bComplite = new System.Windows.Forms.Button();
            this.cbChoiseColors = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.cb_AxeTitle = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.l_ParamName = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cb_XAxisParam = new System.Windows.Forms.ComboBox();
            this.tb_Delitel = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.numTime = new System.Windows.Forms.NumericUpDown();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTime)).BeginInit();
            this.SuspendLayout();
            // 
            // exitTimeFormat
            // 
            this.exitTimeFormat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.exitTimeFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.exitTimeFormat.FormattingEnabled = true;
            this.exitTimeFormat.Items.AddRange(new object[] {
            "Секунды",
            "Минуты",
            "Часы",
            "Другое"});
            this.exitTimeFormat.Location = new System.Drawing.Point(153, 55);
            this.exitTimeFormat.Name = "exitTimeFormat";
            this.exitTimeFormat.Size = new System.Drawing.Size(114, 21);
            this.exitTimeFormat.TabIndex = 16;
            this.exitTimeFormat.SelectedIndexChanged += new System.EventHandler(this.GetFormatFileIndex);
            // 
            // label7
            // 
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(3, 52);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(144, 26);
            this.label7.TabIndex = 15;
            this.label7.Text = "Изменение формата:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // GraphSplitterBox
            // 
            this.GraphSplitterBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GraphSplitterBox.Location = new System.Drawing.Point(381, 3);
            this.GraphSplitterBox.Multiline = true;
            this.GraphSplitterBox.Name = "GraphSplitterBox";
            this.GraphSplitterBox.Size = new System.Drawing.Size(84, 20);
            this.GraphSplitterBox.TabIndex = 13;
            this.GraphSplitterBox.Text = "\" \"";
            this.toolTip1.SetToolTip(this.GraphSplitterBox, "Пример: \" \" - пробел,\r\n               \"    \" - 4 пробела\r\n               \";\" - то" +
        "чка с запятой");
            // 
            // label4
            // 
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(273, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 26);
            this.label4.TabIndex = 12;
            this.label4.Text = "Разделитель";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TimeFormatBox
            // 
            this.TimeFormatBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TimeFormatBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TimeFormatBox.FormattingEnabled = true;
            this.TimeFormatBox.Items.AddRange(new object[] {
            "Секунды",
            "Минуты",
            "Часы"});
            this.TimeFormatBox.Location = new System.Drawing.Point(153, 29);
            this.TimeFormatBox.Name = "TimeFormatBox";
            this.TimeFormatBox.Size = new System.Drawing.Size(114, 21);
            this.TimeFormatBox.TabIndex = 11;
            this.TimeFormatBox.SelectedIndexChanged += new System.EventHandler(this.GetFormatFileIndex);
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(3, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(144, 26);
            this.label3.TabIndex = 10;
            this.label3.Text = "Формат времени:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // bComplite
            // 
            this.bComplite.Location = new System.Drawing.Point(381, 107);
            this.bComplite.Name = "bComplite";
            this.bComplite.Size = new System.Drawing.Size(75, 23);
            this.bComplite.TabIndex = 17;
            this.bComplite.Text = "Принять";
            this.bComplite.UseVisualStyleBackColor = true;
            this.bComplite.Click += new System.EventHandler(this.bComplite_Click);
            // 
            // cbChoiseColors
            // 
            this.cbChoiseColors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbChoiseColors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbChoiseColors.FormattingEnabled = true;
            this.cbChoiseColors.Items.AddRange(new object[] {
            "Секунды",
            "Минуты",
            "Часы"});
            this.cbChoiseColors.Location = new System.Drawing.Point(381, 29);
            this.cbChoiseColors.Name = "cbChoiseColors";
            this.cbChoiseColors.Size = new System.Drawing.Size(84, 21);
            this.cbChoiseColors.TabIndex = 19;
            this.cbChoiseColors.DropDown += new System.EventHandler(this.cbChoiseColors_DropDown);
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(273, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 26);
            this.label1.TabIndex = 18;
            this.label1.Text = "Конфигурация";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54.54546F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.45454F));
            this.tableLayoutPanel1.Controls.Add(this.cb_AxeTitle, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.label8, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.l_ParamName, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.cb_XAxisParam, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.bComplite, 3, 4);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.TimeFormatBox, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label7, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.exitTimeFormat, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.label4, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.GraphSplitterBox, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.label1, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.cbChoiseColors, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.tb_Delitel, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.label5, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.numTime, 1, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(468, 133);
            this.tableLayoutPanel1.TabIndex = 20;
            // 
            // cb_AxeTitle
            // 
            this.cb_AxeTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_AxeTitle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_AxeTitle.FormattingEnabled = true;
            this.cb_AxeTitle.Items.AddRange(new object[] {
            "Стандартно",
            "По параметру"});
            this.cb_AxeTitle.Location = new System.Drawing.Point(381, 55);
            this.cb_AxeTitle.Name = "cb_AxeTitle";
            this.cb_AxeTitle.Size = new System.Drawing.Size(84, 21);
            this.cb_AxeTitle.TabIndex = 28;
            // 
            // label8
            // 
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label8.Location = new System.Drawing.Point(273, 52);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(102, 26);
            this.label8.TabIndex = 27;
            this.label8.Text = "Подпись осей";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // l_ParamName
            // 
            this.l_ParamName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.l_ParamName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.l_ParamName.Location = new System.Drawing.Point(150, 104);
            this.l_ParamName.Margin = new System.Windows.Forms.Padding(0);
            this.l_ParamName.Name = "l_ParamName";
            this.l_ParamName.Size = new System.Drawing.Size(120, 29);
            this.l_ParamName.TabIndex = 26;
            this.l_ParamName.Text = "<Параметр>";
            this.l_ParamName.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 26);
            this.label2.TabIndex = 20;
            this.label2.Text = "Параметр оси X:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cb_XAxisParam
            // 
            this.cb_XAxisParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cb_XAxisParam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_XAxisParam.FormattingEnabled = true;
            this.cb_XAxisParam.Items.AddRange(new object[] {
            "Время",
            "Другой параметр"});
            this.cb_XAxisParam.Location = new System.Drawing.Point(153, 3);
            this.cb_XAxisParam.Name = "cb_XAxisParam";
            this.cb_XAxisParam.Size = new System.Drawing.Size(114, 21);
            this.cb_XAxisParam.TabIndex = 21;
            this.cb_XAxisParam.SelectedIndexChanged += new System.EventHandler(this.cb_XAxisParam_SelectedIndexChanged);
            // 
            // tb_Delitel
            // 
            this.tb_Delitel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tb_Delitel.Location = new System.Drawing.Point(381, 81);
            this.tb_Delitel.Multiline = true;
            this.tb_Delitel.Name = "tb_Delitel";
            this.tb_Delitel.Size = new System.Drawing.Size(84, 20);
            this.tb_Delitel.TabIndex = 23;
            this.tb_Delitel.Text = "1";
            this.toolTip1.SetToolTip(this.tb_Delitel, "Пример: \" \" - пробел,\r\n               \"    \" - 4 пробела\r\n               \";\" - то" +
        "чка с запятой");
            this.tb_Delitel.TextChanged += new System.EventHandler(this.tb_Delitel_TextChanged);
            // 
            // label5
            // 
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(270, 78);
            this.label5.Margin = new System.Windows.Forms.Padding(0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 26);
            this.label5.TabIndex = 22;
            this.label5.Text = "Делитель:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(0, 78);
            this.label6.Margin = new System.Windows.Forms.Padding(0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(150, 26);
            this.label6.TabIndex = 24;
            this.label6.Text = "Номер параметра:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numTime
            // 
            this.numTime.Location = new System.Drawing.Point(153, 81);
            this.numTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numTime.Name = "numTime";
            this.numTime.Size = new System.Drawing.Size(114, 20);
            this.numTime.TabIndex = 25;
            this.numTime.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            this.numTime.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numTime.ValueChanged += new System.EventHandler(this.numTime_ValueChanged);
            // 
            // LoadSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(468, 133);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "LoadSettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Параметры загрузки графиков";
            this.Load += new System.EventHandler(this.LoadSettings_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTime)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.ComboBox exitTimeFormat;
        private System.Windows.Forms.Label label7;
        public System.Windows.Forms.TextBox GraphSplitterBox;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.ComboBox TimeFormatBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button bComplite;
        public System.Windows.Forms.ComboBox cbChoiseColors;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.ComboBox cb_XAxisParam;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.TextBox tb_Delitel;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.NumericUpDown numTime;
        private System.Windows.Forms.Label l_ParamName;
        public System.Windows.Forms.ComboBox cb_AxeTitle;
        private System.Windows.Forms.Label label8;
    }
}