
namespace Gyro2.GraphViewer
{
    partial class TraceAnaliz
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TraceAnaliz));
            this.kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            this.ListParam = new Krypton.Toolkit.KryptonListBox();
            this.kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            this.cbFields = new Krypton.Toolkit.KryptonComboBox();
            this.kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            this.cbCC = new Krypton.Toolkit.KryptonComboBox();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonPanel2 = new Krypton.Toolkit.KryptonPanel();
            this.dgv = new Krypton.Toolkit.KryptonDataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).BeginInit();
            this.kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbFields)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbCC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).BeginInit();
            this.kryptonPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonPanel1
            // 
            this.kryptonPanel1.Controls.Add(this.ListParam);
            this.kryptonPanel1.Controls.Add(this.kryptonLabel2);
            this.kryptonPanel1.Controls.Add(this.cbFields);
            this.kryptonPanel1.Controls.Add(this.kryptonLabel3);
            this.kryptonPanel1.Controls.Add(this.cbCC);
            this.kryptonPanel1.Controls.Add(this.kryptonLabel1);
            this.kryptonPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.kryptonPanel1.Location = new System.Drawing.Point(0, 0);
            this.kryptonPanel1.Name = "kryptonPanel1";
            this.kryptonPanel1.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonPanel1.Size = new System.Drawing.Size(157, 450);
            this.kryptonPanel1.TabIndex = 0;
            // 
            // ListParam
            // 
            this.ListParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ListParam.Location = new System.Drawing.Point(0, 117);
            this.ListParam.Name = "ListParam";
            this.ListParam.Size = new System.Drawing.Size(157, 333);
            this.ListParam.TabIndex = 3;
            // 
            // kryptonLabel2
            // 
            this.kryptonLabel2.AutoSize = false;
            this.kryptonLabel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonLabel2.Location = new System.Drawing.Point(0, 92);
            this.kryptonLabel2.Name = "kryptonLabel2";
            this.kryptonLabel2.Size = new System.Drawing.Size(157, 25);
            this.kryptonLabel2.StateCommon.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.kryptonLabel2.TabIndex = 2;
            this.kryptonLabel2.Values.Text = "Выбрать параметр";
            // 
            // cbFields
            // 
            this.cbFields.Dock = System.Windows.Forms.DockStyle.Top;
            this.cbFields.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbFields.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFields.DropDownWidth = 157;
            this.cbFields.IntegralHeight = false;
            this.cbFields.Location = new System.Drawing.Point(0, 71);
            this.cbFields.Name = "cbFields";
            this.cbFields.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.cbFields.Size = new System.Drawing.Size(157, 21);
            this.cbFields.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.cbFields.TabIndex = 5;
            // 
            // kryptonLabel3
            // 
            this.kryptonLabel3.AutoSize = false;
            this.kryptonLabel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonLabel3.Location = new System.Drawing.Point(0, 46);
            this.kryptonLabel3.Name = "kryptonLabel3";
            this.kryptonLabel3.Size = new System.Drawing.Size(157, 25);
            this.kryptonLabel3.StateCommon.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.kryptonLabel3.TabIndex = 4;
            this.kryptonLabel3.Values.Text = "Выбор поля";
            // 
            // cbCC
            // 
            this.cbCC.Dock = System.Windows.Forms.DockStyle.Top;
            this.cbCC.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbCC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCC.DropDownWidth = 250;
            this.cbCC.IntegralHeight = false;
            this.cbCC.Location = new System.Drawing.Point(0, 25);
            this.cbCC.Name = "cbCC";
            this.cbCC.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.cbCC.Size = new System.Drawing.Size(157, 21);
            this.cbCC.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.cbCC.TabIndex = 1;
            this.cbCC.SelectedIndexChanged += new System.EventHandler(this.cbCC_SelectedIndexChanged);
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.AutoSize = false;
            this.kryptonLabel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonLabel1.Location = new System.Drawing.Point(0, 0);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(157, 25);
            this.kryptonLabel1.StateCommon.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.kryptonLabel1.TabIndex = 0;
            this.kryptonLabel1.Values.Text = "Расшифровать как";
            // 
            // kryptonPanel2
            // 
            this.kryptonPanel2.Controls.Add(this.dgv);
            this.kryptonPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonPanel2.Location = new System.Drawing.Point(157, 0);
            this.kryptonPanel2.Name = "kryptonPanel2";
            this.kryptonPanel2.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.kryptonPanel2.Size = new System.Drawing.Size(949, 450);
            this.kryptonPanel2.TabIndex = 1;
            // 
            // dgv
            // 
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.Location = new System.Drawing.Point(0, 0);
            this.dgv.Name = "dgv";
            this.dgv.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.dgv.RowHeadersVisible = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgv.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(949, 450);
            this.dgv.TabIndex = 0;
            // 
            // TraceAnaliz
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1106, 450);
            this.Controls.Add(this.kryptonPanel2);
            this.Controls.Add(this.kryptonPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "TraceAnaliz";
            this.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Анализ слов состояний";
            this.Load += new System.EventHandler(this.TraceAnaliz_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).EndInit();
            this.kryptonPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbFields)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbCC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).EndInit();
            this.kryptonPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private Krypton.Toolkit.KryptonListBox ListParam;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonComboBox cbCC;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonPanel kryptonPanel2;
        private Krypton.Toolkit.KryptonDataGridView dgv;
        private Krypton.Toolkit.KryptonComboBox cbFields;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
    }
}