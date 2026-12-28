namespace Gyro2
{
    partial class ConvertFileData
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConvertFileData));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.файлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.новыйФайлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.добавитьКФайлуToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.режимButton = new System.Windows.Forms.ToolStripMenuItem();
            this.rFullFile = new System.Windows.Forms.ToolStripMenuItem();
            this.rOR = new System.Windows.Forms.ToolStripMenuItem();
            this.флажокToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.установитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.снятьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.импортToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.добавитьФайлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.удалитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CompareFileBtn = new System.Windows.Forms.ToolStripMenuItem();
            this.добавитьВФайлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripProgressBar1 = new System.Windows.Forms.ToolStripProgressBar();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.файлToolStripMenuItem,
            this.toolStripMenuItem1,
            this.добавитьФайлToolStripMenuItem,
            this.удалитьToolStripMenuItem,
            this.CompareFileBtn,
            this.добавитьВФайлToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(777, 25);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            this.файлToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.новыйФайлToolStripMenuItem,
            this.добавитьКФайлуToolStripMenuItem,
            this.toolStripSeparator1,
            this.режимButton,
            this.флажокToolStripMenuItem,
            this.импортToolStripMenuItem});
            this.файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            this.файлToolStripMenuItem.Size = new System.Drawing.Size(53, 21);
            this.файлToolStripMenuItem.Text = "Меню";
            // 
            // новыйФайлToolStripMenuItem
            // 
            this.новыйФайлToolStripMenuItem.Name = "новыйФайлToolStripMenuItem";
            this.новыйФайлToolStripMenuItem.Size = new System.Drawing.Size(184, 22);
            this.новыйФайлToolStripMenuItem.Text = "Новый файл";
            this.новыйФайлToolStripMenuItem.Click += new System.EventHandler(this.CompareFileBtn_Click);
            // 
            // добавитьКФайлуToolStripMenuItem
            // 
            this.добавитьКФайлуToolStripMenuItem.Name = "добавитьКФайлуToolStripMenuItem";
            this.добавитьКФайлуToolStripMenuItem.Size = new System.Drawing.Size(184, 22);
            this.добавитьКФайлуToolStripMenuItem.Text = "Добавить к файлу";
            this.добавитьКФайлуToolStripMenuItem.Click += new System.EventHandler(this.AddToExistsFile);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(181, 6);
            // 
            // режимButton
            // 
            this.режимButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.rFullFile,
            this.rOR});
            this.режимButton.Name = "режимButton";
            this.режимButton.Size = new System.Drawing.Size(184, 22);
            this.режимButton.Text = "Режим компоновки";
            // 
            // rFullFile
            // 
            this.rFullFile.Checked = true;
            this.rFullFile.CheckOnClick = true;
            this.rFullFile.CheckState = System.Windows.Forms.CheckState.Checked;
            this.rFullFile.Name = "rFullFile";
            this.rFullFile.Size = new System.Drawing.Size(171, 22);
            this.rFullFile.Text = "Полный файл";
            this.rFullFile.CheckedChanged += new System.EventHandler(this.rFullFile_CheckedChanged);
            // 
            // rOR
            // 
            this.rOR.CheckOnClick = true;
            this.rOR.Name = "rOR";
            this.rOR.Size = new System.Drawing.Size(171, 22);
            this.rOR.Text = "Основной режим";
            this.rOR.CheckedChanged += new System.EventHandler(this.rOR_CheckedChanged);
            // 
            // флажокToolStripMenuItem
            // 
            this.флажокToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.установитьToolStripMenuItem,
            this.снятьToolStripMenuItem});
            this.флажокToolStripMenuItem.Name = "флажокToolStripMenuItem";
            this.флажокToolStripMenuItem.Size = new System.Drawing.Size(184, 22);
            this.флажокToolStripMenuItem.Text = "Флажок";
            // 
            // установитьToolStripMenuItem
            // 
            this.установитьToolStripMenuItem.Name = "установитьToolStripMenuItem";
            this.установитьToolStripMenuItem.Size = new System.Drawing.Size(136, 22);
            this.установитьToolStripMenuItem.Text = "Установить";
            this.установитьToolStripMenuItem.Click += new System.EventHandler(this.установитьToolStripMenuItem_Click);
            // 
            // снятьToolStripMenuItem
            // 
            this.снятьToolStripMenuItem.Name = "снятьToolStripMenuItem";
            this.снятьToolStripMenuItem.Size = new System.Drawing.Size(136, 22);
            this.снятьToolStripMenuItem.Text = "Снять";
            this.снятьToolStripMenuItem.Click += new System.EventHandler(this.снятьToolStripMenuItem_Click);
            // 
            // импортToolStripMenuItem
            // 
            this.импортToolStripMenuItem.Name = "импортToolStripMenuItem";
            this.импортToolStripMenuItem.Size = new System.Drawing.Size(184, 22);
            this.импортToolStripMenuItem.Text = "Импорт";
            this.импортToolStripMenuItem.Click += new System.EventHandler(this.импортToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(24, 21);
            this.toolStripMenuItem1.Text = "|";
            // 
            // добавитьФайлToolStripMenuItem
            // 
            this.добавитьФайлToolStripMenuItem.Name = "добавитьФайлToolStripMenuItem";
            this.добавитьФайлToolStripMenuItem.Size = new System.Drawing.Size(101, 21);
            this.добавитьФайлToolStripMenuItem.Text = "Добавить поле";
            this.добавитьФайлToolStripMenuItem.Click += new System.EventHandler(this.добавитьФайлToolStripMenuItem_Click);
            // 
            // удалитьToolStripMenuItem
            // 
            this.удалитьToolStripMenuItem.Name = "удалитьToolStripMenuItem";
            this.удалитьToolStripMenuItem.Size = new System.Drawing.Size(63, 21);
            this.удалитьToolStripMenuItem.Text = "Удалить";
            this.удалитьToolStripMenuItem.Click += new System.EventHandler(this.удалитьToolStripMenuItem_Click);
            // 
            // CompareFileBtn
            // 
            this.CompareFileBtn.Name = "CompareFileBtn";
            this.CompareFileBtn.Size = new System.Drawing.Size(97, 21);
            this.CompareFileBtn.Text = "Собрать файл";
            this.CompareFileBtn.Visible = false;
            this.CompareFileBtn.Click += new System.EventHandler(this.CompareFileBtn_Click);
            // 
            // добавитьВФайлToolStripMenuItem
            // 
            this.добавитьВФайлToolStripMenuItem.Name = "добавитьВФайлToolStripMenuItem";
            this.добавитьВФайлToolStripMenuItem.Size = new System.Drawing.Size(112, 21);
            this.добавитьВФайлToolStripMenuItem.Text = "Добавить в файл";
            this.добавитьВФайлToolStripMenuItem.Visible = false;
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 25);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(777, 251);
            this.panel1.TabIndex = 1;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripProgressBar1,
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel2});
            this.statusStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.statusStrip1.Location = new System.Drawing.Point(0, 276);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(777, 24);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripProgressBar1
            // 
            this.toolStripProgressBar1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.toolStripProgressBar1.Name = "toolStripProgressBar1";
            this.toolStripProgressBar1.Size = new System.Drawing.Size(100, 18);
            this.toolStripProgressBar1.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.toolStripStatusLabel1.BorderStyle = System.Windows.Forms.Border3DStyle.Sunken;
            this.toolStripStatusLabel1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(47, 19);
            this.toolStripStatusLabel1.Text = "Статус";
            this.toolStripStatusLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(101, 19);
            this.toolStripStatusLabel2.Text = "Текущий режим:";
            // 
            // ConvertFileData
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(777, 300);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "ConvertFileData";
            this.Text = "Компоновка файла параметра";
            this.Load += new System.EventHandler(this.ConvertFileData_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem CompareFileBtn;
        private System.Windows.Forms.ToolStripMenuItem добавитьФайлToolStripMenuItem;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStripMenuItem удалитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem добавитьВФайлToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem файлToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem новыйФайлToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem добавитьКФайлуToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem флажокToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem установитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem снятьToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripProgressBar toolStripProgressBar1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripMenuItem режимButton;
        private System.Windows.Forms.ToolStripMenuItem rFullFile;
        private System.Windows.Forms.ToolStripMenuItem rOR;
        private System.Windows.Forms.ToolStripMenuItem импортToolStripMenuItem;
    }
}