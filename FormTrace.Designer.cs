
namespace Gyro2.Graph
{
    partial class FormTrace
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTrace));
            this.kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            this.bOpenFile = new Krypton.Toolkit.KryptonButton();
            this.kryptonPanel2 = new Krypton.Toolkit.KryptonPanel();
            this.dgv = new Krypton.Toolkit.KryptonDataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kryptonPanel3 = new Krypton.Toolkit.KryptonPanel();
            this.chParams = new Krypton.Toolkit.KryptonCheckedListBox();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.bAddGraph = new Krypton.Toolkit.KryptonButton();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.kryptonPanel4 = new Krypton.Toolkit.KryptonPanel();
            this.kryptonComboBox1 = new Krypton.Toolkit.KryptonComboBox();
            this.kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).BeginInit();
            this.kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).BeginInit();
            this.kryptonPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel3)).BeginInit();
            this.kryptonPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel4)).BeginInit();
            this.kryptonPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonComboBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonPanel1
            // 
            this.kryptonPanel1.Controls.Add(this.bOpenFile);
            this.kryptonPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonPanel1.Location = new System.Drawing.Point(0, 0);
            this.kryptonPanel1.Name = "kryptonPanel1";
            this.kryptonPanel1.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonPanel1.Size = new System.Drawing.Size(957, 32);
            this.kryptonPanel1.TabIndex = 0;
            // 
            // bOpenFile
            // 
            this.bOpenFile.Location = new System.Drawing.Point(3, 3);
            this.bOpenFile.Name = "bOpenFile";
            this.bOpenFile.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.bOpenFile.Size = new System.Drawing.Size(144, 25);
            this.bOpenFile.TabIndex = 0;
            this.bOpenFile.Values.Text = "Открыть файл данных";
            this.bOpenFile.Click += new System.EventHandler(this.bOpenFile_Click);
            // 
            // kryptonPanel2
            // 
            this.kryptonPanel2.Controls.Add(this.dgv);
            this.kryptonPanel2.Location = new System.Drawing.Point(0, 32);
            this.kryptonPanel2.Name = "kryptonPanel2";
            this.kryptonPanel2.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonPanel2.Size = new System.Drawing.Size(578, 471);
            this.kryptonPanel2.TabIndex = 1;
            // 
            // dgv
            // 
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.Location = new System.Drawing.Point(0, 0);
            this.dgv.Name = "dgv";
            this.dgv.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(578, 471);
            this.dgv.TabIndex = 0;
            this.dgv.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Сообщение";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Кол-во данных";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // kryptonPanel3
            // 
            this.kryptonPanel3.Controls.Add(this.chParams);
            this.kryptonPanel3.Controls.Add(this.kryptonLabel1);
            this.kryptonPanel3.Controls.Add(this.bAddGraph);
            this.kryptonPanel3.Dock = System.Windows.Forms.DockStyle.Right;
            this.kryptonPanel3.Location = new System.Drawing.Point(712, 32);
            this.kryptonPanel3.Name = "kryptonPanel3";
            this.kryptonPanel3.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonPanel3.Size = new System.Drawing.Size(245, 471);
            this.kryptonPanel3.TabIndex = 2;
            // 
            // chParams
            // 
            this.chParams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chParams.Location = new System.Drawing.Point(0, 32);
            this.chParams.Name = "chParams";
            this.chParams.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.chParams.Size = new System.Drawing.Size(245, 419);
            this.chParams.TabIndex = 1;
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.kryptonLabel1.Location = new System.Drawing.Point(0, 451);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonLabel1.Size = new System.Drawing.Size(245, 20);
            this.kryptonLabel1.TabIndex = 2;
            this.kryptonLabel1.Values.Text = "Кол-во выбранных параметров:";
            // 
            // bAddGraph
            // 
            this.bAddGraph.Dock = System.Windows.Forms.DockStyle.Top;
            this.bAddGraph.Location = new System.Drawing.Point(0, 0);
            this.bAddGraph.Name = "bAddGraph";
            this.bAddGraph.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.bAddGraph.Size = new System.Drawing.Size(245, 32);
            this.bAddGraph.TabIndex = 0;
            this.bAddGraph.Values.Text = "Добавить на график";
            this.bAddGraph.Click += new System.EventHandler(this.bAddGraph_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progressBar1.Location = new System.Drawing.Point(0, 503);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(957, 10);
            this.progressBar1.TabIndex = 3;
            // 
            // kryptonPanel4
            // 
            this.kryptonPanel4.Controls.Add(this.kryptonComboBox1);
            this.kryptonPanel4.Controls.Add(this.kryptonLabel2);
            this.kryptonPanel4.Dock = System.Windows.Forms.DockStyle.Right;
            this.kryptonPanel4.Location = new System.Drawing.Point(655, 32);
            this.kryptonPanel4.Name = "kryptonPanel4";
            this.kryptonPanel4.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonPanel4.Size = new System.Drawing.Size(57, 471);
            this.kryptonPanel4.TabIndex = 4;
            this.kryptonPanel4.Visible = false;
            // 
            // kryptonComboBox1
            // 
            this.kryptonComboBox1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.kryptonComboBox1.DropDownWidth = 49;
            this.kryptonComboBox1.IntegralHeight = false;
            this.kryptonComboBox1.Items.AddRange(new object[] {
            "1",
            "2",
            "3"});
            this.kryptonComboBox1.Location = new System.Drawing.Point(5, 32);
            this.kryptonComboBox1.Name = "kryptonComboBox1";
            this.kryptonComboBox1.Size = new System.Drawing.Size(49, 21);
            this.kryptonComboBox1.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.kryptonComboBox1.TabIndex = 1;
            this.kryptonComboBox1.Text = "1";
            // 
            // kryptonLabel2
            // 
            this.kryptonLabel2.AutoSize = false;
            this.kryptonLabel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonLabel2.Location = new System.Drawing.Point(0, 0);
            this.kryptonLabel2.Name = "kryptonLabel2";
            this.kryptonLabel2.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonLabel2.Size = new System.Drawing.Size(57, 26);
            this.kryptonLabel2.StateNormal.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.kryptonLabel2.StateNormal.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kryptonLabel2.TabIndex = 0;
            this.kryptonLabel2.Values.Text = "НФС";
            // 
            // FormTrace
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(957, 513);
            this.Controls.Add(this.kryptonPanel4);
            this.Controls.Add(this.kryptonPanel2);
            this.Controls.Add(this.kryptonPanel3);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.kryptonPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormTrace";
            this.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Загрузка трасс";
            this.Load += new System.EventHandler(this.FormTrace_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).EndInit();
            this.kryptonPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).EndInit();
            this.kryptonPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel3)).EndInit();
            this.kryptonPanel3.ResumeLayout(false);
            this.kryptonPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel4)).EndInit();
            this.kryptonPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonComboBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private Krypton.Toolkit.KryptonButton bOpenFile;
        private Krypton.Toolkit.KryptonPanel kryptonPanel2;
        private Krypton.Toolkit.KryptonDataGridView dgv;
        private Krypton.Toolkit.KryptonPanel kryptonPanel3;
        private Krypton.Toolkit.KryptonCheckedListBox chParams;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonButton bAddGraph;
        private System.Windows.Forms.ProgressBar progressBar1;
        private Krypton.Toolkit.KryptonPanel kryptonPanel4;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private Krypton.Toolkit.KryptonComboBox kryptonComboBox1;
    }
}