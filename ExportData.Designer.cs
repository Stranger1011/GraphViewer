
namespace Gyro2.GraphViewer
{
    partial class ExportData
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExportData));
            this.cbFieldChoise = new Krypton.Toolkit.KryptonComboBox();
            this.kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            this.cbSelectAll = new Krypton.Toolkit.KryptonCheckBox();
            this.ListAllParams = new Krypton.Toolkit.KryptonCheckedListBox();
            this.kryptonLabel10 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonHeader2 = new Krypton.Toolkit.KryptonHeader();
            this.kryptonHeader1 = new Krypton.Toolkit.KryptonHeader();
            this.kryptonPanel3 = new Krypton.Toolkit.KryptonPanel();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.kryptonDropButton1 = new Krypton.Toolkit.KryptonDropButton();
            this.kryptonContextMenu1 = new Krypton.Toolkit.KryptonContextMenu();
            this.kryptonContextMenuItems1 = new Krypton.Toolkit.KryptonContextMenuItems();
            this.kryptonContextMenuItem1 = new Krypton.Toolkit.KryptonContextMenuItem();
            this.kryptonContextMenuItem2 = new Krypton.Toolkit.KryptonContextMenuItem();
            this.lX = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel5 = new Krypton.Toolkit.KryptonLabel();
            this.tbIndex2 = new Krypton.Toolkit.KryptonTextBox();
            this.tbIndex1 = new Krypton.Toolkit.KryptonTextBox();
            this.rbIndex = new Krypton.Toolkit.KryptonRadioButton();
            this.cbMarker2 = new Krypton.Toolkit.KryptonComboBox();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel8 = new Krypton.Toolkit.KryptonLabel();
            this.cbMarker1 = new Krypton.Toolkit.KryptonComboBox();
            this.kryptonLabel9 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel7 = new Krypton.Toolkit.KryptonLabel();
            this.rbMarker = new Krypton.Toolkit.KryptonRadioButton();
            this.rbCurView = new Krypton.Toolkit.KryptonRadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.cbFieldChoise)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).BeginInit();
            this.kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel3)).BeginInit();
            this.kryptonPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbMarker2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbMarker1)).BeginInit();
            this.SuspendLayout();
            // 
            // cbFieldChoise
            // 
            this.cbFieldChoise.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbFieldChoise.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFieldChoise.DropDownWidth = 101;
            this.cbFieldChoise.IntegralHeight = false;
            this.cbFieldChoise.Location = new System.Drawing.Point(125, 34);
            this.cbFieldChoise.Name = "cbFieldChoise";
            this.cbFieldChoise.Size = new System.Drawing.Size(183, 21);
            this.cbFieldChoise.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.cbFieldChoise.TabIndex = 10;
            this.cbFieldChoise.DropDown += new System.EventHandler(this.cbFieldChoise_DropDown);
            this.cbFieldChoise.SelectedIndexChanged += new System.EventHandler(this.cbFieldChoise_SelectedIndexChanged);
            // 
            // kryptonLabel4
            // 
            this.kryptonLabel4.Location = new System.Drawing.Point(3, 34);
            this.kryptonLabel4.Name = "kryptonLabel4";
            this.kryptonLabel4.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonLabel4.Size = new System.Drawing.Size(116, 20);
            this.kryptonLabel4.TabIndex = 5;
            this.kryptonLabel4.Values.Text = "Параметры в поле";
            // 
            // kryptonPanel1
            // 
            this.kryptonPanel1.Controls.Add(this.cbSelectAll);
            this.kryptonPanel1.Controls.Add(this.ListAllParams);
            this.kryptonPanel1.Controls.Add(this.kryptonLabel10);
            this.kryptonPanel1.Controls.Add(this.kryptonLabel4);
            this.kryptonPanel1.Controls.Add(this.kryptonHeader2);
            this.kryptonPanel1.Controls.Add(this.cbFieldChoise);
            this.kryptonPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.kryptonPanel1.Location = new System.Drawing.Point(0, 0);
            this.kryptonPanel1.Name = "kryptonPanel1";
            this.kryptonPanel1.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonPanel1.Size = new System.Drawing.Size(316, 458);
            this.kryptonPanel1.TabIndex = 11;
            // 
            // cbSelectAll
            // 
            this.cbSelectAll.Location = new System.Drawing.Point(215, 61);
            this.cbSelectAll.Name = "cbSelectAll";
            this.cbSelectAll.Size = new System.Drawing.Size(93, 20);
            this.cbSelectAll.TabIndex = 13;
            this.cbSelectAll.Values.Text = "Выбрать все";
            this.cbSelectAll.CheckedChanged += new System.EventHandler(this.cbSelectAll_CheckedChanged);
            // 
            // ListAllParams
            // 
            this.ListAllParams.Location = new System.Drawing.Point(3, 87);
            this.ListAllParams.Name = "ListAllParams";
            this.ListAllParams.Size = new System.Drawing.Size(305, 367);
            this.ListAllParams.TabIndex = 12;
            this.ListAllParams.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.ListAllParams_ItemCheck);
            // 
            // kryptonLabel10
            // 
            this.kryptonLabel10.LabelStyle = Krypton.Toolkit.LabelStyle.ItalicPanel;
            this.kryptonLabel10.Location = new System.Drawing.Point(3, 243);
            this.kryptonLabel10.Name = "kryptonLabel10";
            this.kryptonLabel10.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonLabel10.Size = new System.Drawing.Size(6, 2);
            this.kryptonLabel10.StateCommon.LongText.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.kryptonLabel10.StateCommon.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.kryptonLabel10.StateNormal.LongText.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.kryptonLabel10.TabIndex = 11;
            this.kryptonLabel10.Values.Text = "";
            // 
            // kryptonHeader2
            // 
            this.kryptonHeader2.AutoSize = false;
            this.kryptonHeader2.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonHeader2.Location = new System.Drawing.Point(0, 0);
            this.kryptonHeader2.Name = "kryptonHeader2";
            this.kryptonHeader2.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonHeader2.Size = new System.Drawing.Size(316, 31);
            this.kryptonHeader2.StateCommon.Content.LongText.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.kryptonHeader2.TabIndex = 12;
            this.kryptonHeader2.Values.Description = "Выбор экспортируемых параметров";
            this.kryptonHeader2.Values.Heading = "Параметры";
            this.kryptonHeader2.Values.Image = null;
            // 
            // kryptonHeader1
            // 
            this.kryptonHeader1.AutoSize = false;
            this.kryptonHeader1.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonHeader1.Location = new System.Drawing.Point(0, 0);
            this.kryptonHeader1.Name = "kryptonHeader1";
            this.kryptonHeader1.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonHeader1.Size = new System.Drawing.Size(337, 31);
            this.kryptonHeader1.StateCommon.Content.LongText.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.kryptonHeader1.TabIndex = 13;
            this.kryptonHeader1.Values.Description = "Выбор диапазона данных";
            this.kryptonHeader1.Values.Heading = "Диапазон";
            this.kryptonHeader1.Values.Image = null;
            // 
            // kryptonPanel3
            // 
            this.kryptonPanel3.Controls.Add(this.progressBar1);
            this.kryptonPanel3.Controls.Add(this.kryptonDropButton1);
            this.kryptonPanel3.Controls.Add(this.kryptonHeader1);
            this.kryptonPanel3.Controls.Add(this.lX);
            this.kryptonPanel3.Controls.Add(this.kryptonLabel5);
            this.kryptonPanel3.Controls.Add(this.tbIndex2);
            this.kryptonPanel3.Controls.Add(this.tbIndex1);
            this.kryptonPanel3.Controls.Add(this.rbIndex);
            this.kryptonPanel3.Controls.Add(this.cbMarker2);
            this.kryptonPanel3.Controls.Add(this.kryptonLabel1);
            this.kryptonPanel3.Controls.Add(this.kryptonLabel8);
            this.kryptonPanel3.Controls.Add(this.cbMarker1);
            this.kryptonPanel3.Controls.Add(this.kryptonLabel9);
            this.kryptonPanel3.Controls.Add(this.kryptonLabel7);
            this.kryptonPanel3.Controls.Add(this.rbMarker);
            this.kryptonPanel3.Controls.Add(this.rbCurView);
            this.kryptonPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonPanel3.Location = new System.Drawing.Point(316, 0);
            this.kryptonPanel3.Name = "kryptonPanel3";
            this.kryptonPanel3.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonPanel3.Size = new System.Drawing.Size(337, 458);
            this.kryptonPanel3.TabIndex = 14;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(228, 444);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(102, 10);
            this.progressBar1.TabIndex = 20;
            // 
            // kryptonDropButton1
            // 
            this.kryptonDropButton1.KryptonContextMenu = this.kryptonContextMenu1;
            this.kryptonDropButton1.Location = new System.Drawing.Point(228, 421);
            this.kryptonDropButton1.Name = "kryptonDropButton1";
            this.kryptonDropButton1.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonDropButton1.Size = new System.Drawing.Size(102, 25);
            this.kryptonDropButton1.Splitter = false;
            this.kryptonDropButton1.TabIndex = 15;
            this.kryptonDropButton1.Values.Text = "Экспорт";
            // 
            // kryptonContextMenu1
            // 
            this.kryptonContextMenu1.Items.AddRange(new Krypton.Toolkit.KryptonContextMenuItemBase[] {
            this.kryptonContextMenuItems1});
            // 
            // kryptonContextMenuItems1
            // 
            this.kryptonContextMenuItems1.Items.AddRange(new Krypton.Toolkit.KryptonContextMenuItemBase[] {
            this.kryptonContextMenuItem1,
            this.kryptonContextMenuItem2});
            // 
            // kryptonContextMenuItem1
            // 
            this.kryptonContextMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("kryptonContextMenuItem1.Image")));
            this.kryptonContextMenuItem1.Tag = "В Excel";
            this.kryptonContextMenuItem1.Text = "В Excel";
            // 
            // kryptonContextMenuItem2
            // 
            this.kryptonContextMenuItem2.Image = ((System.Drawing.Image)(resources.GetObject("kryptonContextMenuItem2.Image")));
            this.kryptonContextMenuItem2.Tag = "В текстовый формат";
            this.kryptonContextMenuItem2.Text = "В текстовый формат";
            // 
            // lX
            // 
            this.lX.Location = new System.Drawing.Point(20, 198);
            this.lX.Name = "lX";
            this.lX.Size = new System.Drawing.Size(65, 20);
            this.lX.TabIndex = 19;
            this.lX.Values.Text = "Значение";
            // 
            // kryptonLabel5
            // 
            this.kryptonLabel5.Location = new System.Drawing.Point(16, 172);
            this.kryptonLabel5.Name = "kryptonLabel5";
            this.kryptonLabel5.Size = new System.Drawing.Size(96, 20);
            this.kryptonLabel5.TabIndex = 19;
            this.kryptonLabel5.Values.Text = "Значение по X:";
            // 
            // tbIndex2
            // 
            this.tbIndex2.Location = new System.Drawing.Point(210, 137);
            this.tbIndex2.Name = "tbIndex2";
            this.tbIndex2.Size = new System.Drawing.Size(120, 20);
            this.tbIndex2.TabIndex = 17;
            this.tbIndex2.Text = "100";
            this.tbIndex2.TextChanged += new System.EventHandler(this.Index2_TextChanged);
            this.tbIndex2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CheckTextBox);
            // 
            // tbIndex1
            // 
            this.tbIndex1.Location = new System.Drawing.Point(50, 137);
            this.tbIndex1.Name = "tbIndex1";
            this.tbIndex1.Size = new System.Drawing.Size(120, 20);
            this.tbIndex1.TabIndex = 18;
            this.tbIndex1.Text = "0";
            this.tbIndex1.TextChanged += new System.EventHandler(this.Index_TextChanged);
            this.tbIndex1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CheckTextBox);
            // 
            // rbIndex
            // 
            this.rbIndex.Location = new System.Drawing.Point(16, 115);
            this.rbIndex.Name = "rbIndex";
            this.rbIndex.Size = new System.Drawing.Size(94, 19);
            this.rbIndex.StateCommon.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rbIndex.TabIndex = 16;
            this.rbIndex.Values.Text = "По индексу";
            this.rbIndex.CheckedChanged += new System.EventHandler(this.rbPointSelect_CheckedChanged);
            // 
            // cbMarker2
            // 
            this.cbMarker2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbMarker2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMarker2.DropDownWidth = 120;
            this.cbMarker2.IntegralHeight = false;
            this.cbMarker2.Location = new System.Drawing.Point(210, 88);
            this.cbMarker2.Name = "cbMarker2";
            this.cbMarker2.Size = new System.Drawing.Size(120, 21);
            this.cbMarker2.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.cbMarker2.TabIndex = 15;
            this.cbMarker2.DropDown += new System.EventHandler(this.cbMarker_DropDown);
            this.cbMarker2.SelectedIndexChanged += new System.EventHandler(this.cbMarker2_SelectedIndexChanged);
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(182, 137);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(26, 20);
            this.kryptonLabel1.TabIndex = 13;
            this.kryptonLabel1.Values.Text = "До";
            // 
            // kryptonLabel8
            // 
            this.kryptonLabel8.Location = new System.Drawing.Point(180, 89);
            this.kryptonLabel8.Name = "kryptonLabel8";
            this.kryptonLabel8.Size = new System.Drawing.Size(28, 20);
            this.kryptonLabel8.TabIndex = 14;
            this.kryptonLabel8.Values.Text = "М2";
            // 
            // cbMarker1
            // 
            this.cbMarker1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbMarker1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMarker1.DropDownWidth = 120;
            this.cbMarker1.IntegralHeight = false;
            this.cbMarker1.Location = new System.Drawing.Point(50, 88);
            this.cbMarker1.Name = "cbMarker1";
            this.cbMarker1.Size = new System.Drawing.Size(120, 21);
            this.cbMarker1.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.cbMarker1.TabIndex = 12;
            this.cbMarker1.DropDown += new System.EventHandler(this.cbMarker_DropDown);
            this.cbMarker1.SelectedIndexChanged += new System.EventHandler(this.cbMarker1_SelectedIndexChanged);
            // 
            // kryptonLabel9
            // 
            this.kryptonLabel9.Location = new System.Drawing.Point(23, 137);
            this.kryptonLabel9.Name = "kryptonLabel9";
            this.kryptonLabel9.Size = new System.Drawing.Size(25, 20);
            this.kryptonLabel9.TabIndex = 10;
            this.kryptonLabel9.Values.Text = "От";
            // 
            // kryptonLabel7
            // 
            this.kryptonLabel7.Location = new System.Drawing.Point(20, 89);
            this.kryptonLabel7.Name = "kryptonLabel7";
            this.kryptonLabel7.Size = new System.Drawing.Size(28, 20);
            this.kryptonLabel7.TabIndex = 11;
            this.kryptonLabel7.Values.Text = "М1";
            // 
            // rbMarker
            // 
            this.rbMarker.Location = new System.Drawing.Point(16, 63);
            this.rbMarker.Name = "rbMarker";
            this.rbMarker.Size = new System.Drawing.Size(107, 19);
            this.rbMarker.StateCommon.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rbMarker.TabIndex = 9;
            this.rbMarker.Values.Text = "По маркерам";
            this.rbMarker.CheckedChanged += new System.EventHandler(this.rbPointSelect_CheckedChanged);
            // 
            // rbCurView
            // 
            this.rbCurView.Location = new System.Drawing.Point(16, 37);
            this.rbCurView.Name = "rbCurView";
            this.rbCurView.Size = new System.Drawing.Size(104, 19);
            this.rbCurView.StateCommon.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rbCurView.TabIndex = 8;
            this.rbCurView.Values.Text = "Текущий вид";
            this.rbCurView.CheckedChanged += new System.EventHandler(this.rbPointSelect_CheckedChanged);
            // 
            // ExportData
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(653, 458);
            this.Controls.Add(this.kryptonPanel3);
            this.Controls.Add(this.kryptonPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ExportData";
            this.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Экспорт данных";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ExportData_FormClosing);
            this.Load += new System.EventHandler(this.ExportData_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbFieldChoise)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).EndInit();
            this.kryptonPanel1.ResumeLayout(false);
            this.kryptonPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel3)).EndInit();
            this.kryptonPanel3.ResumeLayout(false);
            this.kryptonPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbMarker2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbMarker1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonComboBox cbFieldChoise;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private Krypton.Toolkit.KryptonHeader kryptonHeader2;
        private Krypton.Toolkit.KryptonLabel kryptonLabel10;
        private Krypton.Toolkit.KryptonHeader kryptonHeader1;
        private Krypton.Toolkit.KryptonPanel kryptonPanel3;
        private Krypton.Toolkit.KryptonTextBox tbIndex2;
        private Krypton.Toolkit.KryptonTextBox tbIndex1;
        private Krypton.Toolkit.KryptonRadioButton rbIndex;
        private Krypton.Toolkit.KryptonComboBox cbMarker2;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonLabel kryptonLabel8;
        private Krypton.Toolkit.KryptonComboBox cbMarker1;
        private Krypton.Toolkit.KryptonLabel kryptonLabel9;
        private Krypton.Toolkit.KryptonLabel kryptonLabel7;
        private Krypton.Toolkit.KryptonRadioButton rbMarker;
        private Krypton.Toolkit.KryptonRadioButton rbCurView;
        private Krypton.Toolkit.KryptonLabel lX;
        private Krypton.Toolkit.KryptonLabel kryptonLabel5;
        private Krypton.Toolkit.KryptonDropButton kryptonDropButton1;
        private Krypton.Toolkit.KryptonContextMenu kryptonContextMenu1;
        private Krypton.Toolkit.KryptonContextMenuItems kryptonContextMenuItems1;
        private Krypton.Toolkit.KryptonContextMenuItem kryptonContextMenuItem1;
        private Krypton.Toolkit.KryptonContextMenuItem kryptonContextMenuItem2;
        private Krypton.Toolkit.KryptonCheckedListBox ListAllParams;
        private Krypton.Toolkit.KryptonCheckBox cbSelectAll;
        private System.Windows.Forms.ProgressBar progressBar1;
    }
}