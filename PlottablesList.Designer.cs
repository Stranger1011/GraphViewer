
namespace Gyro2.GraphViewer
{
    partial class PlottablesList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PlottablesList));
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem("", 6);
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem(new string[] {
            "",
            "6+66"}, 3);
            System.Windows.Forms.ListViewItem listViewItem3 = new System.Windows.Forms.ListViewItem("", 4);
            System.Windows.Forms.ListViewItem listViewItem4 = new System.Windows.Forms.ListViewItem("", 2);
            System.Windows.Forms.ListViewItem listViewItem5 = new System.Windows.Forms.ListViewItem("", 5);
            System.Windows.Forms.ListViewItem listViewItem6 = new System.Windows.Forms.ListViewItem("", 0);
            System.Windows.Forms.ListViewItem listViewItem7 = new System.Windows.Forms.ListViewItem("", 1);
            this.MainMenu = new Krypton.Ribbon.KryptonRibbon();
            this.buttonSpecAny1 = new Krypton.Toolkit.ButtonSpecAny();
            this.kryptonRibbonContext1 = new Krypton.Ribbon.KryptonRibbonContext();
            this.kryptonRibbonTab1 = new Krypton.Ribbon.KryptonRibbonTab();
            this.kryptonRibbonGroup1 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupLines1 = new Krypton.Ribbon.KryptonRibbonGroupLines();
            this.cbFields = new Krypton.Ribbon.KryptonRibbonGroupComboBox();
            this.kryptonRibbonGroup2 = new Krypton.Ribbon.KryptonRibbonGroup();
            this.kryptonRibbonGroupTriple1 = new Krypton.Ribbon.KryptonRibbonGroupTriple();
            this.bDelOne = new Krypton.Ribbon.KryptonRibbonGroupButton();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.выбранныеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.всеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.ListItems = new Krypton.Toolkit.KryptonListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.dgv = new Krypton.Toolkit.KryptonDataGridView();
            this.Header = new Krypton.Toolkit.KryptonHeaderGroup();
            ((System.ComponentModel.ISupportInitialize)(this.MainMenu)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Header)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Header.Panel)).BeginInit();
            this.Header.Panel.SuspendLayout();
            this.Header.SuspendLayout();
            this.SuspendLayout();
            // 
            // MainMenu
            // 
            this.MainMenu.ButtonSpecs.AddRange(new Krypton.Toolkit.ButtonSpecAny[] {
            this.buttonSpecAny1});
            this.MainMenu.InDesignHelperMode = true;
            this.MainMenu.Name = "MainMenu";
            this.MainMenu.RibbonAppButton.AppButtonVisible = false;
            this.MainMenu.RibbonContexts.AddRange(new Krypton.Ribbon.KryptonRibbonContext[] {
            this.kryptonRibbonContext1});
            this.MainMenu.RibbonTabs.AddRange(new Krypton.Ribbon.KryptonRibbonTab[] {
            this.kryptonRibbonTab1});
            this.MainMenu.SelectedTab = this.kryptonRibbonTab1;
            this.MainMenu.ShowMinimizeButton = false;
            this.MainMenu.Size = new System.Drawing.Size(1055, 115);
            this.MainMenu.TabIndex = 10;
            // 
            // buttonSpecAny1
            // 
            this.buttonSpecAny1.UniqueName = "52da9cebf286470185a4bbdb404dd380";
            // 
            // kryptonRibbonContext1
            // 
            this.kryptonRibbonContext1.ContextTitle = "Context Tools";
            // 
            // kryptonRibbonTab1
            // 
            this.kryptonRibbonTab1.Groups.AddRange(new Krypton.Ribbon.KryptonRibbonGroup[] {
            this.kryptonRibbonGroup1,
            this.kryptonRibbonGroup2});
            this.kryptonRibbonTab1.KeyTip = "W";
            this.kryptonRibbonTab1.Text = "Основное";
            // 
            // kryptonRibbonGroup1
            // 
            this.kryptonRibbonGroup1.DialogBoxLauncher = false;
            this.kryptonRibbonGroup1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            this.kryptonRibbonGroupLines1});
            this.kryptonRibbonGroup1.TextLine1 = "Выбор поля";
            // 
            // kryptonRibbonGroupLines1
            // 
            this.kryptonRibbonGroupLines1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            this.cbFields});
            // 
            // cbFields
            // 
            this.cbFields.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFields.DropDownWidth = 121;
            this.cbFields.FormattingEnabled = false;
            this.cbFields.ItemHeight = 15;
            this.cbFields.Text = "";
            this.cbFields.SelectedIndexChanged += new System.EventHandler(this.cbFields_SelectedIndexChanged);
            // 
            // kryptonRibbonGroup2
            // 
            this.kryptonRibbonGroup2.DialogBoxLauncher = false;
            this.kryptonRibbonGroup2.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupContainer[] {
            this.kryptonRibbonGroupTriple1});
            this.kryptonRibbonGroup2.TextLine1 = " ";
            // 
            // kryptonRibbonGroupTriple1
            // 
            this.kryptonRibbonGroupTriple1.Items.AddRange(new Krypton.Ribbon.KryptonRibbonGroupItem[] {
            this.bDelOne});
            // 
            // bDelOne
            // 
            this.bDelOne.ButtonType = Krypton.Ribbon.GroupButtonType.DropDown;
            this.bDelOne.ContextMenuStrip = this.contextMenuStrip1;
            this.bDelOne.ImageLarge = ((System.Drawing.Image)(resources.GetObject("bDelOne.ImageLarge")));
            this.bDelOne.Tag = "";
            this.bDelOne.TextLine1 = "Удалить";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.выбранныеToolStripMenuItem,
            this.всеToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(140, 48);
            // 
            // выбранныеToolStripMenuItem
            // 
            this.выбранныеToolStripMenuItem.Name = "выбранныеToolStripMenuItem";
            this.выбранныеToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.выбранныеToolStripMenuItem.Text = "Выбранные";
            this.выбранныеToolStripMenuItem.Click += new System.EventHandler(this.выбранныеToolStripMenuItem_Click);
            // 
            // всеToolStripMenuItem
            // 
            this.всеToolStripMenuItem.Name = "всеToolStripMenuItem";
            this.всеToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.всеToolStripMenuItem.Text = "Все";
            this.всеToolStripMenuItem.Click += new System.EventHandler(this.всеToolStripMenuItem_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "comments_96px.png");
            this.imageList1.Images.SetKeyName(1, "length_96px.png");
            this.imageList1.Images.SetKeyName(2, "line_96px.png");
            this.imageList1.Images.SetKeyName(3, "map_pin_96px.png");
            this.imageList1.Images.SetKeyName(4, "typography_96px.png");
            this.imageList1.Images.SetKeyName(5, "view_column_96px.png");
            this.imageList1.Images.SetKeyName(6, "line_chart_96px.png");
            // 
            // ListItems
            // 
            this.ListItems.Alignment = System.Windows.Forms.ListViewAlignment.Left;
            this.ListItems.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1});
            this.ListItems.Dock = System.Windows.Forms.DockStyle.Left;
            this.ListItems.HideSelection = false;
            listViewItem1.Tag = "graph";
            listViewItem2.Tag = "marker";
            listViewItem3.Tag = "text";
            listViewItem4.Tag = "line";
            listViewItem5.Tag = "span";
            listViewItem6.Tag = "comm";
            listViewItem7.Tag = "bracket";
            this.ListItems.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1,
            listViewItem2,
            listViewItem3,
            listViewItem4,
            listViewItem5,
            listViewItem6,
            listViewItem7});
            this.ListItems.ItemStyle = Krypton.Toolkit.ButtonStyle.ListItem;
            this.ListItems.LargeImageList = this.imageList1;
            this.ListItems.Location = new System.Drawing.Point(0, 115);
            this.ListItems.MultiSelect = false;
            this.ListItems.Name = "ListItems";
            this.ListItems.OwnerDraw = true;
            this.ListItems.Scrollable = false;
            this.ListItems.Size = new System.Drawing.Size(51, 637);
            this.ListItems.StateCommon.Item.Content.ShortText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.ListItems.StateCommon.Item.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.ListItems.StateCommon.Item.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.ListItems.TabIndex = 12;
            this.ListItems.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.ListItems_ItemSelectionChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "asdsad";
            this.columnHeader1.Width = 150;
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.Location = new System.Drawing.Point(0, 0);
            this.dgv.Name = "dgv";
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgv.ShowEditingIcon = false;
            this.dgv.Size = new System.Drawing.Size(1002, 602);
            this.dgv.TabIndex = 13;
            // 
            // Header
            // 
            this.Header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Header.Location = new System.Drawing.Point(51, 115);
            this.Header.Name = "Header";
            // 
            // Header.Panel
            // 
            this.Header.Panel.Controls.Add(this.dgv);
            this.Header.Size = new System.Drawing.Size(1004, 637);
            this.Header.TabIndex = 14;
            this.Header.ValuesPrimary.Heading = "Тип элемента";
            this.Header.ValuesPrimary.Image = null;
            this.Header.ValuesSecondary.Heading = "";
            // 
            // PlottablesList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1055, 752);
            this.Controls.Add(this.Header);
            this.Controls.Add(this.ListItems);
            this.Controls.Add(this.MainMenu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PlottablesList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Список элементов";
            this.Load += new System.EventHandler(this.PlottablesList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.MainMenu)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Header.Panel)).EndInit();
            this.Header.Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Header)).EndInit();
            this.Header.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Ribbon.KryptonRibbon MainMenu;
        private Krypton.Toolkit.ButtonSpecAny buttonSpecAny1;
        private Krypton.Ribbon.KryptonRibbonContext kryptonRibbonContext1;
        private Krypton.Ribbon.KryptonRibbonTab kryptonRibbonTab1;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup1;
        private Krypton.Ribbon.KryptonRibbonGroupLines kryptonRibbonGroupLines1;
        private Krypton.Ribbon.KryptonRibbonGroupComboBox cbFields;
        private Krypton.Ribbon.KryptonRibbonGroup kryptonRibbonGroup2;
        private Krypton.Ribbon.KryptonRibbonGroupTriple kryptonRibbonGroupTriple1;
        private Krypton.Ribbon.KryptonRibbonGroupButton bDelOne;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem выбранныеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem всеToolStripMenuItem;
        private System.Windows.Forms.ImageList imageList1;
        private Krypton.Toolkit.KryptonListView ListItems;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private Krypton.Toolkit.KryptonDataGridView dgv;
        private Krypton.Toolkit.KryptonHeaderGroup Header;
    }
}