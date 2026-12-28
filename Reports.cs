using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using System.IO;
using Ionic.Zip;
using System.Diagnostics;
using System.Drawing.Printing;
using System.Xml;

namespace Gyro2
{
    public partial class Reports : Form
    {
        Form2 parent; ReportView rv; ReportEdit re;


        /// <summary>
        /// Путь хранения отчетов
        /// </summary>
        public string pathReport = Properties.Settings.Default.PathServer + "\\Отчеты\\";
        /// <summary>
        /// Кол-во отчетов в архиве
        /// </summary>
        int reports = 0;
        /// <summary>
        /// Путь к архиву выбранного отчета в таблице
        /// </summary>
        string selectReportPath = "";
        /// <summary>
        /// Количество картинок в отчете
        /// </summary>
        string pictures = "";
        /// <summary>
        /// Путь к Excel отчету
        /// </summary>
        string xlsx = "";


        public Reports(Form2 _f)
        {
            InitializeComponent();
            parent = _f;
        }

        private void Reports_Load(object sender, EventArgs e)
        {
            rv = new ReportView(parent, this);
            re = new ReportEdit(this);
            UpdateGrid();
        }

        public void UpdateGrid()
        {
            try
            {
                if (File.Exists(pathReport + "reports.xml"))
                {
                    //rv = new ReportView(parent, this);

                    XDocument x = XDocument.Load(pathReport + "reports.xml");

                    reports = Convert.ToInt32(x.Element("Doc").Element("CountReports").Value);

                    dataGridView1.Rows.Clear();
                    dataGridView1.RowCount = reports;

                    for (int i = 0; i < reports; i++)
                    {
                        dataGridView1[0, i].Value = (i + 1).ToString();
                        dataGridView1[1, i].Value = x.Element("Doc").Element("Report" + (i + 1).ToString()).Element("Number").Value;
                        dataGridView1[2, i].Value = x.Element("Doc").Element("Report" + (i + 1).ToString()).Element("DateTime").Value;
                        dataGridView1[3, i].Value = x.Element("Doc").Element("Report" + (i + 1).ToString()).Element("Regim").Value;
                        dataGridView1[4, i].Value = x.Element("Doc").Element("Report" + (i + 1).ToString()).Element("Pictures").Value.Split('|').Length;
                        dataGridView1[5, i].Value = x.Element("Doc").Element("Report" + (i + 1).ToString()).Element("User").Value;
                    }

                    x.Save(pathReport + "reports.xml");
                }
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                XDocument x = XDocument.Load(pathReport + "reports.xml");

                string s = String.Format("[Описание]:\n{0}\n\n" +
                    "[Приложение]:\n", x.Element("Doc").Element("Report" + (dataGridView1.SelectedRows[0].Index + 1).ToString()).Element("About").Value);

                for (int i = 0; i < x.Element("Doc").Element("Report" + (dataGridView1.SelectedRows[0].Index + 1).ToString()).Element("Pictures").Value.Split('|').Length; i++)
                    s += Path.GetFileName(x.Element("Doc").Element("Report" + (dataGridView1.SelectedRows[0].Index + 1).ToString()).Element("Pictures").Value.Split('|')[i]) + "\n";

                richTextBox1.Text = s;

                selectReportPath = x.Element("Doc").Element("Report" + (dataGridView1.SelectedRows[0].Index + 1).ToString()).Element("PathRAR").Value;
                
                pictures = x.Element("Doc").Element("Report" + (dataGridView1.SelectedRows[0].Index + 1).ToString()).Element("Pictures").Value;

                x.Save(pathReport + "reports.xml");
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); }
        }

        private void просмотретьОтчетToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UnZipReport(true);
        }

        /// <summary>
        /// Распаковка отчета с открытием распакованой папки
        /// </summary>
        /// <param name="isShow">Показывать ли папку</param>
        /// <returns>Путь к распакованной папке</returns>
        private string UnZipReport(bool isShow)
        {
            ZipFile zf = new ZipFile();

            zf.AlternateEncodingUsage = ZipOption.Always;
            zf.AlternateEncoding = Encoding.GetEncoding(866);


            zf = ZipFile.Read(selectReportPath, new ReadOptions()
            {
                Encoding = Encoding.GetEncoding(866)
            });

            string p = parent.catalogTemp + "\\" + Path.GetFileNameWithoutExtension(selectReportPath);
            Directory.CreateDirectory(p);

            zf.ExtractAll(p, ExtractExistingFileAction.OverwriteSilently);

            if(isShow)  Process.Start(p);

            return p;
        }

        private void создатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (parent.projectName != null && parent.projectName != "")
            {
                if (rv.IsDisposed)
                    rv = new ReportView(parent, this);
                rv.Show();

                rv.textBox1.Text = DateTime.Now.Year.ToString() + "-" + (reports + 1).ToString();
            }
            else
                MessageBox.Show("Проект не открыт или не сохранен", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);            
        }

        string printGraph = ""; int pages = 0, curPage = 0;

        private void печатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                ProcessStartInfo info = null;
                Process p = null;

                string repPath = UnZipReport(false);//, xlsx = "";

                int countPNG = 0;
                for (int i = 0; i < Directory.GetFiles(repPath).Length; i++)
                {
                    if (Path.GetExtension(Directory.GetFiles(repPath)[i]) == ".xlsx")
                        xlsx = Directory.GetFiles(repPath)[i];

                    if (Path.GetExtension(Directory.GetFiles(repPath)[i]) == ".png")
                        countPNG++;
                }

                pictures = "";
                for (int i = 0; i < countPNG; i++)
                {
                    if (Path.GetExtension(Directory.GetFiles(repPath)[i]) == ".png")
                    {
                        pictures += Directory.GetFiles(repPath)[i];
                        if (i != countPNG - 1) pictures += "|";
                    }
                }

                if(xlsx != "" && xlsx != null)
                {
                    if (printDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        PrintDocument Document = new PrintDocument();

                        info = new ProcessStartInfo(xlsx);
                        info.Verb = "PrintTo";
                        info.CreateNoWindow = true;
                        info.WindowStyle = ProcessWindowStyle.Hidden;
                        info.Arguments = "\"" + printDialog1.PrinterSettings.PrinterName + "\"";
                        info.UseShellExecute = true;

                        //Печать Excel
                        p = new Process();
                        p.StartInfo = info;
                        p.Start();
                        parent.Log(Form2.LogType.Sys, "Печать отчета:" + info.FileName);
                        try { p.Kill(); }
                        catch (Exception ex) { }


                        if (pictures != "" && pictures != null)
                        {
                            pages = pictures.Split('|').Length;
                            Document.PrintPage += new PrintPageEventHandler(Document_PrintPage);
                            Document.PrinterSettings = printDialog1.PrinterSettings;
                            Document.PrinterSettings.PrintToFile = true;
                            Document.Print();
                        }
                        
                        
                        
                        
                    }

                    
                    
                    
                    
                    /*if (pictures != "" && pictures != null)
                    {
                        pages = pictures.Split('|').Length;

                        if (printDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                        {
                            PrintDocument Document = new PrintDocument();
                                
                            Document.PrintPage += new PrintPageEventHandler(Document_PrintPage);                                
                            Document.PrinterSettings = printDialog1.PrinterSettings;
                            Document.PrinterSettings.PrintToFile = true;
                            Document.Print();                                   
                        }
                    }*/
                  }
                    else
                        MessageBox.Show("Файл отчета не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); }
        }

        void Document_PrintPage(object sender, PrintPageEventArgs e)
        {            
            if (File.Exists(pictures.Split('|')[curPage]))
            {
                Image img = Image.FromStream(File.OpenRead(pictures.Split('|')[curPage]));
                img.RotateFlip(RotateFlipType.Rotate270FlipNone);
                e.Graphics.DrawImage(img, 0, 0, 768, 1100);
                curPage++;
                if(curPage < pages)
                    e.HasMorePages = true;
                else
                    e.HasMorePages = false;
                }
            
        }

        private void добавитьКОтчетуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (re.IsDisposed)
                re = new ReportEdit(this);

            re.Show(this);


            /*var doc = new XmlDocument();
            doc.Load(pathReport + "reports.xml");

            XmlNodeList list = doc.GetElementsByTagName("Report" + (dataGridView1.SelectedRows[0].Index + 1).ToString());

            list[0].ChildNodes[2].InnerText = "ASDASD";

            doc.Save(pathReport + "reports.xml");*/
            
        }

        


    }
}
