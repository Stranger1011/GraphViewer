using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using System.Diagnostics;
using System.IO;
using Krypton.Toolkit;

namespace Gyro2
{
    public partial class LogViewer : KryptonForm
    {
        DateTime dt;
        public string catalog;//@"\\srv-share3\\Sector-222";

        public LogViewer()
        {
            InitializeComponent();
        }

        public void RefreshLog()
        {
            try
            {
                dataGridView1.Rows.Clear();

                FileStream fs = new FileStream(Properties.Settings.Default.PathServer + @"\\log.txt", FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);

                rtbInfo.Text = "";
                rtbWarn.Text = "";
                rtbErr.Text = "";
                string[] s = null;
                while (!sr.EndOfStream)
                {
                    // SearchName(sr.ReadLine());
                    s = sr.ReadToEnd().Split(new string[] { "\n" }, StringSplitOptions.None);
                }

                if (s != null)
                {
                    string[] res = new string[5];
                    Color col = Color.Black;
                    for (int i = 0; i < s.Length; i++)
                    {
                        if (s[i] != "")
                            if (s[i][0] == '[')
                            {
                                int ind = s[i].IndexOf("]");
                                string ch = s[i].Substring(1, ind - 1);
                                //Определяем тип сообщения
                                switch (ch)
                                {
                                    case "Info": res[0] = "Инфо";
                                        col = Color.Blue;
                                        break;
                                    case "Warn": res[0] = "Внимание";
                                        col = Color.Yellow;
                                        break;
                                    case "Err": res[0] = "Ошибка";
                                        col = Color.Red;
                                        break;
                                }

                                //Дата время
                                res[1] = s[i].Substring(ind + 2, 19).Split(' ')[0];
                                res[2] = s[i].Substring(ind + 2, 19).Split(' ')[1];
                                ind = s[i].IndexOf("]", 20);
                                int ind2 = s[i].IndexOf(":", ind);
                                res[3] = s[i].Substring(ind + 1, ind2 - ind - 1);
                                res[4] = s[i].Substring(ind2 + 2, s[i].Length - ind2 - 2);

                                int k = 0;
                                if (s[i + k] != "")
                                    while (s[i + k][0] != '[')
                                    {

                                        res[4] += "\n" + s[i + k];
                                        k++;

                                    }

                                i += k;
                                dataGridView1.Rows.Add();
                                dataGridView1[0, dataGridView1.RowCount - 1].Value = res[0];
                                dataGridView1[0, dataGridView1.RowCount - 1].Style.ForeColor = col;
                                dataGridView1[1, dataGridView1.RowCount - 1].Value = res[1];
                                dataGridView1[2, dataGridView1.RowCount - 1].Value = res[2];
                                dataGridView1[3, dataGridView1.RowCount - 1].Value = res[4];
                                dataGridView1[4, dataGridView1.RowCount - 1].Value = res[3];
                            }

                    }
                }
                else
                    dataGridView1.Rows.Clear();

                richTextBox1.Text = sr.ReadToEnd();
                sr.Close();
            }
            catch (Exception ex) { }


            /*FileStream fs = new FileStream(Properties.Settings.Default.PathServer + @"\\log.txt", FileMode.Open, FileAccess.Read);
            StreamReader sr = new StreamReader(fs);

            rtbInfo.Text = "";
            rtbWarn.Text = "";
            rtbErr.Text = "";

            while (!sr.EndOfStream)
            {
                SearchName(sr.ReadLine());
            }


            richTextBox1.Text = sr.ReadToEnd();
            sr.Close();*/
        }

        private void SearchName(string text)
        {
            try
            {
                int ind = text.IndexOf("]");
                bool inf = false, err = false, war = false;
                string ch = text.Substring(1, ind - 1);
                switch (ch)
                {
                    case "Info":
                        rtbInfo.Text += text + "\n";
                        inf = true;
                        err = false;
                        war = false;

                        break;
                    case "Warn":
                        rtbWarn.Text += text + "\n";
                        inf = false;
                        err = false;
                        war = true;
                        break;
                    case "Err":
                        rtbErr.Text += text + "\n";
                        inf = false;
                        err = true;
                        war = false;
                        break;
                    default:
                        if (inf) rtbInfo.Text += text + "\n";
                        else if (war) rtbWarn.Text += text + "\n";
                        else if (err) rtbErr.Text += text + "\n";
                        break;
                }
            }
            catch (Exception ex) { }
        }


        private void LogViewer_Load(object sender, EventArgs e)
        {

            RefreshLog();
        }

        private void LogViewer_FormClosing(object sender, FormClosingEventArgs e)
        {
            /*Properties.Settings.Default.LogText = richTextBox1.Text;
            Properties.Settings.Default.Save();*/
        }

        private void RefreshLogBtn_Click(object sender, EventArgs e)
        {
            RefreshLog();
        }

        private void ClearLogBtn_Click(object sender, EventArgs e)
        {
            File.Delete(Properties.Settings.Default.PathServer + @"\\log.txt");
            //File.Create(catalog + @"\\log.txt");
            FileStream fs = new FileStream(Properties.Settings.Default.PathServer + @"\\log.txt", FileMode.Create, FileAccess.ReadWrite);
            StreamReader sr = new StreamReader(fs);            
            sr.Close();

            RefreshLog();
            //File.Create(catalog + @"\\log.txt",1, FileOptions.Asynchronous);
            
        }

        void ClearRichColor()
        {
            richTextBox1.SelectAll();
            richTextBox1.SelectionBackColor = Color.White;
        }

        private void toolStripTextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ClearRichColor();
                string find = toolStripTextBox1.Text;
                
                    if (richTextBox1.Text.Contains(find) && find != "")
                    {
                        int i = 0;
                        while (i <= richTextBox1.Text.Length - find.Length)
                        {
                            i = richTextBox1.Text.IndexOf(find, i);
                            if (i < 0) break;
                            richTextBox1.SelectionStart = i;
                            richTextBox1.SelectionLength = find.Length;
                            richTextBox1.SelectionBackColor = Color.Green;
                            i += find.Length;
                        }
                    }
                    else
                        MessageBox.Show("Совпадений не обнаружено");
            }
        }

        private void dataGridView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            MessageBox.Show(String.Format("{0} {1}\n{2}\n{3}", dataGridView1[1, dataGridView1.SelectedRows[0].Index].Value,
               dataGridView1[2, dataGridView1.SelectedRows[0].Index].Value,
               dataGridView1[4, dataGridView1.SelectedRows[0].Index].Value,
               dataGridView1[3, dataGridView1.SelectedRows[0].Index].Value));
        }


        
    }
}
