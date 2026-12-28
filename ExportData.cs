using Krypton.Toolkit;
using ScottAnnotation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace Gyro2.GraphViewer
{
    public partial class ExportData : KryptonForm
    {
        MainGraph f;
        MarkerText Marker1, Marker2;
        InformationWindow iw;

        int StartIndex = -1, EndIndex = -1;
        double StartX = -1, EndX = -1;
        public ExportData(MainGraph _f)
        {
            f = _f;
            InitializeComponent();
            iw = new InformationWindow(f);
        }

        private void cbFieldChoise_DropDown(object sender, EventArgs e)
        {
            KryptonComboBox cb = sender as KryptonComboBox;
            cb.Items.Clear();
            foreach (TreeNode t in f.TreeData.Nodes)
                cb.Items.Add(t.Text);
        }

        private void rbPointSelect_CheckedChanged(object sender, EventArgs e)
        {
            if (rbCurView.Checked)
            {
                cbMarker1.Enabled = false;
                cbMarker2.Enabled = false;
                tbIndex1.Enabled = false;
                tbIndex2.Enabled = false;

                if (ListAllParams.CheckedItems.Count > 0)
                {
                    StartIndex = GetNearestGraphPoint(f.ActualPlot.Axes.Bottom.Min, f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])], tbIndex1);
                    EndIndex = GetNearestGraphPoint(f.ActualPlot.Axes.Bottom.Max, f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])], tbIndex2);
                    lX.Text = String.Format("{0}\n{1}", f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])]._xs[Convert.ToInt32(tbIndex1.Text)],
                        f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])]._xs[Convert.ToInt32(tbIndex2.Text)]);

                }
            }

            if (rbMarker.Checked)
            {
                cbMarker1.Enabled = true;
                cbMarker2.Enabled = true;
                tbIndex1.Enabled = false;
                tbIndex2.Enabled = false;

                if (Marker1 != null && ListAllParams.CheckedItems.Count > 0)
                {                    
                    StartIndex = GetNearestGraphPoint(Marker1.X, f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])], tbIndex1);
                    lX.Text = String.Format("{0}", f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])]._xs[Convert.ToInt32(tbIndex1.Text)]);
                }
                if (Marker2 != null && ListAllParams.CheckedItems.Count > 0)
                {
                    EndIndex = GetNearestGraphPoint(Marker2.X, f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])], tbIndex2);
                    lX.Text = String.Format("{0}", f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])]._xs[Convert.ToInt32(tbIndex2.Text)]);                   
                }
                if (Marker1 != null && Marker2 != null && ListAllParams.CheckedItems.Count > 0)
                {
                    lX.Text = String.Format("{0}\n{1}", f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])]._xs[Convert.ToInt32(tbIndex1.Text)],
                        f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])]._xs[Convert.ToInt32(tbIndex2.Text)]);
                }
            }

            if (rbIndex.Checked)
            {
                cbMarker1.Enabled = false;
                cbMarker2.Enabled = false;
                tbIndex1.Enabled = true;
                tbIndex2.Enabled = true;
            }
        }

        private int GetNearestGraphPoint(double x, ScottSeries series, KryptonTextBox lab)
        {
            int ind = 0;

            double minD = double.PositiveInfinity;

            for (int i = 0; i < series._xs.Count; i++)
            {
                double del = Math.Abs(x - series._xs[i]);

                if (del < minD)
                {
                    minD = del;
                    ind = i;
                }
            }

            lab.Text = ind.ToString();
            return ind;
        }

        private void cbMarker_DropDown(object sender, EventArgs e)
        {
            KryptonComboBox cb = sender as KryptonComboBox;
            cb.Items.Clear();
            foreach (MarkerText t in f.ActualPlot.GetPlottables<MarkerText>())
            {
                cb.Items.Add(t.MarkerName);
            }
        }

        private void cbMarker1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFieldChoise.SelectedIndex != -1)
            {
                Marker1 = f.Plot.Multiplot.Subplots.GetPlots().ToList()[cbFieldChoise.SelectedIndex].GetPlottables<MarkerText>().ToList()[cbMarker1.SelectedIndex];

                if (ListAllParams.CheckedItems.Count > 0)
                {
                    StartIndex = GetNearestGraphPoint(Marker1.X, f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])], tbIndex1);

                    lX.Text = String.Format("{0}", f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])]._xs[Convert.ToInt32(tbIndex1.Text)]);
                }
            }
        }

        public class ListObject
        {
            public string Name { get; set; }
            public ScottSeries Series { get; set; }

            public override string ToString()
            {
                return Name;
            }
        }
        private void cbFieldChoise_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (f.graph[cbFieldChoise.SelectedIndex].Count > 0)
            {
                foreach (var t in f.graph[cbFieldChoise.SelectedIndex])
                {
                    ListObject obj = new ListObject() { Name = t.LegendText, Series = t };
                    ListAllParams.Items.Add(obj.ToString());

                }

                /* ListAllParams.DataSource = f.graph[cbFieldChoise.SelectedIndex].ToList();
                 ListAllParams.DisplayMember = "LegendText";*/
            }
        }

        private void cbMarker2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFieldChoise.SelectedIndex != -1)
            {
                Marker2 = f.Plot.Multiplot.Subplots.GetPlots().ToList()[cbFieldChoise.SelectedIndex].GetPlottables<MarkerText>().ToList()[cbMarker2.SelectedIndex];


                if (ListAllParams.CheckedItems.Count > 0)
                {
                    EndIndex = GetNearestGraphPoint(Marker2.X, f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])], tbIndex2);

                    if (Marker1 != null)
                        lX.Text = String.Format("{0}\n{1}", f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])]._xs[Convert.ToInt32(tbIndex1.Text)],
                            f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])]._xs[Convert.ToInt32(tbIndex2.Text)]);
                    else
                        lX.Text = String.Format("\n{1}", f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])]._xs[Convert.ToInt32(tbIndex2.Text)]);
                }
            }
        }

        private void Index_TextChanged(object sender, EventArgs e)
        {
            try
            {
                StartIndex = Convert.ToInt32(tbIndex1.Text);
                lX.Text = String.Format("{0}\n{1}", f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])]._xs[Convert.ToInt32(tbIndex1.Text)],
                        f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])]._xs[Convert.ToInt32(tbIndex2.Text)]);
            }
            catch (Exception ex) { }
        }
        private void Index2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EndIndex = Convert.ToInt32(tbIndex2.Text);
                lX.Text = String.Format("{0}\n{1}", f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])]._xs[Convert.ToInt32(tbIndex1.Text)],
                        f.graph[cbFieldChoise.SelectedIndex][ListAllParams.Items.IndexOf(ListAllParams.CheckedItems[0])]._xs[Convert.ToInt32(tbIndex2.Text)]);
            }
            catch (Exception ex) { }
        }

        private void ListAllParams_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            
            /*if (ListAllParams.CheckedItems.Count > 0 && e.NewValue == CheckState.Checked)
                kryptonPanel3.Enabled = true;
            else
                kryptonPanel3.Enabled = false;*/
        }

        private void ExportData_Load(object sender, EventArgs e)
        {
            foreach (KryptonContextMenuItems t in kryptonContextMenu1.Items.Where(q => q.GetType().Name == "KryptonContextMenuItems"))
                if (t.GetType().Name == "KryptonContextMenuItems")
                {

                    foreach (KryptonContextMenuItem t1 in t.Items)
                        ((KryptonContextMenuItem)t1).Click += ExportFile;
                }
        }

        public class MyObject
        {
            public double X { get; set; }
            public double Y { get; set; }
            public string Name { get; set; }
        }

        public void ExportFile(object sender, EventArgs e)
        {
            KryptonContextMenuItem item = sender as KryptonContextMenuItem;
            if (ListAllParams.CheckedIndices.Count <= 0)
                iw.ErrorInformation("Внимание", "Проверьте корректность выбора данных", false);
            else if (StartIndex < 0 && EndIndex <= 0)
                iw.ErrorInformation("Внимание", "Неверно указан диапазон экспортируемых параметров", false);
            else
            {
                
                switch (item.Tag.ToString())
                {
                    case "В Excel":

                        using (SaveFileDialog s = new SaveFileDialog())
                        {
                            s.Filter = "Excel2003|*.xls|Excel|*.xlsx";
                            if (s.ShowDialog() == DialogResult.OK)
                            {
                                ExportToXLS(s.FileName);
                            }
                        }
                        break;
                    case "В текстовый формат":
                        using (SaveFileDialog s = new SaveFileDialog())
                        {
                            s.Filter = "CSV файл|*.csv|Текстовый файл|*.txt|DAT файл|*.dat";
                            if (s.ShowDialog() == DialogResult.OK)
                            {
                                ExportToTxt(s.FileName);
                            }
                        }
                        break;
                }
            }
        }

        Excel.Application excelApp = new Excel.Application();
        public void ExportToXLS(string fileName)
        {
            try
            {
                progressBar1.Minimum = 0;
                progressBar1.Maximum = 100;
                progressBar1.Value = 0;
                
                excelApp.Visible = false;

                Excel.Workbook book = excelApp.Workbooks.Add();
                Excel.Worksheet sheet = book.ActiveSheet;

                sheet.Cells[1, 1] = "time";
                ScottSeries ser = f.graph[cbFieldChoise.SelectedIndex][(int)ListAllParams.CheckedIndices[0]];
                for (int i = 0; i < ListAllParams.CheckedIndices.Count; i++)
                {
                    sheet.Cells[1, i + 2] = ListAllParams.Items[(int)ListAllParams.CheckedIndices[i]];
                }

                double prec = 0;
                object[,] array = new object[EndIndex - StartIndex + 1, ListAllParams.CheckedIndices.Count + 1];

                for (int i = StartIndex; i <= EndIndex; i++)
                {
                    List<double> row = new List<double>();

                    //sheet.Cells[i - StartIndex + 2, 1] = ser._xs[i];
                    array[i - StartIndex, 0] = ser._xs[i];
                    for (int k = 0; k < ListAllParams.CheckedIndices.Count; k++)
                    {
                        array[i - StartIndex, k+1] = f.graph[cbFieldChoise.SelectedIndex][(int)ListAllParams.CheckedIndices[k]]._ys[i];
                        //sheet.Cells[i - StartIndex + 2, k + 2] = f.graph[cbFieldChoise.SelectedIndex][(int)ListAllParams.CheckedIndices[k]]._ys[i];
                    }

                    //prec = (double)((double)i / (double)EndIndex * 100);
                    if (i % 100 == 0)
                        progressBar1.Value = (int)((double)i / (double)EndIndex * 100);
                }

                sheet.Range["A2"].Resize[EndIndex - StartIndex + 1, ListAllParams.CheckedIndices.Count + 1].Value = array;

                book.SaveAs(fileName);
                book.Close();
                excelApp.Quit();
                iw.CommonInformation("Экспорт в XLS", $"Данные успешно экспортированы в файл {fileName}", "Открыть файл", fileName, true);
            }
            catch (Exception ex) { iw.ErrorInformation("Ошибка при экспорте в XLS", ex.ToString(),true); }
        }

        private void ExportData_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (excelApp != null)
            {
                excelApp.Quit();
                excelApp.DisplayAlerts = true;

                Marshal.FinalReleaseComObject(excelApp);
            }
            GC.GetTotalMemory(true);
            Dispose();
        }

        /// <summary>
        /// Экспорт в TXT файл
        /// </summary>
        /// <param name="fileName"></param>
        public void ExportToTxt(string fileName)
        {
            if (ListAllParams.CheckedItems.Count > 0 && StartIndex >= 0 && EndIndex > 0)
            {
                using (var writer = new StreamWriter(fileName))
                {
                    try
                    {
                        int maxLenght = -1;
                        ScottSeries ser = null;
                        string s = "time";
                        for (int i = 0; i < ListAllParams.CheckedIndices.Count; i++)

                        //foreach (ScottSeries t in f.graph[cbFieldChoise.SelectedIndex].ToList())
                        {
                            s += " " + ListAllParams.Items[(int)ListAllParams.CheckedIndices[i]];

                            if (maxLenght < f.graph[cbFieldChoise.SelectedIndex][(int)ListAllParams.CheckedIndices[i]]._xs.Count)
                            {
                                maxLenght = f.graph[cbFieldChoise.SelectedIndex][(int)ListAllParams.CheckedIndices[i]]._xs.Count;
                                ser = f.graph[cbFieldChoise.SelectedIndex][(int)ListAllParams.CheckedIndices[i]];
                            }
                        }

                        writer.WriteLine(s);

                        for (int i = StartIndex; i <= EndIndex; i++)
                        {
                            List<double> row = new List<double>();
                            row.Add(ser._xs[i]);
                            for (int k = 0; k < ListAllParams.CheckedIndices.Count; k++)
                            {
                                row.Add(f.graph[cbFieldChoise.SelectedIndex][(int)ListAllParams.CheckedIndices[k]]._ys[i]);
                            }

                            //lines.Add(string.Join(" ", row.Select(q=>q)));
                            writer.WriteLine(string.Join(" ", row.Select(q => q.ToString(CultureInfo.InvariantCulture))));

                            if (i % 100 == 0)
                                progressBar1.Value = (int)((double)i / (double)EndIndex * 100);
                        }

                        iw.CommonInformation("Экспорт в TXT", $"Данные успешно экспортированы в файл {fileName}", "Открыть файл", fileName, true);
                    }
                    catch (Exception ex) { iw.ErrorInformation("Ошибка при экспорте в TXT", ex.ToString(), true); }
                }
            }
        }

        private void cbSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (ListAllParams.Items.Count > 0)
            {
                for (int i = 0; i < ListAllParams.Items.Count; i++)
                    ListAllParams.SetItemChecked(i, cbSelectAll.Checked);
            }
        }

        private void CheckTextBox(object sender, KeyPressEventArgs e)
        {
            KryptonTextBox t = sender as KryptonTextBox;

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                return;
            }            
        }





    }
}
