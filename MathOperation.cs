using Krypton.Toolkit;
using ScottAnnotation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NCalc;
using NCalc.Domain;
using Jace;
using Jace.Operations;
using System.Globalization;
using static SkiaSharp.HarfBuzz.SKShaper;
using ScottPlot;
using System.Text.RegularExpressions;
using ScintillaNET;
using Krypton.Ribbon;
using System.Diagnostics;
using System.IO;

namespace Gyro2.GraphViewer
{
    public partial class MathOperation : KryptonForm
    {
        MainGraph f;

        MarkerText Marker1, Marker2;
        ScottSeries Series, SeriesB, ResultSeries;

        List<double> newX = new List<double>();
        List<double> newY = new List<double>();

        Dictionary<string, List<double>> param = new Dictionary<string, List<double>>();
        Dictionary<string, List<object>> param1 = new Dictionary<string, List<object>>();

        int StartIndex = -1, EndIndex = -1;
        double StartX = -1, EndX = -1;
        public MathOperation(MainGraph _f)
        {
            f = _f;
            InitializeComponent();
                        
            /*foreach (KryptonContextMenuItems t in kryptonContextMenu1.Items.Where(q => q.GetType().Name == "KryptonContextMenuItems"))
                if (t.GetType().Name == "KryptonContextMenuItems")
                {

                    foreach (KryptonContextMenuItem t1 in t.Items)
                        ((KryptonContextMenuItem)t1).StateNormal.
                }*/
            // list1.Zip(list2, (a,b) => a + b).ToList()
        }

        private void rbOperation_CheckedChanged(object sender, EventArgs e)
        {
            /*if (rbOperation1.Checked)
            {
                kryptonGroupBox2.Enabled = false;
                tbOperation2.Enabled = false;

                cbOperation1.Enabled = true;
                tbOperation1.Enabled = true;
            }

            if (rbOperation2.Checked)
            {
                cbOperation1.Enabled = false;
                tbOperation1.Enabled = false;

                tbOperation2.Enabled = true;
                kryptonGroupBox2.Enabled = true;
            }*/
        }

        private void rbPointSelect_CheckedChanged(object sender, EventArgs e)
        {
            if (rbCurView.Checked)
            {
                cbMarker1.Enabled = false;
                cbMarker2.Enabled = false;
                tbIndex1.Enabled = false;
                tbIndex2.Enabled = false;

                if (Series != null)
                {
                    StartIndex = GetNearestGraphPoint(f.ActualPlot.Axes.Bottom.Min, Series, tbIndex1);
                    EndIndex = GetNearestGraphPoint(f.ActualPlot.Axes.Bottom.Max, Series, tbIndex2);

                    lX.Text = String.Format("{0}", f.graph[cbFields.SelectedIndex][cbGraph.SelectedIndex]._xs[Convert.ToInt32(tbIndex1.Text)]);
                    lXX.Text = String.Format("{0}", f.graph[cbFields.SelectedIndex][cbGraph.SelectedIndex]._xs[Convert.ToInt32(tbIndex2.Text)]);
                }
            }

            if (rbMarker.Checked)
            {
                cbMarker1.Enabled = true;
                cbMarker2.Enabled = true;
                tbIndex1.Enabled = false;
                tbIndex2.Enabled = false;

                if (Marker1 != null)
                {
                    StartIndex = GetNearestGraphPoint(Marker1.X, Series, tbIndex1);
                    lX.Text = String.Format("{0}", f.graph[cbFields.SelectedIndex][cbGraph.SelectedIndex]._xs[Convert.ToInt32(tbIndex1.Text)]);
                }
                if (Marker2 != null)
                {
                    EndIndex = GetNearestGraphPoint(Marker2.X, Series, tbIndex2);
                    lXX.Text = String.Format("{0}",f.graph[cbFields.SelectedIndex][cbGraph.SelectedIndex]._xs[Convert.ToInt32(tbIndex2.Text)]);
                }
                if (Marker1 != null && Marker2 != null && Series != null)
                {
                    lX.Text = String.Format("{0}", f.graph[cbFields.SelectedIndex][cbGraph.SelectedIndex]._xs[Convert.ToInt32(tbIndex1.Text)]);
                    lXX.Text = String.Format("{0}", f.graph[cbFields.SelectedIndex][cbGraph.SelectedIndex]._xs[Convert.ToInt32(tbIndex2.Text)]);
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

        private void MathOperation_Load(object sender, EventArgs e)
        {
            //rbOperation1.Checked = true;
            //rbCurView.Checked = true;
            rbIndex.Enabled = false;
            rbMarker.Enabled = false;
            tbGraphName.Enabled = isCalculate;
            bAddGraph.Enabled = isCalculate;
            //dgv.RowCount = 0;


            tbOperation2.Margins[0].Width = 30;
            tbOperation2.Margins[0].Type = ScintillaNET.MarginType.Number;
            tbOperation2.Margins[0].Mask = 0;
            tbOperation2.Margins[0].Sensitive = true;
            tbOperation2.Margins[0].Cursor = ScintillaNET.MarginCursor.Arrow;
           /* tbOperation2.Styles[Style.LineNumber].ForeColor = System.Drawing.Color.Black;
            tbOperation2.Styles[Style.LineNumber].Bold = false;*/

            tbOperation2.Styles[16].ForeColor = System.Drawing.Color.Green;
            tbOperation2.Styles[16].Bold = true;
            tbOperation2.Styles[16].Italic = true;
            tbOperation2.Styles[32].ForeColor = System.Drawing.Color.Blue;
            tbOperation2.Styles[32].Bold = true;

            
        }

        private string ExtractLastWord(string text)
        {
            for (int i = text.Length - 1; i >= 0; i--)
            {
                char c = text[i];
                if (!char.IsLetterOrDigit(c) && c != '_')
                    return text.Substring(i + 1);
            }
            return text;
        }

        private string[] keywordlist = { "sin", "cos" };

        private void ShowAutoCompleteList(string partialWord)
        {
            var matches = keywordlist
                .Where(word => word.StartsWith(partialWord, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (matches.Count > 0)
            {
                string autoCompleteList = string.Join(" ", matches);
                tbOperation2.AutoCSeparator = ' ';
                tbOperation2.AutoCShow(2, autoCompleteList);
            }
            else
                tbOperation2.AutoCCancel();
        }


        private void HighlightPattern(string text, string pattern, int line, int style)
        {
            try
            {
                var matches = Regex.Matches(text, pattern);

                foreach (Match match in matches)
                {
                    int startPos = tbOperation2.Lines[line].Position + match.Index;
                    tbOperation2.StartStyling(startPos);
                    tbOperation2.SetStyling(match.Length, style);
                }
            }
            catch (Exception)
            {
            }
            
        }

        private void HighlightLine(int line)
        {
            string text = tbOperation2.Lines[line].Text;

            HighlightPattern(text, @"\b(sin|cos|tan|ln|log|sqrt|pow|round|floor|ceiling|abs|if|and|or|not|val|jump)\b", line, 32);
            HighlightPattern(text, @"\b(SIN|COS|TAN|LN|LOG|SQRT|POW|ROUND|FLOOR|CEILING|ABS|IF|AND|OR|NOT|VAL|JUMP)\b", line, 32);
            //HighlightPattern(text, @"+|-|/|*", line, 16);
        }

        private void scintilla1_TextChanged(object sender, EventArgs e)
        {
            int currentPos = tbOperation2.CurrentPosition;
            string textBeforeCursor = tbOperation2.Text.Substring(0, currentPos);
            string lasWord = ExtractLastWord(textBeforeCursor);

            if (lasWord.Length >= 1)
                ShowAutoCompleteList(lasWord);
            else
                tbOperation2.AutoCCancel();

            int firstLine = tbOperation2.FirstVisibleLine;
            int lastLine = firstLine + tbOperation2.LinesOnScreen;

            for (int line = firstLine; line <= lastLine; line++)
            {
                if (line < tbOperation2.Lines.Count)
                    HighlightLine(line);
            }
        }

        private void cbField_DropDown(object sender, EventArgs e)
        {
            KryptonRibbonGroupComboBox cb = sender as KryptonRibbonGroupComboBox;
            cb.Items.Clear();
            foreach (TreeNode t in f.TreeData.Nodes)
                cb.Items.Add(t.Text);
        }


        private void UpdateGraphComboBox(object sender, EventArgs e, int index)
        {

            KryptonRibbonGroupComboBox cb = sender as KryptonRibbonGroupComboBox;
            cb.Items.Clear();
            foreach (ScottSeries t in f.graph[index])
                cb.Items.Add(t.LegendText);

        }

        private void cbGraph_DropDown(object sender, EventArgs e)
        {
            UpdateGraphComboBox(sender, e, cbFields.SelectedIndex);
        }

        private ScottSeries UpdateGraphInfo(object sender, EventArgs e, int index)
        {
            KryptonRibbonGroupComboBox cb = sender as KryptonRibbonGroupComboBox;
            if (cb.SelectedIndex != -1)
            {
                ScottSeries s = f.graph[index][cb.SelectedIndex];

                return s;
            }
            return null;
        }
        private ScottSeries UpdateGraphInfo(object sender, EventArgs e, int index, KryptonLabel lab)
        {
            KryptonRibbonGroupComboBox cb = sender as KryptonRibbonGroupComboBox;
            if (cb.SelectedIndex != -1)
            {
                ScottSeries s = f.graph[index][cb.SelectedIndex];

                //double q1 = s._xs.Where(q => q == f.Plot.Multiplot.Subplots.GetPlots()[index].Axes.Bottom.Min).First();

                string info = "";
                info = String.Format("Массив:[{0}] ", s._xs.Count);
                if (s.Unit != null)
                    info += String.Format("Ед.изм.:{0}", s.Unit);
                lab.Text = info;

                return s;
            }
            else
            {
                lab.Text = "Инфо";
            }

            return null;
        }

        private void cbGraph_UpdateInfo(object sender, EventArgs e)
        {
            Series = UpdateGraphInfo(sender, e, cbFields.SelectedIndex);
        }

        public class Markers
        {
            public string field;
            public string Text { get; set; }
        }

        private void cbMarker_DropDown(object sender, EventArgs e)
        {
            KryptonComboBox cb = sender as KryptonComboBox;
            cb.Items.Clear();
            List<Markers> m = new List<Markers>();
            foreach (MarkerText t in f.ActualPlot.GetPlottables<MarkerText>())
            {
                cb.Items.Add(t.MarkerName);
            }
        }

        private void cbMarker1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFields.SelectedIndex != -1)
            {
                Marker1 = f.Plot.Multiplot.Subplots.GetPlots().ToList()[cbFields.SelectedIndex].GetPlottables<MarkerText>().ToList()[cbMarker1.SelectedIndex];

                if (cbGraph.SelectedIndex != -1)
                    StartIndex = GetNearestGraphPoint(Marker1.X, Series, tbIndex1);
            }
        }

        private void cbMarker2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFields.SelectedIndex != -1)
            {
                Marker2 = f.Plot.Multiplot.Subplots.GetPlots().ToList()[cbFields.SelectedIndex].GetPlottables<MarkerText>().ToList()[cbMarker2.SelectedIndex];

                if (cbGraph.SelectedIndex != -1)
                    EndIndex = GetNearestGraphPoint(Marker2.X, Series, tbIndex2);
            }
        }

        private void Index_TextChanged(object sender, EventArgs e)
        {
            try
            {                
                StartIndex = Convert.ToInt32(tbIndex1.Text);
                if (StartIndex >= 0 && StartIndex < f.graph[cbFields.SelectedIndex][cbGraph.SelectedIndex]._xs.Count)
                {
                    lX.Text = String.Format("{0}", f.graph[cbFields.SelectedIndex][cbGraph.SelectedIndex]._xs[Convert.ToInt32(tbIndex1.Text)]);
                    lXX.Text = String.Format("{0}", f.graph[cbFields.SelectedIndex][cbGraph.SelectedIndex]._xs[Convert.ToInt32(tbIndex2.Text)]);
                }
                else
                {
                    lXX.Text = "Индекс вышел за пределы диапазона";
                }
            }
            catch (Exception ex) { }
        }
        private void Index2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EndIndex = Convert.ToInt32(tbIndex2.Text);
                if (EndIndex >= 0 && EndIndex < f.graph[cbFields.SelectedIndex][cbGraph.SelectedIndex]._xs.Count)
                {
                    lX.Text = String.Format("{0}", f.graph[cbFields.SelectedIndex][cbGraph.SelectedIndex]._xs[Convert.ToInt32(tbIndex1.Text)]);
                    lXX.Text = String.Format("{0}", f.graph[cbFields.SelectedIndex][cbGraph.SelectedIndex]._xs[Convert.ToInt32(tbIndex2.Text)]);
                }
                else
                {
                    lXX.Text = "Индекс вышел за пределы диапазона";
                }
            }
            catch (Exception ex) { }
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

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            contextMenuStrip1.Items.Clear();
            foreach (TreeNode t in f.TreeData.Nodes)
            {
                ToolStripMenuItem item = new ToolStripMenuItem();
                item.Text = t.Text;
                item.Image = f.imgFieldsNum.Images[t.Index];
                item.Tag = t.Index;

                item.Click += (s, e1) =>
                {
                    if (newX == null || newY == null)
                    {
                        f.iw.ErrorInformation("Добавление графика", "Не выполнены вычисления", false);
                        return;
                    }
                    if (string.IsNullOrEmpty(tbGraphName.Text))
                    {
                        f.iw.ErrorInformation("Добавление графика", "Не указано наименование нового графика", false);
                        return;
                    }
                    try
                    {
                        if (!f.TreeData.Nodes[t.Index].Nodes.ContainsKey("Расчеты"))
                            f.TreeData.Nodes[t.Index].Nodes.Add("Расчеты", "Расчеты", 15, 15);

                        f.graph[t.Index].Add(new ScottSeries()
                        {
                            LegendText = tbGraphName.Text,
                            LineColor = Colors.Black,
                            FullPathToFile = Series.FullPathToFile,
                            Width = 1,
                            LineWidth = 1
                        });
                        f.graph[t.Index][f.graph[t.Index].Count - 1]._xs = newX;
                        f.graph[t.Index][f.graph[t.Index].Count - 1]._ys = param[cbParams.Text];
                        /*cbIsZeroX.Checked ?
                                    param[cbParams.Text].Skip(StartIndex).Take(EndIndex - StartIndex + 1).Select(q => (q - param[cbParams.Text][StartIndex])).ToList() :
                                    param[cbParams.Text].Skip(StartIndex).Take(EndIndex - StartIndex + 1).ToList();*/


                        //param[cbParams.Text];
                        f.graph[t.Index][f.graph[t.Index].Count - 1].UpdateDataSource();
                        f.graph[t.Index][f.graph[t.Index].Count - 1].IsVisible = false;
                        f.Plot.Multiplot.GetPlot(t.Index).PlottableList.Add(f.graph[t.Index][f.graph[t.Index].Count - 1]);
                        TreeNode path = f.TreeData.Nodes[t.Index].Nodes["Расчеты"].Nodes.Add(f.graph[t.Index][f.graph[t.Index].Count - 1].LegendText, f.graph[t.Index][f.graph[t.Index].Count - 1].LegendText,
                            14, 14);
                        f.graph[t.Index][f.graph[t.Index].Count - 1].TreePath = path.FullPath;

                        f.iw.CommonInformation("Добавление графика", $"График {tbGraphName.Text} с данными переменной '{cbParams.Text}' успешно создан", true);
                    }
                    catch (Exception ex) { f.iw.ErrorInformation("Ошибка добавления графика", ex.ToString(), true); }
                };

                contextMenuStrip1.Items.Add(item);
            }
        }

        private void kryptonDropButton1_Click(object sender, EventArgs e)
        {
            contextMenuStrip1.Show();
        }

        private void scintilla1_AutoCSelection(object sender, AutoCSelectionEventArgs e)
        {
            /*scintilla1.Text += e.Text + "()";
            scintilla1.CurrentPosition = scintilla1.Text.Length - 1;*/
        }

        BindingList<MyClass> _param = new BindingList<MyClass>();
        string unit = "";
        private void bAddParam_Click(object sender, EventArgs e)
        {
            if (Series != null && !string.IsNullOrEmpty(tbName.Text))
            {
                unit = Series.UnitX;
                if (!param.ContainsKey(tbName.Text.Trim()))
                {
                    param.Add(tbName.Text.Trim(), Series._ys);
                    


                    //dgv.Rows.Add();
                   // for (int i = 0; i < param.Count; i++)
                    {
                        _param.Add(new MyClass(){
                            Column1 = tbName.Text.Trim(), 
                            Column2 = cbGraph.Text,
                            Column3 = Series._ys.Count.ToString() });
                        /*dgv[0, dgv.Rows.Count - 1].Value = param.Keys.ToList()[i];
                        dgv[1, dgv.Rows.Count - 1].Value = cbGraph.Text;
                        dgv[2, dgv.Rows.Count - 1].Value = Series._ys.Count;*/
                    }
                                        
                    dgv.DataSource = _param.ToList();
                    UpdateDataSource();
                    dgv.Refresh();
                }
            }

           // UpdateGrid();
        }

        public class MyClass
        {
            [DisplayName("Наименование переменной")]
            public string Column1 { get; set; }
            [DisplayName("Наименование графика")]
            public string Column2 { get; set; }
            [DisplayName("Количество точек")]
            public string Column3 { get; set; }
        }

        private void UpdateGrid()
        {
            /*dgv.Rows.Clear();

            for (int i = 0; i < param.Count; i++)
            {
                dgv.Rows.Add();
                dgv[0, dgv.Rows.Count - 1].Value = param.Keys.ToList()[i];
                dgv[0, dgv.Rows.Count - 1].Value = param.Keys.ToList()[i];
            }*/


        }

        private void cbParams_DropDown(object sender, EventArgs e)
        {
            cbParams.DataSource = param.Keys.ToList();

        }

        private void bDelParam_Click(object sender, EventArgs e)
        {
            /*Form info = new Form();

            info.Size = new Size(200, this.Size.Height);
            info.Location = new Point(this.Location.X - info.Size.Width, this.Location.Y);
            info.FormBorderStyle = FormBorderStyle.None;
            info.TopLevel = true;
            RichTextBox rtb = new RichTextBox();
            rtb.Dock = DockStyle.Fill;
            rtb.ReadOnly = true;

            rtb.Text = "Параметры:\n
A - параметры выбранного графика A\n
B - параметры выбранного графика B\n
RES - результат вычисления одной строки (перезаписывается)\n\n

Арифметические вычисления:\n
"+" - сложение\n
"-" - вычитание\n
"*" - умножение\n
"/" - деление\n
"%" - остаток\n
"sqrt(параметр)" - корень квадратный\n
"pow(параметр,степень)" - возведение в степень\n
"sin(параметр)" - синус\n
"cos(параметр)" - косинус\n
"tan(параметр)" - тангенс\n
"log(параметр)" - логарифм по 10\n
"ln(параметр)" - натуральный логарифм\n
"abs(параметр)" - модуль\n
"round(параметр,число знаков после запятой)" - округление\n
"floor(параметр)" - округление вверх\n
"ceiling(параметр)" - округление вниз\n\n

Логические вычисления:\n
"and" - логическое И\n
"or" - логическое ИЛИ\n
"not" - логическое нет\n
">" - больше\n
"<" - меньше\n
"==" - равно\n
"!=" - не равно\n\n

Условие:\n
if(лог.выражение,действие1,действие2) - если лог.выражение ИСТИНА выполняется действие1,\n
если лог.выражение ЛОЖЬ выполняется действие2";

            info.Controls.Add(rtb);
            info.Show();

            this.Move += (s, ex) =>
            {
                info.Location = new Point(this.Location.X - info.Size.Width, this.Location.Y);
            };*/

            if (dgv.SelectedRows.Count > 0)
            {
                param.Remove(dgv.SelectedRows[0].Cells[0].Value.ToString());
                _param.Remove(_param.First(q => q.Column1 == dgv.SelectedRows[0].Cells[0].Value.ToString()));
                dgv.DataSource = _param.ToList();
                UpdateDataSource();
                //dgv.Refresh();
            }
            
        }

        private void FuncItem_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {            
            tbOperation2.Text += e.ClickedItem.Tag.ToString();
        }

        private void CheckTextBox(object sender, KeyPressEventArgs e)
        {
            KryptonTextBox t = sender as KryptonTextBox;

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                return;
            }

            if (e.KeyChar == '.' && (t.Text.IndexOf('.') > -1))
            {
                e.Handled = true;
                return;
            }

            if (e.KeyChar == '.' && t.Text.Length == 0)
            {
                e.Handled = true;
                return;
            }
        }

        private void kryptonRibbonGroupButton5_Click(object sender, EventArgs e)
        {
            f.iw.ErrorInformation("Ошибка", "Тестовая отправка текста ошибки по почте", true);
        }

        private void UpdateDataSource()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("Индекс");

            foreach (var key in param.Keys)
            {
                dt.Columns.Add(key, typeof(double));
            }

            int maxRows = param.Values.Count != 0 ? param.Values.Max(list => list.Count) : 0;

            for (int i = 0; i < maxRows; i++)
            {
                DataRow row = dt.NewRow();
                foreach (var kvp in param)
                {
                    row["Индекс"] = i;
                    if (i < kvp.Value.Count)
                    {
                        row[kvp.Key] = kvp.Value[i];
                    }
                    else
                    {
                        row[kvp.Key] = DBNull.Value;
                    }
                }

                dt.Rows.Add(row);
            }

            dgv1.DataSource = dt;
            dgv1.Columns[0].Frozen = true;
        }

        bool isCalculate = false;

        private void bSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sf = new SaveFileDialog())
                {
                    sf.Filter = "Файл расчета|*.mgrv";

                    if (sf.ShowDialog() == DialogResult.OK)
                    {
                        FileStream fs = new FileStream(sf.FileName, FileMode.OpenOrCreate);
                        StreamWriter sw = new StreamWriter(fs);

                        sw.WriteLine(tbOperation2.Text);

                        /*foreach (ScintillaNET.Line s in tbOperation2.Lines.ToList())
                        {
                            sw.WriteLine(s.Text);
                        } */                      
                        sw.Close();
                        f.iw.CommonInformation("Сохранение файла вычислений", $"Файл вычислений '{sf.FileName}' успешно сохранен", true);
                    }                    
                }
            }
            catch (Exception ex)
            { f.iw.ErrorInformation("Сохранение файла вычислений", "Ошибка при сохранении текста вычислений:\n" + ex.ToString(), true); }
        }

        private void bLoad_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog of = new OpenFileDialog())
                {
                    of.Filter = "Файл расчета|*.mgrv";

                    if (of.ShowDialog() == DialogResult.OK)
                    {
                        FileStream fs = new FileStream(of.FileName, FileMode.OpenOrCreate);
                        StreamReader sr = new StreamReader(fs);
                        tbOperation2.Text = "";
                        string curline = "";
                        while ((curline = sr.ReadLine()) != null)
                            tbOperation2.Text += curline + Environment.NewLine;

                        sr.Close();
                        f.iw.CommonInformation("Открытие файла вычислений", $"Файл вычислений '{of.FileName}' успешно загружен", true);
                    }
                }
            }
            catch (Exception ex)
            { f.iw.ErrorInformation("Открытие файла вычислений", "Ошибка при открытии текста вычислений:\n" + ex.ToString(), true); }
        }

        private void bCount_Click(object sender, EventArgs e)
        {
            StartIndex = 0;
            EndIndex = int.MaxValue;

            foreach (DataGridViewRow t in dgv.Rows)
            {
                if (Convert.ToInt32(t.Cells[2].Value) < EndIndex)
                    EndIndex = Convert.ToInt32(t.Cells[2].Value);
            }
            
            isCalculate = Calculate();
            tbGraphName.Enabled = isCalculate;
            bAddGraph.Enabled = isCalculate;
            dgv.DataSource = _param.ToList();
            UpdateDataSource();
            dgv.Refresh();
        }

        private bool Calculate()
        {            

            //if (rbOperation2.Checked)
            {
                /*if (tbOperation2.Text.Contains("A") && Series == null)
                {   MessageBox.Show("Не выбран график A");
                    return false;
                }
                if (tbOperation2.Text.Contains("B") && SeriesB == null)
                { MessageBox.Show("Не выбран график B");
                    return false;
                }
                if (StartIndex == -1 || EndIndex == -1 || StartIndex > EndIndex)
                { MessageBox.Show("Неправильно указан диапазон расчета");
                    return false;
                }
                if ((Series == null && SeriesB == null) && (Series._xs.Count != SeriesB._xs.Count))
                { MessageBox.Show("Длина параметров А и B должна быть одинаковой");
                    return false;
                }
                */
                
                //var expr = new Expression(tbOperation2.Lines[0].Text, EvaluateOptions.IgnoreCase);
                
                if (!string.IsNullOrEmpty(tbOperation2.Text))
                {


                    /*
                     * Описание математических выражений
                     * +, -, *, /, %(остаток), ^(степень)
                     * sqrt, sin,cos,tan, log(логарифм по основанию 10), ln(натуральный логарифм), abs, round(x,n) (n - знаков после запятой)
                     * floor, ceiling - округление вниз/вверх
                     * 
                     * Логические:
                     * and, or, not, >, <, ==, !=
                     * 
                     * Условие: if(A>5,A*2,A/2)
                     */
                    try
                    {
                        /*if (SeriesB == null)
                        {
                            List<double> A = Series._ys.Skip(StartIndex).Take(EndIndex - StartIndex + 1).ToList();
                            List<double> Res = A;
                            //newY = SeriesA._ys.Skip(StartIndex).Take(EndInd ex - StartIndex + 1).ToList();
                            for (int i = 0; i < tbOperation2.Lines.Count; i++)
                            {
                                var expr1 = new Expression(tbOperation2.Lines[i].Text.Trim(), EvaluateOptions.IgnoreCase);
                                //expr1.Parameters["A"] = SeriesA._ys.Skip(StartIndex).Take(EndIndex - StartIndex + 1).ToList();
                                //newY = SeriesA._ys.Skip(StartIndex).Take(EndIndex - StartIndex + 1).Select(q => Convert.ToDouble(expr.Evaluate())).ToList();
                                Res = A.Zip<double, double, double>(Res, (a, res) =>
                                 {
                                     expr1.Parameters["A"] = a;
                                     expr1.Parameters["RES"] = res;
                                     return Convert.ToDouble(expr1.Evaluate());
                                 }).ToList();

                            }
                            newY = Res;




                        }
                        else*/

                        

                        {
                            /*List<double> A = Series._ys.Skip(StartIndex).Take(EndIndex - StartIndex + 1).ToList();
                            List<double> B = SeriesB._ys.Skip(StartIndex).Take(EndIndex - StartIndex + 1).ToList();
                            List<double> Res = A;
                            

                            param.Add("A", A);
                            param.Add("B", B);*/

                            // (x) => Convert.ToDouble(Math.Abs(x)));

                            string[] names = new string[] { "time(s)", "NK_Fi", "INS1_Fi", "INS2_Fi", "INS3_Fi", "NK_La", "INS1_La", "INS2_La", "INS3_La" };
                            t1_prev = 0; t2_prev = 0;
                            for (int i = 0; i < tbOperation2.Lines.Count; i++)
                            {
                                if (!param.ContainsKey(tbOperation2.Lines[i].Text.Trim().Split('=')[0]) && !string.IsNullOrEmpty(tbOperation2.Lines[i].Text))                                    
                                {
                                    if (tbOperation2.Lines[i].Text.Split('=')[1].Trim().ToLower().Contains("jump"))
                                    {
                                        foreach (string name in names)
                                        {
                                            Series = f.graph[cbFields.SelectedIndex][GetGraphIndexFromName(name)];
                                            if (Series != null && !string.IsNullOrEmpty(name))
                                            {
                                                unit = Series.UnitX;
                                                if (!param.ContainsKey(name))
                                                {
                                                    param.Add(name, Series._ys);



                                                    //dgv.Rows.Add();
                                                    // for (int i = 0; i < param.Count; i++)
                                                    {
                                                        _param.Add(new MyClass()
                                                        {
                                                            Column1 = name,
                                                            Column2 = cbGraph.Text,
                                                            Column3 = Series._ys.Count.ToString()
                                                        });
                                                        /*dgv[0, dgv.Rows.Count - 1].Value = param.Keys.ToList()[i];
                                                        dgv[1, dgv.Rows.Count - 1].Value = cbGraph.Text;
                                                        dgv[2, dgv.Rows.Count - 1].Value = Series._ys.Count;*/
                                                    }

                                                    dgv.DataSource = _param.ToList();
                                                    UpdateDataSource();
                                                    dgv.Refresh();
                                                }
                                            }
                                        }
                                    }
                                    param.Add(tbOperation2.Lines[i].Text.Trim().Split('=')[0], new List<double>());
                                    

                                }
                            }

                            jump_index = 0;

                            /*var expression = new Expression("2 + 3 * 5");
                            MessageBox.Show(expression.Evaluate().ToString());*/

                            for (int i = 0; i < tbOperation2.Lines.Count; i++)
                            {
                                if (!string.IsNullOrEmpty(tbOperation2.Lines[i].Text))
                                {
                                    var expr1 = new Expression(tbOperation2.Lines[i].Text.Split('=')[1].Trim(), EvaluateOptions.IgnoreCase);
                                    expr1.EvaluateFunction += NCalcExtensionFunctions;

                                    if (tbOperation2.Lines[i].Text.Split('=')[1].Trim().ToLower().Contains("drift"))
                                    {
                                        for (int k = 0; k < param.Keys.Count; k++)
                                        {
                                            expr1.Parameters[param.Keys.ToList()[k]] = param.Keys.ToList()[k];
                                        }

                                        param[tbOperation2.Lines[i].Text.Split('=')[0].Trim()].Add(Convert.ToDouble(expr1.Evaluate()));
                                    }                                    
                                    else
                                    {
                                        param[tbOperation2.Lines[i].Text.Split('=')[0].Trim()] = ZipClass.ZipMany<double, double>(param.Values, a =>
                                       {

                                           for (int k = 0; k < param.Keys.Count; k++)
                                           {
                                               //foreach (var t in param)
                                               {
                                                   expr1.Parameters[param.Keys.ToList()[k]] = a[k];
                                               }
                                               //return Convert.ToDouble(expr1.Evaluate());
                                           }
                                           return Convert.ToDouble(expr1.Evaluate());
                                       }).Take(EndIndex - StartIndex).ToList();
                                    }
                                    _param.Add(new MyClass()
                                    {
                                        Column1 = tbOperation2.Lines[i].Text.Trim().Split('=')[0],
                                        Column2 = tbOperation2.Lines[i].Text.Trim().Split('=')[1],
                                        Column3 = param[tbOperation2.Lines[i].Text.Split('=')[0].Trim()].Count.ToString()
                                    });
                                }
                            }
                            //newY = param["x"];
                        }



                        /*newX = cbIsZeroX.Checked ?
                                    Series._xs.Skip(StartIndex).Take(EndIndex - StartIndex + 1).Select(q => (q - Series._xs[StartIndex])).ToList() :
                                    Series._xs.Skip(StartIndex).Take(EndIndex - StartIndex + 1).ToList();*/

                        newX = Series._xs.Take(EndIndex - StartIndex).ToList();

                        /*newY = cbIsZeroX.Checked ?
                                    Series._xs.Skip(StartIndex).Take(EndIndex - StartIndex + 1).Select(q => (q - Series._xs[StartIndex])).ToList() :
                                    Series._xs.Skip(StartIndex).Take(EndIndex - StartIndex + 1).ToList();*/

                        newY = Series._ys.Take(EndIndex - StartIndex).ToList();

                        if (newX.Count > 0 && newY.Count > 0)
                        {
                            f.iw.CommonInformation("Результат расчета", $"Расчет произведен успешно. Переменная '{tbOperation2.Lines[tbOperation2.Lines.Count].Text.Trim().Split('=')[0]}' добавлена", true);
                            return true;
                        }
                    }
                    catch (Exception ex) { f.iw.ErrorInformation("Ошибка в выражении", ex.ToString(), false); return false; }
                }
                return false;
            }
            return false;
        }

        private void toolStripMenuItem26_Click(object sender, EventArgs e)
        {

        }

        int jump_index = 0;
        double dFi_prev = -1, dLa_prev = -1, t1_prev = -1, t2_prev = -1;
        private void NCalcExtensionFunctions(string name, FunctionArgs functionArgs)
        {
            switch (name)
            {
                case "abs":
                    var param1 = functionArgs.Parameters[0].Evaluate();             
                    functionArgs.Result = Math.Abs((double)param1);
                    break;
                case "random":
                    if (functionArgs.Parameters.Count() == 0)
                    {
                        functionArgs.Result = new Random().Next();
                    }
                    else if (functionArgs.Parameters.Count() == 1)
                    {
                        functionArgs.Result = new Random().Next((int)functionArgs.Parameters[0].Evaluate());
                    }
                    else
                    {
                        functionArgs.Result = new Random().Next((int)functionArgs.Parameters[0].Evaluate(), (int)functionArgs.Parameters[1].Evaluate());
                    }
                    break;
                case "val":
                    var p1 = functionArgs.Parameters[0].Evaluate();
                    var p2 = functionArgs.Parameters[1].Evaluate();

                    string s = functionArgs.Parameters[0].ParsedExpression.ToString()
                        .Substring(1, functionArgs.Parameters[0].ParsedExpression.ToString().Length - 2);

                    if (param.ContainsKey(s))
                        functionArgs.Result = Convert.ToDouble(param[s][(int)p2]);

                   // functionArgs.Result = p2;// Convert.ToDouble(param[(string)p1][(int)p2]);
                    break;
                #region Скорость скачка
              /*  case "jump":

                    if (functionArgs.Parameters.Length != 6)
                        throw new ArgumentOutOfRangeException("Функция расчета скорости требует 6 параметров");

                    var t = functionArgs.Parameters[0]; double t1 = 0, t2 = 0;
                    var fi = functionArgs.Parameters[1]; double fi1 = 0, fi2 = 0;
                    var la = functionArgs.Parameters[2]; double la1 = 0, la2 = 0;
                    var ind1 = functionArgs.Parameters[3].Evaluate();
                    var ind2 = functionArgs.Parameters[4].Evaluate();
                    var fi_gr = functionArgs.Parameters[5].Evaluate();

                    string s_t = t.ParsedExpression.ToString()
                        .Substring(1, t.ParsedExpression.ToString().Length - 2);
                    string s_fi = fi.ParsedExpression.ToString()
                        .Substring(1, fi.ParsedExpression.ToString().Length - 2);
                    string s_la = la.ParsedExpression.ToString()
                        .Substring(1, la.ParsedExpression.ToString().Length - 2);

                    if ((int)ind1 > (int)ind2)
                        throw new ArgumentOutOfRangeException("Ошибка параметров", ind1, "Индекс первой точки должен быть меньше индекса второй точки");

                    if ((int)fi_gr < 0 || (int)fi_gr > 2)
                    {
                        f.iw.ErrorInformation("Ошибка параметров", "Индекс выходного параметра должен быть 0, 1 или 2", true);
                        break;
                    }
                    if (param.ContainsKey(s_t))
                    {
                        t1 = Convert.ToDouble(param[s_t][(int)ind1]);
                        t2 = Convert.ToDouble(param[s_t][(int)ind2]);
                    }
                    if (param.ContainsKey(s_fi))
                    {
                        fi1 = Convert.ToDouble(param[s_fi][(int)ind1]);
                        fi2 = Convert.ToDouble(param[s_fi][(int)ind2]);
                    }
                    if (param.ContainsKey(s_la))
                    {
                        la1 = Convert.ToDouble(param[s_la][(int)ind1]);
                        la2 = Convert.ToDouble(param[s_la][(int)ind2]);
                    }

                    if (jump_index > ((int)ind2 - (int)ind1))
                        jump_index = 0;
                    //break;

                    double Vfi = ((fi2 - fi1) * 60 * 1852) / (t2 - t1);
                    double Vla = ((la2 - la1) * 60 * 1852 * Math.Cos(Convert.ToDouble(param[s_fi][(int)ind1 + jump_index]) * Math.PI / 180)) / (t2 - t1);

                    switch (fi_gr)
                    {
                        case 0:
                            functionArgs.Result = Math.Sqrt(Math.Pow(Vla, 2) + Math.Pow(Vfi, 2));
                            break;
                        case 1:
                            functionArgs.Result = Vfi;
                            break;
                        case 2:
                            functionArgs.Result = Vla;
                            break;
                    }
                    //functionArgs.Result = Math.Sqrt(Math.Pow(Vla, 2) + Math.Pow(Vfi, 2));
                    jump_index++;

                    break;*/
                #endregion

                #region Скорость скачка
                case "jump":

                    if (functionArgs.Parameters.Length != 7)
                        throw new ArgumentOutOfRangeException("Функция расчета скорости требует 7 параметров");

                    var ff = functionArgs.Parameters[0].Parameters;
                    var ind11 = functionArgs.Parameters[0].Evaluate();
                    var ind12 = functionArgs.Parameters[1].Evaluate();
                    var fOff = functionArgs.Parameters[2].Evaluate();
                    var ind21 = functionArgs.Parameters[3].Evaluate();
                    var ind22 = functionArgs.Parameters[4].Evaluate();
                    var sOff = functionArgs.Parameters[5].Evaluate();
                    var outP = functionArgs.Parameters[6].Evaluate();

                    double t11 = -1, t12 = -1, t21 = -1, t22 = -1;
                    double Vf_nk = -1, Vl_nk = -1;
                    //Получение времен начало и конца перехода ИНС

                    int gr_index = GetGraphIndexFromName("time(s)");

                    if (gr_index != -1)
                    {
                        t11 = Convert.ToDouble(f.graph[cbFields.SelectedIndex][gr_index]._xs[(int)ind11]);
                        t12 = Convert.ToDouble(f.graph[cbFields.SelectedIndex][gr_index]._xs[(int)ind12]);
                        t21 = Convert.ToDouble(f.graph[cbFields.SelectedIndex][gr_index]._xs[(int)ind21]);
                        t22 = Convert.ToDouble(f.graph[cbFields.SelectedIndex][gr_index]._xs[(int)ind22]);
                    }


                    if (Convert.ToDouble(ff["time(s)"]) >= t11 && Convert.ToDouble(ff["time(s)"]) <= t12)
                    {
                        switch ((int)fOff)
                        {
                            case 1:
                                Vf_nk = (Convert.ToDouble(ff["NK_Fi"]) - ((Convert.ToDouble(ff["INS2_Fi"]) + Convert.ToDouble(ff["INS3_Fi"])) / 2));
                                Vl_nk = (Convert.ToDouble(ff["NK_La"]) - ((Convert.ToDouble(ff["INS2_La"]) + Convert.ToDouble(ff["INS3_La"])) / 2));
                                
                                //Vl_nk = Vl_nk * 60 * 1852 * Math.Cos(Vf_nk) / (t12 - t11);
                                //if (dFi_prev != -1)
                                {
                                    double x = Vf_nk;
                                    Vf_nk = Vf_nk - dFi_prev;
                                    

                                    dFi_prev = x;                                
                                }
                                //if (dLa_prev != -1)
                                {
                                    double x = Vl_nk;
                                    Vl_nk = Vl_nk - dLa_prev;
                                    dLa_prev = x;
                                }

                               // if (t1_prev != -1)
                                {
                                    //t12 = Convert.ToDouble(ff["time(s)"]) - t1_prev;
                                    t1_prev = Convert.ToDouble(ff["time(s)"]);
                                }
                                //Vl_nk = Vl_nk * 60 * 1852 * Math.Cos(Vf_nk) / (t12 - t11);
                                Vl_nk = Vl_nk * 60 * 1852 * Math.Cos(Convert.ToDouble(ff["NK_Fi"])) / (t12-t11);
                                Vf_nk = Vf_nk * 60 * 1852 / (t12 - t11);
                                break;
                            case 2:
                                Vf_nk = (Convert.ToDouble(ff["NK_Fi"]) - ((Convert.ToDouble(ff["INS1_Fi"]) + Convert.ToDouble(ff["INS3_Fi"])) / 2));
                                Vl_nk = (Convert.ToDouble(ff["NK_La"]) - ((Convert.ToDouble(ff["INS1_La"]) + Convert.ToDouble(ff["INS3_La"])) / 2));

                                //if (dFi_prev != -1)
                                {
                                    double x = Vf_nk;
                                    Vf_nk = Vf_nk - dFi_prev;
                                    dFi_prev = x;
                                }
                                //if (dLa_prev != -1)
                                {
                                    double x = Vl_nk;
                                    Vl_nk = Vl_nk - dLa_prev;
                                    dLa_prev = x;
                                }
                                //if (t1_prev != -1)
                                {
                                   // t12 = Convert.ToDouble(ff["time(s)"]) - t1_prev;
                                    t1_prev = Convert.ToDouble(ff["time(s)"]);
                                }
                               Vl_nk = Vl_nk * 60 * 1852 * Math.Cos(Convert.ToDouble(ff["NK_Fi"])) / (t12 - t11);
                               // Vl_nk = Vl_nk * 60 * 1852 * Math.Cos(Vf_nk) / (t12 - t11);
                                Vf_nk = Vf_nk * 60 * 1852 / (t12 - t11);
                                break;
                            case 3:
                                Vf_nk = (Convert.ToDouble(ff["NK_Fi"]) - ((Convert.ToDouble(ff["INS1_Fi"]) + Convert.ToDouble(ff["INS2_Fi"])) / 2));
                                Vl_nk = (Convert.ToDouble(ff["NK_La"]) - ((Convert.ToDouble(ff["INS1_La"]) + Convert.ToDouble(ff["INS2_La"])) / 2));

                               // if (dFi_prev != -1)
                                {
                                    double x = Vf_nk;
                                    Vf_nk = Vf_nk - dFi_prev;
                                    dFi_prev = x;
                                }
                               // if (dLa_prev != -1)
                                {
                                    double x = Vl_nk;
                                    Vl_nk = Vl_nk - dLa_prev;
                                    dLa_prev = x;
                                }
                               // if (t1_prev != -1)
                                {
                                    //t12 = Convert.ToDouble(ff["time(s)"]) - t1_prev;
                                    t1_prev = Convert.ToDouble(ff["time(s)"]);
                                }

                                Vl_nk = Vl_nk * 60 * 1852 * Math.Cos(Convert.ToDouble(ff["NK_Fi"])) / (t12 - t11);
                                //Vl_nk = Vl_nk * 60 * 1852 * Math.Cos(Vf_nk) / (t12 - t11);
                                Vf_nk = Vf_nk * 60 * 1852 / (t12 - t11);
                                break;
                        }
                    }
                    else if (Convert.ToDouble(ff["time(s)"]) >= t21 && Convert.ToDouble(ff["time(s)"]) <= t22)
                    {
                        switch ((int)sOff)
                        {
                            case 1:
                                if ((int)fOff == 2)
                                {
                                    Vf_nk = (Convert.ToDouble(ff["NK_Fi"]) - (Convert.ToDouble(ff["INS3_Fi"])));
                                    Vl_nk = (Convert.ToDouble(ff["NK_La"]) - (Convert.ToDouble(ff["INS3_La"])));
                                }
                                if ((int)fOff == 3)
                                {
                                    Vf_nk = (Convert.ToDouble(ff["NK_Fi"]) - (Convert.ToDouble(ff["INS2_Fi"])));
                                    Vl_nk = (Convert.ToDouble(ff["NK_La"]) - (Convert.ToDouble(ff["INS2_La"])));
                                }
                              //  if (dFi_prev != -1)
                                {
                                    double x = Vf_nk;
                                    Vf_nk = Vf_nk - dFi_prev;
                                    dFi_prev = x;
                                }
                              //  if (dLa_prev != -1)
                                {
                                    double x = Vl_nk;
                                    Vl_nk = Vl_nk - dLa_prev;
                                    dLa_prev = x;
                                }

                              //  if (t2_prev != -1)
                                {
                                   // t22 = Convert.ToDouble(ff["time(s)"]) - t2_prev;
                                    t2_prev = Convert.ToDouble(ff["time(s)"]);
                                }
                                Vl_nk = Vl_nk * 60 * 1852 * Math.Cos(Convert.ToDouble(ff["NK_Fi"])) / (t22 - t21);
                              //  Vl_nk = Vl_nk * 60 * 1852 * Math.Cos(Vf_nk) / (t22 - t21);
                                Vf_nk = Vf_nk * 60 * 1852 / (t22 - t21);
                                break;
                            case 2:
                                if ((int)fOff == 1)
                                {
                                    Vf_nk = (Convert.ToDouble(ff["NK_Fi"]) - (Convert.ToDouble(ff["INS3_Fi"])));
                                    Vl_nk = (Convert.ToDouble(ff["NK_La"]) - (Convert.ToDouble(ff["INS3_La"])));
                                }
                                if ((int)fOff == 3)
                                {
                                    Vf_nk = (Convert.ToDouble(ff["NK_Fi"]) - (Convert.ToDouble(ff["INS1_Fi"])));
                                    Vl_nk = (Convert.ToDouble(ff["NK_La"]) - (Convert.ToDouble(ff["INS1_La"])));
                                }
                             //   if (dFi_prev != -1)
                                {
                                    double x = Vf_nk;
                                    Vf_nk = Vf_nk - dFi_prev;
                                    dFi_prev = x;
                                }
                               //if (dLa_prev != -1)
                                {
                                    double x = Vl_nk;
                                    Vl_nk = Vl_nk - dLa_prev;
                                    dLa_prev = x;
                                }

                               // if (t2_prev != -1)
                                {
                                   // t22 = Convert.ToDouble(ff["time(s)"]) - t2_prev;
                                    t2_prev = Convert.ToDouble(ff["time(s)"]);
                                }

                                Vl_nk = Vl_nk * 60 * 1852 * Math.Cos(Convert.ToDouble(ff["NK_Fi"])) / (t22 - t21);
                               // Vl_nk = Vl_nk * 60 * 1852 * Math.Cos(Vf_nk) / (t22 - t21);
                                Vf_nk = Vf_nk * 60 * 1852 / (t22 - t21);
                                break;
                            case 3:
                                if ((int)fOff == 2)
                                {
                                    Vf_nk = (Convert.ToDouble(ff["NK_Fi"]) - (Convert.ToDouble(ff["INS1_Fi"])));
                                    Vl_nk = (Convert.ToDouble(ff["NK_La"]) - (Convert.ToDouble(ff["INS1_La"])));
                                }
                                if ((int)fOff == 1)
                                {
                                    Vf_nk = (Convert.ToDouble(ff["NK_Fi"]) - (Convert.ToDouble(ff["INS2_Fi"])));
                                    Vl_nk = (Convert.ToDouble(ff["NK_La"]) - (Convert.ToDouble(ff["INS2_La"])));
                                }
                             //   if (dFi_prev != -1)
                                {
                                    double x = Vf_nk;
                                    Vf_nk = Vf_nk - dFi_prev;
                                    dFi_prev = x;
                                }
                           //     if (dLa_prev != -1)
                                {
                                    double x = Vl_nk;
                                    Vl_nk = Vl_nk - dLa_prev;
                                    dLa_prev = x;
                                }

                            //    if (t2_prev != -1)
                                {
                                   // t22 = Convert.ToDouble(ff["time(s)"]) - t2_prev;
                                    t2_prev = Convert.ToDouble(ff["time(s)"]);
                                }

                                Vl_nk = Vl_nk * 60 * 1852 * Math.Cos(Convert.ToDouble(ff["NK_Fi"])) / (t22 - t21);
                               // Vl_nk = Vl_nk * 60 * 1852 * Math.Cos(Vf_nk) / (t22 - t21);
                                Vf_nk = Vf_nk * 60 * 1852 / (t22 - t21);
                                break;
                        }
                    }
                    else
                    {
                        Vl_nk = 0;
                        Vf_nk = 0;
                    }

                    switch ((int)outP)
                    {
                        case 0:
                            functionArgs.Result = Math.Sqrt(Math.Pow(Vl_nk, 2) + Math.Pow(Vf_nk, 2));
                            break;
                        case 1:
                            functionArgs.Result = Vf_nk;
                            break;
                        case 2:
                            functionArgs.Result = Vl_nk;
                            break;
                    }


                   // functionArgs.Result = Vl_nk;// Math.Sqrt(Math.Pow(Vl_nk, 2) + Math.Pow(Vf_nk, 2));

                    //param[param.Keys.Where(q=>q.Contains("INS1_Fi")).First().ToString()]
                    // double Vfi1 = (ff["INS - fi1) * 60 * 1852) / (t12 - t11);

                    /*double FI_NK = 

                    if ((int)fi_gr < 0 || (int)fi_gr > 2)
                    {
                        f.iw.ErrorInformation("Ошибка параметров", "Индекс выходного параметра должен быть 0, 1 или 2", true);
                        break;
                    }
                    if (param.ContainsKey(s_t))
                    {
                        t1 = Convert.ToDouble(f.graph[cbFields.SelectedIndex][(int)ind1]);
                        t2 = Convert.ToDouble(param[s_t][(int)ind2]);
                    }
                    if (param.ContainsKey(s_fi))
                    {
                        fi1 = Convert.ToDouble(param[s_fi][(int)ind1]);
                        fi2 = Convert.ToDouble(param[s_fi][(int)ind2]);
                    }
                    if (param.ContainsKey(s_la))
                    {
                        la1 = Convert.ToDouble(param[s_la][(int)ind1]);
                        la2 = Convert.ToDouble(param[s_la][(int)ind2]);
                    }

                    if (jump_index > ((int)ind2 - (int)ind1))
                        jump_index = 0;
                    //break;

                    double Vfi = ((fi2 - fi1) * 60 * 1852) / (t2 - t1);
                    double Vla = ((la2 - la1) * 60 * 1852 * Math.Cos(Convert.ToDouble(param[s_fi][(int)ind1 + jump_index]) * Math.PI / 180)) / (t2 - t1);

                    switch (fi_gr)
                    {
                        case 0:
                            functionArgs.Result = Math.Sqrt(Math.Pow(Vla, 2) + Math.Pow(Vfi, 2));
                            break;
                        case 1:
                            functionArgs.Result = Vfi;
                            break;
                        case 2:
                            functionArgs.Result = Vla;
                            break;
                    }*/

                    break;
                #endregion

                #region Дрейф гироскопа в град/ч
                case "drift":
                    if(functionArgs.Parameters.Length != 4)
                        throw new ArgumentOutOfRangeException("Функция расчета скорости требует 2 параметров");

                    var time = functionArgs.Parameters[0]; double[] time1 = { };
                    var drift = functionArgs.Parameters[1]; double[] dr1 = { };
                    var index1 = functionArgs.Parameters[2].Evaluate();
                    var index2 = functionArgs.Parameters[3].Evaluate();

                    string d_t = time.ParsedExpression.ToString()
                        .Substring(1, time.ParsedExpression.ToString().Length - 2);
                    string s_drift = drift.ParsedExpression.ToString()
                        .Substring(1, drift.ParsedExpression.ToString().Length - 2);

                    if (param.ContainsKey(d_t))
                    {
                        time1 = param[d_t].ToArray();
                    }
                    if (param.ContainsKey(s_drift))
                    {
                        dr1 = param[s_drift].ToArray();
                    }

                    double res = CalculateGyroDrift(dr1, time1, (int)index1, (int)index2);
                    functionArgs.Result = res;
                    break;
                    #endregion


            }
        }

        /// <summary>
        /// Получение индекса графика по имени
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        int GetGraphIndexFromName(string name)
        {
            try
            {
                int i = 0;
                foreach (ScottSeries s in f.graph[cbFields.SelectedIndex])
                {
                    if (s.LegendText.Contains(name))
                        return i;
                    else i++;
                }
                return -1;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public static (double slope, double intercept) LinearRegression(double[] x, double[] y, int ind1, int ind2)
        {
            int n = ind2 - ind1;//x.Length;
            double sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0;

            for (int i = 0; i < n; i++)
            {
                sumX += x[i];
                sumY += y[i];
                sumXY += x[i] * y[i];
                sumX2 += x[i] * x[i];
            }

            double slope = (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);
            double intercept = (sumY - slope * sumX) / n;

            return (slope, intercept);
        }

        public static double CalculateGyroDrift(double[] gyroData, double[] timestamps, int ind1, int ind2)
        {
            double accumulatedError = 0;
            List<double> errorOverTime = new List<double>();

            for (int i = ind1; i < ind2; i++)
            {
                double dt = timestamps[i] - timestamps[i - 1];
                accumulatedError += gyroData[i] * dt;
                errorOverTime.Add(accumulatedError);
            }

            double[] timeInSeconds = timestamps
                .Skip(ind1)
                .Select(t => t - timestamps[0])
                .ToArray();
            double[] errorArray = errorOverTime.ToArray();

            var (driftPerSecond, _) = LinearRegression(timeInSeconds, errorArray, ind1, ind2);

            return Math.Abs(driftPerSecond - gyroData[ind1]);
        }

        private void bAddGraph1_Click(object sender, EventArgs e)
        {
            if (newX == null || newY == null)
            {
                f.iw.CommonInformation("Добавление графика", "Не выполнены вычисления", false);
                return;
            }
            if (string.IsNullOrEmpty(tbGraphName.Text))
            {
                f.iw.CommonInformation("Добавление графика", "Не указано наименование нового графика", false);
                return;
            }
            try
            {
                if (!f.TreeData.Nodes[0].Nodes.ContainsKey("Расчеты"))
                    f.TreeData.Nodes[0].Nodes.Add("Расчеты", "Расчеты", 15, 15);

                f.graph[0].Add(new ScottSeries()
                {
                    LegendText = tbGraphName.Text,
                    LineColor = Colors.Black,
                    FullPathToFile = Series.FullPathToFile,
                    LineWidth = 1,
                    Width = 1,
                    UnitX = unit
                });
                f.graph[0][f.graph[0].Count - 1]._xs = newX;
                f.graph[0][f.graph[0].Count - 1]._ys = newY;
                f.graph[0][f.graph[0].Count-1].UpdateDataSource();
                f.graph[0][f.graph[0].Count-1].IsVisible = false;
                f.Plot.Multiplot.GetPlot(0).PlottableList.Add(f.graph[0][f.graph[0].Count - 1]);
                f.TreeData.Nodes[0].Nodes["Расчеты"].Nodes.Add(f.graph[0][f.graph[0].Count - 1].LegendText, f.graph[0][f.graph[0].Count - 1].LegendText,
                    14, 14);

                f.iw.CommonInformation("Добавление графика", $"График {tbGraphName.Text} с данными переменной '{cbParams.Text}' успешно создан", true);
            }
            catch (Exception ex) { f.iw.ErrorInformation("Ошибка добавления графика", ex.ToString(), true); }

        }
    }

    public static class ZipClass
    {
        public static IEnumerable<TResult> Zip<T1, T2, T3, TResult>(
            this IEnumerable<T1> source,
            IEnumerable<T2> second,
            IEnumerable<T3> third,
            Func<T1, T2, T3, TResult> func)
        {
            using (var e1 = source.GetEnumerator())
            using (var e2 = second.GetEnumerator())
            using (var e3 = third.GetEnumerator())
            {
                while (e1.MoveNext() && e2.MoveNext() && e3.MoveNext())
                    yield return func(e1.Current, e2.Current, e3.Current);
            }

        }

        public static IEnumerable<TResult> ZipMany<TIn, TResult>(
            this IEnumerable<IEnumerable<TIn>> sequences,
            Func<TIn[], TResult> resultSelector)
        {
            if (resultSelector == null)
                throw new ArgumentException(nameof(resultSelector));

            var sequenceCollection = sequences as IEnumerable<TIn>[] ?? sequences.ToArray();

            if (sequenceCollection.Any(_ => _ == null))
                throw new ArgumentException("Sequences cannot contain null", nameof(sequences));

            var enumerators = sequenceCollection.Select(seq => seq.GetEnumerator()).ToArray();
            bool hasNext;

            do
            {
                hasNext = false;
                var currentElements = new TIn[enumerators.Length];

                for (int i = 0; i < enumerators.Length; i++)
                {
                    if (!enumerators[i].MoveNext()) break;

                    currentElements[i] = enumerators[i].Current;
                    hasNext = true;
                }

                if (hasNext)
                    yield return resultSelector(currentElements);

            } while (hasNext);

            foreach (var enumerator in enumerators) enumerator.Dispose();
        }

    }
}
