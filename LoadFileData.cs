using Krypton.Toolkit;
using ScottPlot;
using ScottPlot.DataSources;
using ScottPlot.Palettes;
using ScottPlot.Plottables;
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
using Microsoft.VisualBasic.FileIO;
using Sylvan.Data.Csv;
using System.Diagnostics;
using CsvHelper;
using ScottAnnotation;
using System.Collections.Concurrent;

namespace Gyro2.GraphViewer
{
    public partial class LoadFileData : KryptonForm
    {
        MainGraph f = null;
        string FullPathToFile = "";
        public Dictionary<string, string> lastOpenedFiles = new Dictionary<string, string>(5);

        public LoadFileData()
        {
            InitializeComponent();
        }

        public LoadFileData(MainGraph _f)
        {
            InitializeComponent();
            f = _f;
        }

        public void GetDelitel()
        {
            switch (TimeFormatBox.SelectedIndex)
            {
                case 0: //Properties.Settings.Default.FormatFileIndex = "3600";
                    switch (exitTimeFormat.SelectedIndex)
                    {
                        case 0:
                            Properties.Settings.Default.FormatFileIndex = "1";
                            break;
                        case 1:
                            Properties.Settings.Default.FormatFileIndex = "60";
                            break;
                        case 2:
                            Properties.Settings.Default.FormatFileIndex = "3600";
                            break;
                    }
                    break;
                case 1: //Properties.Settings.Default.FormatFileIndex = "60";
                    switch (exitTimeFormat.SelectedIndex)
                    {
                        case 0:
                            Properties.Settings.Default.FormatFileIndex = "0,01666666666666666666666666666667";
                            break;
                        case 1:
                            Properties.Settings.Default.FormatFileIndex = "1";
                            break;
                        case 2:
                            Properties.Settings.Default.FormatFileIndex = "60";
                            break;
                    }
                    break;
                case 2: //Properties.Settings.Default.FormatFileIndex = "1";
                    switch (exitTimeFormat.SelectedIndex)
                    {
                        case 0:
                            Properties.Settings.Default.FormatFileIndex = "0,0002777777778";
                            break;
                        case 1:
                            Properties.Settings.Default.FormatFileIndex = "0,01666666666666666666666666666667";
                            break;
                        case 2:
                            Properties.Settings.Default.FormatFileIndex = "1";
                            break;
                    }
                    break;
            }
            tb_Delitel.Text = Properties.Settings.Default.FormatFileIndex;
        }


        private void cb_XAxisParam_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_XAxisParam.SelectedIndex == 0)
            {
                //tb_Delitel.Enabled = false;
                TimeFormatBox.Enabled = true;
                exitTimeFormat.Enabled = true;
                numTime.Enabled = false;
                numTime.Value = 1;
                exitTimeFormat.SelectedIndex = TimeFormatBox.SelectedIndex;
                GetDelitel();
            }
            else
            {
                TimeFormatBox.Enabled = false;
                exitTimeFormat.Enabled = false;
                tb_Delitel.Enabled = true;
                numTime.Enabled = true;
                exitTimeFormat.SelectedIndex = 3;
                tb_Delitel.Text = "1";
            }
        }

        private void TimeFormatBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GetDelitel();
                tb_Delitel.Text = Properties.Settings.Default.FormatFileIndex;
            }
            catch (Exception ex) { f.iw.ErrorInformation("Ошибка при выборе делителя", ex.ToString(), false);/*f.Log(Form2.LogType.Err, "Ошибка при выборе делителя: " + ex.ToString());*/ }
        }


        string[] fileCount = new string[0];
        private void cbChoiseColors_DropDown(object sender, EventArgs e)
        {
            try
            {
                fileCount = Directory.GetFiles(f.catalog, "*.col", System.IO.SearchOption.TopDirectoryOnly);
                cbChoiseColors.Items.Clear();
                for (int i = 0; i < fileCount.Length; i++)
                    cbChoiseColors.Items.Add(Path.GetFileNameWithoutExtension(fileCount[i]));
            }
            catch (Exception ex){ f.iw.ErrorInformation("Ошибка при загрузке конфигураций", ex.ToString(), false); }            
        }

        private void numTime_ValueChanged(object sender, EventArgs e)
        {
            if (ListAllParams.Items.Count > 0)
            {
                l_ParamName.Text = ListAllParams.Items[(int)numTime.Value - 1].ToString();
            }
        }

        private void bChoiseFile_Click(object sender, EventArgs e)
        {
            string s = f.catalogGraph;
            using (OpenFileDialog o = new OpenFileDialog())
            {
                try
                {
                    o.Filter = Properties.Settings.Default.FormatFiles;//"CSV File|*.csv|DAT File|*.dat";
                    o.InitialDirectory = string.IsNullOrEmpty(f.fullPathToFile) ? f.catalogGraph : Path.GetFullPath(f.fullPathToFile);
                    o.FilterIndex = Properties.Settings.Default.Setting20 + 1;

                    if (o.ShowDialog() == DialogResult.OK)
                    {
                        GetLastOpened(o.FileName);
                        cbFileName.Text = lastOpenedFiles[o.FileName];
                        ChoiseFile(o.FileName);

                        string[] split = o.Filter.Split('|');
                        for (int i = 1; i < split.Length; i = i + 2)
                            if (split[i].Remove(0, 1) == Path.GetExtension(o.FileName))
                            {
                                Properties.Settings.Default.Setting20 = (int)(i / 2);
                                Properties.Settings.Default.Save();
                                break;
                            }
                    }
                }
                catch (Exception ex) { f.iw.ErrorInformation("Ошибка при загрузке файла", ex.ToString(), false); }
            };
        }

        private void ChoiseFile(string s)
        {
            if (Path.GetExtension(s) != ".grv")
            {
                kryptonPanel2.Enabled = true;
                kryptonPanel3.Enabled = true;
                kryptonPanel4.Enabled = true;
                GraphSplitterBox.Enabled = true;
                LoadParams(s);
            }
            else
            {
                kryptonPanel2.Enabled = false;
                kryptonPanel3.Enabled = false;
                kryptonPanel4.Enabled = false;
                GraphSplitterBox.Enabled = false;
            }
        }

        private void LoadParams(string patFile)
        {
            try
            {
                ListAllParams.Items.Clear();

                FileInfo file = new FileInfo(patFile);
                f.fullPathToFile = patFile;
                tbFileName.Text = patFile;
                //cbFileName.Text = patFile;
                using (FileStream fs = new FileStream(patFile, FileMode.Open, FileAccess.Read))
                using (StreamReader sr = new StreamReader(fs))
                {
                    string curline = sr.ReadLine();
                    if (!string.IsNullOrEmpty(GraphSplitterBox.Text))//Properties.Settings.Default.GraphSplitter))
                    {
                        curline = curline.Replace(GraphSplitterBox.Text.Replace("\"", ""), " ");
                        //curline = curline.Replace(Properties.Settings.Default.GraphSplitter.Replace("\"", ""), " ");
                    }

                    var items = curline.Split(' ');
                    foreach (var item in items)
                    {
                        ListAllParams.Items.Add(item);
                    }

                    numTime.Maximum = ListAllParams.Items.Count;


                }
            }
            catch (Exception ex) { f.iw.ErrorInformation("Ошибка при загрузке параметров", ex.ToString(), false); }
        }

        private int CheckLastOpened()
        {
            return Properties.Settings.Default.LastOpened.Split(';').Length;
        }
        /// <summary>
        /// Получение последних открытых файлов
        /// </summary>
        /// <param name="text"></param>
        public void GetLastOpened(string text)
        {
            try
            {
                int x = CheckLastOpened();
                if (x <= 5)
                {
                    if (!lastOpenedFiles.ContainsKey((text)))
                    {
                        if (x == 0)
                            Properties.Settings.Default.LastOpened += text;
                        else
                            Properties.Settings.Default.LastOpened += ";" + text;
                        lastOpenedFiles.Add((text), Path.GetFileName(text));
                    }
                }
                else
                {
                    if (!lastOpenedFiles.ContainsKey((text)))
                    {
                        string[] _s = Properties.Settings.Default.LastOpened.Split(';');
                        for (int i = 0; i < _s.Length; i++)
                        {
                            if (i != _s.Length - 1)
                                _s[i] = _s[i + 1];
                        }
                        _s[_s.Length - 1] = text;
                        Properties.Settings.Default.LastOpened = "";
                        lastOpenedFiles = new Dictionary<string, string>();
                        for (int i = 0; i < _s.Length; i++)
                        {
                            if (i != 0)
                                Properties.Settings.Default.LastOpened += ";";
                            Properties.Settings.Default.LastOpened += _s[i];

                            if (!lastOpenedFiles.ContainsKey((_s[i])))
                                lastOpenedFiles.Add((_s[i]), Path.GetFileName(_s[i]));
                        }

                    }
                    /*lastOpenedFiles.Remove(lastOpenedFiles.Keys.ToArray()[0]);
                    lastOpenedFiles.Add(Path.GetFileName(text), text);*/
                }

                Properties.Settings.Default.Save();
            }
            catch (Exception ex) { f.iw.ErrorInformation("Ошибка при загрузке последних открытых файлов", ex.ToString(), false); }
        }

        private void ListAllParams_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach(var t in ListAllParams.SelectedItems)
            {
                if(ListParams.Items.Contains(t.ToString()))
                {
                    f.iw.CommonInformation("Выбор параметров", "Данный параметр уже выбран в качестве добавляемого", false);
                    //MessageBox.Show("Данный параметр уже выбран в качестве добавляемого");
                    ListAllParams.SelectedItems.Remove(t.ToString());
                    break;
                }
            }

            kryptonLabel10.Text = $"Кол-во выбранных:{ListAllParams.SelectedItems.Count}";
        }

        private void bAddParams_Click(object sender, EventArgs e)
        {
            foreach(var t in ListAllParams.SelectedItems)
                ListParams.Items.Add(t);
            ListAllParams.SelectedItems.Clear();
        }

        private void LoadFileData_Load(object sender, EventArgs e)
        {
            try
            {
                cb_XAxisParam.SelectedIndex = Properties.Settings.Default.selectedTimeParam;
                numTime.Value = Properties.Settings.Default.timeNumber;
                cb_AxeTitle.SelectedIndex = Properties.Settings.Default.AxeTitle;

                if (!string.IsNullOrEmpty(f.fullPathToConfig))
                {
                    kryptonCheckBox1.Checked = true;
                    tbChoiseColor.Text = f.fullPathToConfig;
                }

                if (cb_XAxisParam.SelectedIndex == 0)
                {
                    tb_Delitel.Enabled = false;
                    TimeFormatBox.Enabled = true;
                    exitTimeFormat.Enabled = true;
                }
                else
                {
                    TimeFormatBox.Enabled = false;
                    exitTimeFormat.Enabled = false;
                    tb_Delitel.Enabled = true;
                }

                GraphSplitterBox.Text = Properties.Settings.Default.GraphSplitter;
                TimeFormatBox.SelectedItem = Properties.Settings.Default.FormatFileTime;
                exitTimeFormat.SelectedItem = Properties.Settings.Default.exitFormatFile;
                tb_Delitel.Text = Properties.Settings.Default.FormatFileIndex;


                fileCount = Directory.GetFiles(f.catalog, "*.col", System.IO.SearchOption.TopDirectoryOnly);
                cbChoiseColors.Items.Clear();
                for (int i = 0; i < fileCount.Length; i++)
                    cbChoiseColors.Items.Add(Path.GetFileNameWithoutExtension(fileCount[i]));

                cbChoiseColors.SelectedItem = Path.GetFileNameWithoutExtension(Properties.Settings.Default.DefaultColors);

                if (!string.IsNullOrEmpty(f.fullPathToFile) && File.Exists(f.fullPathToFile))
                {
                    cbFileName.Text = f.fullPathToFile;
                    LoadParams(f.fullPathToFile);
                }

                string[] sLast = Properties.Settings.Default.LastOpened.Split(';');
                for (int i = 0; i < sLast.Length; i++)
                {
                    if (sLast[i] != "" && !lastOpenedFiles.ContainsKey((sLast[i])))
                        lastOpenedFiles.Add((sLast[i]), Path.GetFileName(sLast[i]));
                }


                cbFieldChoise.Items.Clear();
                for (int i = 0; i < f.Plot.Multiplot.GetPlots().Length; i++)
                {
                    cbFieldChoise.Items.Add("Поле" + (i + 1).ToString());
                }
                cbFieldChoise.Text = "Поле1";
            }
            catch (Exception ex) { f.iw.ErrorInformation("Ошибка при загрузке данных", ex.ToString(), false); }

        }

        private void bDelParams_Click(object sender, EventArgs e)
        {
            if(ListParams.Items.Count>0 && ListParams.SelectedItems.Count > 0)
            {
               /* for (int i = 0; i < ListParams.Items.Count; i++)
                    if(ListParams.SelectedItems.Contains(ListParams.Items[i]))
                        ListParams.Items.Remove(ListParams.SelectedItems[i]);*/
                //foreach (var t in ListParams.Items)
                    ListParams.Items.Remove(ListParams.SelectedItem.ToString());

            }
        }



        private async void bComplite_Click(object sender, EventArgs e)
        {
            try
            {
                Properties.Settings.Default.FormatFileTime = TimeFormatBox.SelectedItem.ToString();
                Properties.Settings.Default.exitFormatFile = exitTimeFormat.SelectedItem.ToString();
                Properties.Settings.Default.selectedTimeParam = cb_XAxisParam.SelectedIndex;
                Properties.Settings.Default.AxeTitle = cb_AxeTitle.SelectedIndex;

                if (cb_XAxisParam.SelectedIndex == 0)
                {

                    Properties.Settings.Default.exitFormatFile = exitTimeFormat.SelectedItem.ToString();
                    GetDelitel();
                    Properties.Settings.Default.timeNumber = 1;
                }
                else
                {
                    Properties.Settings.Default.exitFormatFile = "Другое";
                    Properties.Settings.Default.FormatFileIndex = tb_Delitel.Text;
                    Properties.Settings.Default.timeNumber = (int)numTime.Value;
                }
                Properties.Settings.Default.GraphSplitter = GraphSplitterBox.Text;
                Properties.Settings.Default.Save();

                ind = cbFieldChoise.SelectedIndex;
            }
            catch (Exception ex) { f.iw.ErrorInformation("Ошибка при сохранении настроек по умолчанию", ex.ToString(), false); }
            await Task.Run(()=>LoadGraphData());

            //TestLoad();
        }
        int ind = -1;
        private void LoadGraphData()
        {
            string er = "";
            try
            {
                int prec = 0;
                
                Stopwatch watch = new Stopwatch();
                watch.Start();
                using (FileStream fs = new FileStream(f.fullPathToFile, FileMode.Open, FileAccess.Read))
                using (BufferedStream bf = new BufferedStream(fs))
                using (StreamReader sr = new StreamReader(bf))
                {                   
                    int oldCountParam = f.graph[ind].Count;
                    string curline = sr.ReadLine();
                    curline = curline.Replace(Properties.Settings.Default.GraphSplitter.Replace("\"", ""), " ");
                    string[] splitData = curline.Split(' ');
                    List<int> index = new List<int>();
                    List<double[]> ss = new List<double[]>();
                    TreeNode treePath = null;
                    
                    string[] paramCont = Properties.Settings.Default.GraphContainsText.Split(';');
                    string[] colors = Properties.Settings.Default.GraphContainsColor.Split(';');
                    string[] unit = Properties.Settings.Default.GraphContainsUnit.Split(';');

                    ScottPlot.Palettes.Dark col = new Dark();
                    string num = "";
                    this.Invoke((Action)(() => { bComplite.Enabled = false; this.Cursor = Cursors.WaitCursor; }));
                    this.Invoke((Action)(() =>
                    {
                        if (!f.TreeData.Nodes[cbFieldChoise.Text].Nodes.ContainsKey(Path.GetFileName(f.fullPathToFile)))
                        {
                            f.TreeData.Nodes[cbFieldChoise.Text].Nodes.Add(Path.GetFileName(f.fullPathToFile), Path.GetFileName(f.fullPathToFile), 15, 15);                            
                        }

                        if (f.TreeData.Nodes[cbFieldChoise.Text].Nodes[Path.GetFileName(f.fullPathToFile)].Index == 0)
                            num = "";
                        else
                            num = f.TreeData.Nodes[cbFieldChoise.Text].Nodes[Path.GetFileName(f.fullPathToFile)].Index.ToString();
                        
                    }));

                    for (int i = 0; i < splitData.Length; i++)
                    {
                        if (ListParams.Items.Contains(splitData[i]))
                        {
                            index.Add(i);

                            string graphLabel = splitData[i];

                            graphLabel += num;

                            f.graph[ind].Add(new ScottSeries()
                            {
                                //Label = splitData[i],
                                LegendText = graphLabel,//splitData[i],
                                LineColor = col.GetColor(i),
                                FullPathToFile = f.fullPathToFile,
                                LineWidth = 1,
                                Width = 1
                            });
                            
                            this.Invoke((Action)(() =>
                             {
                                 treePath = f.TreeData.Nodes[cbFieldChoise.Text].Nodes[Path.GetFileName(f.graph[ind][f.graph[ind].Count - 1].FullPathToFile)].Nodes.Add(f.graph[ind][f.graph[ind].Count - 1].LegendText, f.graph[ind][f.graph[ind].Count - 1].LegendText, 14, 14);
                                 f.graph[ind][f.graph[ind].Count - 1].TreePath = treePath.FullPath;
                             }));
                        }
                    }

                    double del = double.Parse(tb_Delitel.Text, NumberStyles.Any, CultureInfo.InvariantCulture);
                    int k1 = 0, count = 0;
                    while ((curline = sr.ReadLine()) != null)
                    {
                        //var span = curline.AsSpan().Trim();
                         if (Properties.Settings.Default.GraphSplitter != "")
                         {
                             curline = curline.Replace(Properties.Settings.Default.GraphSplitter.Replace("\"", ""), " ");
                         }

                         splitData = curline.Split(' ');
                         double x = 0; string _s = "";
                         this.Invoke((Action)(() =>
                         {
                             _s = cb_XAxisParam.SelectedItem.ToString();
                         }));

                         if (_s == "Другой параметр")
                         {
                             x = double.Parse(splitData[(int)numTime.Value - 1], NumberStyles.Any, CultureInfo.InvariantCulture) / del;
                         }
                         else
                         {                            
                             x = double.Parse(splitData[0].Replace(",","."), NumberStyles.Any, CultureInfo.InvariantCulture) / del;
                         }

                         for (int i = oldCountParam; i < f.graph[ind].Count; i++)
                         {
                             double y = double.Parse(splitData[index[i - oldCountParam]].Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture);
                             f.graph[ind][i].AddPoint(x, y);
                         }
                        
                        /*var cols = GetColumns(curline, index.ToArray(), ' ');
                        for (int i = oldCountParam; i < f.graph[ind].Count; i++)
                        {
                            er = curline;
                            double y = double.Parse(cols[i - oldCountParam].Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture);
                            double x = double.Parse(GetColumns(curline, new int[] { 0 }, ' ')[0].Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture);
                            f.graph[ind][i].AddPoint(x, y);
                        }*/

                        int curPrec = (int)(((double)fs.Position / (double)fs.Length) * 100);
                        
                        if (curPrec >= prec + 5)
                        this.Invoke((Action)(() =>
                            {
                                progressBar1.Value = curPrec;
                                prec = curPrec;
                            }));
                    }

                    for (int i = oldCountParam; i < f.graph[ind].Count; i++)
                    {
                        f.graph[ind][i].UpdateDataSource();
                        f.graph[ind][i].IsVisible = false;
                        
                        this.Invoke((Action)(() => f.graph[ind][i].UnitX = exitTimeFormat.SelectedItem.ToString()));

                        this.Invoke((Action)(() =>
                        {
                            if (cbChoiseColors.SelectedItem != null || (!string.IsNullOrEmpty(tbChoiseColor.Text) && File.Exists(tbChoiseColor.Text)))
                            {
                                for (int k = 0; k < paramCont.Length; k++)
                                    if (f.graph[ind][i].LegendText.Contains(paramCont[k]))
                                    {
                                        f.graph[ind][i].LineColor = ScottPlot.Color.FromARGB(Convert.ToInt32(colors[k]));
                                        f.graph[ind][i].Unit = unit[k];
                                    }

                            }
                        }));

                        f.Plot.Multiplot.GetPlot(ind).PlottableList.Add(f.graph[ind][i]);
                        //f.Plot.Multiplot.GetPlot(cbChoiseColors.SelectedIndex).PlottableList.Add(f.graph[i]);
                    }
                    watch.Stop();
                    //this.Invoke((Action)(() => this.Visible = true));
                    this.Invoke((Action)(() => { bComplite.Enabled = true; this.Cursor = Cursors.Default; }));
                    
                    /*this.Invoke((Action)(() => f.SetInfo(String.Format("Название файла:{0}\nЗагружены графики:{1}\nКонфигурация:{2}\n" +
                        "Время загрузки:{3}:{4}\n", Path.GetFileName(f.fullPathToFile), ListParams.Items.Count, cbChoiseColors.SelectedItem == null? "Отсутствует": cbChoiseColors.SelectedItem.ToString(),
                        watch.Elapsed.Seconds, watch.Elapsed.Milliseconds))));*/

                    this.Invoke((Action)(() => f.iw.CommonInformation("Загрузка графиков", $"Данные успешно загружены.\n" +
                        String.Format("Название файла:{0}\nЗагружены графики:{1}\nКонфигурация:{2}\n" +
                        "Время загрузки:{3}:{4}\n", Path.GetFileName(f.fullPathToFile), ListParams.Items.Count, cbChoiseColors.SelectedItem == null ? "Отсутствует" : cbChoiseColors.SelectedItem.ToString(),
                        watch.Elapsed.Seconds, watch.Elapsed.Milliseconds), true)));


                    this.Invoke((Action)(() => ListParams.Items.Clear()));

                    //MessageBox.Show("Загрузка параметров завершена");
                };
            }
            catch (Exception ex) { this.Invoke((Action)(() => f.iw.ErrorInformation("Ошибка загрузки параметров", ex.ToString(), true))); }
        }

        #region Параллельная обработка
        private readonly BlockingCollection<string> _quere = new BlockingCollection<string>();

        private void ReadFile(string file)
        {
            try
            {
                Stopwatch sw = new Stopwatch();
                sw.Start();
                using (StreamReader reader = new StreamReader(file))
                {
                    string line = "";
                    while ((line = reader.ReadLine()) != null)
                    {
                        _quere.Add(line);
                    }
                }

                sw.Stop();
                this.Invoke((Action)(() => f.SetInfo(String.Format("Чтение файла\nНазвание файла:{0}\nЗагружены графики:{1}\nКонфигурация:{2}\n" +
                        "Время загрузки:{3}:{4}\n", Path.GetFileName(f.fullPathToFile), ListParams.Items.Count, cbChoiseColors.SelectedItem == null ? "Отсутствует" : cbChoiseColors.SelectedItem.ToString(),
                        sw.Elapsed.Seconds, sw.Elapsed.Milliseconds))));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                _quere.CompleteAdding();
            }
        }

        private void ProcessLines(int oldCountParam, List<int> index)
        {
            try
            {
                Stopwatch sw = new Stopwatch();
                sw.Start();
                int l = 0;
                double del = double.Parse(tb_Delitel.Text, NumberStyles.Any, CultureInfo.InvariantCulture);
                foreach (string line in _quere.GetConsumingEnumerable())
                {
                    if (l > 0)
                    {
                        string _line = "";
                        if (Properties.Settings.Default.GraphSplitter != "")
                        {
                            _line = line.Replace(Properties.Settings.Default.GraphSplitter.Replace("\"", ""), " ");
                        }

                        string[] splitData = _line.Split(' ');
                        double x = 0; string _s = "";
                        this.Invoke((Action)(() =>
                        {
                            _s = cb_XAxisParam.SelectedItem.ToString();
                        }));

                        if (_s == "Другой параметр")
                        {
                            x = double.Parse(splitData[(int)numTime.Value - 1], NumberStyles.Any, CultureInfo.InvariantCulture) / del;
                        }
                        else
                        {
                            x = double.Parse(splitData[0].Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture) / del;
                        }

                        for (int i = oldCountParam; i < f.graph[ind].Count; i++)
                        {
                            double y = double.Parse(splitData[index[i - oldCountParam]].Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture);
                            f.graph[ind][i].AddPoint(x, y);
                        }
                    }
                    l++;
                }
                string[] paramCont = Properties.Settings.Default.GraphContainsText.Split(';');
                string[] colors = Properties.Settings.Default.GraphContainsColor.Split(';');
                string[] unit = Properties.Settings.Default.GraphContainsUnit.Split(';');


                for (int i = oldCountParam; i < f.graph[ind].Count; i++)
                {
                    f.graph[ind][i].UpdateDataSource();
                    f.graph[ind][i].IsVisible = false;

                    this.Invoke((Action)(() => f.graph[ind][i].UnitX = exitTimeFormat.SelectedItem.ToString()));

                    this.Invoke((Action)(() =>
                    {
                        if (cbChoiseColors.SelectedItem != null || (!string.IsNullOrEmpty(tbChoiseColor.Text) && File.Exists(tbChoiseColor.Text)))
                        {
                            for (int k = 0; k < paramCont.Length; k++)
                                if (f.graph[ind][i].LegendText.Contains(paramCont[k]))
                                {
                                    f.graph[ind][i].LineColor = ScottPlot.Color.FromARGB(Convert.ToInt32(colors[k]));
                                    f.graph[ind][i].Unit = unit[k];
                                }

                        }
                    }));

                    f.Plot.Multiplot.GetPlot(ind).PlottableList.Add(f.graph[ind][i]);
                }

                sw.Stop();
                this.Invoke((Action)(() => f.SetInfo(String.Format("Обработка данных\nНазвание файла:{0}\nЗагружены графики:{1}\nКонфигурация:{2}\n" +
                        "Время загрузки:{3}:{4}\n", Path.GetFileName(f.fullPathToFile), ListParams.Items.Count, cbChoiseColors.SelectedItem == null ? "Отсутствует" : cbChoiseColors.SelectedItem.ToString(),
                        sw.Elapsed.Seconds, sw.Elapsed.Milliseconds))));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void LoadGraphData3()
        {
            try
            {
                int prec = 0;
                Stopwatch watch = new Stopwatch();
                watch.Start();
                using (FileStream fs = new FileStream(f.fullPathToFile, FileMode.Open, FileAccess.Read))
                using (BufferedStream bf = new BufferedStream(fs, 32686))
                using (StreamReader sr = new StreamReader(bf))
                {
                    int oldCountParam = f.graph[ind].Count;
                    string curline = sr.ReadLine();
                    curline = curline.Replace(Properties.Settings.Default.GraphSplitter.Replace("\"", ""), " ");
                    string[] splitData = curline.Split(' ');
                    List<int> index = new List<int>();
                    List<double[]> ss = new List<double[]>();
                    TreeNode treePath = null;

                    string[] paramCont = Properties.Settings.Default.GraphContainsText.Split(';');
                    string[] colors = Properties.Settings.Default.GraphContainsColor.Split(';');
                    string[] unit = Properties.Settings.Default.GraphContainsUnit.Split(';');

                    ScottPlot.Palettes.Dark col = new Dark();
                    string num = "";
                    this.Invoke((Action)(() => { bComplite.Enabled = false; this.Cursor = Cursors.WaitCursor; }));
                    this.Invoke((Action)(() =>
                    {
                        if (!f.TreeData.Nodes[cbFieldChoise.Text].Nodes.ContainsKey(Path.GetFileName(f.fullPathToFile)))
                        {
                            f.TreeData.Nodes[cbFieldChoise.Text].Nodes.Add(Path.GetFileName(f.fullPathToFile), Path.GetFileName(f.fullPathToFile), 15, 15);
                        }

                        if (f.TreeData.Nodes[cbFieldChoise.Text].Nodes[Path.GetFileName(f.fullPathToFile)].Index == 0)
                            num = "";
                        else
                            num = f.TreeData.Nodes[cbFieldChoise.Text].Nodes[Path.GetFileName(f.fullPathToFile)].Index.ToString();

                    }));

                    for (int i = 0; i < splitData.Length; i++)
                    {
                        if (ListParams.Items.Contains(splitData[i]))
                        {
                            index.Add(i);

                            string graphLabel = splitData[i];

                            graphLabel += num;

                            f.graph[ind].Add(new ScottSeries()
                            {
                                //Label = splitData[i],
                                LegendText = graphLabel,//splitData[i],
                                LineColor = col.GetColor(i),
                                FullPathToFile = f.fullPathToFile,
                                LineWidth = 1,
                                Width = 1
                            });

                            this.Invoke((Action)(() =>
                            {
                                treePath = f.TreeData.Nodes[cbFieldChoise.Text].Nodes[Path.GetFileName(f.graph[ind][f.graph[ind].Count - 1].FullPathToFile)].Nodes.Add(f.graph[ind][f.graph[ind].Count - 1].LegendText, f.graph[ind][f.graph[ind].Count - 1].LegendText, 14, 14);
                                f.graph[ind][f.graph[ind].Count - 1].TreePath = treePath.FullPath;
                            }));
                        }
                    }

                    Task readerTask = Task.Run(() => ReadFile(f.fullPathToFile));

                    Task processorTask = Task.Run(() => ProcessLines(oldCountParam, index));

                    Task.WaitAll(readerTask, processorTask);
                                        

                    /*for (int i = oldCountParam; i < f.graph[ind].Count; i++)
                    {
                        f.graph[ind][i].UpdateDataSource();
                        f.graph[ind][i].IsVisible = false;

                        this.Invoke((Action)(() => f.graph[ind][i].UnitX = exitTimeFormat.SelectedItem.ToString()));

                        this.Invoke((Action)(() =>
                        {
                            if (cbChoiseColors.SelectedItem != null || (!string.IsNullOrEmpty(tbChoiseColor.Text) && File.Exists(tbChoiseColor.Text)))
                            {
                                for (int k = 0; k < paramCont.Length; k++)
                                    if (f.graph[ind][i].LegendText.Contains(paramCont[k]))
                                    {
                                        f.graph[ind][i].LineColor = ScottPlot.Color.FromARGB(Convert.ToInt32(colors[k]));
                                        f.graph[ind][i].Unit = unit[k];
                                    }

                            }
                        }));

                        f.Plot.Multiplot.GetPlot(ind).PlottableList.Add(f.graph[ind][i]);
                        //f.Plot.Multiplot.GetPlot(cbChoiseColors.SelectedIndex).PlottableList.Add(f.graph[i]);
                    }*/
                    watch.Stop();
                    //this.Invoke((Action)(() => this.Visible = true));
                    this.Invoke((Action)(() => { bComplite.Enabled = true; this.Cursor = Cursors.Default; }));

                    this.Invoke((Action)(() => f.SetInfo(String.Format("Название файла:{0}\nЗагружены графики:{1}\nКонфигурация:{2}\n" +
                        "Время загрузки:{3}:{4}\n", Path.GetFileName(f.fullPathToFile), ListParams.Items.Count, cbChoiseColors.SelectedItem == null ? "Отсутствует" : cbChoiseColors.SelectedItem.ToString(),
                        watch.Elapsed.Seconds, watch.Elapsed.Milliseconds))));
                    this.Invoke((Action)(() => ListParams.Items.Clear()));

                    MessageBox.Show("Загрузка параметров завершена");
                };
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }
        #endregion

        #region Вариант загрузки (Хорошо грузит единичные параметры
        private void LoadGraphData2()
        {
            try
            {
                int prec = 0;
                Stopwatch watch = new Stopwatch();
                watch.Start();
                using (FileStream fs = new FileStream(f.fullPathToFile, FileMode.Open, FileAccess.Read))
                using (BufferedStream bf = new BufferedStream(fs, 32686))
                using (StreamReader sr = new StreamReader(bf))
                {
                    int oldCountParam = f.graph[ind].Count;
                    string curline = sr.ReadLine();
                    curline = curline.Replace(Properties.Settings.Default.GraphSplitter.Replace("\"", ""), " ");
                    string[] splitData = curline.Split(' ');
                    List<int> index = new List<int>();
                    List<double[]> ss = new List<double[]>();
                    TreeNode treePath = null;

                    string[] paramCont = Properties.Settings.Default.GraphContainsText.Split(';');
                    string[] colors = Properties.Settings.Default.GraphContainsColor.Split(';');
                    string[] unit = Properties.Settings.Default.GraphContainsUnit.Split(';');

                    ScottPlot.Palettes.Dark col = new Dark();
                    string num = "";
                    this.Invoke((Action)(() => { bComplite.Enabled = false; this.Cursor = Cursors.WaitCursor; }));
                    this.Invoke((Action)(() =>
                    {
                        if (!f.TreeData.Nodes[cbFieldChoise.Text].Nodes.ContainsKey(Path.GetFileName(f.fullPathToFile)))
                        {
                            f.TreeData.Nodes[cbFieldChoise.Text].Nodes.Add(Path.GetFileName(f.fullPathToFile), Path.GetFileName(f.fullPathToFile), 15, 15);
                        }

                        if (f.TreeData.Nodes[cbFieldChoise.Text].Nodes[Path.GetFileName(f.fullPathToFile)].Index == 0)
                            num = "";
                        else
                            num = f.TreeData.Nodes[cbFieldChoise.Text].Nodes[Path.GetFileName(f.fullPathToFile)].Index.ToString();

                    }));

                    for (int i = 0; i < splitData.Length; i++)
                    {
                        if (ListParams.Items.Contains(splitData[i]))
                        {
                            index.Add(i);

                            string graphLabel = splitData[i];

                            graphLabel += num;

                            f.graph[ind].Add(new ScottSeries()
                            {
                                //Label = splitData[i],
                                LegendText = graphLabel,//splitData[i],
                                LineColor = col.GetColor(i),
                                FullPathToFile = f.fullPathToFile,
                                LineWidth = 1,
                                Width = 1
                            });

                            this.Invoke((Action)(() =>
                            {
                                treePath = f.TreeData.Nodes[cbFieldChoise.Text].Nodes[Path.GetFileName(f.graph[ind][f.graph[ind].Count - 1].FullPathToFile)].Nodes.Add(f.graph[ind][f.graph[ind].Count - 1].LegendText, f.graph[ind][f.graph[ind].Count - 1].LegendText, 14, 14);
                                f.graph[ind][f.graph[ind].Count - 1].TreePath = treePath.FullPath;
                            }));
                        }
                    }

                    double del = double.Parse(tb_Delitel.Text, NumberStyles.Any, CultureInfo.InvariantCulture);
                    int k1 = 0, count = 0;
                    while ((curline = sr.ReadLine()) != null)
                    {
                        var span = curline.AsSpan().Trim();

                        if (Properties.Settings.Default.GraphSplitter != "")
                        {
                            //curline = curline.Replace(Properties.Settings.Default.GraphSplitter.Replace("\"", ""), " ");
                        }

                        /*splitData = curline.Split(' ');
                        double x = 0; string _s = "";
                        this.Invoke((Action)(() =>
                        {
                            _s = cb_XAxisParam.SelectedItem.ToString();
                        }));

                        if (_s == "Другой параметр")
                        {
                            x = double.Parse(splitData[(int)numTime.Value - 1], NumberStyles.Any, CultureInfo.InvariantCulture) / del;
                        }
                        else
                        {
                            x = double.Parse(splitData[0].Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture) / del;
                        }

                        for (int i = oldCountParam; i < f.graph[ind].Count; i++)
                        {
                            double y = double.Parse(splitData[index[i - oldCountParam]].Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture);
                            f.graph[ind][i].AddPoint(x, y);
                        }*/

                        for (int i = oldCountParam; i < f.graph[ind].Count; i++)
                        {
                            (double x, double y) = GetDoubleFromSpan(span, 0, index[i - oldCountParam]);

                            f.graph[ind][i].AddPoint(x, y);
                        }

                        int curPrec = (int)(((double)fs.Position / (double)fs.Length) * 100);

                        if (curPrec >= prec + 5)
                            this.Invoke((Action)(() =>
                            {
                                progressBar1.Value = curPrec;
                                prec = curPrec;
                            }));
                    }

                    for (int i = oldCountParam; i < f.graph[ind].Count; i++)
                    {
                        f.graph[ind][i].UpdateDataSource();
                        f.graph[ind][i].IsVisible = false;

                        this.Invoke((Action)(() => f.graph[ind][i].UnitX = exitTimeFormat.SelectedItem.ToString()));

                        this.Invoke((Action)(() =>
                        {
                            if (cbChoiseColors.SelectedItem != null || (!string.IsNullOrEmpty(tbChoiseColor.Text) && File.Exists(tbChoiseColor.Text)))
                            {
                                for (int k = 0; k < paramCont.Length; k++)
                                    if (f.graph[ind][i].LegendText.Contains(paramCont[k]))
                                    {
                                        f.graph[ind][i].LineColor = ScottPlot.Color.FromARGB(Convert.ToInt32(colors[k]));
                                        f.graph[ind][i].Unit = unit[k];
                                    }

                            }
                        }));

                        f.Plot.Multiplot.GetPlot(ind).PlottableList.Add(f.graph[ind][i]);
                        //f.Plot.Multiplot.GetPlot(cbChoiseColors.SelectedIndex).PlottableList.Add(f.graph[i]);
                    }
                    watch.Stop();
                    //this.Invoke((Action)(() => this.Visible = true));
                    this.Invoke((Action)(() => { bComplite.Enabled = true; this.Cursor = Cursors.Default; }));

                    this.Invoke((Action)(() => f.SetInfo(String.Format("Название файла:{0}\nЗагружены графики:{1}\nКонфигурация:{2}\n" +
                        "Время загрузки:{3}:{4}\n", Path.GetFileName(f.fullPathToFile), ListParams.Items.Count, cbChoiseColors.SelectedItem == null ? "Отсутствует" : cbChoiseColors.SelectedItem.ToString(),
                        watch.Elapsed.Seconds, watch.Elapsed.Milliseconds))));
                    this.Invoke((Action)(() => ListParams.Items.Clear()));

                    MessageBox.Show("Загрузка параметров завершена");
                };
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        public static (double, double) GetDoubleFromSpan(ReadOnlySpan<char> data, int index1, int index2)
        {
            int pos = 0;
            int currentIndex = 0;
            double value1 = 0, value2 = 0;
            bool found1 = false, found2 = false;

            while (pos < data.Length)
            {
                while (pos < data.Length && data[pos] == ' ')
                    pos++;
                if (pos >= data.Length)
                    break;

                int start = pos;
                while (pos < data.Length && data[pos] != ' ')
                    pos++;

                if (currentIndex == index1)
                {
                    value1 = ParseDouble(data.Slice(start, pos - start));
                    found1 = true;
                }
                else if (currentIndex == index2)
                {
                    value2 = ParseDouble(data.Slice(start, pos - start));
                    found2 = true;
                }

                currentIndex++;

                if (found1 && found2)
                    break;
            }

            return (value1, value2);
        }

        private static double ParseDouble(ReadOnlySpan<char> span)
        {
            string temp = span.ToString();
            return double.Parse(temp, CultureInfo.InvariantCulture);

        }
        #endregion



        #region --Новая загрузка параметров--

        private FastParamReader paramReader = new FastParamReader();
        private string dataFile = @"S:\02 Графики испытаний\ОО №1\2025-07-15_АПНК_х_ВДР_ДР_ПП\2025-07-15 14-24-34 КА 153-02 #186542-2С43.Опытный-КК - канал 1.csv";
        private void TestLoad()
        {
            /*if (ListAllParams.SelectedIndices.Count == 0)
            {
                MessageBox.Show("Выберите параметры");
                return;
            }

            paramReader.PrepareColumns(dataFile, ListAllParams);
            var data = paramReader.ReadSelectedData(dataFile);*/

            using (StreamReader reader = new StreamReader(dataFile))
            {
                Stopwatch sw = new Stopwatch();
                sw.Start();
                string line;
                List<string> cols = new List<string>();
                while ((line = reader.ReadLine()) != null)
                {
                    cols = GetColumns(line, new int[] { 0, 1 }, ' ');
                }
                sw.Stop();
                MessageBox.Show($"{sw.Elapsed.TotalSeconds}");
            };
        }

        static List<string> GetColumns(string line, int[] columnNumbers, char delimiter = ' ')
        {
            try
            {
                var result = new List<string>();
                
                // Сортируем номера столбцов по возрастанию — так эффективнее
                Array.Sort(columnNumbers);

                int currentColumn = 1; // текущий номер столбца
                int startIndex = 0;   // начало текущего столбца

                for (int i = 0; i < columnNumbers.Length; i++)
                {
                    int targetColumn = columnNumbers[i];

                    // Пропускаем столбцы до целевого
                    while (currentColumn < targetColumn)
                    {
                        int pos = line.IndexOf(delimiter, startIndex);
                        if (pos == -1) return result; // не хватило разделителей
                        startIndex = pos + 1;
                        currentColumn++;
                    }

                    // Находим конец целевого столбца (следующий разделитель или конец строки)
                    int endIndex = line.IndexOf(delimiter, startIndex);
                    if (endIndex == -1) endIndex = line.Length;

                    string columnValue = line.Substring(startIndex, endIndex - startIndex);
                    result.Add(columnValue);

                    // Перемещаем указатель на начало следующего столбца
                    startIndex = endIndex + 1;
                    currentColumn++;
                }

                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{line}");
                return null;
            }
            
        }


        #endregion


        #region --Выбор файла конфигурации--
        private void kryptonCheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (kryptonCheckBox1.Checked)
            {
                tbChoiseColor.Enabled = true;
                bChoiseConf.Enabled = true;
                cbChoiseColors.Enabled = false;
                cbChoiseColors.SelectedIndex = -1;                
            }
            else
            {
                tbChoiseColor.Enabled = false;
                bChoiseConf.Enabled = false;
                cbChoiseColors.Enabled = true;
                tbChoiseColor.Text = "";
                f.fullPathToConfig = "";
            }
        }

        private void bChoiseConf_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog o = new OpenFileDialog())
            {
                o.Filter = "Конфигурация|*.col";
                o.InitialDirectory = f.catalog;

                if (o.ShowDialog() == DialogResult.OK)
                {
                    tbChoiseColor.Text = o.FileName;
                    f.fullPathToConfig = o.FileName;
                    LoadConfigParams(o.FileName);
                }
            };
        }

        private void cbChoiseColors_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadConfigParams(fileCount[cbChoiseColors.SelectedIndex]);
        }

        private void LoadConfigParams(string file)
        {
            try
            {
                FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);

                string curline;

                string[] _name = new string[0];
                int[] _color = new int[0];
                string[] _unit = new string[0];

                while ((curline = sr.ReadLine()) != null)
                {
                    Array.Resize(ref _name, _name.Length + 1);
                    Array.Resize(ref _color, _color.Length + 1);
                    Array.Resize(ref _unit, _unit.Length + 1);
                    _name[_name.Length - 1] = curline.Split(';')[0];
                    _color[_color.Length - 1] = Convert.ToInt32(curline.Split(';')[1]);
                    _unit[_unit.Length - 1] = curline.Split(';')[2];
                }

                sr.Close();

                Properties.Settings.Default.GraphContainsText = string.Join(";", _name);
                Properties.Settings.Default.GraphContainsColor = string.Join(";", _color);
                Properties.Settings.Default.GraphContainsUnit = string.Join(";", _unit);
                if (cbChoiseColors.SelectedIndex != -1)
                    Properties.Settings.Default.DefaultColors = fileCount[cbChoiseColors.SelectedIndex];

            }
            catch (Exception ex) { /*_form2.Log(Form2.LogType.Err, "Файл конфигурации не соответствует. " + ex.ToString());*/ }
            Properties.Settings.Default.Save();
        }
        #endregion

        private void cbFileName_DropDown(object sender, EventArgs e)
        {
            try
            {
                string[] keys = lastOpenedFiles.Values.ToArray();
                cbFileName.Items.Clear();
                for (int i = 0; i < lastOpenedFiles.Count; i++)
                {
                    if (keys[i] != "")
                    {
                        ToolStripDropDownItem item = new ToolStripMenuItem();
                        item.Text = keys[i];
                        item.ToolTipText = lastOpenedFiles.Keys.ToArray()[i];
                        item.Enabled = true;
                        if (Path.GetExtension(keys[i]) == ".grv")
                        {
                            item.Image = Properties.Resources.ecg_40px;
                            cbFileName.Items.Add(item);
                        }
                        else
                        {
                            item.Image = Properties.Resources.default_file_icon;
                            cbFileName.Items.Add(item);
                        }

                        if (!File.Exists(lastOpenedFiles.Keys.ToArray()[i]))
                        {
                            item.Image = Properties.Resources.unavailable_80px;
                            //item.Text += " (файл не найден)";
                            item.Click += null;
                            item.Enabled = false;
                            cbFileName.Items.Add(item);
                        }

                    }
                }
            }
            catch (Exception ex) { f.iw.ErrorInformation("Ошибка при загрузке последних открытых файлов", ex.ToString(), false); }
        }

        private void cbFileName_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChoiseFile(((ToolStripMenuItem)cbFileName.SelectedItem).ToolTipText);
        }

        private void cbFieldChoise_DropDown(object sender, EventArgs e)
        {
            cbFieldChoise.Items.Clear();

            for (int i = 0; i < f.Plot.Multiplot.GetPlots().Length; i++)
            {
                cbFieldChoise.Items.Add("Поле" + (i+1).ToString());
            }
        }

        private void cbFileName_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Link;
            }
            else
                e.Effect = DragDropEffects.None;
        }

        private void cbFileName_DragDrop(object sender, DragEventArgs e)
        {
            string files = string.Empty;

            if (e.Data.GetData(DataFormats.FileDrop).GetType().Name == "String[]")
                files = ((string[])e.Data.GetData(DataFormats.FileDrop))[0];
            else
                files = (string)e.Data.GetData(DataFormats.FileDrop);

           // var files = e.Data.GetData(DataFormats.FileDrop);
            string[] format = Properties.Settings.Default.FormatFiles.Split('|');
            List<string> formats = new List<string>();

            for (int i = 0; i < format.Length; i= i + 2)
            {
                formats.Add(format[i + 1]);
            }


            try
            {
                if (formats.Contains("*" + Path.GetExtension(files)))
                {
                    GetLastOpened(files);
                    cbFileName.Text = lastOpenedFiles[files];
                    ChoiseFile(files);

                    /* string[] split = o.Filter.Split('|');
                     for (int i = 1; i < split.Length; i = i + 2)
                         if (split[i].Remove(0, 1) == Path.GetExtension(files[0]))
                         {
                             Properties.Settings.Default.Setting20 = (int)(i / 2);
                             Properties.Settings.Default.Save();
                             break;
                         }*/
                }
            }
            catch (Exception ex) { f.iw.ErrorInformation("Ошибка при переносе файла", ex.ToString(), false); }
        }

        private void LoadFileData_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
                e.Effect = DragDropEffects.None;
        }

        private void LoadFileData_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            string[] format = Properties.Settings.Default.FormatFiles.Split('|');
            List<string> formats = new List<string>();

            for (int i = 0; i < format.Length; i++)
            {
                formats.Add(format[i + 1]);
            }


            try
            {
                if (formats.Contains(Path.GetExtension(files[0])))
                {
                    GetLastOpened(files[0]);
                    cbFileName.Text = lastOpenedFiles[files[0]];
                    ChoiseFile(files[0]);

                    /* string[] split = o.Filter.Split('|');
                     for (int i = 1; i < split.Length; i = i + 2)
                         if (split[i].Remove(0, 1) == Path.GetExtension(files[0]))
                         {
                             Properties.Settings.Default.Setting20 = (int)(i / 2);
                             Properties.Settings.Default.Save();
                             break;
                         }*/
                }
            }
            catch (Exception ex) { f.iw.ErrorInformation("Ошибка при переносе файла", ex.ToString(), false); }
        }
    }
}


public class FastParamReader
{
    private List<int> selectedColumnStarts = new List<int>();
    private List<int> selectedColumnLengths = new List<int>();
    private char[] separators = new char[] { ' ' };

    // Загрузка заголовка и выбор колонок
    public void LoadHeaderAndSelectColumns(string filePath, KryptonListBox listBox)
    {
        using (var reader = new StreamReader(filePath))
        {
            string headerLine = reader.ReadLine();
            if (string.IsNullOrEmpty(headerLine))
                return;

            // Разбиваем заголовок, чтобы узнать имена параметров
            string[] headers = headerLine.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            // Заполняем ListBox
            listBox.Items.Clear();
            listBox.Items.AddRange(headers);
        }
    }

    // Подготовка индексов колонок после выбора в ListBox
    public void PrepareColumns(string filePath, KryptonListBox listBox)
    {
        using (var reader = new StreamReader(filePath))
        {
            string headerLine = reader.ReadLine();
            if (string.IsNullOrEmpty(headerLine))
                return;

            // Получаем выбранные индексы
            var selectedIndices = listBox.SelectedIndices;

            // Разбиваем заголовок с сохранением информации о позициях
            // Находим начальные позиции каждого слова
            List<int> allStarts = new List<int>();
            List<int> allLengths = new List<int>();

            bool inWord = false;
            int wordStart = 0;

            for (int i = 0; i < headerLine.Length; i++)
            {
                if (!inWord && headerLine[i] != ' ')
                {
                    inWord = true;
                    wordStart = i;
                }
                else if (inWord && (headerLine[i] == ' ' || i == headerLine.Length - 1))
                {
                    int length = i - wordStart;
                    if (i == headerLine.Length - 1 && headerLine[i] != ' ')
                        length++;

                    allStarts.Add(wordStart);
                    allLengths.Add(length);
                    inWord = false;
                }
            }

            // Сохраняем только выбранные колонки
            selectedColumnStarts.Clear();
            selectedColumnLengths.Clear();

            foreach (int idx in selectedIndices)
            {
                if (idx < allStarts.Count)
                {
                    selectedColumnStarts.Add(allStarts[idx]);
                    selectedColumnLengths.Add(allLengths[idx]);
                }
            }
        }
    }

    // Чтение данных только из выбранных колонок
    public List<List<double>> ReadSelectedData(string filePath)
    {
        var result = new List<List<double>>();

        using (var reader = new StreamReader(filePath))
        {
            // Пропускаем заголовок
            reader.ReadLine();

            string line;
            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var rowData = new List<double>();

                for (int i = 0; i < selectedColumnStarts.Count; i++)
                {
                    int start = selectedColumnStarts[i];
                    int length = sizeof(double);// selectedColumnLengths[i];
                    string token1 = line.Substring(sizeof(double), length+1).Trim();
                    if (start + length <= line.Length)
                    {
                        string token = line.Substring(start, length).Trim();
                        if (!string.IsNullOrEmpty(token))
                        {
                            // Замена запятой на точку для парсинга double
                            token = token.Replace(',', '.');
                            if (double.TryParse(token,
                                System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.InvariantCulture,
                                out double value))
                            {
                                rowData.Add(value);
                            }
                        }
                    }
                }

                if (rowData.Count > 0)
                    result.Add(rowData);
            }
        }

        return result;
    }
}
