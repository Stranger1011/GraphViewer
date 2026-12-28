namespace Gyro2
{
    partial class SavePicture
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.label2 = new System.Windows.Forms.Label();
            this.cbAddReport = new System.Windows.Forms.CheckBox();
            this.cbAsLegend = new System.Windows.Forms.CheckBox();
            this.tbSaveGraphName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.CnlBtn = new System.Windows.Forms.Button();
            this.pngBtn = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(310, 105);
            this.panel1.TabIndex = 0;
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.Color.LightBlue;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.cbAddReport);
            this.splitContainer1.Panel1.Controls.Add(this.cbAsLegend);
            this.splitContainer1.Panel1.Controls.Add(this.tbSaveGraphName);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.CnlBtn);
            this.splitContainer1.Panel2.Controls.Add(this.pngBtn);
            this.splitContainer1.Size = new System.Drawing.Size(310, 105);
            this.splitContainer1.SplitterDistance = 76;
            this.splitContainer1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(3, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Каталог";
            // 
            // cbAddReport
            // 
            this.cbAddReport.AutoSize = true;
            this.cbAddReport.Location = new System.Drawing.Point(183, 21);
            this.cbAddReport.Name = "cbAddReport";
            this.cbAddReport.Size = new System.Drawing.Size(115, 17);
            this.cbAddReport.TabIndex = 2;
            this.cbAddReport.Text = "Добавить в отчет";
            this.cbAddReport.UseVisualStyleBackColor = true;
            this.cbAddReport.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // cbAsLegend
            // 
            this.cbAsLegend.AutoSize = true;
            this.cbAsLegend.Location = new System.Drawing.Point(15, 21);
            this.cbAsLegend.Name = "cbAsLegend";
            this.cbAsLegend.Size = new System.Drawing.Size(98, 17);
            this.cbAsLegend.TabIndex = 2;
            this.cbAsLegend.Text = "Как в легенде";
            this.cbAsLegend.UseVisualStyleBackColor = true;
            this.cbAsLegend.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // tbSaveGraphName
            // 
            this.tbSaveGraphName.Location = new System.Drawing.Point(15, 38);
            this.tbSaveGraphName.Name = "tbSaveGraphName";
            this.tbSaveGraphName.Size = new System.Drawing.Size(283, 20);
            this.tbSaveGraphName.TabIndex = 1;
            this.tbSaveGraphName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbSaveGraphName_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Введите имя файла";
            // 
            // CnlBtn
            // 
            this.CnlBtn.BackColor = System.Drawing.Color.IndianRed;
            this.CnlBtn.Dock = System.Windows.Forms.DockStyle.Left;
            this.CnlBtn.FlatAppearance.BorderColor = System.Drawing.Color.IndianRed;
            this.CnlBtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Salmon;
            this.CnlBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Tomato;
            this.CnlBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CnlBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CnlBtn.Location = new System.Drawing.Point(155, 0);
            this.CnlBtn.Name = "CnlBtn";
            this.CnlBtn.Size = new System.Drawing.Size(155, 25);
            this.CnlBtn.TabIndex = 3;
            this.CnlBtn.Text = "Отмена";
            this.CnlBtn.UseVisualStyleBackColor = false;
            this.CnlBtn.Click += new System.EventHandler(this.BtnClick);
            // 
            // pngBtn
            // 
            this.pngBtn.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.pngBtn.Dock = System.Windows.Forms.DockStyle.Left;
            this.pngBtn.FlatAppearance.BorderColor = System.Drawing.Color.MediumSeaGreen;
            this.pngBtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Green;
            this.pngBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SeaGreen;
            this.pngBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pngBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.pngBtn.Location = new System.Drawing.Point(0, 0);
            this.pngBtn.Name = "pngBtn";
            this.pngBtn.Size = new System.Drawing.Size(155, 25);
            this.pngBtn.TabIndex = 0;
            this.pngBtn.Text = "PNG";
            this.pngBtn.UseVisualStyleBackColor = false;
            this.pngBtn.Click += new System.EventHandler(this.BtnClick);
            // 
            // SavePicture
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(310, 105);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SavePicture";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SavePicture";
            this.Load += new System.EventHandler(this.SavePicture_Load);
            this.panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button CnlBtn;
        private System.Windows.Forms.Button pngBtn;
        public System.Windows.Forms.TextBox tbSaveGraphName;
        public System.Windows.Forms.CheckBox cbAsLegend;
        public System.Windows.Forms.CheckBox cbAddReport;
        public System.Windows.Forms.Label label2;
    }
}