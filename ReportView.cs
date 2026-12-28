using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Globalization;
using OxyPlot.WindowsForms;
using System.Runtime.InteropServices;
using System.Drawing.Printing;
using System.Diagnostics;
using System.Xml;
using System.Xml.Linq;
using Ionic.Zip;

namespace Gyro2
{
    public partial class ReportView : Form
    {
        Form2 parent; Reports rep;
        /// <summary>
        /// Путь хранения отчетов
        /// </summary>
        public string pathReport = Properties.Settings.Default.PathServer + "\\Отчеты\\";
        /// <summary>
        /// Наименование созданного отчета
        /// </summary>
        string reportName = "";
        /// <summary>
        /// Кол-во отчетов в архиве
        /// </summary>
        int reports = 0;
        /// <summary>
        /// Путь к архиву отчета
        /// </summary>
        public string pathRAR = "";

        public ReportView(Form2 _f, Reports r)
        {
            InitializeComponent();
            parent = _f;
            rep = r;
        }

        private void ReportView_Load(object sender, EventArgs e)
        {
            //listBox1.Items.AddRange(parent.m.Series.Select(q=>q.Title).ToArray());
            //listBox2.Items.AddRange(parent.m.Annotations.Select(q => q.Tag).ToArray());
            //listBox4.Items.AddRange(parent.ReportGraph.Select(q => q.Key).ToArray());
            try
            {
                dataGridView2.Enabled = cbAddAnn.Checked;

                UpdateGraphGrid();

                dataGridView2.Rows.Clear();
                dataGridView2.RowCount = parent.AL.Count;
                for (int i = 0; i < parent.AL.Count; i++)
                {
                    dataGridView2[0, i].Value = (i + 1).ToString();
                    dataGridView2[2, i].Value = parent.AL[i].AnnText;
                    // dataGridView1[3, i].Value = "";
                    dataGridView2[3, i].Style.BackColor = parent.AL[i].StrokeColor.ToColor();
                    dataGridView2[4, i].Value = parent.AL[i].GraphName;
                    dataGridView2[5, i].Value = Math.Round(Convert.ToDouble(parent.AL[i].AnnX), 5);
                    dataGridView2[6, i].Value = Math.Round(Convert.ToDouble(parent.AL[i].AnnY), 5);
                    dataGridView2[7, i].Value = parent.AL[i].Index;
                    dataGridView2[8, i].Value = parent.AL[i].AnnType;
                }

                string s = "";
                if (parent.fullPathToFile != null)
                {
                    string[] _s = Path.GetFileNameWithoutExtension(parent.fullPathToFile).Split(' ');
                    DateTime dd1 = new DateTime(), dd2 = new DateTime();

                    for (int i = 0; i < _s.Length; i++)
                    {
                        if (DateTime.TryParseExact(_s[i], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dd1))
                            s = dd1.ToString().Split(' ')[0];
                        if (DateTime.TryParseExact(_s[i], "HH-mm-ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dd2))
                            s += " " + dd2.ToString().Split(' ')[1];
                    }
                }
                string name = "";
                name = s;

                if (parent.projectName != null && parent.projectName != "")
                    name += " (" + Path.GetFileNameWithoutExtension(parent.projectName) + ")";

                textBox2.Text = name;
                textBox3.Text = s;
                richTextBox1.Text = parent.aboutProjectText;
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); }
        }

        private void UpdateGraphGrid()
        {
            dataGridView1.Rows.Clear();
            dataGridView1.RowCount = parent.RC.Count;

            for (int i = 0; i < parent.RC.Count; i++)
            {
                dataGridView1[0, i].Value = (i + 1).ToString();
                dataGridView1[1, i].Value = parent.RC[i].Title;
                dataGridView1[2, i].Style.BackColor = parent.RC[i].color;
                dataGridView1[3, i].Value = GetAnnInGraph(parent.RC[i].Title);
                dataGridView1[4, i].Value = parent.RC[i].pointCount;
                dataGridView1[5, i].Value = Math.Round(parent.RC[i].MinX, 5) + " | " + Math.Round(parent.RC[i].MaxX, 5);
                dataGridView1[6, i].Value = Math.Round(parent.RC[i].MinY, 5) + " | " + Math.Round(parent.RC[i].MaxY, 5);
                dataGridView1[7, i].Value = Math.Round(parent.RC[i].MidY, 5);

                if (!listBox5.Items.Contains(parent.RC[i].filePath))
                    listBox5.Items.Add(parent.RC[i].filePath);
            }
        }
        Microsoft.Office.Interop.Excel.Application excel = null;
        private void сформироватьОтчетToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                excel = new Microsoft.Office.Interop.Excel.Application();
                int rowStart = 9, colStart = 1;

                excel.Workbooks.Add(Type.Missing);
                excel.Workbooks[1].Sheets[1].PageSetup.Orientation = Microsoft.Office.Interop.Excel.XlPageOrientation.xlLandscape;
                excel.Workbooks[1].Sheets[1].PageSetup.TopMargin = 0;
                excel.Workbooks[1].Sheets[1].PageSetup.BottomMargin = 0;
                excel.Workbooks[1].Sheets[1].PageSetup.LeftMargin = 0;
                excel.Workbooks[1].Sheets[1].PageSetup.RightMargin = 0;

                excel.Columns.ColumnWidth = 15;
                excel.Cells.HorizontalAlignment = Microsoft.Office.Interop.Excel.Constants.xlLeft;
                excel.Cells.VerticalAlignment = Microsoft.Office.Interop.Excel.Constants.xlTop;

                XmlWriter xmlWriter = XML_Create(textBox1.Text.Replace("-","_"));


                /*  xmlWriter.WriteEndElement();
                  xmlWriter.WriteEndDocument();
                  xmlWriter.Close();*/


                excel.Cells[1, 1] = "Отчет №:"; excel.Cells[1, 2] = textBox1.Text;
                xmlWriter.WriteStartElement("Report");
                {
                    xmlWriter.WriteStartElement("RepNumber");
                    xmlWriter.WriteElementString("Value", textBox1.Text);
                    xmlWriter.WriteElementString("RC", "1,2");
                    xmlWriter.WriteEndElement();
                }
                excel.Cells[2, 1] = "Наименование:"; excel.Cells[2, 2] = textBox2.Text;
                {
                    xmlWriter.WriteStartElement("RepName");
                    xmlWriter.WriteElementString("Value", textBox2.Text);
                    xmlWriter.WriteElementString("RC", "2,2");
                    xmlWriter.WriteEndElement();
                }
                excel.Cells[3, 1] = "Дата/Время:"; excel.Cells[3, 2] = textBox3.Text;
                {
                    xmlWriter.WriteStartElement("DateTime");
                    xmlWriter.WriteElementString("Value", textBox3.Text);
                    xmlWriter.WriteElementString("RC", "3,2");
                    xmlWriter.WriteEndElement();
                }
                excel.Cells[4, 1] = "Режим:"; excel.Cells[4, 2] = textBox4.Text;
                {
                    xmlWriter.WriteStartElement("Regim");
                    xmlWriter.WriteElementString("Value", textBox4.Text);
                    xmlWriter.WriteElementString("RC", "4,2");
                    xmlWriter.WriteEndElement();
                }
                excel.Cells[5, 1] = "Описание:"; excel.Cells[5, 2] = richTextBox1.Text;
                {
                    xmlWriter.WriteStartElement("About");
                    xmlWriter.WriteElementString("Value", textBox4.Text);
                    xmlWriter.WriteElementString("RC", "5,2");
                    xmlWriter.WriteEndElement();
                } xmlWriter.WriteEndElement();

                excel.Range[excel.Cells[5, 2], excel.Cells[5, 6]].MergeCells = true;
                excel.Cells[5, 2].RowHeight = 150;

                ////////////////////////////////////////////Таблица графиков
                excel.Cells[7, 1] = "Таблица графиков";
                /* if (parent.igt.IsDisposed)
                     parent.igt = new InfoGraphTable(parent);

                 parent.igt.UpdateGrid();*/

                excel.Cells[8, 1] = "Параметр";
                excel.Cells[8, 2] = "Рисунок"; excel.Cells[8, 2].ColumnWidth = 55;
                excel.Cells[8, 3] = "Цвет"; excel.Cells[8, 3].ColumnWidth = 5;
                excel.Cells[8, 4] = "X(от-до)"; excel.Cells[8, 4].ColumnWidth = 15;
                excel.Cells[8, 5] = "Yмин-Yмакс"; excel.Cells[8, 5].ColumnWidth = 17;
                excel.Cells[8, 6] = "Yср"; excel.Cells[8, 6].ColumnWidth = 12;
                excel.Cells[8, 7] = "Точки"; excel.Cells[8, 7].ColumnWidth = 8;
                excel.Cells[8, 8] = "Разм"; excel.Cells[8, 8].ColumnWidth = 5;
                excel.Cells[8, 9] = "Анн"; excel.Cells[8, 9].ColumnWidth = 4;


                excel.Range[excel.Cells[8, 1], excel.Cells[8, 9]].Interior.Color = Color.LightGray;


                int rows = 0;

                for (int i = 0; i < parent.RC.Count; i++)
                {
                    xmlWriter.WriteStartElement("Graphics_" + (i+1).ToString());
                    {
                        excel.Cells[i + rowStart, 1] = parent.RC[i].Title;
                        {
                            xmlWriter.WriteStartElement("Title");
                            xmlWriter.WriteElementString("Value", parent.RC[i].Title);
                            xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",1");
                            xmlWriter.WriteEndElement();
                        }
                        excel.Cells[i + rowStart, 2] = parent.RC[i].fileLink;
                        {
                            xmlWriter.WriteStartElement("FileLink");
                            xmlWriter.WriteElementString("Value", parent.RC[i].fileLink);
                            xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",2");
                            xmlWriter.WriteEndElement();
                        }
                        excel.Cells[i + rowStart, 3].Interior.Color = parent.RC[i].color;
                        {
                            xmlWriter.WriteStartElement("Color");
                            xmlWriter.WriteElementString("Value", parent.RC[i].color.Name);
                            xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",3");
                            xmlWriter.WriteEndElement();
                        }
                        excel.Cells[i + rowStart, 4] = Math.Round(parent.RC[i].MinX, 5) + " - " + Math.Round(parent.RC[i].MaxX, 5);
                        {
                            xmlWriter.WriteStartElement("XformTo");
                            xmlWriter.WriteElementString("Value", (Math.Round(parent.RC[i].MinX, 5) + " - " + Math.Round(parent.RC[i].MaxX, 5)).ToString());
                            xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",4");
                            xmlWriter.WriteEndElement();
                        }
                        excel.Cells[i + rowStart, 5] = Math.Round(parent.RC[i].MinY, 5) + " - " + Math.Round(parent.RC[i].MaxY, 5);
                        {
                            xmlWriter.WriteStartElement("YminMax");
                            xmlWriter.WriteElementString("Value", (Math.Round(parent.RC[i].MinY, 5) + " - " + Math.Round(parent.RC[i].MaxY, 5)).ToString());
                            xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",5");
                            xmlWriter.WriteEndElement();
                        }
                        excel.Cells[i + rowStart, 6] = Math.Round(parent.RC[i].MidY, 6);
                        {
                            xmlWriter.WriteStartElement("Ymid");
                            xmlWriter.WriteElementString("Value", Math.Round(parent.RC[i].MidY, 6).ToString());
                            xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",6");
                            xmlWriter.WriteEndElement();
                        }
                        excel.Cells[i + rowStart, 7] = parent.RC[i].pointCount;
                        {
                            xmlWriter.WriteStartElement("Points");
                            xmlWriter.WriteElementString("Value", parent.RC[i].pointCount.ToString());
                            xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",7");
                            xmlWriter.WriteEndElement();
                        }
                        excel.Cells[i + rowStart, 8] = parent.RC[i].unit;
                        {
                            xmlWriter.WriteStartElement("Unit");
                            xmlWriter.WriteElementString("Value", parent.RC[i].unit);
                            xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",8");
                            xmlWriter.WriteEndElement();
                        }
                        excel.Cells[i + rowStart, 9] = GetAnnInGraph(parent.RC[i].Title);
                        {
                            xmlWriter.WriteStartElement("AnnCount");
                            xmlWriter.WriteElementString("Value", GetAnnInGraph(parent.RC[i].Title).ToString());
                            xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",9");
                            xmlWriter.WriteEndElement();
                        }
                        rows = i;
                    } xmlWriter.WriteEndElement();
                }
                

                excel.Range[excel.Cells[8, 1], excel.Cells[rows + rowStart, 9]].Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;

                ////////////////////////////////////////////Таблица аннотаций
                if (cbAddAnn.Checked)
                {
                    rowStart = rows + rowStart + 2;
                    int rowsLine = rowStart;
                    excel.Cells[rowStart, 1] = "Таблица аннотаций";

                    rowStart++;

                    excel.Cells[rowStart, 1] = "Наименование";
                    excel.Cells[rowStart, 2] = "Рисунок";
                    excel.Cells[rowStart, 3] = "Цвет";
                    excel.Cells[rowStart, 4] = "График";
                    excel.Cells[rowStart, 5] = "Коорд X";
                    excel.Cells[rowStart, 6] = "Коорд Y";
                    excel.Cells[rowStart, 7] = "Индекс";
                    excel.Range[excel.Cells[rowStart, 8], excel.Cells[rowStart, 9]].MergeCells = true;
                    excel.Cells[rowStart, 8] = "Тип";


                    excel.Range[excel.Cells[rowStart, 1], excel.Cells[rowStart, 9]].Interior.Color = Color.LightGray;
                    rowStart++;
                    rows = 0;
                    /*excel.Cells[8, 1] = "Параметр";
                    excel.Cells[8, 2] = "Рисунок";          excel.Cells[8, 2].ColumnWidth = 55;
                    excel.Cells[8, 3] = "Цвет";             excel.Cells[8, 3].ColumnWidth = 5;
                    excel.Cells[8, 4] = "Анн";              excel.Cells[8, 4].ColumnWidth = 4;
                    excel.Cells[8, 5] = "Точки";            excel.Cells[8, 5].ColumnWidth = 8;
                    excel.Cells[8, 6] = "Разм";             excel.Cells[8, 6].ColumnWidth = 5;
                    excel.Cells[8, 7] = "X(от-до)";         excel.Cells[8, 7].ColumnWidth = 15;
                    excel.Cells[8, 8] = "Ymin-Ymax";        excel.Cells[8, 8].ColumnWidth = 17;
                    excel.Cells[8, 9] = "Ymid";             excel.Cells[8, 9].ColumnWidth = 12;*/
                    int[] x = new int[0];
                    for (int i = 0; i < dataGridView2.RowCount; i++)
                    {
                        if (dataGridView2[1, i].Value != null)
                            if ((bool)dataGridView2[1, i].Value)
                            { Array.Resize(ref x, x.Length + 1); x[x.Length - 1] = Convert.ToInt32(dataGridView2[0, i].Value) - 1; }
                    }


                    for (int i = 0; i < x.Length; i++)
                    {
                        if (dataGridView2[1, x[i]].Value != null)
                            if ((bool)dataGridView2[1, x[i]].Value)
                            {
                                xmlWriter.WriteStartElement("Annotation_" + (i + 1).ToString());
                                {
                                    excel.Cells[i + rowStart, 1] = parent.AL[x[i]].AnnText;
                                    {
                                        xmlWriter.WriteStartElement("AnnText");
                                        xmlWriter.WriteElementString("Value", parent.AL[x[i]].AnnText);
                                        xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",1");
                                        xmlWriter.WriteEndElement();
                                    }
                                    excel.Cells[i + rowStart, 2] = "";
                                    {
                                        xmlWriter.WriteStartElement("FileLink");
                                        xmlWriter.WriteElementString("Value", "");
                                        xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",2");
                                        xmlWriter.WriteEndElement();
                                    }
                                    excel.Cells[i + rowStart, 3].Interior.Color = parent.AL[x[i]].StrokeColor.ToColor();
                                    {
                                        xmlWriter.WriteStartElement("Color");
                                        xmlWriter.WriteElementString("Value", parent.AL[x[i]].StrokeColor.ToColor().Name);
                                        xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",3");
                                        xmlWriter.WriteEndElement();
                                    }
                                    excel.Cells[i + rowStart, 4] = parent.AL[x[i]].GraphName;
                                    {
                                        xmlWriter.WriteStartElement("GraphName");
                                        xmlWriter.WriteElementString("Value", parent.AL[x[i]].GraphName);
                                        xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",4");
                                        xmlWriter.WriteEndElement();
                                    }
                                    excel.Cells[i + rowStart, 5] = Math.Round(Convert.ToDouble(parent.AL[x[i]].AnnX), 5);
                                    {
                                        xmlWriter.WriteStartElement("X");
                                        xmlWriter.WriteElementString("Value", Math.Round(Convert.ToDouble(parent.AL[x[i]].AnnX), 5).ToString());
                                        xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",5");
                                        xmlWriter.WriteEndElement();
                                    }
                                    excel.Cells[i + rowStart, 6] = Math.Round(Convert.ToDouble(parent.AL[x[i]].AnnY), 5);
                                    {
                                        xmlWriter.WriteStartElement("Y");
                                        xmlWriter.WriteElementString("Value", Math.Round(Convert.ToDouble(parent.AL[x[i]].AnnY), 5).ToString());
                                        xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",6");
                                        xmlWriter.WriteEndElement();
                                    }
                                    excel.Cells[i + rowStart, 7] = parent.AL[x[i]].Index;
                                    {
                                        xmlWriter.WriteStartElement("Index");
                                        xmlWriter.WriteElementString("Value", parent.AL[x[i]].Index.ToString());
                                        xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",7");
                                        xmlWriter.WriteEndElement();
                                    }

                                    switch (parent.AL[x[i]].AnnType)
                                    {
                                        case "PointAnnotation": excel.Cells[i + rowStart, 8] = "Точка";
                                            {
                                                xmlWriter.WriteStartElement("Type");
                                                xmlWriter.WriteElementString("Value", "Точка");
                                                xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",8");
                                                xmlWriter.WriteEndElement();
                                            }
                                            break;
                                        case "LineAnnotation": excel.Cells[i + rowStart, 8] = "Линия";
                                            {
                                                xmlWriter.WriteStartElement("Type");
                                                xmlWriter.WriteElementString("Value", "Линия");
                                                xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",8");
                                                xmlWriter.WriteEndElement();
                                            }
                                            break;
                                        case "TextAnnotation": excel.Cells[i + rowStart, 8] = "Текст";
                                            {
                                                xmlWriter.WriteStartElement("Type");
                                                xmlWriter.WriteElementString("Value", "Текст");
                                                xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",8");
                                                xmlWriter.WriteEndElement();
                                            }
                                            break;
                                        case "RectangleAnnotation": excel.Cells[i + rowStart, 8] = "Область";
                                            {
                                                xmlWriter.WriteStartElement("Type");
                                                xmlWriter.WriteElementString("Value", "Область");
                                                xmlWriter.WriteElementString("RC", (i + rowStart).ToString() + ",8");
                                                xmlWriter.WriteEndElement();
                                            }
                                            break;
                                    }
                                    

                                    excel.Range[excel.Cells[i + rowStart, 8], excel.Cells[i + rowStart, 9]].MergeCells = true;
                                    rows = i;
                                } xmlWriter.WriteEndElement();
                            }
                    }

                    xmlWriter.WriteEndDocument();
                    xmlWriter.Close();

                    excel.Range[excel.Cells[rowsLine + 1, 1], excel.Cells[rows + rowStart, 9]].Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                    ////////////////////////////////Таблица аннотаций

                    ////////////////////////////////Вставка рисунков

                    //Path.GetFullPath(listBox5.Items[0].ToString())

                    double w = 800, h = 600;

                    excel.Workbooks[1].Sheets[2].Shapes.AddPicture(Path.GetFullPath(listBox5.Items[0].ToString()), Microsoft.Office.Core.MsoTriState.msoFalse,
                        Microsoft.Office.Core.MsoTriState.msoCTrue, 0, 0, w, h);

                    ////////////////////////////////Вставка рисунков
                }


                //excel.Visible = true;
                excel.DisplayAlerts = false;
                reportName = textBox1.Text;
                reports++;


                excel.Workbooks[1].SaveCopyAs(parent.catalogSave + "\\Отчет№" + textBox1.Text + ".xlsx");
                pathRAR = AddToRAR();
                XML_Regist();


            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); }
            finally
            {
                if (MessageBox.Show("Отчет успешно создан. Открыть для просмотра?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == System.Windows.Forms.DialogResult.Yes)
                {
                    excel = new Microsoft.Office.Interop.Excel.Application();
                    excel.Workbooks.Open(parent.catalogSave + "\\Отчет№" + textBox1.Text + ".xlsx", Type.Missing, true, Type.Missing, Type.Missing,
                        Type.Missing, Type.Missing, Type.Missing,
                        Type.Missing, Type.Missing, Type.Missing,
                        Type.Missing, Type.Missing, Type.Missing,
                        Type.Missing);
                    excel.Visible = true;
                }
            }

            //excel.SaveWorkspace(parent.catalogSave + "\\Отчет№" + textBox1.Text + ".xls");
            
        }

        /// <summary>
        /// Формирование XML файла в отчете с содержанием информации по 
        /// </summary>
        /// <param name="repNumber"></param>
        private XmlWriter XML_Create(string repNumber)//(IList<ReportClass> rc)
        {
            XmlWriter xmlWriter = XmlWriter.Create(pathReport + "test.xml");

            xmlWriter.WriteStartDocument();

            xmlWriter.WriteStartElement("Doc");            

            return xmlWriter;
        }


        /// <summary>
        /// Получение кол-ва привязанных к графику аннотаций
        /// </summary>
        /// <param name="graphName">Наименование графика</param>
        /// <returns>Кол-во привязанных аннотаций</returns>
        public int GetAnnInGraph(string graphName)
        {
            int result = 0;
            for (int i = 0; i < parent.AL.Count; i++)
            {
                if (parent.AL[i].GraphName == graphName)
                    result++;
            }
            return result;
        }

        private void bDelPrintFile_Click(object sender, EventArgs e)
        {
            if (listBox5.SelectedIndex != -1)
            {
                for (int i = dataGridView1.RowCount-1; i >=0 ; i--)
                {
                    if (listBox5.SelectedItem.ToString() == parent.RC[i].filePath)
                    {
                        //dataGridView1.Rows.RemoveAt(i);
                        parent.RC.RemoveAt(i);
                    }
                }

                listBox5.Items.RemoveAt(listBox5.SelectedIndex);

                UpdateGraphGrid();

            }
        }

        private void bAddPrintFile_Click(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = Path.GetDirectoryName(parent.projectName);

            if (openFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                listBox5.Items.AddRange(openFileDialog1.FileNames);
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView ch = sender as DataGridView;

            if (e.ColumnIndex == 1)
                ch[e.ColumnIndex, e.RowIndex].Value = (object)true;
        }

        private void ReportView_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (excel != null)
            {                
                excel.Quit();
                excel.DisplayAlerts = true;

                Marshal.FinalReleaseComObject(excel);
            }
            GC.GetTotalMemory(true);
            Dispose();
        }

      /*  string printGraph = ""; int pages = 0, curPage = 0;
        private void печатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                ProcessStartInfo info = null;
                Process p = null;
                if (File.Exists(parent.catalogSave + "\\Отчет№" + textBox1.Text + ".xlsx"))
                {
                    info = new ProcessStartInfo(parent.catalogSave + "\\Отчет№" + textBox1.Text + ".xlsx");
                    info.Verb = "print";
                    info.CreateNoWindow = true;
                    info.WindowStyle = ProcessWindowStyle.Hidden;

                    //Печать Excel
                    p = new Process();
                    p.StartInfo = info;
                    p.Start();
                    parent.Log(Form2.LogType.Sys, "Печать отчета:" + parent.catalogSave + "\\Отчет№" + textBox1.Text + ".xlsx");
                        p.Kill();

                    pages = listBox5.Items.Count;

                    if (printDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        PrintDocument Document = new PrintDocument();
                       
                                Document.PrintPage += new PrintPageEventHandler(Document_PrintPage);
                           
                                //if (printDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                                {
                                    Document.PrinterSettings = printDialog1.PrinterSettings;
                                    Document.PrinterSettings.PrintToFile = true;
                                    Document.Print();
                                    //Log(LogType.Sys, "Печать:" + printDialog1.PrinterSettings.PrinterName + " " + printDialog1.PrinterSettings.Copies.ToString() + " " + printDialog1.PrinterSettings.LandscapeAngle);
                                }
                        
                    }
                           
                }
                else
                {
                    MessageBox.Show("Отчет не найден. Возможно отчет не сформирован или перемещен в другую папку.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    parent.Log(Form2.LogType.Err, String.Format("Попытка печати несформированного отчета {0}.", parent.catalogSave + "\\Отчет№" + textBox1.Text + ".xlsx"));
                }
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); }

         
        }

        void Document_PrintPage(object sender, PrintPageEventArgs e)
        {
           // for (int i = 0; i < listBox5.Items.Count; i++)
            {
                if (File.Exists(listBox5.Items[curPage].ToString()))
                {
                    Image img = Image.FromStream(File.OpenRead(listBox5.Items[curPage].ToString()));
                    img.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    e.Graphics.DrawImage(img, 0, 0, 768, 1100);
                    curPage++;
                    if(curPage < pages)
                        e.HasMorePages = true;
                    else
                        e.HasMorePages = false;
                }
            }
        }*/

        private void cbAddAnn_CheckedChanged(object sender, EventArgs e)
        {
            dataGridView2.Enabled = cbAddAnn.Checked;
        }

        void XML_Regist()
        {
            if (File.Exists(pathReport + "reports.xml"))
            {
                XDocument x = XDocument.Load(pathReport + "reports.xml");

                reports = Convert.ToInt32(x.Element("Doc").Element("CountReports").Value);
                reports++;
                x.Element("Doc").Element("CountReports").Value = reports.ToString();
                //x.Element("CountReports").SetElementValue("CountReports", reports.ToString());

                string pictures = "";
                for (int i = 0; i < listBox5.Items.Count; i++)
                {
                    pictures += listBox5.Items[i].ToString();
                    if (i != listBox5.Items.Count - 1) pictures += "|";
                }

                XElement ex = new XElement("Report" + reports.ToString(),
                    new XElement("Number", reportName),
                    new XElement("DateTime", textBox3.Text),
                    new XElement("Regim", textBox4.Text),
                    new XElement("About", richTextBox1.Text),
                    new XElement("Pictures", pictures),
                    new XElement("GraphDataCount", dataGridView1.RowCount.ToString()),
                    new XElement("AnnDataCount", dataGridView2.RowCount.ToString()),
                    new XElement("PathRAR", pathRAR),
                    new XElement("User", parent.userName)
                    );

                x.Root.Add(ex);

                x.Save(pathReport + "reports.xml");

                rep.UpdateGrid();
            }
            else
            {
                XmlWriter xmlWriter = XmlWriter.Create(pathReport + "reports.xml");

                xmlWriter.WriteStartDocument();

                xmlWriter.WriteStartElement("Doc");
                xmlWriter.WriteElementString("CountReports", reports.ToString());

                xmlWriter.WriteStartElement("Report" + reports.ToString());
                {
                    xmlWriter.WriteElementString("Number", reportName);
                    xmlWriter.WriteElementString("DateTime", textBox3.Text);
                    xmlWriter.WriteElementString("Regim", textBox4.Text);
                    xmlWriter.WriteElementString("About", richTextBox1.Text);

                    string pictures = "";
                    for (int i = 0; i < listBox5.Items.Count; i++)
                    {
                        pictures += listBox5.Items[i].ToString();
                        if (i != listBox5.Items.Count - 1) pictures += "|";
                    }

                    xmlWriter.WriteElementString("Pictures", pictures);
                    xmlWriter.WriteElementString("GraphDataCount", dataGridView1.RowCount.ToString());
                    xmlWriter.WriteElementString("AnnDataCount", dataGridView2.RowCount.ToString());
                    xmlWriter.WriteElementString("PathRAR", pathRAR);
                    xmlWriter.WriteElementString("User", parent.userName);
                }

                xmlWriter.WriteEndElement();

                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndDocument();
                xmlWriter.Close();

                rep.UpdateGrid();
            }
            
        }

        /// <summary>
        /// Добавление файлов отчета в архив
        /// </summary>
        /// <returns>Путь к архиву</returns>
        string AddToRAR()
        {
            try
            {
                ZipFile zf = new ZipFile();
                string file = "Отчет№" + textBox1.Text + ".7z";
                zf.Name = pathReport + file;
                zf.AlternateEncodingUsage = ZipOption.Always;
                zf.AlternateEncoding = Encoding.GetEncoding(866);


                //this.Invoke(new ThreadStart(delegate { lf.progressBar1.Maximum = zipOpen.FileNames.Length; lf.progressBar1.Value = 0; }));

                zf.AddItem(parent.catalogSave + "\\Отчет№" + textBox1.Text + ".xlsx", "");

                for (int i = 0; i < listBox5.Items.Count; i++)
                {
                    zf.AddItem(listBox5.Items[i].ToString(), "");
                    // this.Invoke(new ThreadStart(delegate { lf.progressBar1.Value++; lf.label1.Text = "Упаковано файлов " + (i + 1).ToString() + " из " + lf.progressBar1.Maximum; }));                            
                }
                zf.Save();

                File.Delete(parent.catalogSave + "\\Отчет№" + textBox1.Text + ".xlsx");

                for (int i = 0; i < listBox5.Items.Count; i++)
                {
                    File.Delete(listBox5.Items[i].ToString());
                    // this.Invoke(new ThreadStart(delegate { lf.progressBar1.Value++; lf.label1.Text = "Упаковано файлов " + (i + 1).ToString() + " из " + lf.progressBar1.Maximum; }));                            
                }

                return zf.Name;
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); return ""; }
        }

    }
}
