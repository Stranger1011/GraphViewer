using Ionic.Zip;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace Gyro2
{
    public partial class ReportEdit : Form
    {
        Reports rv = null;
        /// <summary>
        /// Кол-во приложений
        /// </summary>
        int countPics = -1;
        /// <summary>
        /// Путь к архиву для добавления
        /// </summary>
        string pathRar = "";


        public ReportEdit(Reports _rv)
        {
            InitializeComponent();
            rv = _rv;
        }

        private void ReportEdit_Load(object sender, EventArgs e)
        {
            var doc = new XmlDocument();
            doc.Load(rv.pathReport + "reports.xml");

            XmlNodeList list = doc.GetElementsByTagName("Report" + (rv.dataGridView1.SelectedRows[0].Index + 1).ToString());


            label6.Text = "№" + list[0].ChildNodes[0].InnerText;
            dateTime.Value = DateTime.ParseExact(list[0].ChildNodes[1].InnerText, "dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            tbRegim.Text = list[0].ChildNodes[2].InnerText;
            rtbAbout.Text = list[0].ChildNodes[3].InnerText;

            string[] pics = list[0].ChildNodes[4].InnerText.Split('|');

            for (int i = 0; i < pics.Length; i++)
                lbFiles.Items.Add(pics[i]);

            pathRar = list[0].ChildNodes[7].InnerText;


            doc.Save(rv.pathReport + "reports.xml");

            /*
            list[0].ChildNodes[2].InnerText = "ASDASD";

            doc.Save(rv.pathReport + "reports.xml");*/
        }

        private void bAddPrintFile_Click(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = Properties.Settings.Default.PathSave;

            if (openFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                lbFiles.Items.AddRange(openFileDialog1.FileNames);
            }
        }

        private void bDelPrintFile_Click(object sender, EventArgs e)
        {
            if (lbFiles.SelectedIndex != -1)
            {
                lbFiles.Items.RemoveAt(lbFiles.SelectedIndex);
            }
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /////Редактирвоание файла xml
            var doc = new XmlDocument();
            doc.Load(rv.pathReport + "reports.xml");

            XmlNodeList list = doc.GetElementsByTagName("Report" + (rv.dataGridView1.SelectedRows[0].Index + 1).ToString());

            list[0].ChildNodes[1].InnerText = dateTime.Value.ToShortDateString() + " " + dateTime.Value.ToLongTimeString();
            list[0].ChildNodes[2].InnerText = tbRegim.Text;
            list[0].ChildNodes[3].InnerText = rtbAbout.Text;

            string pics = "";
            for (int i = 0; i < lbFiles.Items.Count; i++)
            {
                pics += lbFiles.Items[i].ToString();
                if (i != lbFiles.Items.Count - 1) pics += "|";

            }

            list[0].ChildNodes[4].InnerText = pics;

            doc.Save(rv.pathReport + "reports.xml");
            ////////////////////////////////////////

            /////Корректировака файла ZIP
            /*
            
            ZipFile zf = new ZipFile();
            zf.Name = pathRar;
            zf.AlternateEncodingUsage = ZipOption.Always;
            zf.AlternateEncoding = Encoding.GetEncoding(866);

            

            zf.AddItem(parent.catalogSave + "\\Отчет№" + textBox1.Text + ".xlsx", "");

            for (int i = 0; i < listBox5.Items.Count; i++)
            {
                zf.AddItem(listBox5.Items[i].ToString(), "");
                // this.Invoke(new ThreadStart(delegate { lf.progressBar1.Value++; lf.label1.Text = "Упаковано файлов " + (i + 1).ToString() + " из " + lf.progressBar1.Maximum; }));                            
            }
            zf.Save();
            */
            ///////////////////
        }
    }
}
