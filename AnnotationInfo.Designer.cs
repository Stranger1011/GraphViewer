namespace Gyro2
{
    partial class AnnotationInfo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnnotationInfo));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbFirstAnn = new System.Windows.Forms.ComboBox();
            this.cbSecondAnn = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbFresult = new System.Windows.Forms.TextBox();
            this.tbSresult = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.cbFirstAnn, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.cbSecondAnn, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.label4, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.tbFresult, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.tbSresult, 0, 7);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 8;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(198, 182);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(3, 90);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Разница по оси X";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(3, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Вторая аннотация";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Первая аннотация";
            // 
            // cbFirstAnn
            // 
            this.cbFirstAnn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbFirstAnn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFirstAnn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbFirstAnn.FormattingEnabled = true;
            this.cbFirstAnn.Location = new System.Drawing.Point(3, 23);
            this.cbFirstAnn.Name = "cbFirstAnn";
            this.cbFirstAnn.Size = new System.Drawing.Size(192, 21);
            this.cbFirstAnn.TabIndex = 1;
            this.cbFirstAnn.SelectedIndexChanged += new System.EventHandler(this.cbFirstAnn_SelectedIndexChanged);
            // 
            // cbSecondAnn
            // 
            this.cbSecondAnn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbSecondAnn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSecondAnn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbSecondAnn.FormattingEnabled = true;
            this.cbSecondAnn.Location = new System.Drawing.Point(3, 68);
            this.cbSecondAnn.Name = "cbSecondAnn";
            this.cbSecondAnn.Size = new System.Drawing.Size(192, 21);
            this.cbSecondAnn.TabIndex = 3;
            this.cbSecondAnn.SelectedIndexChanged += new System.EventHandler(this.cbSecondAnn_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(3, 135);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 15);
            this.label4.TabIndex = 5;
            this.label4.Text = "Разница по оси Y";
            // 
            // tbFresult
            // 
            this.tbFresult.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.tbFresult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbFresult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbFresult.Location = new System.Drawing.Point(3, 113);
            this.tbFresult.Name = "tbFresult";
            this.tbFresult.ReadOnly = true;
            this.tbFresult.Size = new System.Drawing.Size(192, 20);
            this.tbFresult.TabIndex = 6;
            // 
            // tbSresult
            // 
            this.tbSresult.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.tbSresult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbSresult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbSresult.Location = new System.Drawing.Point(3, 158);
            this.tbSresult.Name = "tbSresult";
            this.tbSresult.ReadOnly = true;
            this.tbSresult.Size = new System.Drawing.Size(192, 20);
            this.tbSresult.TabIndex = 7;
            // 
            // AnnotationInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(198, 182);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AnnotationInfo";
            this.Text = "Расчет значений";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AnnotationInfo_FormClosing);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.ComboBox cbFirstAnn;
        public System.Windows.Forms.ComboBox cbSecondAnn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbFresult;
        private System.Windows.Forms.TextBox tbSresult;

    }
}