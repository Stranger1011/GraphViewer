
namespace Gyro2.GraphViewer
{
    partial class TheBat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TheBat));
            this.bSend = new Krypton.Toolkit.KryptonButton();
            this.bClear = new Krypton.Toolkit.KryptonButton();
            this.bChoiseFiles = new Krypton.Toolkit.KryptonButton();
            this.lbIncude = new Krypton.Toolkit.KryptonListBox();
            this.rtbMailBody = new Krypton.Toolkit.KryptonRichTextBox();
            this.tbEmail = new Krypton.Toolkit.KryptonTextBox();
            this.SuspendLayout();
            // 
            // bSend
            // 
            this.bSend.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bSend.Location = new System.Drawing.Point(556, 436);
            this.bSend.Name = "bSend";
            this.bSend.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.bSend.Size = new System.Drawing.Size(139, 25);
            this.bSend.TabIndex = 9;
            this.bSend.Values.Text = "Отправить";
            this.bSend.Click += new System.EventHandler(this.bSend_Click);
            // 
            // bClear
            // 
            this.bClear.Dock = System.Windows.Forms.DockStyle.Top;
            this.bClear.Location = new System.Drawing.Point(556, 292);
            this.bClear.Name = "bClear";
            this.bClear.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.bClear.Size = new System.Drawing.Size(139, 25);
            this.bClear.TabIndex = 8;
            this.bClear.Values.Text = "Удалить файл";
            this.bClear.Click += new System.EventHandler(this.bClear_Click);
            // 
            // bChoiseFiles
            // 
            this.bChoiseFiles.Dock = System.Windows.Forms.DockStyle.Top;
            this.bChoiseFiles.Location = new System.Drawing.Point(556, 267);
            this.bChoiseFiles.Name = "bChoiseFiles";
            this.bChoiseFiles.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.bChoiseFiles.Size = new System.Drawing.Size(139, 25);
            this.bChoiseFiles.TabIndex = 7;
            this.bChoiseFiles.Values.Text = "Добавить файл";
            this.bChoiseFiles.Click += new System.EventHandler(this.bChoiseFiles_Click);
            // 
            // lbIncude
            // 
            this.lbIncude.Dock = System.Windows.Forms.DockStyle.Left;
            this.lbIncude.Location = new System.Drawing.Point(0, 267);
            this.lbIncude.Name = "lbIncude";
            this.lbIncude.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.lbIncude.Size = new System.Drawing.Size(556, 194);
            this.lbIncude.StateCommon.Item.Content.LongText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbIncude.TabIndex = 6;
            // 
            // rtbMailBody
            // 
            this.rtbMailBody.Dock = System.Windows.Forms.DockStyle.Top;
            this.rtbMailBody.Location = new System.Drawing.Point(0, 0);
            this.rtbMailBody.Name = "rtbMailBody";
            this.rtbMailBody.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.rtbMailBody.Size = new System.Drawing.Size(695, 267);
            this.rtbMailBody.StateCommon.Content.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rtbMailBody.TabIndex = 5;
            this.rtbMailBody.Text = "";
            // 
            // tbEmail
            // 
            this.tbEmail.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tbEmail.Location = new System.Drawing.Point(556, 416);
            this.tbEmail.Name = "tbEmail";
            this.tbEmail.Size = new System.Drawing.Size(139, 20);
            this.tbEmail.TabIndex = 10;
            this.tbEmail.Text = "@elprib.ru";
            // 
            // TheBat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(695, 461);
            this.Controls.Add(this.tbEmail);
            this.Controls.Add(this.bSend);
            this.Controls.Add(this.bClear);
            this.Controls.Add(this.bChoiseFiles);
            this.Controls.Add(this.lbIncude);
            this.Controls.Add(this.rtbMailBody);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "TheBat";
            this.PaletteMode = Krypton.Toolkit.PaletteMode.Global;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Обратная связь";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public Krypton.Toolkit.KryptonButton bSend;
        private Krypton.Toolkit.KryptonButton bClear;
        private Krypton.Toolkit.KryptonButton bChoiseFiles;
        private Krypton.Toolkit.KryptonListBox lbIncude;
        public Krypton.Toolkit.KryptonRichTextBox rtbMailBody;
        public Krypton.Toolkit.KryptonTextBox tbEmail;
    }
}