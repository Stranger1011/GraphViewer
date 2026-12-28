using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.IO.MemoryMappedFiles;
using OxyPlot;
using OxyPlot.WindowsForms;
using OxyPlot.Series;
using OxyPlot.Annotations;
using OxyPlot.Axes;
using System.Threading;
using System.Drawing.Printing;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Globalization;
using System.Xml;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using Ionic.Zip;
using System.Net.Mail;
using System.Net;
using System.Collections;
using Microsoft.Office.Interop;
using System.Reflection;
using System.Drawing.Drawing2D;
using Gyro2.SelectedItems;
using Gyro2.GraphViewer;
using Newtonsoft.Json;
using OxyPlot.Legends;
using Krypton.Toolkit;
using Krypton.Ribbon;

namespace Gyro2
{

    public partial class Form2 : KryptonForm
    {
        public string[] dataName = new string[252];

        public string userName = "";

        public bool tempStatus = false;
        GraphSettings gs = null;
        public ColorPickerAxe cpa = null;
        public LinePicker lp = null;
        public PointPicker pp = null;
        public TextPicker tp = null;
        public RectangleArea ra = null;
        
        AxisPicker ap = null;
        LegendPicker LP = null;
        GridPicker gp = null;
        TrendLine tl = null;
        MaxMin mm = null;
        MathNormal mn = null;
        AboutProject aboutProject = null;
        SavePicture sp = new SavePicture();
        CurrentLocation cl = new CurrentLocation();
        LogViewer lv = new LogViewer();
        LoadSettings ls = null;
        ChoiseGraph cg = null;
        public GetPoints GetP;
        public AnnotationInfo AI = null;
        public InfoGraphTable igt = null;
        MiddleValue mv = null;
        cData _cData = null;
        GraphData gd = null;
        CuttingGraph cutG = null;
        ErrorCount ec = null;
        SendBat sb = null;
        LVDgrid lvd = null;
        ReportView rv = null;
        InfoPanel ip = null;
        Reports rep = null;
        ErrorCounter ercounter = null;
        DispForm df = null;
        MathCount mc = null;

        public LoadForm lf = null;

        public NotifyIcon not;

        public PlotModel m;
        public PlotModel m2 = new PlotModel();

        double bAxScale_min = 0, bAxScale_max = 10, lAxScale_min = 0, lAxScale_max = 10;
        public string[] AllPlotFiles = new string[1000];
        LineAnnotation ann;

        public LinearAxis bAxis = new LinearAxis()
        {
            Key = "Время",
            MajorGridlineStyle = LineStyle.Solid,
            MajorGridlineColor = OxyColors.LightGray,
            MajorGridlineThickness = 1,
            //bAxis.MajorStep = 1000;
            FontSize = 15,
            TitleFontSize = 13,
            //StringFormat = "0.00",


            MinorGridlineStyle = LineStyle.Dot,
            MinorGridlineColor = OxyColors.LightGray,
            MinorGridlineThickness = 0.5,
            //bAxis.MinorStep = 200;

            Position = AxisPosition.Bottom,         //Положение оси
            Title = "Время"



        };

        /*public DateTimeAxis bAxis = new DateTimeAxis()
        {

            Key = "Время",
            MajorGridlineStyle = LineStyle.Solid,
            MajorGridlineColor = OxyColors.LightGray,
            MajorGridlineThickness = 1,
            //bAxis.MajorStep = 1000;
            FontSize = 15,
            TitleFontSize = 13,
            //StringFormat = "0.00",


            MinorGridlineStyle = LineStyle.Dot,
            MinorGridlineColor = OxyColors.LightGray,
            MinorGridlineThickness = 0.5,
            //bAxis.MinorStep = 200;
            StringFormat = "dd-MM HH:mm:ss",
            Position = AxisPosition.Bottom,         //Положение оси
            Title = "Время"
        };*/

        public LinearAxis lAxis = new LinearAxis()
        {
            Key = "Параметр",
            MajorGridlineStyle = LineStyle.Solid,
            MajorGridlineColor = OxyColors.LightGray,
            MajorGridlineThickness = 1,
            //StringFormat = "0.00",
            //bAxis.MajorStep = 1000;
            FontSize = 15,
            TitleFontSize = 13,
            // StartPosition = 0,
            MinorGridlineStyle = LineStyle.Dot,
            MinorGridlineColor = OxyColors.LightGray,
            MinorGridlineThickness = 0.5,
            //bAxis.MinorStep = 200;

            Position = AxisPosition.Left,         //Положение оси
            Title = "Параметр"
        };

        GraphData GD;

        public IList<GraphList> GL = new List<GraphList>();
        public IList<ReportClass> RC = new List<ReportClass>();
        public IList<AnnList> AL = new List<AnnList>();
        //public IList<AnnPoints> AP = new List<AnnPoints>();

        //public IList<FunctionSeries> graphic = new List<FunctionSeries>();
        public IList<LineSeries> graphic = new List<LineSeries>();
        public IList<object> ModelAxes = new List<object>();

        IList<FunctionSeries> error = new List<FunctionSeries>();
        //public FunctionSeries f;
        public LineSeries f;
        ListBox.SelectedIndexCollection sc;

        public System.Diagnostics.Stopwatch stopWatch = new System.Diagnostics.Stopwatch();
        public TimeSpan ts;

        List<double> data2 = new List<double>();
        List<double> time = new List<double>();

        public string[] data;// = new string[1000000];
        //public string[] splitData;// = new string[1000000];

        //Настройки ProcessBar
        public int minimum = 0, maximum = 100, step = 1;

        public int[] checkCount = new int[9];
        public int CC = 0, countNewTableParam = 0;
        public double plotPosX1 = 0, plotPosY1 = 0, plotPosX2 = 0, plotPosY2 = 0, plotPosX3 = 0, plotPosY3 = 0;
        public int indexPoint = 0;
        public bool statusPoint = false, checkDraw = false;

        public int countProgress = 0;
        public object o = new object();
        public string[] allCatalog = Properties.Settings.Default.AllPath.Split('|');
        public string catalogGraph = Properties.Settings.Default.PathGraph;//"I:/03 2С/02 Графики испытаний/";
        public string catalog = Properties.Settings.Default.PathSystem;//"I:/03 2С/01 Программное обеспечение/Ivanov2/Gyro/Gyro/";
        public string catalogTemp = "", tempFile = "", catalogSave = "", srv_catalog = @"\\srv-share3\\Sector-222";

        public string projectName = "";
        FileStream fs;
        StreamReader sr;

        public string fullPathToFile, fileName, fileFolder;
        public string[] _fullPathToFile = new string[0];
        FileInfo file;


        public Dictionary<string, string> Units = new Dictionary<string, string>();

        private void AddUnits()
        {
            Units.Add(" ", " ");            //NULL
            Units.Add("м/с", "м/с");        //метр в секунду
            Units.Add("км/ч", "км/ч");      //километр в час
            Units.Add("⁰/с", "⁰/с");        //угл. градус в секунду            
            Units.Add("⁰/ч", "⁰/ч");        //угл. градус в час
            Units.Add("рад/с", "рад/с");    //радиан в час
            Units.Add("м/с^2", "м/с^2");    //метр на секунду в квадрате
            Units.Add("м", "м");            //метр
            Units.Add("км", "км");          //километр
            Units.Add("⁰", "⁰");            //угл. градус
            Units.Add("рад", "рад");        //радиан
            Units.Add("⁰С", "⁰С");          //градус Цельсия
            Units.Add("мА", "мА");          //миллиампер
        }
        

        public Form2()
        {
            InitializeComponent();
            not = notifyIcon1;
            GD = new GraphData(this);
            this.KeyPreview = true;
            отрисоватьГрафикСToolStripMenuItem.Enabled = false;
            /*catalogTemp = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Temp_Gyro/";
            if (!Directory.Exists(catalogTemp))
                Directory.CreateDirectory(catalogTemp);*/

            for (int i = 1; i < 6; i++)
            {
                toolStripComboBox2.Items.Add(i);
            }

            for (double i = 1; i < 3; i = i + 0.2)
            {
                toolStripComboBox8.Items.Add(Math.Round(i, 1));
            }

            AddUnits();

        }


        public void OpenNewFile(string fileName)
        {
            try
            {
                char[] symbol = new char[255];
                double first = 0;
                this.Cursor = Cursors.WaitCursor;
                //checkedListBox1.Items.Clear();
                listBox1.Items.Clear();
                //GL[0].DList.Clear();

                FileInfo file = new FileInfo(fileName);
                fullPathToFile = fileName;

                fs = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                sr = new StreamReader(fs);

                string curline;
                string[] name = new string[255];

                int i = 0;

                curline = sr.ReadLine();
                
                if (Properties.Settings.Default.GraphSplitter != "")
                {
                    curline = curline.Replace(Properties.Settings.Default.GraphSplitter.Replace("\"", ""), " ");
                }

                for (int x = 0; x < curline.Split(' ').Length; x++)
                    listBox1.Items.Add(curline.Split(' ')[x]);


                /*while ((curline = sr.ReadLine()) != null)                                     
                    i++;*/


                fs.Close();

                //label2.Text = String.Format("{0:00}:{1:00}:{2:00}", ts.Minutes, ts.Seconds, ts.Milliseconds);

                maximum = i;

                //textBox5.Text = GL[0].DList[0].ToString();
                // maximum = File.ReadAllLines(fileName).Rank;

                //form1.not.ShowBalloonTip(2000, "Инфо", "Файл успешно загружен", ToolTipIcon.Info);

                l_fileName.Text = "Файл " + fileName;
                //button3.Enabled = true;

                //label2.Text = "Количество точек в файле: " + i.ToString();

                /* m.Axes.Add(bAxis);
                    m.Axes.Add(lAxis);*/

                this.Cursor = Cursors.Default;
                
                
            }
            catch (Exception ex) { Log(LogType.Err, ex.Message); }
        }

        private int CheckLastOpened()
        {
            return Properties.Settings.Default.LastOpened.Split(';').Length;            
        }

        byte buffer = 0;
        private void открытьToolStripButton_Click(object sender, EventArgs e)
        {
            OpenFile();
        }

        private void OpenFile()
        {
            double first = 0;

            try
            {
                openFileDialog1.Filter = Properties.Settings.Default.FormatFiles;//"CSV File|*.csv|DAT File|*.dat";

                openFileDialog1.InitialDirectory = catalogGraph;

                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    OpenDataFile(openFileDialog1.FileName);

                    if (Properties.Settings.Default.selectedTimeParam == 0)
                    {
                        ls.GetDelitel();
                        l_timeParam.Text = listBox1.Items[0].ToString();
                        Properties.Settings.Default.timeNumber = 1;
                    }
                    else
                    {
                        Properties.Settings.Default.timeNumber = (int)ls.numTime.Value;
                        l_timeParam.Text = listBox1.Items[(int)ls.numTime.Value - 1].ToString();
                    }

                    catalogGraph = Path.GetDirectoryName(openFileDialog1.FileName);
                }
            }
            catch (Exception ex)
            { Log(LogType.Err, ex.StackTrace); }
        }

        private async Task OpenDataFile(string fileName)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                listBox1.Items.Clear();

                FileInfo file = new FileInfo(fileName);
                fullPathToFile = fileName;

                using (FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
                using (StreamReader sr = new StreamReader(fs))
                {
                    string curline = sr.ReadLine();
                    if (!string.IsNullOrEmpty(Properties.Settings.Default.GraphSplitter))
                    {
                        curline = curline.Replace(Properties.Settings.Default.GraphSplitter.Replace("\"", ""), " ");
                    }

                    var items = curline.Split(' ');
                    foreach (var item in items)
                    {
                        listBox1.Items.Add(item);
                    }
                }

                l_fileName.Text = "Файл " + fileName;
                this.Cursor = Cursors.Default;
                Log(LogType.Info, "Загружен файл " + fullPathToFile);
                MessageBox.Show("Загружен файл - " + fileName);
                bLoadSettings.Enabled = true;
                GetLastOpened(fullPathToFile);
            }
            catch (Exception ex)
            {
                Log(LogType.Err, ex.Message);
            }
        }
              
        private void GetLastOpened(string text)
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
                    Properties.Settings.Default.Save();
                }
                /*lastOpenedFiles.Remove(lastOpenedFiles.Keys.ToArray()[0]);
                lastOpenedFiles.Add(Path.GetFileName(text), text);*/
            }
        }

        public bool isFileTime = false;
        

        //int oldCountParam = 0;
        
        public async Task AddGraph1(int[] currentIndex, int _oldCountParam)
{
    try
    {       
        double del = Convert.ToDouble(Properties.Settings.Default.FormatFileIndex);
        string curline = "", curlineT = "";
        int i = 0;

        using (FileStream fs = new FileStream(fullPathToFile, FileMode.Open, FileAccess.Read))
        using (BufferedStream bf = new BufferedStream(fs, 32686))
        using (StreamReader sr = new StreamReader(bf))
        {
            // Если есть файл времени, открываем его
            FileStream fs1 = null;
            StreamReader sr1 = null;
            if (isFileTime)
            {
                fs1 = new FileStream(fullPathToFile + ".time", FileMode.Open, FileAccess.Read);
                sr1 = new StreamReader(fs1);
            }

           /* List<DataPoint>[] batchPoints = new List<DataPoint>[currentIndex.Length];
            for (int k = 0; k < currentIndex.Length; k++)
            {
                batchPoints[k] = new List<DataPoint>();
            }*/

            while ((curline = sr.ReadLine()) != null)
            {
                if (i != 0)
                {
                    //curline = curline.Replace('.', ',');
                    if (Properties.Settings.Default.GraphSplitter != "")
                    {
                        curline = curline.Replace(Properties.Settings.Default.GraphSplitter.Replace("\"", ""), " ");
                    }

                    string[] splitData = curline.Split(' ');
                    if (splitData.Length == listBox1.Items.Count)
                    {
                        if (isFileTime) curlineT = sr1.ReadLine();

                        for (int k = 0; k < currentIndex.Length; k++)
                        {
                            if (!string.IsNullOrEmpty(splitData[currentIndex[k]]) && splitData[currentIndex[k]] != "\t\t")
                            {
                                double y = 0;// = Convert.ToDouble(splitData[currentIndex[k]]);
                                double x = 0, _x = 0;
                                double.TryParse(splitData[currentIndex[k]], NumberStyles.Any, CultureInfo.InvariantCulture, out y); 
                                if (!isFileTime)
                                {
                                    if (bAxis.GetType().Name == "LinearAxis")
                                    {
                                        double.TryParse(splitData[Properties.Settings.Default.timeNumber - 1], NumberStyles.Any, CultureInfo.InvariantCulture, out _x); 

                                        x = Math.Round(_x / del, 6);
                                    }
                                    else
                                    {
                                        dataTime = Math.Round(defDataTime + Convert.ToDouble(splitData[Properties.Settings.Default.timeNumber - 1]) / 3600 / 24, 9);
                                        x = dataTime;
                                    }
                                }
                                else
                                {
                                    string[] splitDataT = curlineT.Split(' ');
                                    if (!string.IsNullOrEmpty(splitDataT[currentIndex[k]]) && splitDataT[currentIndex[k]] != "\t\t")
                                    {
                                        double.TryParse(splitDataT[currentIndex[k]], NumberStyles.Any, CultureInfo.InvariantCulture, out _x); 
                                        x = Math.Round(_x / del, 6);
                                    }
                                }
                                //graphic[_oldCountParam + k].Points.Add(new DataPoint(x, y));
                               // batchPoints[k].Add(new DataPoint(x, y));
                                GL[_oldCountParam + k].Name = checkedListBox1.Items[_oldCountParam + k].ToString();
                                GL[_oldCountParam + k].Last = y;
                                graphic[_oldCountParam + k].Points.Add(new DataPoint(x, y));
                            }
                        }
                    }

                    // Обновление прогресс-бара
                    this.Invoke(new Action(() =>
                    {
                        if (!isFileTime)
                        {
                            pb_loadInfo.Value = (int)(((double)fs.Position / (double)fs.Length) * 100);
                        }
                        else
                        {
                            pb_loadInfo.Value = (int)(((double)fs1.Position / (double)fs1.Length) * 100);
                        }
                        l_loadInfo.Text = "Загрузка.." + pb_loadInfo.Value + "%";
                    }));
                }
                i++;
            }

            // Добавление всех точек за один раз
            /*this.Invoke((Action)(() =>
            {
                for (int k = 0; k < currentIndex.Length; k++)
                {
                    foreach (var point in batchPoints[k])
                    {
                        graphic[_oldCountParam + k].Points.Add(point);
                    }
                }

                batchPoints = null;
                
            }));*/

            //plotView1.InvalidatePlot(true);
           
            l_loadInfo.Text = "Готово";
            Log(LogType.Info, String.Format("Успешно загружено {0} графиков", currentIndex.Length));
        }
    }
    catch (Exception ex)
    {
        Log(LogType.Err, ex.ToString());
    }
}

        public async Task AddGraph(int[] currentIndex, int _oldCountParam)
        {
            try
            {
                double del = Convert.ToDouble(Properties.Settings.Default.FormatFileIndex);
               // string fullPathToFile = fullPathToFile; // Замените на ваш путь к бинарному файлу

                using (FileStream fs = new FileStream(fullPathToFile, FileMode.Open, FileAccess.Read))
                using (BinaryReader br = new BinaryReader(fs))
                {
                    List<List<DataPoint>> batchPointsList = new List<List<DataPoint>>(currentIndex.Length);

                    for (int k = 0; k < currentIndex.Length; k++)
                    {
                        batchPointsList.Add(new List<DataPoint>());
                    }
                    while (fs.Position < fs.Length)
                    {
                        string x1 = "";
                        for (int i = 0; i < currentIndex.Length; i++)
                        {
                            unsafe
                            {
                            if (currentIndex[i] == 2)
                                x1 = br.ReadString((sizeof(int)));
                            else
                                fs.Seek(sizeof(double) * 2, SeekOrigin.Current);
                            }
                        }


                        double[] rowData = new double[currentIndex.Length];

                        for (int i = 0; i < currentIndex.Length; i++)
                        {
                            if (fs.Position + sizeof(double) > fs.Length) break; // Проверка на конец файла
                            rowData[i] = br.ReadDouble(true); // Чтение значения типа double
                        }

                        for (int k = 0; k < currentIndex.Length; k++)
                        {
                            double y = rowData[k];
                            double x = 0;

                            if (!isFileTime)
                            {
                                if (bAxis.GetType().Name == "LinearAxis")
                                {
                                    x = Math.Round(rowData[Properties.Settings.Default.timeNumber - 1] / del, 6);
                                }
                                else
                                {
                                    dataTime = Math.Round(defDataTime + rowData[Properties.Settings.Default.timeNumber - 1] / 3600 / 24, 9);
                                    x = dataTime;
                                }
                            }
                            else
                            {
                                if (fs.Position + sizeof(double) <= fs.Length)
                                {
                                    x = Math.Round(br.ReadDouble() / del, 6);
                                }
                            }

                            batchPointsList[k].Add(new DataPoint(x, y));
                            GL[_oldCountParam + k].Name = checkedListBox1.Items[_oldCountParam + k].ToString();
                            //GL[_oldCountParam + k].Last = rowData[currentIndex[k]];
                        }

                        // Обновление прогресс-бара
                        this.Invoke(new Action(() =>
                        {
                            pb_loadInfo.Value = (int)(((double)fs.Position / (double)fs.Length) * 100);
                            l_loadInfo.Text = "Загрузка.." + pb_loadInfo.Value + "%";
                        }));

                        // Если батч слишком большой, обрабатываем его и начинаем новый
                        if (batchPointsList[0].Count >= 10000) // Можно настроить размер батча по потребностям
                        {
                            this.Invoke((Action)(() =>
                            {
                                for (int k = 0; k < currentIndex.Length; k++)
                                {
                                    foreach (var point in batchPointsList[k])
                                    {
                                        graphic[_oldCountParam + k].Points.Add(point);
                                    }
                                }
                            }));

                            foreach (var points in batchPointsList)
                            {
                                points.Clear(); // Очищаем батч после добавления в график
                            }
                        }
                    }

                    // Добавление всех оставшихся точек за один раз
                    this.Invoke((Action)(() =>
                    {
                        for (int k = 0; k < currentIndex.Length; k++)
                        {
                            foreach (var point in batchPointsList[k])
                            {
                                graphic[_oldCountParam + k].Points.Add(point);
                            }
                        }
                    }));

                    l_loadInfo.Text = "Готово";
                    Log(LogType.Info, String.Format("Успешно загружено {0} графиков", currentIndex.Length));
                }
            }
            catch (Exception ex)
            {
                Log(LogType.Err, ex.ToString());
            }
        }
   
        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Properties.Settings.Default.ChoiseVersion != 0)
            {
                Properties.Settings.Default.Save();


                if (/*projectName != "" && projectName != null && */Properties.Settings.Default.AutoSaveProject)
                {
                    if (projectName == "" || projectName == null)
                    {
                        switch (MessageBox.Show("Данный сеанс работы не сохранен. Сохранить как проект?", "Внимание", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
                        {
                            case System.Windows.Forms.DialogResult.Yes:

                                SaveFileDialog svd = new SaveFileDialog();
                                svd.InitialDirectory = catalogSave;
                                svd.Filter = "GraphViewer Project|*.grv";
                                if (svd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                                {
                                    Directory.Delete(catalogTemp, true);

                                    projectName = svd.FileName;

                                    _t = null;
                                    cts = new CancellationTokenSource();
                                    ct = cts.Token;

                                    e.Cancel = true;
                                    SaveProject(projectName, null);
                                }
                                break;

                            case System.Windows.Forms.DialogResult.No:
                                this.Dispose();
                                break;

                            case System.Windows.Forms.DialogResult.Cancel:
                                _t = null;
                                cts = new CancellationTokenSource();
                                ct = cts.Token;
                                e.Cancel = true;
                                break;
                        }
                    }
                    else
                    {
                        Directory.Delete(catalogTemp, true);

                        _t = null;
                        cts = new CancellationTokenSource();
                        ct = cts.Token;

                        e.Cancel = true;
                        SaveProject(projectName, null);
                    }
                    //projectName = catalogSave + @"\Project_AutoSave_" + DateTime.Now.ToShortDateString().Replace('.','_') + "_" + DateTime.Now.ToShortTimeString().Replace(':','_') + ".grv";


                }
            }
           // if (MessageBox.Show("Автосохранение проекта") == System.Windows.Forms.DialogResult.OK)
                //this.Dispose();

         /*   if (tempStatus)
            {
                foreach (string x in Directory.GetFiles(catalogTemp))
                    File.Delete(x);
                //File.Delete(catalogTemp + fullPathToFile);
                Dispose();
            }
            else
                Dispose();*/
        }

        double dataTime = 0, defDataTime = 0; DateTime dd;

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                l_loadInfo.Text = "Загрузка..";
                button3.Enabled = false;
                listBox1.Enabled = false;
                bLoadSettings.Enabled = false;

                sc = listBox1.SelectedIndices;
                int[] x = new int[sc.Count];
                for (int i = 0; i < sc.Count; i++)
                {
                    x[i] = sc[i];
                }

                int oldCountParam = checkedListBox1.Items.Count;

                try
                {
                    string[] _s = fileName.Split(' ');
                    DateTime dd1 = new DateTime(), dd2 = new DateTime();
                    string s = "";
                    for (int i = 0; i < _s.Length; i++)
                    {
                        if (DateTime.TryParseExact(_s[i], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dd1))
                            s = dd1.ToString().Split(' ')[0];
                        if (DateTime.TryParseExact(_s[i], "HH-mm-ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dd2))
                            s += " " + dd2.ToString().Split(' ')[1];
                    }
                    //s = dd1.ToString() + " " + dd2.ToString();

                    dd = DateTime.ParseExact(s, "dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    
                    dataTime = dd.ToOADate();
                    defDataTime = dataTime;
                }
                catch (Exception ex) { }
                gd.dataGridView1.ColumnCount = x.Length;
                for (int q = 0; q < x.Length; q++)
                {
                    GL.Add(new GraphList());
                    if (defDataTime != 0)
                        GL[GL.Count - 1].startTime = defDataTime;
                    GL[GL.Count - 1].TimeFormat = Properties.Settings.Default.exitFormatFile;
                    GL[GL.Count - 1].filePath = fullPathToFile;


                    f = new LineSeries() { Title = listBox1.Items[x[q]].ToString(), Tag = listBox1.Items[x[q]].ToString()/*graphic.Count*/, LineStyle = LineStyle.Solid, Color = Color.Black.ToOxyColor() };
                    GL[GL.Count - 1].xTitle = l_timeParam.Text;
                    GL[GL.Count - 1].yTitle = f.Title;

                    string[] paramCont = Properties.Settings.Default.GraphContainsText.Split(';');
                    string[] colors = Properties.Settings.Default.GraphContainsColor.Split(';');
                    string[] unit = Properties.Settings.Default.GraphContainsUnit.Split(';');

                    for (int i = 0; i < paramCont.Length; i++)
                        if (paramCont[i] != "")
                            if (f.Title.Contains(paramCont[i]))
                            {
                                f.Color = Color.FromArgb(Convert.ToInt32(colors[i])).ToOxyColor();
                                if(unit.Length == paramCont.Length)
                                    GL[GL.Count - 1].unit = unit[i];
                            }
                  /*  if (f.Title.Contains("INS1")) f.Color = Color.Red.ToOxyColor();
                    if (f.Title.Contains("INS2")) f.Color = Color.Green.ToOxyColor();
                    if (f.Title.Contains("INS3")) f.Color = Color.Blue.ToOxyColor();*/
                    graphic.Add(f);
                    checkedListBox1.Items.Add(listBox1.Items[x[q]].ToString());
                    
                    graphic[oldCountParam + q].XAxisKey = CurrentAxisX_key;//GetKeyAxis(AxisPosition.Bottom)[0];
                    graphic[oldCountParam + q].YAxisKey = CurrentAxisY_key;//GetKeyAxis(AxisPosition.Left)[0];
                    m.Series.Add(graphic[oldCountParam + q]);
                    m.Series[oldCountParam + q].IsVisible = false;
                 }

                Task.Run(async () =>
                {
                    await AddGraph1(x, oldCountParam);
                    this.Invoke((Action)(() => button3.Enabled = true));
                    this.Invoke((Action)(() => listBox1.Enabled = true));
                    this.Invoke((Action)(() => bLoadSettings.Enabled = true));
                });
                
                
                //AddFunc(sc[0]);
                //     AddFunc(sc);
            }
            catch (Exception ex) { Log(LogType.Err, ex.ToString()); };
        }


        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            double max = 0, min = 0;

            if (checkedListBox1.SelectedIndex != -1)
                if (checkedListBox1.GetItemCheckState(checkedListBox1.SelectedIndex) == CheckState.Checked)
                {
                    try
                    {
                        if (Properties.Settings.Default.AxeTitle == 1 && m.Series[checkedListBox1.SelectedIndex].IsVisible != checkedListBox1.GetItemChecked(checkedListBox1.SelectedIndex))
                        {
                            
                            AddGraphTitle(checkedListBox1.SelectedIndex);
                                                        
                            //graphic[checkedListBox1.SelectedIndex].YAxisKey = lAxis.Title;
                        }
                        m.Series[checkedListBox1.SelectedIndex].IsVisible = true;

                        for (int i = 0; i < AL.Count; i++)
                            if (AL[i].GraphName.ToString() == m.Series[checkedListBox1.SelectedIndex].Title)
                            {
                                switch (AL[i].AnnType)
                                {
                                    case "PointAnnotation":
                                        ((PointAnnotation)m.Annotations[i]).Fill = AL[i].StrokeColor;
                                        ((PointAnnotation)m.Annotations[i]).TextColor = Color.Black.ToOxyColor();
                                        break;
                                    case "LineAnnotation":
                                        ((LineAnnotation)m.Annotations[i]).Color = AL[i].StrokeColor;
                                        ((LineAnnotation)m.Annotations[i]).TextColor = Color.Black.ToOxyColor();
                                        break;
                                    case "TextAnnotation":
                                        ((TextAnnotation)m.Annotations[i]).TextColor = AL[i].TextColor;
                                        ((TextAnnotation)m.Annotations[i]).Stroke = AL[i].StrokeColor;
                                        ((TextAnnotation)m.Annotations[i]).Background = AL[i].BackgroundColor;
                                        break;
                                    case "RectangleAnnotation":
                                        ((RectangleAnnotation)m.Annotations[i]).TextColor = AL[i].TextColor;
                                        ((RectangleAnnotation)m.Annotations[i]).Stroke = AL[i].StrokeColor;
                                        break;
                                }
                                /*((RectangleAnnotation)m.Annotations[i]).TextColor = AL[i].TextColor;
                                ((RectangleAnnotation)m.Annotations[i]).Stroke = AL[i].StrokeColor;*/
                                AL[i].isRectVisible = true;
                                //break;
                            }

                        //m.InvalidatePlot(false);
                        plotView1.InvalidatePlot(true);

                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        /*  bAxis.Minimum = bAxis.DataMinimum + bAxis.DataMinimum * 0.1;
                          bAxis.Maximum = bAxis.DataMaximum + bAxis.DataMaximum * 0.1;
                          lAxis.Minimum = lAxis.DataMinimum + lAxis.DataMinimum * 0.1;
                          lAxis.Maximum = lAxis.DataMaximum + lAxis.DataMaximum * 0.1;*/

                       /* textBox14.Text = lAxis.ActualMinimum.ToString();
                        textBox13.Text = lAxis.ActualMaximum.ToString();
                        textBox11.Text = lAxis.ActualMajorStep.ToString();
                        textBox12.Text = lAxis.ActualMinorStep.ToString();

                        textBox5.Text = Math.Round(bAxis.ActualMinimum, 3).ToString();
                        textBox6.Text = bAxis.ActualMaximum.ToString();
                        textBox10.Text = bAxis.ActualMajorStep.ToString();
                        textBox7.Text = bAxis.ActualMinorStep.ToString();*/

                    }
                    catch (Exception ex) { Log(LogType.Err, ex.Message); };
                }
                else
                    if (checkedListBox1.GetItemCheckState(checkedListBox1.SelectedIndex) == CheckState.Unchecked)
                    {
                        try
                        {
                            m.Series[checkedListBox1.SelectedIndex].IsVisible = false;
                            //plotView1.Refresh();
                            if(Properties.Settings.Default.AxeTitle == 1) RemoveGraphTitle(checkedListBox1.SelectedIndex);


                            for(int i =0; i < AL.Count;i++)
                                if (AL[i].GraphName.ToString() == m.Series[checkedListBox1.SelectedIndex].Title)
                                {
                                    switch (AL[i].AnnType)
                                    {
                                        case "PointAnnotation":
                                            ((PointAnnotation)m.Annotations[i]).Fill = Color.Transparent.ToOxyColor();
                                            ((PointAnnotation)m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                            break;
                                        case "LineAnnotation":
                                            ((LineAnnotation)m.Annotations[i]).Color = Color.Transparent.ToOxyColor();
                                            ((LineAnnotation)m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                            break;
                                        case "TextAnnotation":
                                            ((TextAnnotation)m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                            ((TextAnnotation)m.Annotations[i]).Stroke = Color.Transparent.ToOxyColor();
                                            ((TextAnnotation)m.Annotations[i]).Background = Color.Transparent.ToOxyColor();
                                            break;
                                        case "RectangleAnnotation":
                                            ((RectangleAnnotation)m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                            ((RectangleAnnotation)m.Annotations[i]).Stroke = Color.Transparent.ToOxyColor();
                                            break;
                                    }

                                  /*  ((RectangleAnnotation)m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                    ((RectangleAnnotation)m.Annotations[i]).Stroke = Color.Transparent.ToOxyColor();*/
                                    AL[i].isRectVisible = false;
                                    //break;
                                }

                            //plotView1.InvalidatePlot(true);
                            plotView1.Model.InvalidatePlot(true);


                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            //plotView1.Refresh();

                            /*bAxis.Minimum = bAxis.DataMinimum + bAxis.DataMinimum * 0.1;
                            bAxis.Maximum = bAxis.DataMaximum + bAxis.DataMaximum * 0.1;
                            lAxis.Minimum = lAxis.DataMinimum + lAxis.DataMinimum * 0.1;
                            lAxis.Maximum = lAxis.DataMaximum + lAxis.DataMaximum * 0.1;*/

                          /*  textBox14.Text = lAxis.ActualMinimum.ToString();
                            textBox13.Text = lAxis.ActualMaximum.ToString();
                            textBox11.Text = lAxis.ActualMajorStep.ToString();
                            textBox12.Text = lAxis.ActualMinorStep.ToString();

                            textBox5.Text = bAxis.ActualMinimum.ToString();
                            textBox6.Text = bAxis.ActualMaximum.ToString();
                            textBox10.Text = bAxis.ActualMajorStep.ToString();
                            textBox7.Text = bAxis.ActualMinorStep.ToString();*/


                        }
                        catch (Exception ex) { Log(LogType.Err, ex.Message); };
                    }
            if(checkedListBox1.SelectedIndex != -1)
                lTimeGraphInfo.Text = "Время: " + GL[checkedListBox1.SelectedIndex].TimeFormat;

            if (GetP != null && !GetP.IsDisposed)
                GetP.UpdateGrid();
        }

        /// <summary>
        /// Добавление наименование параметра в наименования оси
        /// </summary>
        /// <param name="_graphIndex">Индекс добавляемого параметра</param>
        public void AddGraphTitle(int _graphIndex)
        {
            int ind = GetAxisIndex(graphic[_graphIndex].YAxisKey);
            if (!m.Axes[ind].Title.Contains(checkedListBox1.Items[_graphIndex].ToString()))
           // if (!graphic[_graphIndex].YAxis.Title.Contains(checkedListBox1.Items[_graphIndex].ToString()))
            {
                if (graphic.Where(q => q.IsVisible && q.YAxisKey == m.Axes[ind].Key).Count() > 0)
                   // graphic[_graphIndex].YAxis.Title += "," + checkedListBox1.Items[_graphIndex].ToString();
                    m.Axes[ind].Title += "," + checkedListBox1.Items[_graphIndex].ToString();
                else
                   // graphic[_graphIndex].YAxis.Title = checkedListBox1.Items[_graphIndex].ToString();
                    m.Axes[ind].Title = checkedListBox1.Items[_graphIndex].ToString();
                
            }            
        }

        /// <summary>
        /// Добавление наименование параметра в наименования определенной оси
        /// </summary>
        /// <param name="_graphIndex">Индекс добавляемого параметра</param>
        public void AddGraphTitle(int _graphIndex, string _lastKey)
        {
            int ind = GetAxisIndex(graphic[_graphIndex].YAxisKey);
            if (!m.Axes[ind].Title.Contains(checkedListBox1.Items[_graphIndex].ToString()))
            // if (!graphic[_graphIndex].YAxis.Title.Contains(checkedListBox1.Items[_graphIndex].ToString()))
            {
                if (graphic.Where(q => q.IsVisible && q.YAxisKey == _lastKey).Count() > 1)
                    // graphic[_graphIndex].YAxis.Title += "," + checkedListBox1.Items[_graphIndex].ToString();
                    m.Axes[ind].Title += "," + checkedListBox1.Items[_graphIndex].ToString();
                else
                    // graphic[_graphIndex].YAxis.Title = checkedListBox1.Items[_graphIndex].ToString();
                    m.Axes[ind].Title = checkedListBox1.Items[_graphIndex].ToString();

            }
        }


        /// <summary>
        /// Удаление наименование параметра из наименования оси
        /// </summary>
        /// <param name="_graphIndex">Индекс удаляемого параметра</param>
        public int RemoveGraphTitle(int _graphIndex)
        {
            int ind = GetAxisIndex(graphic[_graphIndex].YAxisKey);
            if (m.Axes[ind].Title.Contains(checkedListBox1.Items[_graphIndex].ToString()))
            //if (graphic[_graphIndex].YAxis.Title.Contains(checkedListBox1.Items[_graphIndex].ToString()))
            {
                int i = m.Axes[ind].Title.IndexOf(checkedListBox1.Items[_graphIndex].ToString());
                //int i = m.DefaultYAxis.Title.IndexOf(checkedListBox1.Items[_graphIndex].ToString());
                if (i == 0) i++;
                if(m.Series.Where(q=>q.IsVisible).Count() > 0)
                    m.Axes[ind].Title = m.Axes[ind].Title.Substring(0, i - 1) + m.Axes[ind].Title.Substring(i + checkedListBox1.Items[_graphIndex].ToString().Length, m.Axes[ind].Title.Length - (i + checkedListBox1.Items[_graphIndex].ToString().Length));
                    //graphic[_graphIndex].YAxis.Title = m.DefaultYAxis.Title.Substring(0, i - 1) + m.DefaultYAxis.Title.Substring(i + checkedListBox1.Items[_graphIndex].ToString().Length, m.DefaultYAxis.Title.Length - (i + checkedListBox1.Items[_graphIndex].ToString().Length));
                else
                    m.Axes[ind].Title = "Параметр";
                    //graphic[_graphIndex].YAxis.Title = "Параметр";
                /*if (s == "")
                    lAxis.Title = "Параметр";
                else
                    lAxis.Title = s;*/
                return i;
            }
            return -1;
        }

        /// <summary>
        /// Удаление наименование параметра из наименования оси
        /// </summary>
        /// <param name="_axeKey">Ключ оси из которой удалить</param>
        /// <param name="_graphIndex">Индекс графика, который удалить</param>
        /// <returns></returns>
        public int RemoveGraphTitle(string _axeKey, int _graphIndex)
        {
            int ind = GetAxisIndex(_axeKey);
            if (m.Axes[ind].Title.Contains(checkedListBox1.Items[_graphIndex].ToString()))
            //if (graphic[_graphIndex].YAxis.Title.Contains(checkedListBox1.Items[_graphIndex].ToString()))
            {
                int i = m.Axes[ind].Title.IndexOf(checkedListBox1.Items[_graphIndex].ToString());
                //int i = m.DefaultYAxis.Title.IndexOf(checkedListBox1.Items[_graphIndex].ToString());
                if (i == 0) i++;

                int xx = m.Series.Where(q => q.IsVisible).Count();

                if (graphic.Where(q => q.IsVisible && q.YAxisKey == _axeKey).Count() > 0)
                    m.Axes[ind].Title = m.Axes[ind].Title.Substring(0, i - 1) + m.Axes[ind].Title.Substring(i + checkedListBox1.Items[_graphIndex].ToString().Length, m.Axes[ind].Title.Length - (i + checkedListBox1.Items[_graphIndex].ToString().Length));
                //graphic[_graphIndex].YAxis.Title = m.DefaultYAxis.Title.Substring(0, i - 1) + m.DefaultYAxis.Title.Substring(i + checkedListBox1.Items[_graphIndex].ToString().Length, m.DefaultYAxis.Title.Length - (i + checkedListBox1.Items[_graphIndex].ToString().Length));
                else
                    m.Axes[ind].Title = "Параметр";
                //graphic[_graphIndex].YAxis.Title = "Параметр";
                /*if (s == "")
                    lAxis.Title = "Параметр";
                else
                    lAxis.Title = s;*/
                return i;
            }
            return -1;
        }

       

        public LinearAxis GetAxis(string _key)
        {
            foreach (var t in m.Axes)
                if (t.Key == _key)
                    return (LinearAxis)t;
            return null;
        }

        private void Form2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.E && e.Alt && e.Control )
            {
                расчетОшибкиToolStripMenuItem.Visible = true;
                l_Error.Visible = true;
            }
            else if (e.KeyCode == Keys.E && e.Alt && e.Control)
            {
                расчетОшибкиToolStripMenuItem.Visible = false;
                l_Error.Visible = false;
            }
            if (e.KeyCode == Keys.F1)
                Process.Start(catalog + @"\\GVHelp.chm");

            /*if (e.KeyCode == Keys.G)    //Открытие окна графиков
                графикToolStripMenuItem.PerformClick();
            if (e.KeyCode == Keys.A)    //Открытие окна осей
                осиToolStripMenuItem.PerformClick();
            if (e.KeyCode == Keys.S)    //Открытие окна сетки
                сеткаToolStripMenuItem.PerformClick();
            /*if (e.KeyCode == Keys.L)    //Открытие окна легенды
                легендаToolStripMenuItem.PerformClick();*/
           /* if (e.KeyCode == Keys.T)    //Открытие окна заметки
                текстToolStripMenuItem.PerformClick();
            if (e.KeyCode == Keys.L)    //Открытие окна линии
                линияToolStripMenuItem.PerformClick();
            if (e.KeyCode == Keys.R)    //Открытие окна области
                областьToolStripMenuItem.PerformClick();
            if (e.KeyCode == Keys.P)    //Открытие окна точки
                точкаToolStripMenuItem.PerformClick();*/
           
            //Help.ShowHelp(this, catalog + "GyroHelp.chm", HelpNavigator.Index);



        }

        private void выбратьЦветToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex == -1)
                not.ShowBalloonTip(3000, "Ошибка", "Выберите график", ToolTipIcon.Error);
            else
            {
                colorDialog1.ShowDialog();

                graphic[checkedListBox1.SelectedIndex].Color = colorDialog1.Color.ToOxyColor();

                plotView1.Refresh();

            }
        }


        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
               /* pb_loadInfo.Minimum = 0;
                pb_loadInfo.Maximum = GL[0].DList.Count;

                if (checkedListBox1.SelectedIndex == -1)
                    not.ShowBalloonTip(3000, "Ошибка", "Выберите график", ToolTipIcon.Error);
                else
                {
                    graphic.Add(new FunctionSeries() { Title = "Err_" + checkedListBox1.Text });

                    GL.Add(new GraphList());
                    checkedListBox1.Items.Add("Error_" + checkedListBox1.Text, true);
                    GL[GL.Count - 1].Name = "Error_" + checkedListBox1.Text;


                    GD.dataGridView1.Columns.Add("Col" + (GL.Count - 1).ToString(), checkedListBox1.Items[GL.Count - 1].ToString());
                    GD.dataGridView1.Columns[GL.Count - 1].SortMode = DataGridViewColumnSortMode.NotSortable;
                    GD.comboBox1.Items.Clear();
                    //  GD.comboBox1.Items.AddRange(GL.Select(q => q.Name).ToArray());
                    GD.textBox2.Text = "0";
                    GD.textBox3.Text = GD.dataGridView1.RowCount.ToString();


                    for (int i = 0; i < GL[checkedListBox1.SelectedIndex].DTList.Count; i++)
                    {
                        double points = Math.Abs(GL[checkedListBox1.SelectedIndex].DList[i] - Convert.ToDouble(textBox15.Text)) * Convert.ToDouble(textBox16.Text) * Convert.ToDouble(textBox17.Text);
                        GL[checkedListBox1.Items.Count - 1].DList.Add(points);
                        GL[checkedListBox1.Items.Count - 1].DTList.Add(GL[checkedListBox1.SelectedIndex].DTList[i]);
                        graphic[checkedListBox1.Items.Count - 1].Points.Add(new DataPoint(GL[GL.Count - 1].DTList[i], points));

                        pb_loadInfo.Value = i;
                    }

                    m.Series.Add(graphic[checkedListBox1.Items.Count - 1]);

                    plotView1.InvalidatePlot(true);
                    //plotView1.Refresh();
                    CC++;
                }*/
            }
            catch (Exception ex)
            { Log(LogType.Err, ex.Message); };

        }

        private void button9_Click(object sender, EventArgs e)
        {
            try
            {
                if (checkedListBox1.SelectedIndex != -1)
                {
                    /*double or5 = 0;
                    graphic.Add(new FunctionSeries() { Title = "Err_" + domainUpDown1.Text });

                    GL.Add(new GraphList());
                    checkedListBox1.Items.Add("Err_" + domainUpDown1.Text, true);

                    GD.dataGridView1.Columns.Add("Col" + (GL.Count - 1).ToString(), checkedListBox1.Items[GL.Count - 1].ToString());
                    GD.dataGridView1.Columns[GL.Count - 1].SortMode = DataGridViewColumnSortMode.NotSortable;
                    GD.comboBox1.Items.Clear();
                    //  GD.comboBox1.Items.AddRange(GL.Select(q => q.Name).ToArray());
                    GD.textBox2.Text = "0";
                    GD.textBox3.Text = GD.dataGridView1.RowCount.ToString();



                    //double x = GL[0].DList.Find(a => a == Convert.ToDouble(textBox9.Text));

                    //int x = GL[0].DList.IndexOf(Convert.ToDouble(textBox9.Text));
                    //Convert.ToInt32(textBox9.Text)*3600
                    /*  for (double i = GL[0].DList[Convert.ToInt32(textBox9.Text)*3600]; i < GL[0].DList[GL[0].DList.Count]; i = GL[0].DList[1] - GL[0].DList[0])
                      {
                          if (i < (Convert.ToInt32(textBox9.Text) + Convert.ToInt32(textBox19.Text))*3600)
                          {
                              GL[checkedListBox1.Items.Count].DList.Add(Convert.ToDouble(textBox18.Text));
                              graphic[checkedListBox1.Items.Count-1].Points.Add(new DataPoint(GL[0].DList[i], Convert.ToDouble(textBox18.Text)));
                              or5 = i;
                          }
                          else
                          {
                              GL[checkedListBox1.Items.Count].DList.Add(Convert.ToDouble(textBox18.Text) + ((i - or5) * Convert.ToDouble(textBox20.Text))/3600);
                              graphic[checkedListBox1.Items.Count-1].Points.Add(new DataPoint(GL[0].DList[i], Convert.ToDouble(textBox18.Text) + ((i - or5) * Convert.ToDouble(textBox20.Text))/3600));
                          }
                      }*/

/*                    if (radioButton4.Checked)
                    {
                        for (int i = Convert.ToInt32(indexPoint); i < (GL[checkedListBox1.SelectedIndex].DTList.Count); i++)
                        {
                            if (i < (Convert.ToInt32((Convert.ToDouble(textBox9.Text) + Convert.ToDouble(textBox19.Text)) * 60)))
                            {
                                GL[checkedListBox1.Items.Count - 1].DList.Add(Convert.ToDouble(textBox18.Text));
                                GL[checkedListBox1.Items.Count - 1].DTList.Add(i);
                                graphic[checkedListBox1.Items.Count - 1].Points.Add(new DataPoint(GL[checkedListBox1.SelectedIndex].DTList[i], Convert.ToDouble(textBox18.Text)));
                                or5 = i;
                            }
                            else
                            {
                                GL[checkedListBox1.Items.Count - 1].DList.Add(Convert.ToDouble(textBox18.Text) + ((i - or5) * Convert.ToDouble(textBox20.Text)) / 60);
                                graphic[checkedListBox1.Items.Count - 1].Points.Add(new DataPoint(GL[checkedListBox1.SelectedIndex].DTList[i], Convert.ToDouble(textBox18.Text) + ((i - or5) * Convert.ToDouble(textBox20.Text)) / 60));
                            }
                        }
                    }
                    else
                    {
                        for (int i = Convert.ToInt32(Convert.ToDouble(textBox9.Text) * 1800); i < (GL[checkedListBox1.SelectedIndex].DTList.Count); i++)
                        {
                            if (i < (Convert.ToInt32((Convert.ToDouble(textBox9.Text) + Convert.ToDouble(textBox19.Text)) * 1800)))
                            {
                                GL[checkedListBox1.Items.Count - 1].DList.Add(Convert.ToDouble(textBox18.Text));
                                GL[checkedListBox1.Items.Count - 1].DTList.Add(i);
                                graphic[checkedListBox1.Items.Count - 1].Points.Add(new DataPoint(GL[checkedListBox1.SelectedIndex].DTList[i], Convert.ToDouble(textBox18.Text)));
                                or5 = i;
                            }
                            else
                            {
                                GL[checkedListBox1.Items.Count - 1].DList.Add(Convert.ToDouble(textBox18.Text) + ((i - or5) * Convert.ToDouble(textBox20.Text)) / 1800);
                                graphic[checkedListBox1.Items.Count - 1].Points.Add(new DataPoint(GL[checkedListBox1.SelectedIndex].DTList[i], Convert.ToDouble(textBox18.Text) + ((i - or5) * Convert.ToDouble(textBox20.Text)) / 1800));
                            }
                        }
                    }
*/                   
                   /* m.Series.Add(graphic[checkedListBox1.Items.Count - 1]);
                    plotView1.InvalidatePlot(true);
                    //plotView1.Refresh();
                    CC++;*/
                }
                else
                    not.ShowBalloonTip(1000, "Ошибка", "(Временно) Выберите график и проверьте что индекс не равен 0", ToolTipIcon.Error);
            }
            catch (Exception ex)
            { Log(LogType.Err, ex.Message); };
        }

        public void text_press(object sender, KeyPressEventArgs e)
        {
            TextBox TBox = (TextBox)sender;
            if (!(Char.IsDigit(e.KeyChar)) && !((e.KeyChar == ',') && TBox.Text.IndexOf(",") == -1) && (TBox.Text.Length != 0) && !(TBox.Text.IndexOf("") == -1) && (TBox.Text.IndexOf(" ") == -1))
                if (e.KeyChar != (char)Keys.Back)
                {
                    e.Handled = true;
                }
        }


        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (checkedListBox1.SelectedIndex == -1)
                    not.ShowBalloonTip(3000, "Ошибка", "Выберите график", ToolTipIcon.Error);
                else
                {
                    int i = checkedListBox1.SelectedIndex;

                    if (checkedListBox1.GetItemChecked(checkedListBox1.SelectedIndex) == true)
                    {
                        checkedListBox1.SetItemChecked(checkedListBox1.SelectedIndex, false);
                        plotView1.InvalidatePlot(true);
                        //plotView1.Refresh();
                    }

                    for (int k = AL.Count - 1; k >= 0; k--)
                    {
                        if (AL[k].GraphName == checkedListBox1.SelectedItem.ToString())
                        {
                            AL.RemoveAt(k);
                            m.Annotations.RemoveAt(k);
                        }
                    }

                    graphic.RemoveAt(i);
                    GL.RemoveAt(i);

                    m.Series.RemoveAt(i);
                    //if (GD.dataGridView1.Columns[checkedListBox1.SelectedIndex]
                    //GD.dataGridView1.Columns.RemoveAt(checkedListBox1.SelectedIndex);

                    checkedListBox1.Items.RemoveAt(checkedListBox1.SelectedIndex);


                    plotView1.InvalidatePlot(true);
                }

                //plotView1.Refresh();
            }
            catch (Exception ex) { Log(LogType.Err, ex.Message); }
        }

        private void сохранитьToolStripButton_Click(object sender, EventArgs e)
        {
            //SaveGraph("png");
            SaveAsPNG();
        }

        void SaveAsPNG()
        {
            var png = new PngExporter { Width = 1680, Height = 1050 };
            //FileStream str = new FileStream(catalog, FileMode.Create, FileAccess.Write);

            saveFileDialog1.InitialDirectory = catalogSave;
            //saveFileDialog1.ValidateNames = true;
            saveFileDialog1.FileName = "График";
            saveFileDialog1.Filter = "PNG|*.png";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileStream str = new FileStream(saveFileDialog1.FileName, FileMode.Create, FileAccess.Write);
                png.Export(plotView1.Model, str);
                str.Close();

                if (Path.GetDirectoryName(saveFileDialog1.FileName) != catalogSave)
                    if (MessageBox.Show("Путь 'PathSave' не совпадает с текущим сохранением файла. Заменить путь параметра 'PathSave' для дальнейшего сохранения в указаную папку?",
                        "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == System.Windows.Forms.DialogResult.Yes)
                    {
                        Properties.Settings.Default.AllPath = Properties.Settings.Default.AllPath.Replace("PathSave|" + catalogSave, "PathSave|" + Path.GetDirectoryName(saveFileDialog1.FileName));
                        catalogSave = Path.GetDirectoryName(saveFileDialog1.FileName);
                        Properties.Settings.Default.PathSave = catalogSave;
                        
                        Properties.Settings.Default.Save();
                    }
                Log(LogType.Info, "Текущий вид сохранен в формате PNG. Путь: " + saveFileDialog1.FileName);
            }
        }

        public void GetActualData(int _index)
        {
            int startIndexCoord = -1, endIndexCoord = -1;
            int index = -1;
            for (int i = 0; i < m.Axes.Count; i++)
            {
                if (graphic[_index].YAxisKey == m.Axes[i].Key)
                {
                    index = i;
                    break;
                }
            }

            LineSeries ls = graphic[_index];
            if (ls.IsVisible)
            {
                for (int i = 0; i < ls.Points.Count; i++)
                {
                    if (ls.GetScreenRectangle().Contains(ls.Transform(ls.Points[i])))
                    {
                        if (startIndexCoord == -1)
                            startIndexCoord = i;
                    }

                    if (startIndexCoord != -1 && ls.GetScreenRectangle().Contains(ls.Transform(ls.Points[i])))
                    {
                        endIndexCoord = i;
                        continue;
                    }

                }

                RC[RC.Count-1].MinX = graphic[_index].Points.GetRange(startIndexCoord, endIndexCoord - startIndexCoord + 1).ToArray().Select(q => q.X).Min();
                RC[RC.Count - 1].MaxX = graphic[_index].Points.GetRange(startIndexCoord, endIndexCoord - startIndexCoord + 1).ToArray().Select(q => q.X).Max();
                RC[RC.Count - 1].MinY = graphic[_index].Points.GetRange(startIndexCoord, endIndexCoord - startIndexCoord + 1).ToArray().Select(q => q.Y).Min();
                RC[RC.Count - 1].MaxY = graphic[_index].Points.GetRange(startIndexCoord, endIndexCoord - startIndexCoord + 1).ToArray().Select(q => q.Y).Max();

                double mid = 0;

                for (int i = startIndexCoord; i < endIndexCoord; i++)
                    mid += graphic[_index].Points[i].Y;
                RC[RC.Count - 1].MidY = mid / (endIndexCoord - startIndexCoord);
                RC[RC.Count - 1].pointCount = endIndexCoord - startIndexCoord;
                //
            }
        }

        public string SaveGraph(string format)
        {
            string s = null;
            switch (format)
            {
                case "png":
                    var png = new PngExporter { Width = 1680, Height = 1050 };
                    {
                        FileStream str = new FileStream(catalogSave + "\\" + sp.tbSaveGraphName.Text + ".png", FileMode.Create, FileAccess.Write);

                    plotView1.Model.Title = Path.GetFileNameWithoutExtension(projectName) + String.Format("({0})", sp.tbSaveGraphName.Text);
                    png.Export(plotView1.Model, str);
                    
                    str.Close();
                    Log(LogType.Info, "Сохранение " + catalogSave + "\\" + sp.tbSaveGraphName.Text + ".png" + " в формате PNG");
                    s = catalogSave + "\\" + sp.tbSaveGraphName.Text + ".png";
                    }

                    if (sp.cbAddReport.Checked)
                        for (int i = 0; i < checkedListBox1.CheckedItems.Count; i++)
                        {
                            /*if (!ReportGraph.ContainsKey(checkedListBox1.CheckedItems[i].ToString()))
                                ReportGraph.Add(checkedListBox1.CheckedItems[i].ToString(), s);*/
                            int ind = checkedListBox1.CheckedIndices[i];

                            RC.Add(new ReportClass() {
                                Title = checkedListBox1.CheckedItems[i].ToString(),
                                filePath = s,
                               color = graphic[ind].Color.ToColor(),
                               unit = GL[ind].unit,
                                fileLink = plotView1.Model.Title
                            });


                            GetActualData(ind);
                        }

                    plotView1.Model.Title = "";
                   /* saveFileDialog1.InitialDirectory = "Рабочий стол";
                    saveFileDialog1.ValidateNames = true;
                    saveFileDialog1.FileName = "График";
                    saveFileDialog1.Filter = "PNG|*.png";
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        FileStream str = new FileStream(saveFileDialog1.FileName, FileMode.Create, FileAccess.Write);
                        png.Export(plotView1.Model, str);
                        str.Close();
                        Log(LogType.Info, "Сохранение " + saveFileDialog1.FileName + " в формате PNG");
                        s = saveFileDialog1.FileName;
                    }*/
                    break;
                case "pdf":
                    var pdf = new PdfExporter { Width = 1680, Height = 1050 };
                    {
                        Encoding win = Encoding.GetEncoding(866);
                        FileStream str = new FileStream(catalogSave + "\\" + sp.tbSaveGraphName.Text + ".pdf", FileMode.Create, FileAccess.Write);
                        //StreamWriter sw = new StreamWriter(str, win);
                      //  StreamWriter sw = new StreamWriter(str, win);

                      //  pdf.Export(plotView1.Model, sw.BaseStream);
                        
                        pdf.Export(plotView1.Model, str);
                        str.Close();
                     //   sw.Close();
                        Log(LogType.Info, "Сохранение " + catalogSave + "\\" + sp.tbSaveGraphName.Text + ".pdf" + " в формате PDF");
                        s = catalogSave + "\\" + sp.tbSaveGraphName.Text + ".pdf";
                        
                    }
                    /*saveFileDialog1.InitialDirectory = "Рабочий стол";
                    saveFileDialog1.ValidateNames = true;
                    saveFileDialog1.FileName = "График";
                    saveFileDialog1.Filter = "PDF|*.pdf";
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        FileStream str = new FileStream(saveFileDialog1.FileName, FileMode.Create, FileAccess.Write);
                        pdf.Export(plotView1.Model, str);
                        str.Close();
                        Log(LogType.Info, "Сохранение " + saveFileDialog1.FileName + " в формате PDF");
                        s = saveFileDialog1.FileName;
                    }*/

                    break;
                case "svg":
                    var svg = new OxyPlot.SvgExporter { Width = 1680, Height = 1050 };
                    {
                        FileStream str = new FileStream(catalogSave + "\\" + sp.tbSaveGraphName.Text + ".svg", FileMode.Create, FileAccess.Write);
                        svg.Export(plotView1.Model, str);
                        str.Close();
                        Log(LogType.Info, "Сохранение " + catalogSave + "\\" + sp.tbSaveGraphName.Text + ".svg" + " в формате SVG");
                        s = catalogSave + "\\" + sp.tbSaveGraphName.Text + ".svg";
                    }
                    /* saveFileDialog1.InitialDirectory = "Рабочий стол";
                     saveFileDialog1.ValidateNames = true;
                     saveFileDialog1.FileName = "График";
                     saveFileDialog1.Filter = "SVG|*.svg";
                     if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                     {
                         FileStream str = new FileStream(saveFileDialog1.FileName, FileMode.Create, FileAccess.Write);
                         svg.Export(plotView1.Model, str);
                         str.Close();
                         Log(LogType.Info, "Сохранение " + saveFileDialog1.FileName + " в формате SVG");
                         s = saveFileDialog1.FileName;
                     }*/
                    break;
                default: return null;
            }
            if (s != null)
                if (MessageBox.Show("Открыть сохраненный файл?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                    Process.Start(s);
            format = "";
            return null;
        }

        void PrintGraph()
        {
            File.Delete(catalogTemp + "/temp_print.png");

            PrintDocument Document = new PrintDocument();

            Document.PrintPage += new PrintPageEventHandler(Document_PrintPage);

            if (printDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Document.PrinterSettings = printDialog1.PrinterSettings;
                Document.PrinterSettings.PrintToFile = true;
                Document.Print();
                Log(LogType.Sys, "Печать:" + printDialog1.PrinterSettings.PrinterName + " " + printDialog1.PrinterSettings.Copies.ToString() + " " + printDialog1.PrinterSettings.LandscapeAngle);
            }
        }

        private void печатьToolStripButton_Click(object sender, EventArgs e)
        {
            PrintGraph();
        }

        void Document_PrintPage(object sender, PrintPageEventArgs e)
        {
            var png = new PngExporter { Width = 1680, Height = 1050 };

            FileStream str = new FileStream(catalogTemp + "/temp_print.png", FileMode.CreateNew, FileAccess.Write);


            string s = "";
            if (fullPathToFile != null)
            {
                string[] _s = Path.GetFileNameWithoutExtension(fullPathToFile).Split(' ');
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
            if (projectName != null && projectName != "")
                name += " (" + Path.GetFileNameWithoutExtension(projectName) + ")";

            plotView1.Model.Subtitle = name;
            png.Export(plotView1.Model, str); //I:/Ivanov/Gyro" + "/temp_print.png
            plotView1.Model.Subtitle = "";
            
            str.Close();
            Log(LogType.Sys, "Создан временный файл для печати");

            Image img = Image.FromStream(File.OpenRead(catalogTemp + "/temp_print.png"));//@"I:/Ivanov2/Gyro/temp_print.png"
            img.RotateFlip(RotateFlipType.Rotate90FlipNone);

            //e.Graphics.DrawImage(img, 0,0, new Rectangle(new Point(0,0), new Size(2067, 2922)), GraphicsUnit.Document);
//            e.Graphics.DrawImage(img, e.MarginBounds);
            e.Graphics.DrawImage(img, 0, 0, 768, 1100);
            //e.Graphics.ScaleTransform(2, 2);
            e.HasMorePages = false;
            
        }


        private void plot1_MouseClick(object sender, MouseEventArgs e)
        {
            statusPoint = true;
            //bAxis.AxisChanged += new EventHandler<AxisChangedEventArgs>(bAxis_AxisChanged);
            //if(e.Location == new Point(Convert.ToInt32(bAxis.StartPosition), Convert.ToInt32(bAxis.EndPosition)))
            /*  bAxis.MouseDown += new EventHandler<OxyMouseDownEventArgs>(toolStripButton1_Click);
              lAxis.MouseDown += new EventHandler<OxyMouseDownEventArgs>(lAxis_MouseDown);*/

            // m.MouseDown +=new EventHandler<OxyMouseDownEventArgs>(m_MouseDownZoom);

            m.MouseUp += m_MouseUp;
            m.MouseDown += m_MouseDown;

          /*  m.MouseUp +=m_MouseUp;
            m.MouseDown +=m_MouseDown;*/
        }


        /*void bAxis_MouseDown(object sender, OxyMouseEventArgs e)
         {
             //if(e.IsAltDown == true)
             //if (e.ChangedButton == OxyMouseButton.Right)
             {
                 if (gs.IsDisposed)
                     gs = new GraphSettings();
                 gs.Show();
                 //gs.Visible = true;
             }
         }*/


        #region --FillPanels--
                /// <summary>
                /// Заполнение панели точки 
                /// </summary>
                /// <param name="p"></param>
                /// <param name="index"></param>
               private void FillPointPanel(PointAnnotation p, int index)
        {
            try
            {
                lp_YAxisKeyBox.Items.Clear();
                lp_XAxisKeyBox.Items.Clear();
                for (int i = 0; i < m.Axes.Count; i++)
                {
                    if (m.Axes[i].IsHorizontal())
                        pp_XAxisKeyBox.Items.Add(m.Axes[i].Key);
                    else
                        pp_YAxisKeyBox.Items.Add(m.Axes[i].Key);
                }

                pp_XAxisKeyBox.SelectedItem = CurrentAxisX_key;
                pp_YAxisKeyBox.SelectedItem = CurrentAxisY_key;

                    pp_tbPointText.Text = p.Text;
                    pp_tbPointTag.Text = p.Tag.ToString();

                    pp_ColorButton.BackColor = AL[index].BackgroundColor.ToColor();//x.Color.ToColor();
                    pp_ColorStrokeButton.BackColor = AL[index].StrokeColor.ToColor();//x.Color.ToColor();
                    pp_cbStrokeSize.SelectedItem = AL[index].StrokeThikness.ToString();
                    pp_bTextPointColor.BackColor = AL[index].TextColor.ToColor();

                    /*  Расположение текста вокруг точки
                    *      0   1   2
                    *      3   т   4
                    *      5   6   7
                    *      ВверхуСлева ВверхуЦентр ВверхуСправа ЦентрСлева ЦентрСправа СнизуСлева СнизуЦентр СнизуСправа
                    */
                    switch (p.TextHorizontalAlignment)
                    {
                        case OxyPlot.HorizontalAlignment.Left:

                            switch (p.TextVerticalAlignment)
                            {
                                case VerticalAlignment.Bottom: pp_cbTextPosition.SelectedIndex = 2;
                                    break;
                                case VerticalAlignment.Middle: pp_cbTextPosition.SelectedIndex = 4;
                                    break;
                                case VerticalAlignment.Top: pp_cbTextPosition.SelectedIndex = 7;
                                    break;
                            }
                            break;

                        case OxyPlot.HorizontalAlignment.Right:

                            switch (p.TextVerticalAlignment)
                            {
                                case VerticalAlignment.Bottom: pp_cbTextPosition.SelectedIndex = 0;
                                    break;
                                case VerticalAlignment.Middle: pp_cbTextPosition.SelectedIndex = 3;
                                    break;
                                case VerticalAlignment.Top: pp_cbTextPosition.SelectedIndex = 5;
                                    break;
                            }
                            break;

                        case OxyPlot.HorizontalAlignment.Center:

                            switch (p.TextVerticalAlignment)
                            {
                                case VerticalAlignment.Bottom: pp_cbTextPosition.SelectedIndex = 1;
                                    break;
                                case VerticalAlignment.Top: pp_cbTextPosition.SelectedIndex = 6;
                                    break;
                            }
                            break;
                    }

                    pp_tbTextMargin.Text = p.TextMargin.ToString();


                    switch (p.Shape)
                    {
                        case MarkerType.Circle:
                            pp_PointTypeBox.SelectedIndex = 0;
                            break;
                        case MarkerType.Cross:
                            pp_PointTypeBox.SelectedIndex = 1;
                            break;
                        case MarkerType.Diamond:
                            pp_PointTypeBox.SelectedIndex = 2;
                            break;
                        case MarkerType.Plus:
                            pp_PointTypeBox.SelectedIndex = 3;
                            break;
                        case MarkerType.Square:
                            pp_PointTypeBox.SelectedIndex = 4;
                            break;
                        case MarkerType.Star:
                            pp_PointTypeBox.SelectedIndex = 5;
                            break;
                        case MarkerType.Triangle:
                            pp_PointTypeBox.SelectedIndex = 6;
                            break;
                    }
                    pp_SizeBox.SelectedItem = p.Size.ToString();
                    pp_PositionXBox.Text = p.X.ToString();
                    pp_PositionYBox.Text = p.Y.ToString();
                    PointLabelPanel.Text = "Точка " + AL[index].Index.ToString();
                    pp_XAxisKeyBox.SelectedItem = p.XAxisKey;
                    pp_YAxisKeyBox.SelectedItem = p.YAxisKey;
                              
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }

               /// <summary>
               /// Заполнение панели линии 
               /// </summary>
               /// <param name="p"></param>
               /// <param name="index"></param>
               private void FillLinePanel(LineAnnotation l, int index)
               {
                   try
                   {

                       lp_YAxisKeyBox.Items.Clear();
                       lp_XAxisKeyBox.Items.Clear();
                       for (int i = 0; i < m.Axes.Count; i++)
                       {
                           if (m.Axes[i].IsHorizontal())
                               lp_XAxisKeyBox.Items.Add(m.Axes[i].Key);
                           else
                               lp_YAxisKeyBox.Items.Add(m.Axes[i].Key);
                       }

                       lp_tbLineText.Text = l.Text;
                       lp_tbLineTag.Text = l.Tag.ToString();

                       lp_ColorButton.BackColor = AL[index].StrokeColor.ToColor();//x.Color.ToColor();
                       lp_bTextColor.BackColor = AL[index].TextColor.ToColor();

                       switch (l.Type)
                       {
                           case LineAnnotationType.Horizontal:
                               lp_cbLineTextPosition.Items.Clear();
                               lp_cbLineTextPosition.Items.AddRange(new string[4] { "СправаНад", "СправаПод", "СлеваНад", "СлеваПод" });
                               lp_OrientBox.SelectedIndex = 0;
                               lp_PositionBox.Text = l.Y.ToString();

                               if (l.TextLinePosition == 1)
                               {
                                   // "СправаНад","СправаПод","СлеваНад","СлеваПод"
                                   if (l.TextVerticalAlignment == OxyPlot.VerticalAlignment.Top)
                                       lp_cbLineTextPosition.SelectedItem = "СправаПод";
                                   else
                                       lp_cbLineTextPosition.SelectedItem = "СправаНад";
                               }
                               else
                               {
                                   if (l.TextVerticalAlignment == OxyPlot.VerticalAlignment.Top)
                                       lp_cbLineTextPosition.SelectedItem = "СлеваПод";
                                   else
                                       lp_cbLineTextPosition.SelectedItem = "СлеваНад";
                               }
                               break;

                           case LineAnnotationType.Vertical:
                               lp_cbLineTextPosition.Items.Clear();
                               lp_cbLineTextPosition.Items.AddRange(new string[4] { "СверхуСлева", "СверхуСправа", "СнизуСлева", "СнизуСправа" });
                               lp_OrientBox.SelectedIndex = 1;
                               lp_PositionBox.Text = l.X.ToString();

                               if (l.TextLinePosition == 1)
                               {
                                   if (l.TextVerticalAlignment == OxyPlot.VerticalAlignment.Top)
                                       lp_cbLineTextPosition.SelectedItem = "СверхуСправа";
                                   else
                                       lp_cbLineTextPosition.SelectedItem = "СверхуСлева";
                               }
                               else
                               {
                                   if (l.TextVerticalAlignment == OxyPlot.VerticalAlignment.Top)
                                       lp_cbLineTextPosition.SelectedItem = "СнизуСправа";
                                   else
                                       lp_cbLineTextPosition.SelectedItem = "СнизуСлева";
                               }
                               break;
                           case LineAnnotationType.LinearEquation:
                               lp_OrientBox.SelectedIndex = 2;
                               lp_PositionBox.Text = l.Slope.ToString();
                               lp_textBox1.Text = l.Intercept.ToString();
                               break;
                       }

                       switch (l.LineStyle)
                       {
                           case LineStyle.Solid:
                               lp_LineTypeBox.SelectedIndex = 0;
                               break;
                           case LineStyle.Dash:
                               lp_LineTypeBox.SelectedIndex = 1;
                               break;
                           case LineStyle.Dot:
                               lp_LineTypeBox.SelectedIndex = 2;
                               break;
                           case LineStyle.DashDot:
                               lp_LineTypeBox.SelectedIndex = 3;
                               break;
                       }
                       lp_WidthBox.Text = l.StrokeThickness.ToString();

                       lp_tbLineTextPadding.Text = l.TextPadding.ToString();

                       lp_XAxisKeyBox.SelectedItem = l.XAxisKey;
                       lp_YAxisKeyBox.SelectedItem = l.YAxisKey;

                   }
                   catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
               }
        #endregion



               int selectedItemIndex = -1, prevItemIndex = -1;
        void m_MouseDown(object sender, OxyMouseDownEventArgs e)
        {
            try
            {
                object[] ob = m.Series.Where(q => q.IsVisible == true).ToArray();

                for (int i = 0; i < ob.Length; i++)
                {
                    ((Series)ob[i]).EdgeRenderingMode = EdgeRenderingMode.PreferSpeed;
                }

                if (e.ChangedButton == OxyMouseButton.Left)
                {
                    e.ChangedButton = OxyMouseButton.Middle;

                    if (e.HitTestResult != null)
                    {
                        Element a1 = e.HitTestResult.Element;
                        if (a1 != null)
                        {
                            if (a1.GetType().Name == "PointAnnotation")
                            {
                                if (SelectedItem.prevPoint != null)
                                {

                                    SelectedItem.prevPoint.Fill = AL[SelectedItem.pointIndex].BackgroundColor;
                                    
                                    

                                    
                                }
                                if (SelectedItem.line != null)
                                {
                                    SelectedItem.prevLine = SelectedItem.line;
                                    SelectedItem.prevLine.Color = AL[SelectedItem.lineIndex].StrokeColor;
                                    



                                }

                                a1.SelectionMode = OxyPlot.SelectionMode.Single;
                                //PanelMain.Dock = DockStyle.None;
                                PanelMain.Visible = false;

                                //PanelLine.Dock = DockStyle.None;
                                PanelLine.Visible = false;

                                //PanelPoint.Dock = DockStyle.Fill;
                                PanelPoint.Visible = true;

                                SelectedItem.point = (PointAnnotation)(a1);
                                SelectedItem.prevPoint = SelectedItem.point;

                                SelectedItem.pointIndex = GetPointIndex(SelectedItem.point);
                                SelectedItem.list = AL[SelectedItem.pointIndex];

                                FillPointPanel(SelectedItem.point, SelectedItem.pointIndex);

                                SelectedItem.point.Fill = Color.Black.ToOxyColor();

                                SelectedItem.prevPointIndex = SelectedItem.pointIndex;
                                //SelectedItem.point.Size = SelectedItem.point.Size + 2;
                            }

                            if (a1.GetType().Name == "LineAnnotation")
                            {
                                if (SelectedItem.prevLine != null)
                                {
                                    SelectedItem.prevLine.Color = AL[SelectedItem.lineIndex].StrokeColor;

                                    if (SelectedItem.point != null)
                                    {
                                        SelectedItem.prevPoint = SelectedItem.point;
                                        SelectedItem.prevPoint.Fill = AL[SelectedItem.pointIndex].BackgroundColor;
                                    }
                                }

                                a1.SelectionMode = OxyPlot.SelectionMode.Single;
                                //PanelMain.Dock = DockStyle.None;
                                PanelMain.Visible = false;

                                //PanelPoint.Dock = DockStyle.None;
                                PanelPoint.Visible = false;

                                //PanelLine.Dock = DockStyle.Fill;
                                PanelLine.Visible = true;

                                SelectedItem.line = (LineAnnotation)(a1);
                                SelectedItem.prevLine = SelectedItem.line;
                                SelectedItem.lineIndex = GetPointIndex(SelectedItem.line);
                                SelectedItem.list = AL[SelectedItem.lineIndex];

                                FillLinePanel(SelectedItem.line, SelectedItem.lineIndex);

                                SelectedItem.line.Color = Color.Black.ToOxyColor();

                                SelectedItem.prevLineIndex = SelectedItem.lineIndex;
                                //SelectedItem.point.Size = SelectedItem.point.Size + 2;
                            }
                        }
                    }
                    else
                    {
                        if (SelectedItem.point != null)
                        {
                            //SelectedItem.prevPoint.Fill = AL[selectedItemIndex].BackgroundColor;
                            SelectedItem.point.Fill = AL[SelectedItem.prevPointIndex].BackgroundColor;
                            //SelectedItem.point.Size = SelectedItem.point.Size - 2;
                            SelectedItem.point = null;
                            
                           // PanelPoint.Dock = DockStyle.None;
                            PanelPoint.Visible = false;
                        }

                        if (SelectedItem.line != null)
                        {
                            //SelectedItem.prevPoint.Fill = AL[selectedItemIndex].BackgroundColor;
                            SelectedItem.line.Color = AL[SelectedItem.prevLineIndex].StrokeColor;
                            //SelectedItem.point.Size = SelectedItem.point.Size - 2;
                            SelectedItem.line = null;

                           // PanelLine.Dock = DockStyle.None;
                            PanelLine.Visible = false;
                        }


                        

                        //PanelMain.Dock = DockStyle.Fill;
                        PanelMain.Visible = true;
                    }



                    plotPosX3 = bAxis.InverseTransform(e.Position.X);// Math.Round(Convert.ToDouble(a.ToString().Split(' ')[0]), 6);
                    plotPosY3 = lAxis.InverseTransform(e.Position.Y); //Convert.ToDouble(a.ToString().Split(' ')[1]);

                    cl.richTextBox1.Text = String.Format("X:{0}\nY:{1}\nIndex:{2}", plotPosX3, plotPosY3, "NaN");
                    

                    statusPoint = false;

                    if (e.IsShiftDown == true && e.ClickCount == 1)//!statusPoint)        //statusPoint            
                    {
                        MarkerType mType = new MarkerType();
                        OxyColor mColor = new OxyColor();
                        double mSize = 0, stroke = 0;

                        switch (toolStripComboBox1.SelectedIndex)
                        {
                            case 0:
                                mType = MarkerType.Circle;
                                break;
                            case 1:
                                mType = MarkerType.Cross;
                                stroke = 1;
                                break;
                            case 2:
                                mType = MarkerType.Diamond;
                                break;
                            case 3:
                                mType = MarkerType.Plus;
                                stroke = 1;
                                break;
                            case 4:
                                mType = MarkerType.Square;
                                break;
                            case 5:
                                mType = MarkerType.Star;
                                stroke = 1;
                                break;
                            case 6:
                                mType = MarkerType.Triangle;
                                break;

                        }

                        switch (toolStripComboBox3.Text)
                        {
                            case "Красный":
                                mColor = Color.Red.ToOxyColor();
                                break;
                            case "Зеленый":
                                mColor = Color.Green.ToOxyColor();
                                break;
                            case "Синий":
                                mColor = Color.Blue.ToOxyColor();
                                break;
                        }

                        mSize = Convert.ToDouble(toolStripComboBox2.Text);

                        PointAnnotation ann1 = new OxyPlot.Annotations.PointAnnotation()
                        {
                            X = plotPosX3,
                            Y = plotPosY3,
                            Text = toolStripTextBox2.Text + AL.Count,
                            Tag = toolStripTextBox2.Text + AL.Count,
                            Shape = mType,
                            Fill = mColor,
                            Stroke = OxyColors.Transparent,
                            //Layer = AnnotationLayer.AboveSeries,
                            StrokeThickness = stroke,
                            Size = mSize,
                            XAxisKey = CurrentAxisX_key,
                            YAxisKey = CurrentAxisY_key//GetKeyAxis(AxisPosition.Left)[0]
                        };

                        AL.Add(new AnnList());
                        AL[m.Annotations.Count].AnnText = ann1.Text;
                        AL[m.Annotations.Count].AnnTag = ann1.Tag.ToString();
                        AL[m.Annotations.Count].AnnX = ann1.X;
                        AL[m.Annotations.Count].AnnY = ann1.Y;
                        AL[m.Annotations.Count].AnnType = ann1.GetType().Name;
                            AL[m.Annotations.Count].ID = m.Annotations.Count;

                        AL[m.Annotations.Count].BackgroundColor = ann1.Fill;
                        AL[m.Annotations.Count].StrokeColor = ann1.Stroke;
                        AL[m.Annotations.Count].StrokeThikness = ann1.StrokeThickness;
                        AL[m.Annotations.Count].TextColor = ann1.TextColor;


                        e.ClickCount = 1;
                        m.Annotations.Add(ann1);

                        if (GetP != null && !GetP.IsDisposed)
                            GetP.UpdateGrid();


                        ann1.MouseDown += (s, ex) =>
                            {
                                PointAnnotation w = (PointAnnotation)s;
                                //if (ex.IsAltDown)
                                if (ex.IsControlDown && ex.IsAltDown)
                                {
                                    w.X = plotPosX3;
                                    w.Y = plotPosY3;
                                    for (int i = 0; i < AL.Count; i++)
                                    {
                                        if (AL[i].AnnText == w.Text)
                                        {
                                            AL[i].AnnX = w.X;
                                            AL[i].AnnY = w.Y;

                                            if (GetP != null)
                                                GetP.UpdateGrid();
                                        }
                                    }
                                    m.InvalidatePlot(true);
                                }
                            };

                        statusPoint = true;
                        m.InvalidatePlot(false);
                        plotView1.InvalidatePlot(false);
                        Log(LogType.Info, String.Format("Добавлен маркер:{0} ({1},{2},{3},{4})", ann1.Text, ann1.X, ann1.Y, ann1.TextColor.ToString(), ann1.GetType().Name));
                    }
                    else
                        if (e.IsAltDown)
                        {
                            object a = e.HitTestResult.Item;
                            LineSeries _series = (LineSeries)(e.HitTestResult.Element);
                            //statusPoint = true;


                            int index = GetSeriesIndex(_series);
                            if (bAxis.GetType().Name == "DateTimeAxis")
                                plotPosX1 = Math.Round(Convert.ToDouble(a.ToString().Split(' ')[0]), 9);
                            else
                                plotPosX1 = Math.Round(Convert.ToDouble(a.ToString().Split(' ')[0]), 6);
                            plotPosY1 = Convert.ToDouble(a.ToString().Split(' ')[1]);
                            DataPoint pp = new DataPoint(plotPosX1, plotPosY1);

                            indexPoint = graphic[index].Points.IndexOf(pp);
                            indexPoint = graphic[index].Points.FindIndex(q => q.X == plotPosX1);

                            //                             indexPoint = GL[index].DTList.IndexOf(plotPosX1);
                            //plotPosX1 = bAxis.InverseTransform(e.HitTestResult.NearestHitPoint.X);
                            //plotPosY1 = lAxis.InverseTransform(e.HitTestResult.NearestHitPoint.Y);
                            var x = 0;

                            cl.richTextBox1.Text = String.Format("График:{0}\nX:{1}\nY:{2}\nIndex:{3}", _series.Title, plotPosX1, plotPosY1, indexPoint);

                            if (indexPoint != -1)
                            {
                                toolStripTextBox4.Text = indexPoint.ToString();
                                отрисоватьГрафикСToolStripMenuItem.Enabled = true;


                            }
                            else
                            {
                                toolStripTextBox4.Text = "Ошибка";
                                отрисоватьГрафикСToolStripMenuItem.Enabled = false;
                                отрисоватьГрафикСToolStripMenuItem.ToolTipText = "Индекс точки не найден";
                            }
                        }
                        else
                            if (e.IsControlDown)
                            {



                                object a = e.HitTestResult.Item;
                                LineSeries _series = (LineSeries)(e.HitTestResult.Element);
                                //statusPoint = true;


                                int index = GetSeriesIndex(_series);
                                if (bAxis.GetType().Name == "DateTimeAxis")
                                    plotPosX1 = Math.Round(Convert.ToDouble(a.ToString().Split(' ')[0]), 9);
                                else
                                    plotPosX1 = Math.Round(Convert.ToDouble(a.ToString().Split(' ')[0]), 6);
                                plotPosY1 = Convert.ToDouble(a.ToString().Split(' ')[1]);

                                indexPoint = graphic[index].Points.IndexOf(new DataPoint(plotPosX1, plotPosY1));
                                indexPoint = graphic[index].Points.FindIndex(q => q.X == plotPosX1);
                                //indexPoint = GL[index].DTList.IndexOf(plotPosX1);
                                //plotPosX1 = bAxis.InverseTransform(e.HitTestResult.NearestHitPoint.X);
                                //plotPosY1 = lAxis.InverseTransform(e.HitTestResult.NearestHitPoint.Y);
                                var x = 0;

                                cl.richTextBox1.Text = String.Format("График:{0}\nX:{1}\nY:{2}\nIndex:{3}", _series.Title, plotPosX1, plotPosY1, indexPoint);

                                if (indexPoint != -1)
                                {
                                    toolStripTextBox4.Text = indexPoint.ToString();
                                    отрисоватьГрафикСToolStripMenuItem.Enabled = true;
                                }
                                else
                                {
                                    toolStripTextBox4.Text = "Ошибка";
                                    отрисоватьГрафикСToolStripMenuItem.Enabled = false;
                                    отрисоватьГрафикСToolStripMenuItem.ToolTipText = "Индекс точки не найден";
                                } 

                                //if (e.IsControlDown == true && e.ClickCount == 1)//statusPoint)
                                {
                                    SetPointAnn(e, toolStripComboBox1.SelectedIndex, toolStripComboBox3.Text, toolStripTextBox2.Text + AL.Count, indexPoint);
                                }
                            }
                }
            }
            catch (Exception ex)
            { not.ShowBalloonTip(2000, "Внимание", "Промах, цельтесь лучше", ToolTipIcon.Info); }
        }



     

        public void SetPointAnn(OxyMouseDownEventArgs e, int marker, string color, string text, int index)
        {
            MarkerType mType = new MarkerType();
            OxyColor mColor = new OxyColor();
            double mSize = 0, stroke = 0;

            switch (marker)
            {
                case 0:
                    mType = MarkerType.Circle;
                    break;
                case 1:
                    mType = MarkerType.Cross;
                    stroke = 1;
                    break;
                case 2:
                    mType = MarkerType.Diamond;
                    break;
                case 3:
                    mType = MarkerType.Plus;
                    stroke = 1;
                    break;
                case 4:
                    mType = MarkerType.Square;
                    break;
                case 5:
                    mType = MarkerType.Star;
                    stroke = 1;
                    break;
                case 6:
                    mType = MarkerType.Triangle;
                    break;
            }

            switch (color)
            {
                case "Красный":
                    mColor = OxyColors.Red;
                    break;
                case "Зеленый":
                    mColor = OxyColors.Green;
                    break;
                case "Синий":
                    mColor = OxyColors.Blue;
                    break;
            }

            mSize = Convert.ToDouble(toolStripComboBox2.Text);

            PointAnnotation ann1 = new OxyPlot.Annotations.PointAnnotation()
            {
                X = plotPosX1,
                Y = plotPosY1,
                Text = text,
                Tag = text,
                Shape = mType,
                Fill = mColor,
                Stroke = OxyColors.Transparent,
                StrokeThickness = stroke,
                Layer = AnnotationLayer.AboveSeries,
                Size = mSize,
                XAxisKey = CurrentAxisX_key,
                YAxisKey = CurrentAxisY_key
            };
            LineSeries _series = (LineSeries)(e.HitTestResult.Element);
            AL.Add(new AnnList());
            AL[m.Annotations.Count].AnnText = ann1.Text;
            AL[m.Annotations.Count].AnnTag = ann1.Tag.ToString();
            AL[m.Annotations.Count].AnnX = ann1.X;
            AL[m.Annotations.Count].AnnY = ann1.Y;
            AL[m.Annotations.Count].AnnType = ann1.GetType().Name;
            AL[m.Annotations.Count].Index = index;
                AL[m.Annotations.Count].ID = m.Annotations.Count;
            AL[m.Annotations.Count].GraphName = _series.Title;
            AL[m.Annotations.Count].BackgroundColor = ann1.Fill;
            AL[m.Annotations.Count].StrokeColor = ann1.Stroke;
            AL[m.Annotations.Count].StrokeThikness = ann1.StrokeThickness;
            AL[m.Annotations.Count].TextColor = ann1.TextColor;

            m.Annotations.Add(ann1);

            

            ann1.MouseDown += (s, ex) =>
            {
                /*PointAnnotation w = (PointAnnotation)s;
                if (ex.IsAltDown)
                {
                    w.X = plotPosX3;
                    w.Y = plotPosY3;
                    for(int i = 0; i < AL.Count; i++)
                    {
                        if (AL[i].AnnText == w.Text)
                        {
                            AL[i].AnnX = w.X;
                            AL[i].AnnY = w.Y;
                            
                            LineSeries _series = (LineSeries)(e.HitTestResult.Element);
                            object a = ex.HitTestResult.Item;
                            int _index = GetSeriesIndex(_series);
                            AL[i].Index = GL[_index].DTList.IndexOf(Math.Round(Convert.ToDouble(a.ToString().Split(' ')[0]), 6));
                            GetP.UpdateGrid();
                        }
                    }
                    m.InvalidatePlot(true);
                }*/
            };


            if (GetP != null && !GetP.IsDisposed)
                GetP.UpdateGrid();

            statusPoint = false;
            m.InvalidatePlot(false);
            plotView1.Invalidate(false);
        }

        /// <summary>
        /// Получние индеска точки из списка
        /// </summary>
        /// <param name="pa">Точка</param>
        /// <returns>Индекс</returns>
        public int GetPointIndex(PointAnnotation pa)
        {
            for (int i = 0; i < m.Annotations.Count; i++)
            {
                if (pa.Tag == AL[i].AnnTag)
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// Получние индеска линии из списка
        /// </summary>
        /// <param name="la">Точка</param>
        /// <returns>Индекс</returns>
        public int GetPointIndex(LineAnnotation la)
        {
            for (int i = 0; i < m.Annotations.Count; i++)
            {
                if (la.Tag == AL[i].AnnTag)
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// Получние индеска заметки из списка
        /// </summary>
        /// <param name="ta">Точка</param>
        /// <returns>Индекс</returns>
        public int GetPointIndex(TextAnnotation ta)
        {
            for (int i = 0; i < m.Annotations.Count; i++)
            {
                if (ta.Tag == AL[i].AnnTag)
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// Получние индеска точки из списка
        /// </summary>
        /// <param name="ra">Точка</param>
        /// <returns>Индекс</returns>
        public int GetPointIndex(RectangleAnnotation ra)
        {
            for (int i = 0; i < m.Annotations.Count; i++)
            {
                if (ra.Tag == AL[i].AnnTag)
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// Получние индеска точки из списка
        /// </summary>
        /// <param name="pa">Точка</param>
        /// <returns>Индекс</returns>
        public int GetRectIndex(string pa)
        {
            for (int i = 0; i < m.Annotations.Count; i++)
            {
                if(m.Annotations[i].Tag != null)
                    if (m.Annotations[i].Tag.ToString() == pa)
                        return i;
            }
            return -1;
        }

        /// <summary>
        /// Получение индекса графика из списка
        /// </summary>
        /// <param name="_ser">График</param>
        /// <returns>Индекс</returns>
       /* public int GetSeriesIndex(LineSeries _ser)
        {
            for (int i =0; i < graphic.Count; i++)
            {
                if (_ser.Title == graphic[i].Title)
                    return i;
            }
            return -1;
        }*/

        /// <summary>
        /// Получение индекса графика из списка
        /// </summary>
        /// <param name="_ser">График</param>
        /// <returns>Индекс</returns>
        public int GetSeriesIndex(string _ser)
        {
            for (int i = 0; i < graphic.Count; i++)
            {
                if (_ser == graphic[i].Title)
                    return i;
            }
            return -1;
        }

        ScreenPoint currentPlotCursorPosition;
        void m_MouseMove(object sender, OxyMouseEventArgs e)
        {
            currentPlotCursorPosition = e.Position;
        }

        /* void ch_MouseDown(object sender, OxyMouseDownEventArgs e)
         {
             if (e.IsControlDown)
             {
                 if (gs.IsDisposed)
                     gs = new GraphSettings();
                 gs.Show();
                 gs.button1.Click += new EventHandler(GSbutton1_Click);
                 gs.FormClosing += new FormClosingEventHandler(gs_FormClosing);
             }
         }   */

        private void справкаToolStripButton_Click(object sender, EventArgs e)
        {
            /*Instruction i = new Instruction();
            i.ShowDialog();*/
        }

        private void toolStripTextBox1_KeyUp(object sender, KeyEventArgs e)
        {
            if (checkedListBox1.SelectedIndex == -1)
                not.ShowBalloonTip(3000, "Ошибка", "Выберите график", ToolTipIcon.Error);
            else
            {
                if (e.KeyCode == Keys.Enter)
                {
                    int k = checkedListBox1.SelectedIndex;

                    //if (Properties.Settings.Default.AxeTitle == 1 && m.Series[k].IsVisible) startInd = RemoveGraphTitle(k);// -toolStripTextBox1.Text.Length;
                    string s = m.Series[k].Title;
                    m.Series[k].Title = toolStripTextBox1.Text;
                    checkedListBox1.Items[k] = toolStripTextBox1.Text;

                    if (Properties.Settings.Default.AxeTitle == 1 && m.Series[k].IsVisible) { m.DefaultYAxis.Title = m.DefaultYAxis.Title.Replace(s, toolStripTextBox1.Text); }
                    
                    contextMenuStrip1.Close();
                    plotView1.InvalidatePlot(true);
                }
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            fontDialog1.ShowApply = true;
            fontDialog1.ShowColor = true;
            fontDialog1.Color = m.TitleColor.ToColor();

            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                m.TitleColor = fontDialog1.Color.ToOxyColor();
                m.TitleFont = fontDialog1.Font.Name;
                m.TitleFontSize = fontDialog1.Font.Size;
                bAxis.Reset();
                lAxis.Reset();
                plotView1.InvalidatePlot(true);
            }
        }

        private void button11_Click_1(object sender, EventArgs e)
        {
            fontDialog1.ShowApply = true;
            fontDialog1.ShowColor = true;
            fontDialog1.Color = m.Legends[0].LegendTitleColor.ToColor();

            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                m.Legends[0].LegendTitleColor = fontDialog1.Color.ToOxyColor();
                m.Legends[0].LegendTitleFont = fontDialog1.Font.Name;
                m.Legends[0].LegendTitleFontSize = fontDialog1.Font.Size;
                bAxis.Reset();
                lAxis.Reset();
                plotView1.InvalidatePlot(true);
            }
        }
               

        void добавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /*            GL.Add(new GraphList()
                            {
                                Name = GD.Names[GD.dataGridView1.CurrentCell.ColumnIndex].Name,
                                DList = GD.Names[GD.dataGridView1.CurrentCell.ColumnIndex].DList,
                                DTList = GD.Names[GD.dataGridView1.CurrentCell.ColumnIndex].DTList
                            });*/
           /* checkedListBox1.Items.Add(GL[GL.Count - 1].Name);
            f = new FunctionSeries() { Title = GL[GL.Count - 1].Name };
            graphic.Add(f);
            for (int i = 0; i < GL[GL.Count - 1].DTList.Count; i++)
                graphic[GL.Count - 1].Points.Add(new DataPoint(GL[GL.Count - 1].DTList[i], GL[GL.Count - 1].DList[i]));

            m.Series.Add(graphic[GL.Count - 1]);
            m.Series[GL.Count - 1].IsVisible = false;*/

        }

        private void button17_Click(object sender, EventArgs e)
        {
            //for(int i = 0; i < comboBox5.Items.Count; i++)
            {
                //m.Annotations.RemoveAt(i); 

                m.Annotations.Clear();
                plotView1.InvalidatePlot(true);
            }

        }

        private void button18_Click(object sender, EventArgs e)
        {
        }

        
        FileStream logFile = null;
        StreamWriter logFileWrite = null;
        public string CurrentAxisX_key, CurrentAxisY_key, outsideFileName = "";
        public Dictionary<string, string> lastOpenedFiles = new Dictionary<string, string>(5);

        private void Form2_Load(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.UpdateRequire)
            {
                Properties.Settings.Default.Upgrade();
                Properties.Settings.Default.UpdateRequire = false;
                Properties.Settings.Default.Save();
            }


            //Инициализация кнопки "Открыть"
            foreach (KryptonContextMenuItems t in cmPlotOpen.Items.Where(q => q.GetType().Name == "KryptonContextMenuItems"))
                if (t.GetType().Name == "KryptonContextMenuItems")
                {

                    foreach (KryptonContextMenuItem t1 in t.Items)
                        ((KryptonContextMenuItem)t1).Click += OpenButton;
                }

            //Инициализация кнопки "Другие окна"
            foreach (KryptonContextMenuItems t in cmPlotOtherView.Items.Where(q => q.GetType().Name == "KryptonContextMenuItems"))
                if (t.GetType().Name == "KryptonContextMenuItems")
                {

                    foreach (KryptonContextMenuItem t1 in t.Items)
                        ((KryptonContextMenuItem)t1).Click += OpenWindowBtn;
                }
            //Инициализация кнопки "Расчет"
            foreach (KryptonContextMenuItems t in cmPlotDataMath.Items.Where(q => q.GetType().Name == "KryptonContextMenuItems"))
                if (t.GetType().Name == "KryptonContextMenuItems")
                {

                    foreach (KryptonContextMenuItem t1 in t.Items)
                        ((KryptonContextMenuItem)t1).Click += OpenMathBtn;
                }






            pb_loadInfo.Alignment = ToolStripItemAlignment.Right;
            l_loadInfo.Alignment = ToolStripItemAlignment.Right;
            l_coord.Alignment = ToolStripItemAlignment.Right;
            l_reserveCopy.Alignment = ToolStripItemAlignment.Right;
            l_autoSave.Alignment = ToolStripItemAlignment.Right;
            l_isAxeFixed.Alignment = ToolStripItemAlignment.Right;

            PanelMain.Visible = true;
            PanelMain.Dock = DockStyle.Fill;

            PanelPoint.Visible = false;

            PanelPoint.Dock = DockStyle.Fill;
            PanelLine.Dock = DockStyle.Fill;

            try
            {
                gs = new GraphSettings(this);
                cpa = new ColorPickerAxe(this);
                lp = new LinePicker(this);
                pp = new PointPicker(this);
                ap = new AxisPicker(this);
                LP = new LegendPicker(this);
                gp = new GridPicker(this);
                mv = new MiddleValue(this);
                tl = new TrendLine(this);
                mn = new MathNormal(this);
                tp = new TextPicker(this);
                ra = new RectangleArea(this);
                ls = new LoadSettings(this);
                mm = new MaxMin(this);
                //aboutProject = new AboutProject(this);
                _cData = new cData(this);
                gd = new GraphData(this);
                lf = new LoadForm();
                cg = new ChoiseGraph(this);
                AI = new AnnotationInfo(this);
                igt = new InfoGraphTable(this);
                cutG = new CuttingGraph(this);
                ec = new ErrorCount(this);
                sb = new SendBat(this);
                lvd = new LVDgrid(this);                
                ip = new InfoPanel();
                rep = new Reports(this);
               // ercounter = new ErrorCounter(this);
                df = new DispForm(this);
                mc = new MathCount(this);
                //rv = new ReportView(this, rep);

                try
                {
                    catalog = allCatalog[1];//"I:/03 2С/01 Программное обеспечение/Ivanov2/Gyro/Gyro/";
                    catalogGraph = allCatalog[3];//"I:/03 2С/02 Графики испытаний/";           
                    catalogTemp = "C:/gv_temp"; //allCatalog[5];
                    catalogSave = allCatalog[7];
                    srv_catalog = allCatalog[9];
                }
                catch (Exception ex) { Log(LogType.Err, ex.ToString()); }

                try
                {
                    Directory.GetFiles(srv_catalog);
                }
                catch (Exception ex) { srv_catalog = catalog; lv.catalog = catalog; Properties.Settings.Default.PathServer = catalog; Properties.Settings.Default.Save();
                отправитьToolStripMenuItem.Enabled = false;
                }

                try
                {
                    if (!Directory.Exists(Properties.Settings.Default.PathSystem))
                        Directory.CreateDirectory(Properties.Settings.Default.PathSystem);
                    if (!Directory.Exists(Properties.Settings.Default.PathTemp))
                        Directory.CreateDirectory(Properties.Settings.Default.PathTemp);
                    if (!Directory.Exists(Properties.Settings.Default.PathServer + "\\Отчеты"))
                        Directory.CreateDirectory(Properties.Settings.Default.PathServer + "\\Отчеты");
                    if (!Directory.Exists(Properties.Settings.Default.PathSave))
                        Directory.CreateDirectory(Properties.Settings.Default.PathSave);

                    File.Copy(srv_catalog+/*@"\\srv-share3\\Sector-222*/@"\\chm\\GVHelp.chm", catalog + @"\\GVHelp.chm", true);
                }
                catch (Exception ex) { Log(LogType.Err, ex.ToString()); }

                try
                {
                    not.ShowBalloonTip(3000, "Трудности?", "Используйте справку", ToolTipIcon.Info);
                    m = new PlotModel();
                    m.Axes.Add(lAxis);
                    m.Axes.Add(bAxis);
                    m.Legends.Add(new Legend() { ShowInvisibleSeries = false});

                    for (int i = 0; i < m.Axes.Count; i++)
                    {
                        if (m.Axes[i].IsHorizontal())
                            cbActiveAxisX.Items.Add(m.Axes[i].Key);
                        else
                            cbActiveAxisY.Items.Add(m.Axes[i].Key);
                    }

                    CurrentAxisX_key = bAxis.Key;
                    cbActiveAxisX.SelectedItem = CurrentAxisX_key;
                    CurrentAxisY_key = lAxis.Key;
                    cbActiveAxisY.SelectedItem = CurrentAxisY_key;
                    UpdateActiveAxis();

                    ModelAxes.Add(lAxis);
                    ModelAxes.Add(bAxis);
                    m.Legends[0].LegendFont = "Microsoft Sans Serif";
                    m.Legends[0].LegendPosition = LegendPosition.TopRight;
                    plotView1.Model = m;
                    m.InvalidatePlot(true);

                    userName = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Split('\\')[1];
                }
                catch (Exception ex) { Log(LogType.Err, ex.ToString()); }
                /*for (int i = 0; i < m.Axes.Count; i++)
                {
                    if (m.Axes[i].IsVertical())
                        toolStripComboBox6.Items.Add("Y/" + m.Axes[i].Key);
                    else
                        toolStripComboBox6.Items.Add("X/" + m.Axes[i].Key);
                }

                if (toolStripComboBox6.SelectedIndex == -1)
                {
                    toolStripButton10.Enabled = false;
                    toolStripButton9.Enabled = false;
                }
                else
                {
                    toolStripButton10.Enabled = true;
                    toolStripButton9.Enabled = true;
                }*/


                try
                {
                    toolStripComboBox9.Items.Clear();
                    for (int i = 0; i < Directory.GetFiles(catalogGraph, Properties.Settings.Default.FormatListDown, SearchOption.AllDirectories).Length; i++)
                    {
                        toolStripComboBox9.Items.Add(Path.GetFileNameWithoutExtension(Directory.GetFiles(catalogGraph, Properties.Settings.Default.FormatListDown, SearchOption.AllDirectories)[i]));
                    }
                }
                catch (Exception ex)
                { Log(LogType.Err, ex.ToString()); }
                toolStripComboBox1.SelectedIndex = 0;
                toolStripComboBox2.SelectedIndex = 0;
                toolStripComboBox3.SelectedIndex = 0;
                
                UpdateSettings();


                if (Properties.Settings.Default.isInfoPanel)
                    ip.ShowDialog();
                
            }
            catch (Exception ex) { Log(LogType.Err, ex.ToString()); }

            try
            {
                //SetIcon(".grv", "I:\\03 2С\\01 Программное обеспечение\\Ivanov2\\Gyro\\Gyro\\test.ico", "GraphViewer", "GraphViewer");
                SetIcon(".grv", srv_catalog + /*"\\SRV-Share3\\Sector-222*/"\\chm\\test.ico", "GraphViewer", "GraphViewer");
                SetIcon(".csv", srv_catalog + /*"\\SRV-Share3\\Sector-222*/"\\chm\\test.ico", "GraphViewer", "GraphViewer1");
            }
            catch (Exception ex) { Log(LogType.Err, "1" + ex.ToString()); }

            AppDomain dom = AppDomain.CurrentDomain;

            

            try
            {
                if (dom != null)    //SetupInformation.ActivationArguments
                {
                    if (dom.SetupInformation.ActivationArguments != null)
                    {
                        Task _t = Task.Factory.StartNew((Action)(() =>
                        {
                            //MessageBox.Show(dom.SetupInformation.ActivationArguments.ActivationData[0]);
                            if (Path.GetExtension(dom.SetupInformation.ActivationArguments.ActivationData[0]) == ".grv")
                            {
                                //MessageBox.Show("IF0");
                                Uri fileUri = new Uri(dom.SetupInformation.ActivationArguments.ActivationData[0]);
                                string file = Uri.UnescapeDataString(dom.SetupInformation.ActivationArguments.ActivationData[0]);//fileUri.AbsolutePath);

                                OpenProjectFile(file);
                                UpdateSettings();

                                this.Text = "GraphViewer - " + Path.GetFileName(file);
                            }

                            if (Path.GetExtension(dom.SetupInformation.ActivationArguments.ActivationData[0]) == ".csv")
                            {
                                //MessageBox.Show("IF1");
                                Uri fileUri = new Uri(dom.SetupInformation.ActivationArguments.ActivationData[0]);
                                string file = Uri.UnescapeDataString(dom.SetupInformation.ActivationArguments.ActivationData[0]);
                                outsideFileName = file;
                                OpenDataFile(file);
                                UpdateSettings();

                               // this.Text = "GraphViewer - " + Path.GetFileName(file);
                            }
                            /*
                            OpenProjectFile(dom.SetupInformation.ActivationArguments.ActivationData[0]);
                            
                            UpdateSettings();
                            byte[] byt = Encoding.Default.GetBytes(Path.GetFileName(dom.SetupInformation.ActivationArguments.ActivationData[0]));


                            this.Text = "GraphViewer - " + Encoding.ASCII.GetString(byt);*/
                        }));
                    }
                }
            }
            catch (Exception ex) { /*Постоянная ошибка "Ссылка на объект не указывает на экземпляр объекта"*/ }
        }

        public void UpdateSettings()
        {
            ViewAxe.Checked = Properties.Settings.Default.toolAxe;
            ViewMarker.Checked = Properties.Settings.Default.toolMarker;
            ViewListGraph.Checked = Properties.Settings.Default.toolListGraph;
            ViewFastTool.Checked = Properties.Settings.Default.toolFast;
            viewGraph.Checked = Properties.Settings.Default.viewGraph;
            ViewAreas.Checked = Properties.Settings.Default.viewAreas;
            ViewTools.Checked = Properties.Settings.Default.viewTools;

            toolStrip1.Visible = Properties.Settings.Default.toolFast;
            toolStrip2.Visible = Properties.Settings.Default.toolMarker;
            toolStrip3.Visible = Properties.Settings.Default.toolAxe;
            toolStrip6.Visible = Properties.Settings.Default.viewTools;
            toolStrip8.Visible = Properties.Settings.Default.viewAreas;

            splitContainer5.SplitterDistance = Properties.Settings.Default.Splitter;

            allCatalog = Properties.Settings.Default.AllPath.Split('|');
            catalog = allCatalog[1];//"I:/03 2С/01 Программное обеспечение/Ivanov2/Gyro/Gyro/";
            catalogGraph = allCatalog[3];//"I:/03 2С/02 Графики испытаний/";           
            catalogTemp = "C:/gv_temp"; //allCatalog[5];
            catalogSave = allCatalog[7];            

            try
            {
                srv_catalog = allCatalog[9];
                Directory.GetFiles(srv_catalog);
            }
            catch (Exception ex) { srv_catalog = catalog; lv.catalog = catalog; }

            lTimeGraphInfo.Text = "Время: " + Properties.Settings.Default.exitFormatFile;
            lDelGraphInfo.Text = "Делитель:" + Properties.Settings.Default.FormatFileIndex;
            lSeparatorInfo.Text = "Разделитель:" + Properties.Settings.Default.GraphSplitter;

            string[] _s = Properties.Settings.Default.VisibleInfoBar.Split(';');

            l_fileName.Visible = Convert.ToBoolean(Convert.ToInt32(_s[0]));
            pb_loadInfo.Visible = Convert.ToBoolean(Convert.ToInt32(_s[1]));
            l_loadInfo.Visible = Convert.ToBoolean(Convert.ToInt32(_s[1]));
            l_coord.Visible = Convert.ToBoolean(Convert.ToInt32(_s[2]));
            l_isAxeFixed.Visible = Convert.ToBoolean(Convert.ToInt32(_s[3]));

            //Получение словаря последних открытых файлов
            string[] sLast = Properties.Settings.Default.LastOpened.Split(';');
            for (int i = 0; i < sLast.Length; i++)
            {
                if (sLast[i] != "" && !lastOpenedFiles.ContainsKey((sLast[i])))
                    lastOpenedFiles.Add((sLast[i]), Path.GetFileName(sLast[i]));
            }

            //Загрузка автосохранения и резервной копии
            if (Properties.Settings.Default.AutoSaveProject)
            {
                l_autoSave.Image = Properties.Resources.autosave_on;
                l_autoSave.ToolTipText = "Автосохранение (включено)";
            }
            else
            {
                l_autoSave.Image = Properties.Resources.autosave_off;
                l_autoSave.ToolTipText = "Автосохранение (выключено)";
            }

            if (Properties.Settings.Default.ReserveCopy)
            {
                l_reserveCopy.Image = Properties.Resources.reservecopy_on;
                l_reserveCopy.Text = Properties.Settings.Default.RCcount.ToString();
                l_reserveCopy.ToolTipText = "Резервное копирование (включено)";
            }
            else
            {
                l_reserveCopy.Image = Properties.Resources.reservecopy_off;
                l_reserveCopy.Text = "-";
                l_reserveCopy.ToolTipText = "Резервное копирование (выключено)";
            }
        }



        const uint SHCNE_ASSOCCHANGED = 0x8000000;//08000000;
        const uint SHCNF_IDLIST = 0x0000;

        /*const long SHCNE_ASSOCCHANGED = 0x8000000L;
        const uint SHCNF_IDLIST = 0x0U;*/
        [DllImport("Kernel32.dll")]
        private static extern uint GetShortPathName(string lpszLongPath, [Out]StringBuilder lpszShortPath, uint cchBuffer);
        [DllImport("shell32.dll", SetLastError = true)]
        static extern void SHChangeNotify(uint wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);
        void SetIcon(string ext, string iconpath, string typename, string typedescr)
        {
            RegistrySecurity regSec = new RegistrySecurity();
            RegistryAccessRule accessRule = new RegistryAccessRule(WindowsIdentity.GetCurrent().User, RegistryRights.FullControl, AccessControlType.Allow);
            regSec.SetAccessRule(accessRule);

            RegistryKey key;
            key = Registry.ClassesRoot.CreateSubKey(Application.ProductName, RegistryKeyPermissionCheck.ReadWriteSubTree, regSec);
            using (key)
            {
                key.SetValue("", ext);
            
                RegistryKey subkey = Registry.ClassesRoot.CreateSubKey("DefaultIcon");
                using (subkey)
                {
                    subkey.SetValue("", ToShortPathName(iconpath));
                    //subkey.CreateSubKey(@"*\\Shell\\Open\\Command").SetValue("", Application.ExecutablePath + "\"%1");
                }

            }
           /* key = Registry.ClassesRoot.CreateSubKey(@"*\\shell\\GraphViewer", RegistryKeyPermissionCheck.ReadWriteSubTree, regSec);
            key.SetValue("", "GraphViewer");
            key = Registry.ClassesRoot.CreateSubKey(@"*\\shell\\GraphViewer\\Command", RegistryKeyPermissionCheck.ReadWriteSubTree, regSec);
            key.SetValue("", ToShortPathName(Application.ExecutablePath) + " \"%1\""); //"\\%1\"");*/

           /* key = Registry.ClassesRoot.CreateSubKey(@"Shell\\open", RegistryKeyPermissionCheck.ReadWriteSubTree, regSec);
            using(key)
                key.SetValue("", "GraphViewer");*/
            key = Registry.ClassesRoot.CreateSubKey(@"Shell\Open\Command", RegistryKeyPermissionCheck.ReadWriteSubTree, regSec);
            using (key)
                key.SetValue("", ToShortPathName(Application.ExecutablePath) + " \"%1\""); //"\\%1\"");
            //key = Registry.ClassesRoot.CreateSubKey(@"Shell\Open\Command", RegistryKeyPermissionCheck.ReadWriteSubTree, 

                
            SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
        }

        static string ToShortPathName(string longname)
        {
            StringBuilder s = new StringBuilder(1000);
            uint iSize = (uint)s.Capacity;
            uint iRet = GetShortPathName(longname, s, iSize);
            return s.ToString();
        }

        public enum LogType
        {
            Info,
            Warn,
            Err,
            Sys
        }

        public void Log(LogType lt, string s)
        {
            string text = "";         
            string str = String.Format("[{0}][{1}]{2}: {3}\n", lt.ToString(), DateTime.Now, Environment.MachineName, s);            
            File.AppendAllText(srv_catalog + @"\\log.txt", str);           
            lv.RefreshLog();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            try
            {
                toolStripComboBox5.Items.Clear();
                toolStripTextBox1.Text = checkedListBox1.SelectedItem.ToString();
                if (GL[checkedListBox1.SelectedIndex].CheckZero)
                    нульToolStripMenuItem.CheckState = CheckState.Checked;
                else
                    нульToolStripMenuItem.CheckState = CheckState.Unchecked;
                if (GL[checkedListBox1.SelectedIndex].CheckDraw)
                    отрисоватьГрафикСToolStripMenuItem.CheckState = CheckState.Checked;
                else
                    отрисоватьГрафикСToolStripMenuItem.CheckState = CheckState.Unchecked;

                for (int i = 0; i < m.Axes.Count; i++)
                {
                    if (m.Axes[i].IsVertical())
                        toolStripComboBox5.Items.Add("Y/" + m.Axes[i].Key);
                    else
                        toolStripComboBox5.Items.Add("X/" + m.Axes[i].Key);
                }
               // toolStripComboBox5.Text = graphic[checkedListBox1.SelectedIndex].YAxisKey;

                toolStripComboBox5.SelectedIndex = 0;
                toolStripComboBox7.SelectedIndex = 0;
                toolStripComboBox8.SelectedIndex = 0;
                цветToolStripMenuItem.BackColor = graphic[checkedListBox1.SelectedIndex].ActualColor.ToColor();
            }
            catch (Exception ex) { }

        }

        private void button10_Click(object sender, EventArgs e)
        {
            /*m.Title = textBox21.Text;
            m.LegendTitle = textBox22.Text;
            bAxis.FontSize = Convert.ToDouble(numericUpDown1.Value);
            bAxis.TitleFontSize = Convert.ToDouble(numericUpDown3.Value);
            
            lAxis.FontSize = Convert.ToDouble(numericUpDown2.Value);
            lAxis.TitleFontSize = Convert.ToDouble(numericUpDown4.Value);*/


            gs.Show();
            gs.button1.Click += new EventHandler(GSbutton1_Click);
            gs.FormClosing += new FormClosingEventHandler(gs_FormClosing);


        }

        void gs_FormClosing(object sender, FormClosingEventArgs e)
        {
            /*e.Cancel = true;
            this.Visible = false;*/
            /*bAxis.TitleFontSize = gs.bTitleSize;
            bAxis.Reset();
            plotView1.InvalidatePlot(true);*/
        }

        void GSbutton1_Click(object sender, EventArgs e)
        {
            
        }


        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if (gs.IsDisposed)
                gs = new GraphSettings(this);

            gs.Show(this);
            gs.LoadSettings();         
        }

        public void LoadGrid(string[] s, DataGridView dgv)
        {
            //string[] s1 = Properties.Settings.Default.AllPath.Split('|');
            dgv.RowCount = s.Length / 2;
            //dgv.Rows.Add((s.Length) / 2);
            int k = 0;
            for (int i = 0; i < s.Length-1; i = i + 2)
            {
                dgv.Rows[k].Cells[0].Value = s[i];
                dgv.Rows[k].Cells[1].Value = s[i + 1];
                k++;
            }
        }

        

        private void настройкаМаркеровToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (ViewMarker.Checked)
            {
                toolStrip2.Visible = true;
                not.ShowBalloonTip(3000, "Подсказка", "Для установки маркера используйте SHIFT + ЛКМ", ToolTipIcon.Info);
                //toolTip1.Show("Для установки маркера используйте SHIFT + ЛКМ", toolStrip2, (toolStrip2.Location.X + toolStrip2.Size.Height), toolStrip2.Size.Height, 2500);
            }
            else
                toolStrip2.Visible = false;

            Properties.Settings.Default.toolMarker = ViewAxe.Checked;
            Properties.Settings.Default.Save();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {

        }

        private void plot1_MouseEnter(object sender, EventArgs e)
        {
            m.MouseDown += new EventHandler<OxyMouseDownEventArgs>(m_MouseDown);
            //m.MouseUp +=new EventHandler<OxyMouseEventArgs>(m_MouseUp);
            // m.MouseUp += new EventHandler<OxyMouseEventArgs>(m_MouseUp);
        }

        void m_MouseUp(object sender, OxyMouseEventArgs e)
        {            
            object[] ob = m.Series.Where(q => q.IsVisible == true).ToArray();

            for (int i = 0; i < ob.Length; i++)
            {
                ((Series)ob[i]).EdgeRenderingMode = EdgeRenderingMode.PreferGeometricAccuracy;
                m.InvalidatePlot(false);
            }
           /* double x1, x2, y1, y2, mx, my;
            plotPosX2 = bAxis.InverseTransform(e.Position.X);
            plotPosY2 = lAxis.InverseTransform(e.Position.Y);
            x2 = bAxis.ActualMaximum;
            y1 = lAxis.ActualMinimum;
            y2 = lAxis.ActualMaximum;

            //label2.Text = plotPosX2.ToString() + " " + plotPosX1.ToString();
            if (plotPosX2 < plotPosX1)
            {

                bAxis.Minimum = double.NaN;
                bAxis.Maximum = double.NaN;
                bAxis.MajorStep = double.NaN;
                bAxis.MinorStep = double.NaN;
                bAxis.Reset();
                lAxis.Minimum = double.NaN;
                lAxis.Maximum = double.NaN;
                lAxis.MajorStep = double.NaN;
                lAxis.MinorStep = double.NaN;
                lAxis.Reset();

                plotView1.InvalidatePlot(true);
            }
            if (e.IsControlDown)
            {

            }*/
        }

        public void DrawPoligon()
        {

        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            if (AI.IsDisposed)
                AI = new AnnotationInfo();
            AI.Show();
        }

      

        private void нульToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (нульToolStripMenuItem.Checked)
            {
               // graphic[checkedListBox1.SelectedIndex].Points.Clear();

                
                for (int i = 0; i < graphic[checkedListBox1.SelectedIndex].Points.Count; i++)                
                    graphic[checkedListBox1.SelectedIndex].Points[i] = new DataPoint(graphic[checkedListBox1.SelectedIndex].Points[i].X,graphic[checkedListBox1.SelectedIndex].Points[i].Y - GL[checkedListBox1.SelectedIndex].Last);
                 
                GL[checkedListBox1.SelectedIndex].CheckZero = true;

               /* for (int i = 0; i < GL[checkedListBox1.SelectedIndex].DList.Count; i++)
                    graphic[checkedListBox1.SelectedIndex].Points.Add(new DataPoint(GL[checkedListBox1.SelectedIndex].DTList[i], GL[checkedListBox1.SelectedIndex].D0List[i]));
                GL[checkedListBox1.SelectedIndex].CheckZero = true;*/

                for (int i = 0; i < AL.Count; i++)
                {
                    if (AL[i].GraphName == GL[checkedListBox1.SelectedIndex].Name)
                    {
                        switch (AL[i].AnnType)
                        {
                            case "PointAnnotation":
                                AL[i].AnnY = Convert.ToDouble(AL[i].AnnY) - GL[checkedListBox1.SelectedIndex].Last;
                                ((PointAnnotation)m.Annotations[i]).Y = ((PointAnnotation)m.Annotations[i]).Y - GL[checkedListBox1.SelectedIndex].Last;
                                break;
                            case "LineAnnotation":
                                if (((LineAnnotation)m.Annotations[i]).Type == LineAnnotationType.Horizontal)
                                {
                                    AL[i].AnnY = Convert.ToDouble(AL[i].AnnY) - GL[checkedListBox1.SelectedIndex].Last;
                                    ((LineAnnotation)m.Annotations[i]).Y = ((LineAnnotation)m.Annotations[i]).Y - GL[checkedListBox1.SelectedIndex].Last;
                                }
                                break;
                            case "TextAnnotation":
                                AL[i].AnnY = Convert.ToDouble(AL[i].AnnY) - GL[checkedListBox1.SelectedIndex].Last;
                                ((TextAnnotation)m.Annotations[i]).TextPosition = new DataPoint(((TextAnnotation)m.Annotations[i]).TextPosition.X, ((TextAnnotation)m.Annotations[i]).TextPosition.Y - GL[checkedListBox1.SelectedIndex].Last);
                                break;
                            case "RectangleAnnotation":
                                AL[i].AnnY = Convert.ToDouble(AL[i].AnnY) - GL[checkedListBox1.SelectedIndex].Last;
                                ((RectangleAnnotation)m.Annotations[i]).TextPosition = new DataPoint(((RectangleAnnotation)m.Annotations[i]).TextPosition.X, ((RectangleAnnotation)m.Annotations[i]).TextPosition.Y - GL[checkedListBox1.SelectedIndex].Last);
                                ((RectangleAnnotation)m.Annotations[i]).MinimumY = ((RectangleAnnotation)m.Annotations[i]).MinimumY -GL[checkedListBox1.SelectedIndex].Last; // new DataPoint(((TextAnnotation)m.Annotations[i]).TextPosition.X, ((PointAnnotation)m.Annotations[i]).Y - GL[checkedListBox1.SelectedIndex].Last);
                                ((RectangleAnnotation)m.Annotations[i]).MaximumY = ((RectangleAnnotation)m.Annotations[i]).MaximumY - GL[checkedListBox1.SelectedIndex].Last;
                                break;
                        }
                    }
                }


            }
            else
            {
              //  graphic[checkedListBox1.SelectedIndex].Points.Clear();

                for (int i = 0; i < graphic[checkedListBox1.SelectedIndex].Points.Count; i++)
                    graphic[checkedListBox1.SelectedIndex].Points[i] = new DataPoint(graphic[checkedListBox1.SelectedIndex].Points[i].X, graphic[checkedListBox1.SelectedIndex].Points[i].Y + GL[checkedListBox1.SelectedIndex].Last);

                GL[checkedListBox1.SelectedIndex].CheckZero = false;

               /* for (int i = 0; i < GL[checkedListBox1.SelectedIndex].DTList.Count; i++)
                    graphic[checkedListBox1.SelectedIndex].Points.Add(new DataPoint(GL[checkedListBox1.SelectedIndex].DTList[i], GL[checkedListBox1.SelectedIndex].DList[i]));
                GL[checkedListBox1.SelectedIndex].CheckZero = false;*/

                for (int i = 0; i < AL.Count; i++)
                {
                    if (AL[i].GraphName == GL[checkedListBox1.SelectedIndex].Name)
                    {
                        switch (AL[i].AnnType)
                        {
                            case "PointAnnotation":
                                AL[i].AnnY = Convert.ToDouble(AL[i].AnnY) + GL[checkedListBox1.SelectedIndex].Last;
                                ((PointAnnotation)m.Annotations[i]).Y = ((PointAnnotation)m.Annotations[i]).Y + GL[checkedListBox1.SelectedIndex].Last;
                                break;
                            case "LineAnnotation":
                                if (((LineAnnotation)m.Annotations[i]).Type == LineAnnotationType.Horizontal)
                                {
                                    AL[i].AnnY = Convert.ToDouble(AL[i].AnnY) + GL[checkedListBox1.SelectedIndex].Last;
                                    ((LineAnnotation)m.Annotations[i]).Y = ((LineAnnotation)m.Annotations[i]).Y + GL[checkedListBox1.SelectedIndex].Last;
                                }
                                break;
                            case "TextAnnotation":
                                AL[i].AnnY = Convert.ToDouble(AL[i].AnnY) + GL[checkedListBox1.SelectedIndex].Last;
                                ((TextAnnotation)m.Annotations[i]).TextPosition = new DataPoint(((TextAnnotation)m.Annotations[i]).TextPosition.X, ((TextAnnotation)m.Annotations[i]).TextPosition.Y + GL[checkedListBox1.SelectedIndex].Last);
                                break;
                            case "RectangleAnnotation":
                                AL[i].AnnY = Convert.ToDouble(AL[i].AnnY) + GL[checkedListBox1.SelectedIndex].Last;
                                ((RectangleAnnotation)m.Annotations[i]).TextPosition = new DataPoint(((RectangleAnnotation)m.Annotations[i]).TextPosition.X, ((RectangleAnnotation)m.Annotations[i]).TextPosition.Y + GL[checkedListBox1.SelectedIndex].Last);
                                ((RectangleAnnotation)m.Annotations[i]).MinimumY = ((RectangleAnnotation)m.Annotations[i]).MinimumY + GL[checkedListBox1.SelectedIndex].Last; // new DataPoint(((TextAnnotation)m.Annotations[i]).TextPosition.X, ((PointAnnotation)m.Annotations[i]).Y - GL[checkedListBox1.SelectedIndex].Last);
                                ((RectangleAnnotation)m.Annotations[i]).MaximumY = ((RectangleAnnotation)m.Annotations[i]).MaximumY + GL[checkedListBox1.SelectedIndex].Last;
                                break;
                        }
                    }
                }
            }


            plotView1.InvalidatePlot(true);
        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            if (ViewAxe.Checked)
            {
                toolStrip3.Visible = true;
                toolStripComboBox6.Items.Clear();
                for (int i = 0; i < m.Axes.Count; i++)
                {
                    if (m.Axes[i].IsVertical())
                        toolStripComboBox6.Items.Add("Y/" + m.Axes[i].Key);
                    else
                        toolStripComboBox6.Items.Add("X/" + m.Axes[i].Key);
                }
            }
            else
                toolStrip3.Visible = false;

            Properties.Settings.Default.toolMarker = ViewAxe.Checked;
            Properties.Settings.Default.Save();
        }

        private void toolStripButton7_Click(object sender, EventArgs e)
        {
            LinearAxis newAxes = new LinearAxis();

            int count = 0;

            for (int i = 0; i < m.Axes.Count; i++)
                if (m.Axes.Select(q => q.Position).ToArray()[i] == AxisPosition.Left)
                    count++;



            switch (toolStripComboBox4.Text)
            {
                case "Вертикальная":
                    newAxes = new LinearAxis
                        {
                            Position = AxisPosition.Left,
                            Title = toolStripTextBox3.Text,
                            Key = toolStripTextBox3.Text,
                            FontSize = 15,
                            TitleFontSize = 13,
                            PositionTier = count,
                            IsAxisVisible = false
                        };
                    break;
                case "Горизонтальная":
                    newAxes = new LinearAxis
                    {
                        Position = AxisPosition.Bottom,
                        Title = toolStripTextBox3.Text,
                        Key = toolStripTextBox3.Text,
                        FontSize = 15,
                        TitleFontSize = 13,
                        PositionTier = 1,
                        // StartPosition = count / (count + 1),
                        IsAxisVisible = false
                    };
                    break;

            }
            m.Axes.Add(newAxes);
            ModelAxes.Add(newAxes);

            /*foreach (LinearAxis x in m.Axes)
            {
                ModelAxes[m.Axes.Count].MouseDown += (s, ex) =>
                {
                    ModelAxes[
                    m.GetAxesFromPoint(ex.Position, bAxis, bAxis);
                   // m.Axes[())].Color = Color.Red.ToOxyColor();
                };
            }*/

            /* newAxes.MouseDown += (s, ex) =>
             {
                 if (ex.IsControlDown == true)
                 {
                     if (gs.IsDisposed)
                         gs = new GraphSettings();

                     gs.comboBox13.Items.Clear();

                     for (int i = 0; i < m.Axes.Count; i++)
                     {
                         if (m.Axes[i].IsVertical())
                             gs.comboBox13.Items.Add("Y/" + m.Axes[i].Key);
                         else
                             gs.comboBox13.Items.Add("X/" + m.Axes[i].Key);
                     }
                     //gs.comboBox13.Items.AddRange(m.Axes.Select(q => q.Title).ToArray());

                     for (int i = 0; i < m.Axes.Count; i++)
                     {

                         gs.axesFrom[i] = m.Axes[i].ActualMinimum;
                         gs.axesTo[i] = m.Axes[i].ActualMaximum;
                         gs.axesMajorStep[i] = m.Axes[i].ActualMajorStep;
                         gs.axesMinorStep[i] = m.Axes[i].ActualMinorStep;
                         gs.axesTitle[i] = m.Axes[i].Title;
                         gs.axesTitleSize[i] = m.Axes[i].TitleFontSize;
                         gs.axesFontSize[i] = m.Axes[i].FontSize;

                         switch (m.Axes[i].AxislineStyle)
                         {
                             case LineStyle.Solid:
                                 gs.axesTypeAxis[i] = 0;
                                 break;
                             case LineStyle.Dash:
                                 gs.axesTypeAxis[i] = 1;
                                 break;
                             case LineStyle.Dot:
                                 gs.axesTypeAxis[i] = 2;
                                 break;
                         }
                         gs.axesGridMajorThickness[i] = m.Axes[i].MajorGridlineThickness;
                         gs.axesGridMajorColor[i] = m.Axes[i].MajorGridlineColor.ToColor();
                         switch (m.Axes[i].MajorGridlineStyle)
                         {
                             case LineStyle.Solid:
                                 gs.axesGridMajorType[i] = 0;
                                 break;
                             case LineStyle.Dash:
                                 gs.axesGridMajorType[i] = 1;
                                 break;
                             case LineStyle.Dot:
                                 gs.axesGridMajorType[i] = 2;
                                 break;
                         }
                         gs.axesGridMinorThickness[i] = m.Axes[i].MinorGridlineThickness;
                         gs.axesGridMinorColor[i] = m.Axes[i].MinorGridlineColor.ToColor();
                         switch (m.Axes[i].MinorGridlineStyle)
                         {
                             case LineStyle.Solid:
                                 gs.axesGridMinorType[i] = 0;
                                 break;
                             case LineStyle.Dash:
                                 gs.axesGridMinorType[i] = 1;
                                 break;
                             case LineStyle.Dot:
                                 gs.axesGridMinorType[i] = 2;
                                 break;
                         }
                     }

                     //Легенда графика
                     gs.legendBorderColor = m.LegendBorder.ToColor();
                     gs.legendBorderThickness = m.LegendBorderThickness;
                     gs.legendItemsSpacing = m.LegendColumnSpacing;
                     gs.legendFont = m.LegendFont;
                     gs.legendFontSize = m.LegendFontSize;
                     gs.legendPos = m.LegendPosition;
                     gs.legendVisible = m.IsLegendVisible;

                     //Заголовок графика
                     gs.graphTitle = m.Title;
                     gs.graphFont = m.TitleFont;
                     gs.graphTitleColor = m.TitleColor.ToColor();
                     gs.graphTitleSize = m.TitleFontSize;

                     if (newAxes.IsVertical())
                         gs.comboBox13.Text = ("Y/" + newAxes.Key);
                     else
                         gs.comboBox13.Text = ("X/" + newAxes.Key);


                     gs.Show();
                     gs.button1.Click += new EventHandler(GSbutton1_Click);
                     gs.FormClosing += new FormClosingEventHandler(gs_FormClosing);
                     ex.Handled = true;
                     toolStripButton1.Click += new EventHandler(toolStripButton1_Click);
                     gs.comboBox13.SelectedIndex = 0;
                 }
             };*/


            m.InvalidatePlot(true);
            toolStripTextBox3.Text = "";
            toolStripComboBox6.Items.Clear();
            for (int i = 0; i < m.Axes.Count; i++)
            {
                if (m.Axes[i].IsVertical())
                    toolStripComboBox6.Items.Add("Y/" + m.Axes[i].Key);
                else
                    toolStripComboBox6.Items.Add("X/" + m.Axes[i].Key);
            }

        }

        private void toolStripComboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (m.Axes[toolStripComboBox5.SelectedIndex].Position == AxisPosition.Left)
            {
                graphic[checkedListBox1.SelectedIndex].YAxisKey = toolStripComboBox5.Text.Split('/')[1];
                m.Axes[toolStripComboBox5.SelectedIndex].IsAxisVisible = true;
            }
            else
                if (m.Axes[toolStripComboBox5.SelectedIndex].Position == AxisPosition.Bottom)
                {
                    graphic[checkedListBox1.SelectedIndex].XAxisKey = toolStripComboBox5.Text.Split('/')[1];
                    m.Axes[toolStripComboBox5.SelectedIndex].IsAxisVisible = true;
                }

            plotView1.InvalidatePlot(true);
        }

        private void toolStripButton8_Click(object sender, EventArgs e)
        {
            int[] series = new int[m.Series.Count];
            bool s = false;

            if (toolStripComboBox6.Text != "")
            {
                if (toolStripComboBox6.Text == "Y/Параметр" || toolStripComboBox6.Text == "X/Время")
                    MessageBox.Show("Данную ось невозможно удалить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                {
                    for (int i = 0; i < m.Series.Count; i++)
                    {
                        if (graphic[i].YAxisKey == toolStripComboBox6.Text.Split('/')[1] || graphic[i].XAxisKey == toolStripComboBox6.Text.Split('/')[1])
                        {
                            //if(i == m.Series.Count-1)
                            if (MessageBox.Show("К данной оси привязан график '" + m.Series[i].Title + "'. Вы хотите убрать привязку?", "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == System.Windows.Forms.DialogResult.Yes)
                            {
                                if (toolStripComboBox6.Text.Split('/')[0] == "Y")
                                    graphic[i].YAxisKey = "Yaxis";
                                else
                                    graphic[i].XAxisKey = "Xaxis";

                                if (i == m.Series.Count - 1)
                                {
                                    if (m.Axes[toolStripComboBox6.SelectedIndex].IsAxisVisible)
                                        m.Axes[toolStripComboBox6.SelectedIndex].IsAxisVisible = false;
                                    m.Axes.RemoveAt(toolStripComboBox6.SelectedIndex);
                                    toolStripComboBox6.Items.RemoveAt(toolStripComboBox6.SelectedIndex);

                                    m.InvalidatePlot(true);
                                }
                            }

                            else
                            {
                                /*if (m.Axes[toolStripComboBox6.SelectedIndex].IsAxisVisible)
                                    m.Axes[toolStripComboBox6.SelectedIndex].IsAxisVisible = false;*/
                                m.Axes.RemoveAt(toolStripComboBox6.SelectedIndex);
                                toolStripComboBox6.Items.RemoveAt(toolStripComboBox6.SelectedIndex);
                                m.InvalidatePlot(true);
                                break;
                            }
                        }
                    }

                    toolStripComboBox6.Items.Clear();
                    for (int k = 0; k < m.Axes.Count; k++)
                    {
                        if (m.Axes[k].IsVertical())
                            toolStripComboBox6.Items.Add("Y/" + m.Axes[k].Key);
                        else
                            toolStripComboBox6.Items.Add("X/" + m.Axes[k].Key);
                    }
                }

            }
            else

                not.ShowBalloonTip(2000, "Выберите ось", "Ошибка", ToolTipIcon.Error);
        }

        private void toolStripButton9_Click(object sender, EventArgs e)
        {
            if (toolStripComboBox6.SelectedIndex != -1)
            {
                m.Axes[toolStripComboBox6.SelectedIndex].Minimum = double.NaN;
                m.Axes[toolStripComboBox6.SelectedIndex].Maximum = double.NaN;
                m.Axes[toolStripComboBox6.SelectedIndex].MajorStep = double.NaN;
                m.Axes[toolStripComboBox6.SelectedIndex].MinorStep = double.NaN;
                m.Axes[toolStripComboBox6.SelectedIndex].Reset();
                m.InvalidatePlot(true);
            }
        }

        private void toolStripButton10_Click(object sender, EventArgs e)
        {
            if (toolStripButton10.Checked)
            {
                m.Axes[toolStripComboBox6.SelectedIndex].IsAxisVisible = true;
                toolStripButton10.Image = new Bitmap(Properties.Resources.видимый);
                toolStripButton10.ToolTipText = "Видимый";
                m.Axes[toolStripComboBox6.SelectedIndex].IsZoomEnabled = true;
                m.Axes[toolStripComboBox6.SelectedIndex].IsPanEnabled = true;

            }
            else
            {
                m.Axes[toolStripComboBox6.SelectedIndex].IsAxisVisible = false;
                toolStripButton10.Image = new Bitmap(Properties.Resources.невидимый);
                toolStripButton10.ToolTipText = "Невидимый";
            }
            plotView1.InvalidatePlot(true);
        }

        private void toolStripComboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (toolStripComboBox6.Text == null)
            {
                toolStripButton10.Enabled = false;
                toolStripButton9.Enabled = false;
            }
            else
            {
                toolStripButton10.Enabled = true;
                toolStripButton9.Enabled = true;
            }
            if (m.Axes[toolStripComboBox6.SelectedIndex].IsAxisVisible)
            {
                toolStripButton10.CheckState = CheckState.Checked;
                toolStripButton10.Image = new Bitmap(Properties.Resources.видимый);
                toolStripButton10.ToolTipText = "Видимый";
            }
            else
            {
                toolStripButton10.CheckState = CheckState.Unchecked;
                toolStripButton10.Image = new Bitmap(Properties.Resources.невидимый);
                toolStripButton10.ToolTipText = "Невидимый";
            }
        }


        private void показатьТочкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (показатьТочкиToolStripMenuItem.Checked)
            {
                if (toolStripComboBox7.SelectedIndex != -1 || toolStripComboBox8.SelectedIndex != -1)
                {
                    MarkerType markerType = new MarkerType();
                    switch (toolStripComboBox7.SelectedIndex)
                    {
                        case 0:
                            markerType = MarkerType.Square;
                            break;
                        case 1:
                            markerType = MarkerType.Circle;
                            break;
                        case 2:
                            markerType = MarkerType.Triangle;
                            break;
                    }

                    graphic[checkedListBox1.SelectedIndex].MarkerType = markerType;
                    graphic[checkedListBox1.SelectedIndex].MarkerSize = Convert.ToDouble(toolStripComboBox8.Text);
                    graphic[checkedListBox1.SelectedIndex].MarkerFill = цветToolStripMenuItem.BackColor.ToOxyColor();
                }
                else
                    not.ShowBalloonTip(2000, "Ошибка", "Выберите тип и размер маркера", ToolTipIcon.Error);
            }
            else
                graphic[checkedListBox1.SelectedIndex].MarkerType = MarkerType.None;
            plotView1.InvalidatePlot(true);
        }

        private void цветToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                цветToolStripMenuItem.BackColor = colorDialog1.Color;
            }
        }

        private void отрисоватьГрафикСToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /* if (отрисоватьГрафикСToolStripMenuItem.Checked)
             {
                 отрисоватьГрафикСToolStripMenuItem.Checked = false;
             }
             else
                 отрисоватьГрафикСToolStripMenuItem.Checked = true;*/
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
        }

        private void checkedListBox1_MouseDown(object sender, MouseEventArgs e)
        {
            CheckedListBox ch = (CheckedListBox)sender;
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                
                ch.SelectedIndex = ch.IndexFromPoint(e.Location);
            }
            else
                if (e.Button == System.Windows.Forms.MouseButtons.Left)
                {
                    if (ch.IndexFromPoint(e.Location) == -1)
                    {
                        
                    }
                }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (m.Annotations.Count != 0)
            {
                for (int i = 0; i < m.Annotations.Count; i++)
                {
                    if (m.Annotations[i].GetType().Name == "LineAnnotation")
                    {
                        for (int k = 0; k < checkedListBox1.Items.Count; k++)
                        {
                            var newPoint = new PointAnnotation()
                            {
                                X = (double)AL[i].AnnX,
                                //XAxisKey = plotPosX.ToString(),
                                Y = GL[k].DList[GL[k].DTList.IndexOf((double)AL[i].AnnX)],
                                //YAxisKey = plotPosY.ToString(),

                                Text = checkedListBox1.Items[k].ToString() + i.ToString(),
                                Shape = MarkerType.Triangle,
                                Stroke = OxyColors.Violet,
                                Layer = AnnotationLayer.AboveSeries,
                                Size = 3
                            };

                            AL.Add(new AnnList());


                            AL[m.Annotations.Count].AnnText = newPoint.Text;
                            AL[m.Annotations.Count].AnnX = newPoint.X;
                            AL[m.Annotations.Count].AnnY = newPoint.Y;

                            /*for(int i =0; i<comboBox5.Items.Count;i++)
                                {
                                
                                }*/

                            m.Annotations.Add(newPoint);


                        }
                    }
                }
                plotView1.InvalidatePlot(false);
            }
            else
                not.ShowBalloonTip(2000, "Ошибка", "Нет вспомогательных вертикальных линий", ToolTipIcon.Error);
        }

        private void toolStripButton11_Click(object sender, EventArgs e)
        {
            if (GetP == null || GetP.IsDisposed)
                GetP = new GetPoints(this);
            else
                GetP.Visible = true;

            
            GetP.Show(this);
        }

        private void toolStripComboBox9_SelectedIndexChanged(object sender, EventArgs e)
        {
            isFileTime = false;
            string f = Properties.Settings.Default.FormatListDown;
            Path.GetFullPath(toolStripComboBox9.SelectedItem.ToString());
            fileFolder = Path.GetDirectoryName(catalogGraph + toolStripComboBox9.SelectedItem.ToString()) + "/";
            string[] s = Directory.GetFiles(fileFolder, "*.time", SearchOption.AllDirectories);
            for (int i = 0; i < s.Length; i++)
                if (Path.GetFileName(s[i]) == Path.GetFileName(toolStripComboBox9.SelectedItem.ToString()) + ".time")
                {
                    isFileTime = true;
                    break;
                }
                else
                    isFileTime = false;
            string _s = Directory.GetFiles(fileFolder, toolStripComboBox9.SelectedItem.ToString(), SearchOption.AllDirectories)[0];
            //OpenNewFile(catalogGraph + toolStripComboBox9.SelectedItem.ToString());
            OpenNewFile(_s);
            fileFolder = Path.GetDirectoryName(catalogGraph + toolStripComboBox9.SelectedItem.ToString()) + "/";
            checkedListBox1.Focus();
        }

        private void plot1_MouseMove(object sender, MouseEventArgs e)
        {
            plotPosX2 = bAxis.InverseTransform(e.Location.X);
            plotPosY2 = lAxis.InverseTransform(e.Location.Y);
            if(bAxis.GetType().Name == "LinearAxis")
                l_coord.Text = "X:" + Math.Round(plotPosX2, 6).ToString() + " Y:" + Math.Round(plotPosY2, 6).ToString();
            else
                l_coord.Text = "Дата:" + DateTime.FromOADate(bAxis.ActualMinimum).ToLongDateString();
                                   
            
            // m.MouseDown +=new EventHandler<OxyMouseDownEventArgs>(m_MouseDown);
        }

        private void отрисоватьГрафикСToolStripMenuItem_CheckStateChanged(object sender, EventArgs e)
        {
            if (отрисоватьГрафикСToolStripMenuItem.Checked)
            {
                int GLindexOf = GL[checkedListBox1.SelectedIndex].DTList.IndexOf(plotPosX1);//GL[checkedListBox1.SelectedIndex+1].DList.IndexOf(Convert.ToDouble(textBox23.Text));
                GL[checkedListBox1.SelectedIndex].DTORList.Clear();
                GL[checkedListBox1.SelectedIndex].DPORList.Clear();

                graphic[checkedListBox1.SelectedIndex].Points.Clear();
                for (int i = 0; i < (GL[checkedListBox1.SelectedIndex].DList.Count - GLindexOf); i++)
                {
                    GL[checkedListBox1.SelectedIndex].DTORList.Add(GL[checkedListBox1.SelectedIndex].DTList[GLindexOf + i]);
                    GL[checkedListBox1.SelectedIndex].DPORList.Add(GL[checkedListBox1.SelectedIndex].DList[GLindexOf + i]);
                    //DTORList - начинается с места времени по графику, DTList - начинается график с 0
                    graphic[checkedListBox1.SelectedIndex].Points.Add(new DataPoint(GL[checkedListBox1.SelectedIndex].DTList[i], GL[checkedListBox1.SelectedIndex].DPORList[i]));
                }
                GL[checkedListBox1.SelectedIndex].CheckDraw = true;

            }

            else
            {
                graphic[checkedListBox1.SelectedIndex].Points.Clear();
                for (int i = 0; i < GL[checkedListBox1.SelectedIndex].DList.Count; i++)
                    graphic[checkedListBox1.SelectedIndex].Points.Add(new DataPoint(GL[checkedListBox1.SelectedIndex].DTList[i], GL[checkedListBox1.SelectedIndex].DList[i]));
                GL[checkedListBox1.SelectedIndex].CheckDraw = false;
            }

            contextMenuStrip1.Close();
            m.InvalidatePlot(false);
        }

        private void toolStripTextBox4_TextChanged(object sender, EventArgs e)
        {
            if (toolStripTextBox4.Text != "" || toolStripTextBox4.Text != " ")
                отрисоватьГрафикСToolStripMenuItem.Enabled = true;
            else
                отрисоватьГрафикСToolStripMenuItem.Enabled = false;
        }

        private void toolStripButton12_Click(object sender, EventArgs e)
        {

        }
        
        private double DayCount_LVD(string fDate, string sDate)
        {
            DateTime dt1 = DateTime.ParseExact(fDate, "dd.MM.yy HH:mm:ss.fff", CultureInfo.InvariantCulture);
            DateTime dt2 = DateTime.ParseExact(sDate, "dd.MM.yy HH:mm:ss.fff", CultureInfo.InvariantCulture);

            return (dt2 - dt1).TotalHours;
        }

        private void GetLVD(OpenFileDialog openFile)
        {
            string fullPathToFile = openFile.FileName;
            string fileName = openFile.SafeFileName;
            string[] splitData = new string[200], splitDataString = new string[1000];

            string[] nameStart = new string[30];
            double[] timeStart = new double[30];
            int x = 0;
            timeStart[0] = 0;
            nameStart[0] = "";

            FileStream fs = new FileStream(fullPathToFile, FileMode.Open, FileAccess.Read);
            StreamReader sr = new StreamReader(fs);

            string curline;
            string[] name = new string[255];
            string PPr_startDate = "";
            double PPr_startTime = 0, PPr_fullTime = 0;
            int i = 0;

            while ((curline = sr.ReadLine()) != null)
            {
                //curline = curline.ToString().Replace('.', ',');
                splitData = curline.ToString().Split(' ');
                for (int k = 0; k < splitData.Length; k++)
                {
                    //splitDataString = splitData[k].Split(' ');
                    if (splitData[k] == "Дата," && splitData.Length == 12)
                    {   /*richTextBox1.Text += splitData[k+6];*/
                        if ((splitData[k + 9] == "Вкл" || splitData[k + 9] == "Включение" || splitData[k + 9] == "Участок" || splitData[k + 9] == "Выкл") && splitData[k + 11] == "(Выставлен)")
                        {
                            splitData[k + 6] = splitData[k + 6].Replace('.', ',');
                            //richTextBox1.Text += splitData[k + 10] + " " + splitData[k + 6] + "\n";
                            //maskedTextBox2.Text = (Math.Truncate(Convert.ToDouble(splitData[k + 6]) / 60)).ToString() + ":" + Math.Round(((Convert.ToDouble(splitData[k + 6]) - Math.Truncate(Convert.ToDouble(splitData[k + 6]))) * 60)).ToString();
                            if (splitData[k + 10] == "пуска")
                                splitData[k + 10] = "ОР";

                            nameStart[x + 1] = splitData[k + 10];
                            timeStart[x + 1] = Convert.ToDouble(splitData[k + 6].Replace('.', ','));


                            x++;
                        }
                        if (splitData[k + 9] == "Включение" && splitData[k + 10] == "27V")
                        {
                            if (splitData[k + 11] == "(Выставлен)" && x > 1)
                            {
                                splitData[k + 10] = "ППр";
                                nameStart[x + 1] = splitData[k + 10];

                                timeStart[x + 1] = Convert.ToDouble(splitData[k + 6].Replace('.', ','));
                                PPr_startTime = timeStart[x + 1];
                                PPr_startDate = splitData[k + 2] + " " + splitData[k + 3];
                            }

                            if (splitData[k + 11] == "(Снят)")
                            {
                                splitData[k + 10] = "110V";
                                nameStart[x + 1] = splitData[k + 10];
                                timeStart[x + 1] = Convert.ToDouble(splitData[k + 6].Replace('.', ','));
                            }
                            x++;
                        }

                        if (splitData[k + 9] == "Включение" && splitData[k + 10] == "110V" && splitData[k + 11] == "(Выставлен)" && x > 1)
                        {
                            PPr_fullTime = DayCount_LVD(PPr_startDate, splitData[k + 2] + " " + splitData[k + 3]);
                        }
                    }

                }


                i++;
            }

            double hour = 0, min = 0;


            /*ann = new OxyPlot.Annotations.LineAnnotation()
            {
                Type = OxyPlot.Annotations.LineAnnotationType.Vertical,
                X = Convert.ToDouble(timeStart[k]),
                Color = Color.Red.ToOxyColor(),
                LineStyle = LineStyle.Dash,
                Text = "V_" + nameStart[k]
            };*/



            OxyPlot.Annotations.LineAnnotation ann = null;
            double Regim_time = 0;
            for (int k = 0; k < x + 1; k++)
            {
                timeStart[k] = timeStart[k] / 60;

                switch (nameStart[k])
                {
                    case "АПНК":
                        /*hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                        min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);*/
                        Regim_time = timeStart[k] + timeStart[k + 1] / 60;
                        ann = new OxyPlot.Annotations.LineAnnotation()
                        {
                            Type = OxyPlot.Annotations.LineAnnotationType.Vertical,
                            X = Convert.ToDouble(timeStart[k]),
                            Color = Color.Red.ToOxyColor(),
                            LineStyle = LineStyle.Dash,
                            Text = "АПНК",
                            Tag = Text,
                            XAxisKey = CurrentAxisX_key,
                            YAxisKey = CurrentAxisY_key,
                            StrokeThickness = 1
                        };
                        m.Annotations.Add(ann);

                        break;
                    case "ППр":
                        /*hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                        min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);*/

                        ann = new OxyPlot.Annotations.LineAnnotation()
                        {
                            Type = OxyPlot.Annotations.LineAnnotationType.Vertical,
                            X = Convert.ToDouble(timeStart[k]),
                            Color = Color.Red.ToOxyColor(),
                            LineStyle = LineStyle.Dash,
                            Text = "ППр",
                            Tag = Text,
                            XAxisKey = CurrentAxisX_key,
                            YAxisKey = CurrentAxisY_key,
                            StrokeThickness = 1
                        };
                        m.Annotations.Add(ann);

                        break;
                    case "ДР":
                        /*hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                        min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);*/
                        if (hour > 5.75)
                        {
                            ann = new OxyPlot.Annotations.LineAnnotation()
                            {
                                Type = OxyPlot.Annotations.LineAnnotationType.Vertical,
                                X = Convert.ToDouble(timeStart[k] + 5.75 + PPr_fullTime + Regim_time),
                                Color = Color.Red.ToOxyColor(),
                                LineStyle = LineStyle.Dash,
                                Text = "ДР",
                                Tag = Text,
                            XAxisKey = CurrentAxisX_key,
                            YAxisKey = CurrentAxisY_key,
                            StrokeThickness = 1
                            };
                            m.Annotations.Add(ann);
                        }
                        else
                            if (hour == 5.75 && min > 0)
                            {

                            }
                            else
                                if (hour < 5.75)
                                {
                                    ann = new OxyPlot.Annotations.LineAnnotation()
                                    {
                                        Type = OxyPlot.Annotations.LineAnnotationType.Vertical,
                                        X = Convert.ToDouble(timeStart[k] + PPr_fullTime + Regim_time),
                                        Color = Color.Red.ToOxyColor(),
                                        LineStyle = LineStyle.Dash,
                                        Text = "ВДР",
                                        Tag = Text,
                                        XAxisKey = CurrentAxisX_key,
                                        YAxisKey = CurrentAxisY_key,
                                        StrokeThickness = 1
                                    };
                                    m.Annotations.Add(ann);
                                }
                        break;
                    case "ПП":
                        hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                        min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);
                        ann = new OxyPlot.Annotations.LineAnnotation()
                        {
                            Type = OxyPlot.Annotations.LineAnnotationType.Vertical,
                            X = Convert.ToDouble(timeStart[k] + PPr_fullTime + Regim_time),
                            Color = Color.Red.ToOxyColor(),
                            LineStyle = LineStyle.Dash,
                            Text = "ПП",
                            Tag = Text,
                            XAxisKey = CurrentAxisX_key,
                            YAxisKey = CurrentAxisY_key,
                            StrokeThickness = 1
                        };
                        m.Annotations.Add(ann);
                       
                        break;
                    case "ОР":
                        // if (nameStart[k + 1] == "110V" || nameStart[k + 1] == "НК")
                        {
                            hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                            min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);
                            ann = new OxyPlot.Annotations.LineAnnotation()
                            {
                                Type = OxyPlot.Annotations.LineAnnotationType.Vertical,
                                X = Convert.ToDouble(timeStart[k] + PPr_fullTime + Regim_time),
                                Color = Color.Red.ToOxyColor(),
                                LineStyle = LineStyle.Dash,
                                Text = "ОР",
                                Tag = Text,
                                XAxisKey = CurrentAxisX_key,
                                YAxisKey = CurrentAxisY_key,
                                StrokeThickness = 1
                            };
                            m.Annotations.Add(ann);
                        }
                        /*else
                            maskedTextBox7.Text = "Error";*/

                        break;
                    case "УКРП":
                        hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                        min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);
                        ann = new OxyPlot.Annotations.LineAnnotation()
                        {
                            Type = OxyPlot.Annotations.LineAnnotationType.Vertical,
                            X = Convert.ToDouble(timeStart[k]),
                            Color = Color.Red.ToOxyColor(),
                            LineStyle = LineStyle.Dash,
                            Text = "УКРП",
                            Tag = Text,
                            XAxisKey = CurrentAxisX_key,
                            YAxisKey = CurrentAxisY_key,
                            StrokeThickness = 1
                        };
                        m.Annotations.Add(ann);
                        break;
                    case "КРП":
                        hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                        min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);
                        ann = new OxyPlot.Annotations.LineAnnotation()
                        {
                            Type = OxyPlot.Annotations.LineAnnotationType.Vertical,
                            X = Convert.ToDouble(timeStart[k]),
                            Color = Color.Red.ToOxyColor(),
                            LineStyle = LineStyle.Dash,
                            Text = "КРП",
                            Tag = Text,
                            XAxisKey = CurrentAxisX_key,
                            YAxisKey = CurrentAxisY_key,
                            StrokeThickness = 1
                        };
                        m.Annotations.Add(ann);
                        break;
                    case "КРП-II":
                        hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                        min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);
                        ann = new OxyPlot.Annotations.LineAnnotation()
                        {
                            Type = OxyPlot.Annotations.LineAnnotationType.Vertical,
                            X = Convert.ToDouble(timeStart[k]),
                            Color = Color.Red.ToOxyColor(),
                            LineStyle = LineStyle.Dash,
                            Text = "КРП-II",
                            Tag = Text,
                            XAxisKey = CurrentAxisX_key,
                            YAxisKey = CurrentAxisY_key,
                            StrokeThickness = 1
                        };
                        m.Annotations.Add(ann);
                        break;

                }
                if (ann != null)
                {
                    AL.Add(new AnnList());
                    AL[m.Annotations.Count - 1].AnnText = ann.Text;
                    AL[m.Annotations.Count - 1].AnnTag = ann.Tag.ToString();
                    AL[m.Annotations.Count - 1].AnnX = ann.X;
                    AL[m.Annotations.Count - 1].AnnY = ann.Y;
                    AL[m.Annotations.Count - 1].AnnType = ann.GetType().Name;
                        AL[m.Annotations.Count].ID = m.Annotations.Count;
                    AL[m.Annotations.Count - 1].GraphName = "";
                    AL[m.Annotations.Count - 1].StrokeColor = ann.Color;
                    AL[m.Annotations.Count - 1].TextColor = ann.TextColor;
                    AL[m.Annotations.Count - 1].isRectVisible = true;

                }
                ann = null;
                plotView1.InvalidatePlot(true);

            }
        }

        public struct lvd_command
        {
            /// <summary>
            /// Дата получения команды по ЛВД в формате "dd.MM.yy"
            /// </summary>
            public string date;
            /// <summary>
            /// Время получения команды по ЛВД в формате "HH:mm:ss.fff"
            /// </summary>
            public string time;
            /// <summary>
            /// Время работы КИА
            /// </summary>
            public string kiaTime;
            /// <summary>
            /// Источник слова состояния
            /// </summary>
            public string cc;
            /// <summary>
            /// Наименование команды
            /// </summary>
            public string text;
            /// <summary>
            /// Признак (Выставлен) или (Снят)
            /// </summary>
            public string priz;
            /// <summary>
            /// Дата и время начала режима по ЛВД в формате "dd.MM.yy HH:mm:ss.fff"
            /// </summary>
            public DateTime dateTime;
            /// <summary>
            /// Расчетная длительность режима по дате и времени
            /// </summary>
            public double _dlit;
        }

        public IList<lvd_command> ReadLVD(OpenFileDialog openFile)
        {
            IList<lvd_command> rList = new List<lvd_command>();
            string fullPathToFile = openFile.FileName;
            string fileName = openFile.SafeFileName;
            string[] splitData = new string[200], splitDataString = new string[1000];

            string[] nameStart = new string[30];
            double[] timeStart = new double[30];
            int x = 0;
            timeStart[0] = 0;
            nameStart[0] = "";

            FileStream fs = new FileStream(fullPathToFile, FileMode.Open, FileAccess.Read);
            StreamReader sr = new StreamReader(fs);

            string curline; int rezCount = 0;

            while ((curline = sr.ReadLine()) != null)
            {
                //curline = curline.ToString().Replace('.', ',');
                if ((curline.Contains("Команда") && curline.Contains("Выставлен") && curline.Contains("Вкл")) || (curline.Contains("Команда") && curline.Contains("Выставлен") && curline.Contains("Выкл")))
                {
                    splitData = curline.ToString().Split(' ');
                    rList.Add(new lvd_command() { text = splitData[10], date = splitData[2], time = splitData[3], kiaTime = splitData[6], cc = "Команда", 
                        dateTime = DateTime.ParseExact(splitData[2] + " " + splitData[3], "dd.MM.yy HH:mm:ss.fff", CultureInfo.InvariantCulture), priz = splitData[11] });
                    rezCount++;

                    if(rList.Count >=2)
                    for (int i = rList.Count - 2; i >= 0; i--)
                    {
                        if (rList[i].cc == "Команда")
                        {
                            var _l = rList[i];
                            _l._dlit = (rList[rList.Count - 1].dateTime - _l.dateTime).TotalMinutes;
                            rList[i] = _l;
                            break;
                        }
                    }
                }
                else
                    if (curline.Contains("Команда") && curline.Contains("Снят") && curline.Contains("Вкл"))
                    {
                        splitData = curline.ToString().Split(' ');
                        rList.Add(new lvd_command()
                        {
                            text = splitData[10],
                            date = splitData[2],
                            time = splitData[3],
                            kiaTime = splitData[6],
                            cc = "Команда ",
                            dateTime = DateTime.ParseExact(splitData[2] + " " + splitData[3], "dd.MM.yy HH:mm:ss.fff", CultureInfo.InvariantCulture),
                            priz = splitData[11]
                        });
                    }

                if (curline.Contains("Донесение"))
                {
                    splitData = curline.ToString().Split(' ');
                    string[] getText = curline.ToString().Split('|')[1].Split(' ');
                    string _text = "", _priz = "";

                    if (getText.Length == 4)
                    {
                        _text = String.Format("{0} {1}", getText[1], getText[2]);
                        _priz = getText[3];
                    }
                    else
                    {
                        _text = String.Format("{0} {1} {2}", getText[1], getText[2], getText[3]);
                        _priz = getText[4];
                    }


                    if (splitData.Length < 70)
                    {
                        rList.Add(new lvd_command()
                        {
                            date = splitData[2],
                            time = splitData[3],
                            kiaTime = splitData[6],
                            cc = splitData[10],
                            text = _text,
                            priz = _priz
                        });
                    }
                    else
                    {
                        string _date="", _time="", _kiaTime="", _cc;
                        if(rList.Count >=1)
                            for (int i = rList.Count - 1; i >= 0; i--)
                            {
                                if (rList[i].date != null)
                                {
                                    _date = rList[i].date;
                                    _time = rList[i].time;
                                    _kiaTime = rList[i].kiaTime;
                                    break;
                                }
                            }
                        rList.Add(new lvd_command()
                        {
                            date = _date,
                            time = _time,
                            kiaTime = _kiaTime,
                            cc = splitData[65],
                            text = _text,
                            priz = _priz
                        });

                    }
                }

              /*  if (curline.Contains("Команда") && curline.Contains("Снят") && (curline.Contains("Выкл")||curline.Contains("готов")))
                {
                    splitData = curline.ToString().Split(' ');
                    var _l = rList[rezCount-1];
                    _l.endRez = DateTime.ParseExact(splitData[2] + " " + splitData[3], "dd.MM.yy HH:mm:ss.fff", CultureInfo.InvariantCulture);
                    _l._dlit = (_l.endRez - _l.startRez).TotalHours;
                    rList[rezCount-1] = _l;                    
                }*/
            }
            return rList;


        }

        private void toolStripButton13_Click(object sender, EventArgs e)
        {
            if (lvd.IsDisposed)
                lvd = new LVDgrid(this);

            lvd.Show(this);
        }

        private void checkedListBox1_MouseMove(object sender, MouseEventArgs e)
        {
            /* CheckedListBox ch = (CheckedListBox)sender;
             if(ch.IndexFromPoint(e.Location)!=-1)
                 ch.SelectedIndex = ch.IndexFromPoint(e.Location);*/
        }

        private void toolStripButton13_CheckStateChanged(object sender, EventArgs e)
        {

            for (int i = 0; i < Directory.GetFiles(fileFolder, "*.txt", SearchOption.AllDirectories).Length; i++)
            {
                fullPathToFile = Directory.GetFiles(fileFolder, "*.txt")[0];
            }

            string[] nameStart = new string[30];
            double[] timeStart = new double[30];
            int x = 0;
            timeStart[0] = 0;
            nameStart[0] = "";


            string[] splitData = new string[200], splitDataString = new string[1000];
            //checkedListBox1.Items.Clear();

            //GL[0].DList.Clear();

            FileStream fs = new FileStream(fullPathToFile, FileMode.Open, FileAccess.Read);
            StreamReader sr = new StreamReader(fs);

            string curline;
            string[] name = new string[255];



            while ((curline = sr.ReadLine()) != null)
            {
                //curline = curline.ToString().Replace('.', ',');
                splitData = curline.ToString().Split(' ');
                for (int k = 0; k < splitData.Length; k++)
                {
                    //splitDataString = splitData[k].Split(' ');
                    if (splitData[k] == "Дата," && splitData.Length == 12)
                    {   /*richTextBox1.Text += splitData[k+6];*/
                        if ((splitData[k + 9] == "Вкл" || splitData[k + 9] == "Участок" || splitData[k + 9] == "Выкл") && splitData[k + 11] == "(Выставлен)")
                        {
                            splitData[k + 6] = splitData[k + 6].Replace('.', ',');
                            //richTextBox1.Text += splitData[k + 10] + " " + splitData[k + 6] + "\n";
                            //maskedTextBox2.Text = (Math.Truncate(Convert.ToDouble(splitData[k + 6]) / 60)).ToString() + ":" + Math.Round(((Convert.ToDouble(splitData[k + 6]) - Math.Truncate(Convert.ToDouble(splitData[k + 6]))) * 60)).ToString();
                            if (splitData[k + 10] == "пуска")
                                splitData[k + 10] = "ОР";

                            nameStart[x + 1] = splitData[k + 10];
                            timeStart[x + 1] = Convert.ToDouble(splitData[k + 6].Replace('.', ','));


                            x++;
                        }
                    }

                }



            }

            double hour = 0, min = 0, fHour = 0, fMin = 0;
            int t = 0;

            for (int k = 0; k < x; k++)
            {
                switch (nameStart[k])
                {
                    case "АПНК":
                        hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                        min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);

                        break;
                    case "ДР":
                        hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                        min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);

                        break;
                    case "ПП":
                        hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                        min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);

                        break;
                    case "ОР":
                        if (nameStart[k + 1] == "110В")
                        {
                            hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                            min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);

                        }

                        break;
                    case "УКРП":
                        hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                        min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);

                        break;
                    case "КРП":
                        hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                        min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);

                        break;
                    case "КРП-II":
                        hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                        min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);

                        break;

                }

                if (timeStart[k + 1] > timeStart[k])
                    fHour += timeStart[k + 1] - timeStart[k];
                else
                    fHour += timeStart[k + 1];
                //t = GL[0].DTList.IndexOf(fHour/60);
                fMin += min;
                if (nameStart[k] != "" || nameStart[k] != "110В")
                {
                    ann = new OxyPlot.Annotations.LineAnnotation()
                    {
                        Type = OxyPlot.Annotations.LineAnnotationType.Vertical,
                        X = fHour / 60,
                        Color = OxyColors.Red,
                        LineStyle = LineStyle.Dash,
                        Text = nameStart[k]
                    };

                    m.Annotations.Add(ann);
                    AL.Add(new AnnList());


                    AL[m.Annotations.Count - 1].AnnText = ann.Text;
                    AL[m.Annotations.Count - 1].AnnX = ann.X;
                    AL[m.Annotations.Count - 1].AnnY = ann.Y;
                    AL[m.Annotations.Count - 1].AnnType = ann.GetType().Name;
                    plotView1.InvalidatePlot(true);
                }
            }
            // string s = "";
            //s = ( (0.5) * 60)
            //maskedTextBox2.Text = 



            /*openFileDialog1.InitialDirectory = catalogGraph;
            openFileDialog1.Filter = "CSV File|*.csv|DAT File|*.dat";

            if (openFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                fs = new FileStream(openFileDialog1.FileName, FileMode.Open, FileAccess.ReadWrite);
                sr = new StreamReader(fs);
                StreamWriter sw = new StreamWriter(fs);

                string curline;
                string text = "";

                curline = sr.ReadToEnd();
                //while ((curline = sr.ReadLine()) != null)
                try
                {                   
                    text = curline.Replace("    ", " ");
                    text = text.Replace('.', ',');                    
                    sw.Write(text);
                }
                catch (Exception ex)
                { not.ShowBalloonTip(1000, "Ошибка", ex.Message, ToolTipIcon.Error); }
                    

            }*/
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            toolStripComboBox9.Items.Clear();
            for (int i = 0; i < Directory.GetFiles(catalogGraph, "*.csv", SearchOption.AllDirectories).Length; i++)
            {
                toolStripComboBox9.Items.Add(Directory.GetFiles(catalogGraph, "*.csv", SearchOption.AllDirectories)[i].Split('/')[3]);
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            toolStripComboBox9.Items.Clear();
            for (int i = 0; i < Directory.GetFiles(catalogGraph, "*.dat", SearchOption.AllDirectories).Length; i++)
            {
                toolStripComboBox9.Items.Add(Directory.GetFiles(catalogGraph, "*.dat", SearchOption.AllDirectories)[i].Split('/')[3]);
            }
        }

        private void toolStripButton14_Click(object sender, EventArgs e)
        {
            ConvertFileData cfd = new ConvertFileData();
            cfd.workCatalog = catalogGraph;
            cfd.Show(this);
        }

        private void toolStripComboBox10_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Переключение моделей с графиками
            switch (toolStripComboBox10.SelectedIndex)
            {
                case 0: plotView1.Model = m; break;
                case 1: plotView1.Model = m2; break;
            }

        }

        private void toolStripComboBox9_Click(object sender, EventArgs e)
        {
            
        }

        private void закрытьГрафикиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Очистить все графики, оси, аннотации и прочее? Данное действие восстановлению не подлежит.", "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            {
                GL.Clear();
                AL.Clear();
                ModelAxes.Clear();
                checkedListBox1.Items.Clear();

                m.Series.Clear();
                graphic.Clear();
                m.Annotations.Clear();
                m.Axes.Clear();

                m = new PlotModel();
                m.Axes.Add(lAxis);
                m.Axes.Add(bAxis);

                for (int i = 0; i < m.Axes.Count; i++)
                {
                    if (m.Axes[i].IsHorizontal())
                        cbActiveAxisX.Items.Add(m.Axes[i].Key);
                    else
                        cbActiveAxisY.Items.Add(m.Axes[i].Key);
                }

              /*  CurrentAxisX_key = bAxis.Key;
                cbActiveAxisX.SelectedItem = CurrentAxisX_key;
                CurrentAxisY_key = lAxis.Key;
                cbActiveAxisY.SelectedItem = CurrentAxisY_key;*/
                UpdateActiveAxis();

                ModelAxes.Add(lAxis);
                ModelAxes.Add(bAxis);

                CurrentAxisX_key = cbActiveAxisX.SelectedItem.ToString();
                CurrentAxisY_key = cbActiveAxisY.SelectedItem.ToString();

                m.Legends[0].LegendFont = "Microsoft Sans Serif";
                m.Legends[0].LegendPosition = LegendPosition.TopRight;
                projectName = "";
                this.Text = "GraphViewer";
                plotView1.Model = m;
                m.InvalidatePlot(true);

                bLoadSettings.Enabled = false;
            }
        }

        private void панельСпискаФайловToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }



        /*
         * 
         * 
         * Работа с окном параметров графиков
         * 
         * 
         * 
         * 
         */
        private void GraphColorsPicker_Click(object sender, EventArgs e)
        {
            try
            {
                if (cpa.IsDisposed)
                    cpa = new ColorPickerAxe(this);

                cpa.AxeList.Items.Clear();
                cpa.AxeList.Items.AddRange(m.Series.Select(q => q.Title).ToArray());

                cpa.UnitBox.Items.Clear();
                cpa.UnitBox.Items.AddRange(Units.Keys.ToArray());

                for (int i = 0; i < m.Axes.Count; i++)
                {
                    if (m.Axes[i].IsHorizontal())
                        cpa.XAxisKeyBox.Items.Add(m.Axes[i].Key);
                    else
                        cpa.YAxisKeyBox.Items.Add(m.Axes[i].Key);
                }
                cpa.Show(this);
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
            // cpa.FormClosing += new FormClosingEventHandler(gs_FormClosing);
        }


        private void линияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (lp.IsDisposed)
                    lp = new LinePicker(this);

                AnnToList(lp.LineList, "LineAnnotation");

                for (int i = 0; i < m.Axes.Count; i++)
                {
                    if (m.Axes[i].IsHorizontal())
                        lp.XAxisKeyBox.Items.Add(m.Axes[i].Key);
                    else
                        lp.YAxisKeyBox.Items.Add(m.Axes[i].Key);
                }

                for (int i = 0; i < m.Series.Count; i++)
                    lp.cbGraphList.Items.Add(m.Series[i].Tag);

                lp.XAxisKeyBox.SelectedItem = CurrentAxisX_key;
                lp.YAxisKeyBox.SelectedItem = CurrentAxisY_key;

                lp.Show(this);
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }

        /// <summary>
        /// Получение списка аннотаций (тип линия) в лист
        /// </summary>
        /// <param name="lb">ListBox в котором отобразятся аннотации</param>
        /// <param name="type">Тип аннотации (точка, линия...)</param>
        public void AnnToList(ListBox lb, string _type, int selectedIndex)
        {            
            lb.Items.Clear();
            for (int i = 0; i < AL.Count; i++)
            {
                if (AL[i].AnnType == _type)
                {
                    switch (_type)
                    {
                        case "LineAnnotation":
                            var x = (LineAnnotation)(m.Annotations[i]);
                            lb.Items.Add(AL[i].AnnTag);
                            break;
                        case "PointAnnotation":
                            var x1 = (PointAnnotation)(m.Annotations[i]);
                            lb.Items.Add(AL[i].AnnTag);
                            break;
                         case "TextAnnotation":
                            var x2 = (TextAnnotation)(m.Annotations[i]);
                            lb.Items.Add(AL[i].AnnTag);
                            break;
                         case "RectangleAnnotation":
                            var x3 = (RectangleAnnotation)(m.Annotations[i]);
                            lb.Items.Add(AL[i].AnnTag);
                            break;
                    }
                }
            }
            //lb.SelectedIndex = selectedIndex;
            lb.SetSelected(selectedIndex, true);
        }

        /// <summary>
        /// Получение списка аннотаций (тип линия) в лист
        /// </summary>
        /// <param name="lb">ListBox в котором отобразятся аннотации</param>
        /// <param name="type">Тип аннотации (точка, линия...)</param>
        public void AnnToList(ListBox lb, string _type)
        {
            lb.Items.Clear();
            for (int i = 0; i < AL.Count; i++)
            {
                if (AL[i].AnnType == _type)
                {
                    switch (_type)
                    {
                        case "LineAnnotation":
                            var x = (LineAnnotation)(m.Annotations[i]);
                            lb.Items.Add(AL[i].AnnTag);
                            break;
                        case "PointAnnotation":
                            var x1 = (PointAnnotation)(m.Annotations[i]);
                            lb.Items.Add(AL[i].AnnTag);
                            break;
                        case "TextAnnotation":
                            var x2 = (TextAnnotation)(m.Annotations[i]);
                            lb.Items.Add(AL[i].AnnTag);
                            break;
                        case "RectangleAnnotation":
                            var x3 = (RectangleAnnotation)(m.Annotations[i]);
                            lb.Items.Add(AL[i].AnnTag);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Удаление аннотации из списка по имени
        /// </summary>
        /// <param name="lb"></param>
        public void DeleteAnnotation(ListBox lb)
        {
            bool isDel = false; int index = lb.SelectedIndex;
            for (int i = 0; i < AL.Count; i++)
            {
                switch(lb.Name)
                {
                    case "PointList":
                        if((lb.SelectedItem.ToString() == AL[i].AnnText) && AL[i].AnnType == "PointAnnotation")
                        {
                            m.Annotations.RemoveAt(i);
                            AL.RemoveAt(i);
                            if(GetP != null)
                                GetP.DeleteRow(i);
                            lb.Items.RemoveAt(lb.SelectedIndex);
                            isDel = true;
                        }

                        break;
                    case "LineList":
                        if((lb.SelectedItem.ToString() == AL[i].AnnText) && AL[i].AnnType == "LineAnnotation")
                        {
                            m.Annotations.RemoveAt(i);
                            AL.RemoveAt(i);
                            if (GetP != null)
                                GetP.DeleteRow(i);
                            lb.Items.RemoveAt(lb.SelectedIndex);
                            isDel = true;
                        }
                        break;
                    case "TextList":
                        if ((lb.SelectedItem.ToString() == AL[i].AnnTag) && AL[i].AnnType == "TextAnnotation")
                        {
                            m.Annotations.RemoveAt(i);
                            AL.RemoveAt(i);
                            if (GetP != null)
                                GetP.DeleteRow(i);
                            lb.Items.RemoveAt(lb.SelectedIndex);
                            isDel = true;
                        }
                        break;
                    case "RectList":
                        if ((lb.SelectedItem.ToString() == AL[i].AnnTag) && AL[i].AnnType == "RectangleAnnotation")
                        {
                            m.Annotations.RemoveAt(i);
                            AL.RemoveAt(i);
                            if (GetP != null)
                                GetP.DeleteRow(i);
                            lb.Items.RemoveAt(lb.SelectedIndex);
                            isDel = true;
                        }
                        break;
                }

               /* if (isDel)
                {
                    if (CorrectionAnnID(i))
                        break;
                    else
                        MessageBox.Show("Беда");
                }*/
            }


            CorrectionAnnID(0);
            lb.SelectedIndex = index - 1;
            m.InvalidatePlot(true);
            plotView1.Invalidate(true);
        }

       
        /// <summary>
        /// Получение индекса аннотации из общего списка
        /// </summary>
        /// <param name="lb"></param>
        /// <returns></returns>
        public int GetCurrentAnnotation(ListBox lb)
        {
            if (lb.SelectedIndex != -1)
            {
                switch (lb.Name)
                {
                    case "PointList":
                        for (int i = 0; i < AL.Count; i++)
                        {
                            if (lb.Items.Count > 0)
                                if ((lb.SelectedItem.ToString() == AL[i].AnnTag) && AL[i].AnnType == "PointAnnotation")
                                    return i;
                        }
                        break;
                    case "LineList":
                        for (int i = 0; i < AL.Count; i++)
                        {
                            if (lb.Items.Count > 0)
                                if ((lb.SelectedItem.ToString() == AL[i].AnnTag) && AL[i].AnnType == "LineAnnotation")
                                    return i;
                        }
                        break;
                    case "TextList":
                        for (int i = 0; i < AL.Count; i++)
                        {
                            if (lb.Items.Count > 0)
                                if ((lb.SelectedItem.ToString() == AL[i].AnnTag) && AL[i].AnnType == "TextAnnotation")
                                    return i;
                        }
                        break;
                    case "RectList":
                        for (int i = 0; i < AL.Count; i++)
                        {
                            if (lb.Items.Count > 0)
                                if ((lb.SelectedItem.ToString() == AL[i].AnnTag) && AL[i].AnnType == "RectangleAnnotation")
                                    return i;
                        }
                        break;
                }
            }

            return -1;
            /*string[] s = new string[0];
            if (_pa != null)
            {
                for (int i = 0; i < AL.Count; i++)
                {
                    if (AL[i].AnnText == lb.SelectedItem.ToString())
                    {
                        Array.Resize(ref s, s.Length + 1);
                        s[s.Length - 1] = AL[i].AnnText;
                    }
                }

                return s[lb.SelectedIndex];
            }
            for (int i = 0; i < ap.Count; i++)
            {
                if (ap[i].AnnText == lb.SelectedItem.ToString())
                {
                    return i;
                }
            }
            return -1;*/
        }

        /// <summary>
        /// Првоерка аннотации на совпадение имени
        /// </summary>
        /// <param name="newName"></param>
        /// <returns></returns>
        public bool CheckNameAnnotation(string newName, int index)
        {
            for (int i = 0; i < AL.Count; i++)
            {
                if (i == index) continue;
                if (AL[i].AnnTag == newName)
                {
                        //MessageBox.Show("Аннотация с таким обозначением уже существует", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    //not.ShowBalloonTip(3000, "Внимание", "Аннотация с таким именем уже существует", ToolTipIcon.Error);
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Првоерка аннотации на совпадение имени
        /// </summary>
        /// <param name="newName"></param>
        /// <returns></returns>
        public bool CheckNameAnnotation(string newName, bool isNew)
        {
            for (int i = 0; i < AL.Count; i++)
            {
                if (AL[i].AnnTag == newName)
                {
                    if (isNew)
                        MessageBox.Show("Аннотация с таким обозначением уже существует", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    //not.ShowBalloonTip(3000, "Внимание", "Аннотация с таким именем уже существует", ToolTipIcon.Error);
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Првоерка аннотации на совпадение имени
        /// </summary>
        /// <param name="newName"></param>
        /// <returns></returns>
        public int GetNameAnnotation(string newName, bool isNew)
        {
            for (int i = 0; i < AL.Count; i++)
            {
                if (AL[i].AnnTag == newName)                                   
                    return i;                
            }
            return -1;
        }

        /// <summary>
        /// Изменение ID аннотаций
        /// </summary>
        /// <param name="newName"></param>
        /// <returns></returns>
        public bool CorrectionAnnID(int startID)
        {
            try
            {
                for (int i = startID; i < m.Annotations.Count; i++)
                {
                    //AL[i].ID = AL[i].ID - 1;
                    AL[i].ID = i;
                }
                return true;
            }
            catch (Exception ex) { return false; }
        }

        /// <summary>
        /// Првоерка аннотации на совпадение имени
        /// </summary>
        /// <param name="newName"></param>
        /// <returns></returns>
        public bool CheckNameAxis(string newName, bool isNew)
        {
            for (int i = 0; i < ModelAxes.Count; i++)
            {
                string title = "";
                if (ModelAxes[i].GetType().Name == "LinearAxis")
                    title = ((LinearAxis)ModelAxes[i]).Key;
                else
                    title = ((DateTimeAxis)ModelAxes[i]).Key;
                if (title == newName)
                {
                    if(isNew)
                        MessageBox.Show("Ось с таким обозначением уже существует", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    //not.ShowBalloonTip(3000, "Внимание", "Ось с таким именем уже существует", ToolTipIcon.Error);
                    return true;
                }
            }
            return false;
        }

        /*
         * 
         * 
         * 
         *  Аннотация точка
         * 
         * 
         * 
         */
        public void точкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (pp.IsDisposed)
                    pp = new PointPicker(this);

                AnnToList(pp.PointList, "PointAnnotation");

                for (int i = 0; i < m.Axes.Count; i++)
                {
                    if (m.Axes[i].IsHorizontal())
                        pp.XAxisKeyBox.Items.Add(m.Axes[i].Title);
                    else
                        pp.YAxisKeyBox.Items.Add(m.Axes[i].Title);
                }

                for (int i = 0; i < m.Series.Count; i++)
                    pp.cbGraphList.Items.Add(m.Series[i].Title);

                pp.XAxisKeyBox.SelectedItem = CurrentAxisX_key;
                pp.YAxisKeyBox.SelectedItem = CurrentAxisY_key;

                pp.Show(this);
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }            
        }

        /*
         * 
         * 
         * 
         *  Оси
         * 
         * 
         * 
         */
        private void осиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (ap.IsDisposed)
                    ap = new AxisPicker(this);

                UpdateListAxe(ap.AxisList);
                ap.cbAxisType.SelectedIndex = 0;

                if (Properties.Settings.Default.AxeTitle == 1)
                    ap.AxisName.Enabled = false;
                else
                    ap.AxisName.Enabled = true;

                ap.Show(this);
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }

        public void UpdateListAxe(ListBox lst)
        {
            lst.Items.Clear();
            lst.Items.AddRange(m.Axes.Select(q => q.Key).ToArray());
            if (lst.Name == "cbActiveAxisY") lst.SelectedItem = m.DefaultYAxis;
            if (lst.Name == "cbActiveAxisX") lst.SelectedItem = m.DefaultYAxis;
            m.InvalidatePlot(true);
            
            //plotView1.InvalidatePlot(true);
        }

        
        /// <summary>
        /// Получение количества осей определенной ориентации
        /// </summary>
        /// <param name="ap"></param>
        /// <returns></returns>
        public int GetCountPositionAxis(AxisPosition ap)
        {
            int count = 0;
            for (int i = 0; i < m.Axes.Count; i++)
            {
                if (m.Axes[i].Position == ap)
                    count++;
            }
            return count;
        }

        /// <summary>
        /// Получение количества вертикальных или горизонтальных осей
        /// </summary>s
        /// <param name="vert_hor">0 - вертикальная, 1 - горизонтальная</param>
        /// <returns></returns>
        public int GetOrientAxisCount(int vert_hor)
        {
            int vert = 0, hor = 0;
            for (int i = 0; i < m.Axes.Count; i++)
            {
                if (m.Axes[i].IsHorizontal())
                    hor++;
                if (m.Axes[i].IsVertical())
                    vert++;
            }
            if (vert_hor == 0)
                return vert;
            if (vert_hor == 1)
                return hor;
            return -1;
        }

        /// <summary>
        /// Получение количества вертикальных или горизонтальных осей
        /// </summary>s
        /// <param name="vert_hor">0 - вертикальная, 1 - горизонтальная</param>
        /// <returns></returns>
        public int GetOrientAxis(int index)
        {
            //if(m.Axes[index].
            return 0;
        }

        /// <summary>
        /// Получение ключей осей определенной ориентации
        /// </summary>
        /// <param name="ap"></param>
        /// <returns></returns>
        public string[] GetKeyAxis(AxisPosition ap)
        {
            string[] s = new string[0];
            
            for (int i = 0; i < m.Axes.Count; i++)
            {
                if (m.Axes[i].Position == ap)
                {
                    Array.Resize(ref s, s.Length + 1);
                    s[s.Length - 1] = m.Axes[i].Key;
                }
            }
            return s;
        }


        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (cl.IsDisposed)
                cl = new CurrentLocation();

            cl.Show(this);            
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItems.Count > 0)
            {
                button3.Enabled = true;
                bLoadSettings.Enabled = true;
            }
            else
            {
                button3.Enabled = false;
                bLoadSettings.Enabled = false;
            }
        }

        private void окноЛогированияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lv.IsDisposed)
                lv = new LogViewer();

            lv.catalog = srv_catalog;
            lv.Show(this); 
        }

        public Dictionary<string, string> ReportGraph = new Dictionary<string, string>();

        private void plot1_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyData == (Keys.P | Keys.Control))
                {
                    PrintGraph();
                }

                if (e.KeyData == (Keys.S | Keys.Control))
                {
                    if (sp.IsDisposed)
                        sp = new SavePicture();

                    sp.cbAsLegend.Checked = Properties.Settings.Default.AsLegend;

                    if (sp.cbAsLegend.Checked)
                    {
                        sp.tbSaveGraphName.Text = GetVisibleGraph();
                    }

                    if (!Directory.Exists(catalogSave))
                    {
                        MessageBox.Show("Каталог 'PathSave' не найден. Измените путь сохранения в настройках.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                    else
                    {
                        if (sp.tbSaveGraphName.Text != null && sp.tbSaveGraphName.Text != "")
                        {
                            int x = 0;
                            for (int i = 0; i < Directory.GetFiles(catalogSave).Length; i++)
                                if (Directory.GetFiles(catalogSave)[i].Contains(sp.tbSaveGraphName.Text))
                                    x++;
                            if (x != 0) sp.tbSaveGraphName.Text += String.Format("({0})", x);
                        }

                        sp.label2.Text = "Каталог:" + catalogSave;
                        sp.ShowDialog(this);
                        
                        SaveGraph(sp.formatSaveGraph);
                    }
                }

                if (e.KeyData == (Keys.X | Keys.Control))
                {
                    if (bAxis.IsPanEnabled)
                    {
                        bAxis.IsPanEnabled = false;
                        lAxis.IsPanEnabled = false;

                        bAxis.IsZoomEnabled = false;
                        lAxis.IsZoomEnabled = false;

                        l_isAxeFixed.Text = "Оси зафиксированы";
                        l_isAxeFixed.ForeColor = Color.Red;
                    }
                    else
                    {
                        bAxis.IsPanEnabled = true;
                        lAxis.IsPanEnabled = true;

                        bAxis.IsZoomEnabled = true;
                        lAxis.IsZoomEnabled = true;

                        l_isAxeFixed.Text = "Оси не зафиксированы";
                        l_isAxeFixed.ForeColor = Color.ForestGreen;
                    }
                }     
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }

        public string GetVisibleGraph()
        {
            string str = "";

            for (int i = 0; i < m.Series.Count; i++)
            {
                if (m.Series[i].IsVisible)
                {
                    if (str != "")
                        str += "-" + m.Series[i].Title;
                    else
                        str = m.Series[i].Title;
                }
            }
            return str;
        }

        private void pDFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveGraph("pdf");
        }

        private void sVGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveGraph("svg");
        }

        private void легендаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (LP.IsDisposed)
                    LP = new LegendPicker(this);

                LP.Show(this);

                GetLegendSettings();
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }

        void GetLegendSettings()
        {
            try
            {
                LP.LName.Text = m.Legends[0].LegendTitle;
                LP.LTextBox.SelectedItem = m.Legends[0].LegendFont;
                LP.LTextSizeBox.SelectedItem = m.Legends[0].LegendTitleFontSize.ToString();

                switch (m.Legends[0].LegendPosition)
                {
                    case LegendPosition.TopCenter:
                        LP.LPositionAxe.SelectedIndex = 0;
                        break;
                    case LegendPosition.TopLeft:
                        LP.LPositionAxe.SelectedIndex = 1;
                        break;
                    case LegendPosition.TopRight:
                        LP.LPositionAxe.SelectedIndex = 2;
                        break;
                    case LegendPosition.BottomCenter:
                        LP.LPositionAxe.SelectedIndex = 3;
                        break;
                    case LegendPosition.BottomLeft:
                        LP.LPositionAxe.SelectedIndex = 4;
                        break;
                    case LegendPosition.BottomRight:
                        LP.LPositionAxe.SelectedIndex = 5;
                        break;
                    case LegendPosition.LeftMiddle:
                        LP.LPositionAxe.SelectedIndex = 6;
                        break;
                    case LegendPosition.RightMiddle:
                        LP.LPositionAxe.SelectedIndex = 7;
                        break;
                }

                switch (m.Legends[0].LegendOrientation)
                {
                    case LegendOrientation.Horizontal: LP.LOrientAxe.SelectedIndex = 0;
                        break;
                    case LegendOrientation.Vertical: LP.LOrientAxe.SelectedIndex = 1;
                        break;
                }

                LP.LBorderSize.SelectedItem = m.Legends[0].LegendBorderThickness.ToString();
                LP.BorderColor.BackColor = m.Legends[0].LegendBorder.ToColor();
                LP.ColorButton.BackColor = m.Legends[0].LegendBackground.ToColor();
                LP.LVisible.Checked = m.IsLegendVisible;
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }            
        }

        private void сеткаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (gp.IsDisposed)
                    gp = new GridPicker(this);

                gp.Show(this);
                UpdateListAxe(gp.AxisGridList);
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }            
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            Process.Start(catalog + @"\\GVHelp.chm");
        }

        public string aboutProjectText = "";

        private async void сохранитьПроектToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await SaveProjectFile(sender);
        }

        private async Task SaveProjectFile(object sender)
        {
            try
            {
                //Сохранение проекта
                SaveFileDialog sf = new SaveFileDialog();
                sf.Filter = "GraphViewer|*.grv";
                sf.InitialDirectory = catalogSave;

                if (sf.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    projectName = sf.FileName;

                    await SaveProject(projectName, (sender as ToolStripMenuItem));
                }
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }


        private string[] GetReserveFiles(string _projectName)
        {
            string path = Path.GetDirectoryName(_projectName);

            string[] _files = Directory.GetFiles(Path.GetDirectoryName(_projectName));
            string[] result = new string[0];
            for (int i = 0; i < _files.Length; i++)
            {
                if (((Path.GetExtension(_files[i]) == ".rar") || (Path.GetExtension(_files[i]) == ".zip")) && _files[i].Contains(Path.GetFileNameWithoutExtension(_projectName)))
                {
                    Array.Resize(ref result, result.Length + 1);
                    result[result.Length - 1] = _files[i];
                }
            }

            return result;
        }


        public Task _t = null;
        CancellationTokenSource cts = new CancellationTokenSource();
        CancellationToken ct = new CancellationToken();
        /// <summary>
        /// Сохранение проекта
        /// </summary>
        /// <param name="_projectName">Путь к проекту</param>
        private async Task SaveProject(string _projectName, object sender)
        {
            //Создание резервной копии при закрытии
            // Формат имени файла резервной копии: 20230425_<имя проекта>_РК
            if (Properties.Settings.Default.ReserveCopy && _projectName != "" && _projectName != null && File.Exists(_projectName))
            {
                try
                {
                    
                    ZipFile zf = new ZipFile();
                    //string Data = "/Графики_" + DateTime.Now.Day + "_" + DateTime.Now.Month + "_" + DateTime.Now.Year + " " + DateTime.Now.ToLongTimeString().Replace(':', '_');
                    //string file = Data + ".rar";

                    string date = DateTime.Now.ToString("yyyyMMdd_HHmm");// DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString();
                    zf.Name = Path.GetDirectoryName(_projectName) + "/" + date + "_" + Path.GetFileNameWithoutExtension(_projectName) + "_РК.rar";
                    zf.AlternateEncodingUsage = ZipOption.Always;
                    zf.AlternateEncoding = Encoding.GetEncoding(866);

                    zf.AddFile(_projectName);

                    zf.Save();


                    string[] resFiles = GetReserveFiles(_projectName);
                    int x = (int)Properties.Settings.Default.RCcount;
                    if (resFiles.Length > x)
                    {
                        int[] _s = new int[resFiles.Length];
                        for (int i = resFiles.Length - 1 - x; i >= 0 ; i--)
                        {
                            File.Delete(resFiles[i]);
                            //_s[i] = Convert.ToInt32(resFiles[i].Split('_')[0].ToString() + resFiles[i].Split('_')[1].ToString());
                        }                        
                    }
                }
                catch (Exception ex) { Log(LogType.Err, ex.ToString()); }
            }



            XML_Project xml = new XML_Project(this);

            string[] annotationXML = new string[m.Annotations.Count],
            axisXML = new string[m.Axes.Count],
            axisGridXML = new string[m.Axes.Count],
            graphSettingsXML = new string[0],
            graphParam_XML = new string[0];


            if (lf.IsDisposed)
                lf = new LoadForm(this);

            lf.Show(this);
            _t = Task.Factory.StartNew((System.Action)(() =>
            {
                ct = cts.Token;
                try
                {
                    this.BeginInvoke(new ThreadStart(delegate
                    {
                        lf.progressBar1.Maximum = m.Annotations.Count + m.Axes.Count + graphic.Count + 1;
                        lf.progressBar1.Value = 0;
                    }));
                    //Компановка аннотаций
                    for (int i = 0; i < m.Annotations.Count; i++)
                    {
                        //if (m.Annotations[i].GetType().Name == "PointAnnotation")
                        {
                            annotationXML[i] = xml.CompareAnnotations(m.Annotations[i], AL[i]);
                        }
                        this.Invoke(new ThreadStart(delegate { lf.progressBar1.Value++; lf.label1.Text = "Сохранение аннотаций " + i.ToString(); }));
                    }
                    //Компановка легенды
                    string legendXML = xml.CompareLegend(m);
                    lf.progressBar1.Invoke(new ThreadStart(delegate { lf.progressBar1.Value++; lf.label1.Text = "Сохранение легенды"; }));
                    //Компановка осей
                    for (int i = 0; i < m.Axes.Count; i++)
                    {
                        LinearAxis la = (m.Axes[i]) as LinearAxis;
                        string[] _s = xml.CompareAxis(la);
                        axisXML[i] = _s[0];
                        axisGridXML[i] = _s[1];
                        this.Invoke(new ThreadStart(delegate { lf.progressBar1.Value++; lf.label1.Text = "Сохранение осей " + i.ToString(); }));
                    }

                    //Компановка графиков
                    /* for (int i = 0; i < graphic.Count; i++)
                     {
                         Array.Resize(ref graphSettingsXML, graphSettingsXML.Length + 1);
                         Array.Resize(ref graphParam_XML, graphParam_XML.Length + 1);
                         string[] _s = xml.CompareGraph(graphic[i], i);
                         graphSettingsXML[graphSettingsXML.Length - 1] = _s[0];
                         graphParam_XML[graphParam_XML.Length - 1] = _s[1];
                         this.Invoke(new ThreadStart(delegate { lf.progressBar1.Value++; lf.label1.Text = "Сохранение графиков " + i.ToString(); }));
                     }*/

                    xml.SaveProject(_projectName, null, annotationXML, axisXML, axisGridXML, legendXML, graphSettingsXML, graphParam_XML, aboutProjectText);
                    Log(LogType.Info, "Сохранен проект - " + _projectName);
                    this.Invoke(new ThreadStart(delegate { this.Text = "GraphViewer - " + Path.GetFileName(_projectName); }));
                 //   this.BeginInvoke((Action)(() => { this.Text = "GraphViewer - " + Path.GetFileName(_projectName); }));
                    this.Invoke(new ThreadStart(delegate { lf.Close(); }));
                    if (MessageBox.Show("Сохранен проект - " + _projectName) == System.Windows.Forms.DialogResult.OK)

                        //Автоматическое сохранение проекта при закрытии
                        if (Properties.Settings.Default.AutoSaveProject /*&& projectName != "" && projectName != null*/ && sender == null)
                        {
                            this.Invoke(new ThreadStart(delegate { this.Dispose(); }));
                        }

                }
                catch (Exception ex) { Log(LogType.Err, ex.ToString()); }

                xml = null;
                cts.Cancel();
                _t = null;
                cts = new CancellationTokenSource();
                ct = cts.Token;
            }),ct);

            
        }

        #region --Новое сохранение проекта
        public int GetSeriesIndex(LineSeries series)
        {
            for (int i = 0; i < graphic.Count; i++)
            {
                if (series.Title == graphic[i].Title)
                {
                    return i;
                }
            }
            return -1;
        }

        public string GetAnnotationGraphName(Annotation ann)
        {
            for (int i = 0; i < AL.Count; i++)
            {
                if (AL[i].AnnTag == ann.Tag.ToString())
                {
                    return AL[i].GraphName;
                }
            }
            return "";
        }



        public void OpenProjectFile(string s)
        {
            try
            {
                XML_Project xml = new XML_Project(this);

                /*OpenFileDialog of = new OpenFileDialog();
                of.Filter = "GraphViewer|*.grv";
                of.InitialDirectory = catalog;

                if (of.ShowDialog() == System.Windows.Forms.DialogResult.OK)*/
                {
                    m.Axes.Clear();
                    xml.LoadProject(s, m);
                    UpdateActiveAxis();
                    m.InvalidatePlot(true);
                    plotView1.InvalidatePlot(true);
                    projectName = s.Replace("file:///","");

                    Log(LogType.Info, "Загружен проект - " + s);
                }
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }

        public void ClearModel()
        {
            m.Axes.Clear();
            m.Series.Clear();
            m.Annotations.Clear();
            AL.Clear();
            ModelAxes.Clear();
            this.Invoke(new ThreadStart(delegate
            {
                listBox1.Items.Clear();
                checkedListBox1.Items.Clear();
            }));
            GL.Clear();
            graphic.Clear();
        }
        #endregion

     

        private async void проектToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await OpenProjectFile();
        }

        private async Task OpenProjectFile()
        {
            try
            {
                XML_Project xml = new XML_Project(this);

                OpenFileDialog of = new OpenFileDialog();
                of.Filter = "GraphViewer|*.grv";
                of.InitialDirectory = catalogGraph;

                if (of.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    await OpenProject(xml, of.FileName);
                }
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }

        private async Task OpenProject(XML_Project xml, string of)
        {
            projectName = of;

            if (lf.IsDisposed)
                lf = new LoadForm(this);

            lf.Show(this);
            Task _t = Task.Factory.StartNew((Action)(() =>
            {

                if (xml.LoadProject(of, m))
                {

                    this.Invoke(new ThreadStart(delegate { UpdateActiveAxis(); }));

                    Log(LogType.Info, "Загружен проект - " + projectName);
                    m.InvalidatePlot(true);
                    plotView1.InvalidatePlot(true);
                    this.Invoke(new ThreadStart(delegate { this.Text = "GraphViewer - " + Path.GetFileName(projectName); }));

                    this.Invoke(new ThreadStart(delegate { lf.Close(); }));
                    MessageBox.Show("Загружен проект - " + projectName);

                    GetLastOpened(projectName);
                }
                else
                {
                    this.Invoke(new ThreadStart(delegate { lf.Close(); }));
                }
            }));
        }

        private void среднееЗначениеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (mv.IsDisposed)
                    mv = new MiddleValue(this);

                mv.Show(this);

                mv.lb_ActualGraph.DataSource = m.Series.Where(q => q.IsVisible).ToList();
                mv.lb_ActualGraph.DisplayMember = "Title";               
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }      
        }

        private void панельБыстрогоДоступаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ViewFastTool.Checked)
                toolStrip1.Visible = true;
            else
                toolStrip1.Visible = false;

            Properties.Settings.Default.toolFast = toolStrip1.Visible;
            Properties.Settings.Default.Save();
        }

        private void панельИнструментовToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ViewTools.Checked)
                toolStrip6.Visible = true;
            else
                toolStrip6.Visible = false;

            Properties.Settings.Default.viewTools = toolStrip6.Visible;
            Properties.Settings.Default.Save();
        }

        private void трендToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (tl.IsDisposed)
                    tl = new TrendLine(this);

                tl.Show(this);
                //tl.GraphBox.Items.AddRange(m.Series.Select(q => q.Title).ToArray());

                tl.lb_ActualGraph.DataSource = m.Series.Where(q => q.IsVisible).ToList();
                tl.lb_ActualGraph.DisplayMember = "Title";  

              /*  for (int i = 0; i < m.Annotations.Count; i++)
                {
                    if (m.Annotations[i].GetType().Name == "PointAnnotation" && (int)AL[i].Index != -1)
                    {
                        tl.comboBox1.Items.Add(AL[i].AnnText);
                        tl.comboBox2.Items.Add(AL[i].AnnText);
                        continue;
                    }
                }*/
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            try
            {
               /* if (ercounter.IsDisposed)
                    ercounter = new ErrorCounter(this);
                ercounter.Show(this);

                ercounter.menuStrip1.Focus();*/


               /* if (mn.IsDisposed)
                    mn = new MathNormal(this);

                mn.Show(this);
                mn.GraphBox.Items.AddRange(m.Series.Select(q => q.Title).ToArray());
                for (int i = 0; i < m.Annotations.Count; i++)
                {
                    if (m.Annotations[i].GetType().Name == "PointAnnotation" && (int)AL[i].Index != -1)
                    {
                        mn.comboBox1.Items.Add(AL[i].AnnText);
                        mn.comboBox2.Items.Add(AL[i].AnnText);
                        continue;
                    }
                }*/
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }

        double sin(double s) { return Math.Sin(0) + 1; }
        
        
        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox ab = new AboutBox();
            ab.ShowDialog();
            
            //Func<double,double> f = new Func<double,double>(
           /* Func<double, double> s = sin;
            FunctionAnnotation ff = new FunctionAnnotation()
            {
                Equation = s,
                
            };

            m.Annotations.Add(ff);
            m.InvalidatePlot(true);*/
        }

        private void splitContainer5_SplitterMoved(object sender, SplitterEventArgs e)
        {
            if (viewGraph.Checked != false)
            {
                Properties.Settings.Default.Splitter = splitContainer5.SplitterDistance;
                Properties.Settings.Default.Save();
            }
        }

        private void cbListFiles_DropDown(object sender, EventArgs e)
        {
            cbListFiles.Items.Clear();
            for (int i = 0; i < Directory.GetFiles(catalogGraph, Properties.Settings.Default.FormatListDown, SearchOption.AllDirectories).Length; i++)
            {
                cbListFiles.Items.Add(Path.GetFileName(Directory.GetFiles(catalogGraph, Properties.Settings.Default.FormatListDown, SearchOption.AllDirectories)[i]));
            }
        }

        private void cbGetAxis(object sender, EventArgs e)
        {
            KryptonRibbonGroupComboBox cb = sender as KryptonRibbonGroupComboBox;

            switch (cb.Tag.ToString())
            {
                case "cbActiveAxisX":
                    cb.Items.Clear();
                    for (int i = 0; i < m.Axes.Count; i++)
                    {
                        if (m.Axes[i].IsHorizontal())
                            cb.Items.Add(m.Axes[i].Key);
                    }
                    break;
                case "cbActiveAxisY":
                    cb.Items.Clear();
                    for (int i = 0; i < m.Axes.Count; i++)
                    {
                        if (!m.Axes[i].IsHorizontal())
                            cb.Items.Add(m.Axes[i].Key);
                    }
                    break;
            }
        }
        
        /// <summary>
        /// Обновление активных осей в списке
        /// </summary>
        public void UpdateActiveAxis()
        {
            try
            {
                cbActiveAxisX.Items.Clear();
                cbActiveAxisY.Items.Clear();
                for (int i = 0; i < m.Axes.Count; i++)
                {
                    if (m.Axes[i].IsHorizontal())
                        cbActiveAxisX.Items.Add(m.Axes[i].Key);
                    else
                        cbActiveAxisY.Items.Add(m.Axes[i].Key);
                }

                cbActiveAxisX.SelectedItem = GetKeyAxis(AxisPosition.Bottom)[0];
                cbActiveAxisY.SelectedItem = GetKeyAxis(AxisPosition.Left)[0];
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }
        
        /// <summary>
        /// Получение оси по ключу и индекса
        /// </summary>
        /// <param name="axisKey">Ключ оси</param>
        /// <returns></returns>
        public object[] GetLinearAxis(string axisKey)
        {
            for (int i = 0; i < m.Axes.Count; i++)
                if (m.Axes[i].Key == axisKey)
                    return new object[] { (LinearAxis)m.Axes[i], i };
            return null;
        }


        private void текстToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (tp.IsDisposed)
                    tp = new TextPicker(this);

                AnnToList(tp.TextList, "TextAnnotation");

                for (int i = 0; i < m.Axes.Count; i++)
                {
                    if (m.Axes[i].IsHorizontal())
                        tp.XAxisKeyBox.Items.Add(m.Axes[i].Key);
                    else
                        tp.YAxisKeyBox.Items.Add(m.Axes[i].Key);
                }
                for (int i = 0; i < m.Series.Count; i++)
                    tp.cbGraphList.Items.Add(m.Series[i].Title);

                tp.XAxisKeyBox.SelectedItem = CurrentAxisX_key;
                tp.YAxisKeyBox.SelectedItem = CurrentAxisY_key;

                tp.Show(this);
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }       
        }

        private void cbActiveAxisX_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeAxisX(cbActiveAxisX.SelectedItem.ToString());
            if (bAxis.GetType().Name == "LinearAxis")
            {
                bAxis = (LinearAxis)GetLinearAxis(cbActiveAxisX.SelectedItem.ToString())[0];
                for (int i = 0; i < m.Annotations.Count; i++)
                {
                    if (m.Annotations[i].Tag == "Date")
                    {
                        AL.RemoveAt(i);
                        m.Annotations.RemoveAt(i);
                        m.InvalidatePlot(true);
                        break;
                    }

                }
            }
            else
            {
                bAxis = (DateTimeAxis)GetLinearAxis(cbActiveAxisX.SelectedItem.ToString())[0];

                /*var x = new TextAnnotation();
                double _x, _y;
                x.Tag = "Date";
                x.Text = "Дата: " + DateTime.FromOADate(bAxis.ActualMinimum).ToLongDateString();

                x.Layer = AnnotationLayer.AboveSeries;

                x.Font = "Arial Black";
                x.FontSize = 12;

                x.TextColor = Color.Black.ToOxyColor();
                x.Background = Color.Transparent.ToOxyColor();
                x.Stroke = Color.Black.ToOxyColor();

                x.StrokeThickness = 1;
                _x = bAxis.ActualMinimum + (bAxis.ActualMaximum - bAxis.ActualMinimum) * 0.1;
                _y = lAxis.ActualMinimum + (lAxis.ActualMaximum - lAxis.ActualMinimum) * 0.1;
                x.TextPosition = new OxyPlot.DataPoint(_x, _y);

                x.XAxisKey = bAxis.Key;
                x.YAxisKey = lAxis.Key;

                x.TextRotation = 0;


                AL.Add(new AnnList());
                AL[m.Annotations.Count].AnnText = x.Text;
                AL[m.Annotations.Count].AnnTag = x.Tag.ToString();
                AL[m.Annotations.Count].AnnX = _x;
                AL[m.Annotations.Count].AnnY = _y;
                AL[m.Annotations.Count].AnnType = x.GetType().Name;
                AL[m.Annotations.Count].Index = -1;
                AL[m.Annotations.Count].ID = m.Annotations.Count;
                AL[m.Annotations.Count].GraphName = "";

                AL[m.Annotations.Count].StrokeColor = x.Stroke;
                AL[m.Annotations.Count].TextColor = x.TextColor;
                AL[m.Annotations.Count].BackgroundColor = x.Background;
                AL[m.Annotations.Count].isRectVisible = true;



                m.Annotations.Add(x);
                //AnnToList(x.Tag, "TextAnnotation");
                m.InvalidatePlot(true);*/
            }
                        
            CurrentAxisX_key = bAxis.Key;

            
        }

        public void ChangeAxisX(string xAxis)
        {
            object[] a = GetLinearAxis(xAxis);
            if ((int)a[1] != 1)
            {
                LinearAxis x = (LinearAxis)m.Axes[1];
                m.Axes[1] = (LinearAxis)a[0];
                m.Axes[(int)a[1]] = x;
                m.Axes[1].Reset();
                m.Axes[(int)a[1]].Reset();
            }
        }

        private void cbActiveAxisY_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeAxisY(cbActiveAxisY.SelectedItem.ToString());
            
            lAxis = (LinearAxis)GetLinearAxis(cbActiveAxisY.SelectedItem.ToString())[0];
            CurrentAxisY_key = lAxis.Key;

            
        }

        public void ChangeAxisY(string yAxis)
        {
            object[] a = GetLinearAxis(yAxis);
            if ((int)a[1] != 1)
            {
                LinearAxis x = (LinearAxis)m.Axes[0];
                m.Axes[0] = (LinearAxis)a[0];
                m.Axes[(int)a[1]] = x;
                m.Axes[0].Reset();
                m.Axes[(int)a[1]].Reset();
            }
        }

        RectangleClass rc;
        public double x1, x2, y1, y2;
        private void toolStripButton14_Click_1(object sender, EventArgs e)
        {
            
        }

        private void toolStripButton15_Click(object sender, EventArgs e)
        {
            if (rc != null)
            {
                rc.View((int)GetLinearAxis(CurrentAxisX_key)[1], (int)GetLinearAxis(CurrentAxisY_key)[1]);
                plotView1.InvalidatePlot(true);
            }
        }

        private void областьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (ra.IsDisposed)
                    ra = new RectangleArea(this);

                AnnToList(ra.RectList, "RectangleAnnotation");

                for (int i = 0; i < m.Axes.Count; i++)
                {
                    if (m.Axes[i].IsHorizontal())
                        ra.XAxisKeyBox.Items.Add(m.Axes[i].Title);
                    else
                        ra.YAxisKeyBox.Items.Add(m.Axes[i].Title);
                }

                for (int i = 0; i< m.Series.Count; i++)
                    ra.cbGraphList.Items.Add(m.Series[i].Title);

                ra.XAxisKeyBox.SelectedItem = CurrentAxisX_key;
                ra.YAxisKeyBox.SelectedItem = CurrentAxisY_key;

                ra.Show(this);
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }       
        }

        bool GetRectGraph(int indexAL)
        {
            for (int k = 0; k < m.Series.Count; k++)
                //for (int i = 0; i < AL.Count; i++)
                if (AL[indexAL].GraphName.ToString() == m.Series[k].Title.ToString())
                {
                    if (m.Series[k].IsVisible)
                        return true;
                    else
                        return false;
                }
                else
                    if (AL[indexAL].GraphName.ToString() == "")
                        return true;
                    else
                        continue;//return false;
            return false;
        }

        private void cbRectList_DropDown(object sender, EventArgs e)
        {
            cbRectList.Items.Clear();
            cbRectList.Items.Add("Нет");
            for (int i = 0; i < m.Annotations.Count; i++)
            {
                if (m.Annotations[i].GetType().Name == "RectangleAnnotation" && GetRectGraph(i))
                    cbRectList.Items.Add(AL[i].AnnTag);//m.Annotations[i].Tag);
            }
            //cbRectList.Items.AddRange(m.Annotations.Where(q => q.GetType().Name == "RectangleAnnotation").ToArray());
        }

        public int GetAxisIndex(string aKey)
        {
            int index = 0;
            for (int i = 0; i < m.Axes.Count; i++)
            {
                if (m.Axes[i].Key == aKey)
                {
                    return index;
                }
                index++;
            }
            return -1;
        }

        private void cbRectList_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = GetRectIndex(cbRectList.SelectedItem.ToString());
            if (index != -1)
                if (AL[index].isRectVisible == true)
                {
                    bAreaVisible.Checked = true;
                    bAreaVisible.Image = new Bitmap(Properties.Resources.vis);
                }
                else
                {
                    bAreaVisible.Checked = false;
                    bAreaVisible.Image = new Bitmap(Properties.Resources.invis);
                }

        }

        private void bAreaVisible_Click(object sender, EventArgs e)
        {
            int index = GetRectIndex(cbRectList.SelectedItem.ToString());
            if(cbRectList.SelectedIndex != 0)
            {
                if (bAreaVisible.CheckState == CheckState.Checked)
                {
                    ((RectangleAnnotation)m.Annotations[index]).TextColor = AL[index].TextColor;
                    ((RectangleAnnotation)m.Annotations[index]).Stroke = AL[index].StrokeColor;
                    AL[index].isRectVisible = true;
                    bAreaVisible.Image = new Bitmap(Properties.Resources.vis);
                }
                else
                {
                    ((RectangleAnnotation)m.Annotations[index]).TextColor = Color.Transparent.ToOxyColor();//AL[index].TextColor;
                    ((RectangleAnnotation)m.Annotations[index]).Stroke = Color.Transparent.ToOxyColor(); //AL[index].StrokeColor;
                    AL[index].isRectVisible = false;
                    bAreaVisible.Image = new Bitmap(Properties.Resources.invis);
                }
                m.InvalidatePlot(true);
                plotView1.InvalidatePlot(true);
            }
        }

        private void toolStripButton16_Click(object sender, EventArgs e)
        {
            int xIndex = -1, yIndex = -1;
            if (cbRectList.SelectedItem != null)
            {
                int index = GetRectIndex(cbRectList.SelectedItem.ToString());


                if (cbRectList.SelectedIndex != 0 && AL[index].isRectVisible == true)
                {
                    ChangeAxisX(((RectangleAnnotation)m.Annotations[index]).XAxisKey);
                    ChangeAxisY(((RectangleAnnotation)m.Annotations[index]).YAxisKey);


                    xIndex = GetAxisIndex(((RectangleAnnotation)m.Annotations[index]).XAxisKey);
                    yIndex = GetAxisIndex(((RectangleAnnotation)m.Annotations[index]).YAxisKey);


                    cbActiveAxisX.SelectedItem = ((RectangleAnnotation)m.Annotations[index]).XAxisKey;
                    cbActiveAxisY.SelectedItem = ((RectangleAnnotation)m.Annotations[index]).YAxisKey;

                    m.Axes[xIndex].Minimum = ((RectangleAnnotation)m.Annotations[index]).MinimumX;
                    m.Axes[yIndex].Minimum = ((RectangleAnnotation)m.Annotations[index]).MinimumY;
                    m.Axes[xIndex].Maximum = ((RectangleAnnotation)m.Annotations[index]).MaximumX;
                    m.Axes[yIndex].Maximum = ((RectangleAnnotation)m.Annotations[index]).MaximumY;
                    m.Axes[yIndex].Reset();
                    m.Axes[xIndex].Reset();
                }
                else
                {
                    xIndex = GetAxisIndex(CurrentAxisX_key);
                    yIndex = GetAxisIndex(CurrentAxisY_key);
                    /*m.Axes[yIndex].IsZoomEnabled = true;
                    m.Axes[yIndex].IsPanEnabled = true;*/
                    m.Axes[yIndex].Minimum = double.NaN;
                    m.Axes[yIndex].Maximum = double.NaN;
                    /*m.Axes[yIndex].MajorStep = double.NaN;
                    m.Axes[yIndex].MinorStep = double.NaN;*/
                    m.Axes[yIndex].Reset();

                    /*m.Axes[xIndex].IsZoomEnabled = true;
                    m.Axes[xIndex].IsPanEnabled = true;*/
                    m.Axes[xIndex].Minimum = double.NaN;
                    m.Axes[xIndex].Maximum = double.NaN;
                    /*m.Axes[xIndex].MajorStep = double.NaN;
                    m.Axes[xIndex].MinorStep = double.NaN;*/
                    m.Axes[xIndex].Reset();
                }
                m.InvalidatePlot(true);
                plotView1.InvalidatePlot(true);
            }
        }

        private void ViewAreas_Click(object sender, EventArgs e)
        {
            if (ViewAreas.Checked)
            {
                toolStrip8.Visible = true;
            }
            else
                toolStrip8.Visible = false;

            Properties.Settings.Default.viewAreas = ViewAreas.Checked;
            Properties.Settings.Default.Save();
        }

        private void viewGraph_Click(object sender, EventArgs e)
        {
            if (viewGraph.Checked)
            {
                splitContainer5.SplitterDistance = Properties.Settings.Default.Splitter;
                splitContainer5.IsSplitterFixed = false;
            }
            else
            {
                splitContainer5.SplitterDistance = this.Width;
                splitContainer5.IsSplitterFixed = true;
            }
            Properties.Settings.Default.viewGraph = viewGraph.Checked;
            Properties.Settings.Default.Save();
        }

        private void пересчетToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (_cData.IsDisposed)
                    _cData = new cData(this);

                _cData.Show(this);
                _cData.GraphBox.Items.AddRange(m.Series.Select(q => q.Title).ToArray());                
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }

        private void описаниеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /*try
            {
                if (aboutProject.IsDisposed)
                    aboutProject = new AboutProject(this);

                aboutProject.Show(this);
                aboutProject.richTextBox1.Text = aboutProjectText;
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }*/
        }

        private void bLoadSettings_Click(object sender, EventArgs e)
        {
            try
            {
                if (ls.IsDisposed)
                    ls = new LoadSettings(this);

                ls.Show(this);
                
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }
        private void toolStripButton15_Click_1(object sender, EventArgs e)
        {
            
        }

        private void наибольшееНаименьшееToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {                
                if (mm.IsDisposed)
                    mm = new MaxMin(this);

                mm.lb_ActualGraph.DataSource = m.Series.Where(q=>q.IsVisible).ToList();
                mm.lb_ActualGraph.DisplayMember = "Title";
                //mm.lb_ActualGraph.Items.AddRange(m.Series.ToArray());

                for (int i = 0; i < m.Annotations.Count; i++)
                {
                    if (m.Annotations[i].GetType().Name == "PointAnnotation" && (int)AL[i].Index != -1)
                    {
                        mm.comboBox1.Items.Add(AL[i].AnnText);
                        mm.comboBox2.Items.Add(AL[i].AnnText);
                        continue;
                    }
                }

                mm.Show(this);

            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveAsPNG();
        }

        private void файлToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
            if (checkedListBox1.Items.Count == 0)
                loadFileFromGraph.Enabled = false;
            else
                loadFileFromGraph.Enabled = true;

            string[] keys = lastOpenedFiles.Values.ToArray();
            tsLastFiles.DropDownItems.Clear();
            for (int i = 0; i < lastOpenedFiles.Count; i++)
            {
                if (keys[i] != "")
                {
                    ToolStripDropDownItem item = new ToolStripMenuItem();
                    item.Text = keys[i];
                    item.ToolTipText = lastOpenedFiles.Keys.ToArray()[i];
                    item.Enabled = true;
                    item.Click += new EventHandler(item_Click);
                    if (Path.GetExtension(keys[i]) == ".grv")
                    {
                        item.Image = Properties.Resources.ecg_40px;
                        tsLastFiles.DropDownItems.Add(item);
                    }
                    else
                    {
                        item.Image = Properties.Resources.default_file_icon;
                        tsLastFiles.DropDownItems.Add(item);
                    }

                    if (!File.Exists(lastOpenedFiles.Keys.ToArray()[i]))
                    {
                        item.Image = Properties.Resources.unavailable_80px;
                        //item.Text += " (файл не найден)";
                        item.Click += null;
                        item.Enabled = false;
                        tsLastFiles.DropDownItems.Add(item);
                    }

                }
            }
            
        }

        void item_Click(object sender, EventArgs e)
        {
            ToolStripDropDownItem item = sender as ToolStripMenuItem;
            XML_Project xml = new XML_Project(this);

            int key = -1;
            for (int i = 0; i < lastOpenedFiles.Count; i++)
            {
                if (lastOpenedFiles.Values.ToArray()[i] == item.Text)
                {
                    key = i;
                    break;
                }
            }

            if(key > -1)
            if (File.Exists(lastOpenedFiles.Keys.ToArray()[key]))
            {
                if (Path.GetExtension(lastOpenedFiles.Keys.ToArray()[key]) == ".grv")
                {
                    OpenProject(xml, lastOpenedFiles.Keys.ToArray()[key]);
                }
                else
                {
                    OpenDataFile(lastOpenedFiles.Keys.ToArray()[key]);
                }
            }
        }

        private void loadFileFromGraph_Click(object sender, EventArgs e)
        {
            LoadFileFromGraph();
        }

        private void LoadFileFromGraph()
        {
            try
            {
                if (cg.IsDisposed)
                    cg = new ChoiseGraph(this);

                cg.GraphBox.Items.AddRange(m.Series.Select(q => q.Title).ToArray());

                cg.Show();
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            MainGraph mm = new MainGraph();
            mm.Show();
        }

        private void сменитьВерсиюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.ChoiseVersion = 0;
            Properties.Settings.Default.Save();

            Application.Restart();
        }

        private void разницаЗначенийToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (AI.IsDisposed)
                    AI = new AnnotationInfo(this);
               
                for(int i =0; i < m.Annotations.Count; i++)
                    if (m.Annotations[i].GetType().Name == "PointAnnotation" || m.Annotations[i].GetType().Name == "LineAnnotation")
                    {
                        AI.cbFirstAnn.Items.Add(AL[i].AnnText);
                        AI.cbSecondAnn.Items.Add(AL[i].AnnText);
                    }
                

                AI.Show();
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }

        private void обрезатьФайлToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (cutG.IsDisposed)
                    cutG = new CuttingGraph(this);

               /* for (int i = 0; i < m.Annotations.Count; i++)
                    if (m.Annotations[i].GetType().Name == "PointAnnotation" || m.Annotations[i].GetType().Name == "LineAnnotation")
                    {
                        AI.cbFirstAnn.Items.Add(AL[i].AnnText);
                        AI.cbSecondAnn.Items.Add(AL[i].AnnText);
                    }*/


                cutG.Show(this);
            }
            catch (Exception ex) { Log(LogType.Err, ex.StackTrace); }
        }


        

        private void упаковатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog zipOpen = new OpenFileDialog();

                zipOpen.Filter = "Все файлы|*.*";
                zipOpen.RestoreDirectory = true;
                zipOpen.Multiselect = true;
                if (zipOpen.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    ZipFile zf = new ZipFile();
                    string Data = "/Графики_" + DateTime.Now.Day + "_" + DateTime.Now.Month + "_" + DateTime.Now.Year + " " + DateTime.Now.ToLongTimeString().Replace(':', '_');
                    string file = Data + ".7z";
                    zf.Name = catalog + file;
                    zf.AlternateEncodingUsage = ZipOption.Always;
                    zf.AlternateEncoding = Encoding.GetEncoding(866);
                    zf.SaveProgress += new EventHandler<SaveProgressEventArgs>(zf_SaveProgress);
                    
                    if (lf.IsDisposed)
                        lf = new LoadForm(this);

                    lf.Show(this);

                    //this.Invoke(new ThreadStart(delegate { lf.progressBar1.Maximum = zipOpen.FileNames.Length; lf.progressBar1.Value = 0; }));


                   
                        for (int i = 0; i < zipOpen.FileNames.Length; i++)
                        {
                            zf.AddItem(zipOpen.FileNames[i], Data);
                           // this.Invoke(new ThreadStart(delegate { lf.progressBar1.Value++; lf.label1.Text = "Упаковано файлов " + (i + 1).ToString() + " из " + lf.progressBar1.Maximum; }));                            
                        }
                                                
                        zf.Save();
                        this.Invoke(new ThreadStart(delegate { lf.Close(); }));
                        if (MessageBox.Show("Архивация успешно выполнена! Удалить исходные файлы?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == System.Windows.Forms.DialogResult.Yes)
                        {
                            for (int i = 0; i < zipOpen.FileNames.Length; i++)
                            {
                                File.Delete(zipOpen.FileNames[i]);
                            }
                            MessageBox.Show("Файлы удалены!");
                        }
                   
                }
                
            }
            catch (Exception ex) { Log(LogType.Err, ex.ToString()); MessageBox.Show("Что-то пошло не так, ошибка сохранена в окне логгирования", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        void zf_SaveProgress(object sender, SaveProgressEventArgs e)
        {
            if (e.EventType == ZipProgressEventType.Saving_BeforeWriteEntry)
            {
                this.Invoke(new MethodInvoker(delegate
                    {
                        pb_loadInfo.Maximum = e.EntriesTotal;
                        pb_loadInfo.Value = e.EntriesSaved + 1;
                        lf.label1.Text = "Упаковано файлов " + pb_loadInfo.Value + " из " + pb_loadInfo.Maximum;
                        lf.label1.Update();
                        //pb_loadInfo.Update();
                    }));
            }

            if (e.EventType == ZipProgressEventType.Saving_EntryBytesRead)
            {
                lf.progressBar1.Invoke(new MethodInvoker(delegate
                {
                    lf.progressBar1.Maximum = 100;
                    lf.progressBar1.Value = (int)((e.BytesTransferred * 100) / e.TotalBytesToTransfer);
                    lf.progressBar1.Update();
                }));
            }

            
        }

        private void упаковатьПапкуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog zipOpen = new FolderBrowserDialog();

                if (zipOpen.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    ZipFile zf = new ZipFile();
                    string Data = "/Графики_" + DateTime.Now.Day + "_" + DateTime.Now.Month + "_" + DateTime.Now.Year + " " + DateTime.Now.ToLongTimeString().Replace(':', '_');
                    string file = Data + ".7z";
                    zf.Name = catalog + file;
                    zf.AlternateEncodingUsage = ZipOption.Always;
                    zf.AlternateEncoding = Encoding.GetEncoding(866);
                    if (lf.IsDisposed)
                        lf = new LoadForm(this);

                    lf.Show(this);

                    int count_folders = Directory.GetDirectories(zipOpen.SelectedPath).Length;
                    zf.SaveProgress += new EventHandler<SaveProgressEventArgs>(zf_SaveProgress);

                    zf.AddDirectory(zipOpen.SelectedPath, Data);

                    zf.Save();
                    lf.Close();

                    if (MessageBox.Show("Архивация успешно выполнена! Удалить исходную папку?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == System.Windows.Forms.DialogResult.Yes)
                    {
                        Directory.Delete(zipOpen.SelectedPath);
                        MessageBox.Show("Папка удалена!");
                    }
                }

            }
            catch (Exception ex) { Log(LogType.Err, ex.ToString()); MessageBox.Show("Что-то пошло не так, ошибка сохранена в окне логгирования", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }

        }

        private void распаковатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog zipOpen = new OpenFileDialog();
            zipOpen.Filter = "ZIP архив |*.7z";
            zipOpen.RestoreDirectory = true;
            zipOpen.InitialDirectory = catalog;
            if (zipOpen.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ZipFile zf = new ZipFile();
                
                zf.AlternateEncodingUsage = ZipOption.Always;
                zf.AlternateEncoding = Encoding.GetEncoding(866);
                
                if (lf.IsDisposed)
                    lf = new LoadForm(this);

                lf.Show(this);

                zf = ZipFile.Read(zipOpen.FileName, new ReadOptions()
                {
                    Encoding = Encoding.GetEncoding(866)
                });

                zf.ExtractProgress += new EventHandler<ExtractProgressEventArgs>(zf_ExtractProgress);
                zf.ExtractAll(catalog, ExtractExistingFileAction.OverwriteSilently);
                lf.Close();
                MessageBox.Show("Архив успешно распакован!");
            }
        }

        void zf_ExtractProgress(object sender, ExtractProgressEventArgs e)
        {
            if (e.EventType == ZipProgressEventType.Extracting_EntryBytesWritten)
            {
                lf.progressBar1.Invoke(new MethodInvoker(delegate
                {
                    lf.progressBar1.Maximum = 100;
                    lf.progressBar1.Value = (int)((e.BytesTransferred * 100) / e.TotalBytesToTransfer);
                    lf.progressBar1.Update();
                }));
            }
            if (e.EventType == ZipProgressEventType.Extracting_BeforeExtractEntry)
            {
                this.Invoke(new MethodInvoker(delegate
                {
                    pb_loadInfo.Maximum = e.EntriesTotal;
                    pb_loadInfo.Value = e.EntriesExtracted + 1;
                    lf.label1.Text = "Распаковка файлов " + pb_loadInfo.Value + " из " + pb_loadInfo.Maximum;
                    lf.label1.Update();
                    //pb_loadInfo.Update();
                }));
            }
        }

        private void окноГрафиковToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (igt.IsDisposed)
                igt = new InfoGraphTable(this);
            igt.Show(this);

            /*if (GetP == null || GetP.IsDisposed)
                GetP = new GetPoints(this);
            else
                GetP.Visible = true;*/
        }

        private void расчетОшибкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ec.IsDisposed)
                ec = new ErrorCount(this);
            ec.Show();
        }

        private void theBatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (sb.IsDisposed)
                sb = new SendBat(this);
            sb.Show();

            sb.tbFrom.Text = userName;
        }

        private void сообщитьОбОшибкеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            theBatToolStripMenuItem.PerformClick();
            sb.tbTo.Text = "ivanov_na";
            sb.tbTo.ReadOnly = true;
            sb.rtbMailBody.Text = "[Ошибка]\n\n" +
                "Дата/Время обнаружения ошибки:\n\n" +
                "Описание ошибки:\n\n"+
                "Скриншоты, шт:";
        }

        private void чтоНовогоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ip.IsDisposed)
                ip = new InfoPanel();
            ip.ShowDialog();

            /*MessageBox.Show("Версия 1.2.1"+
                "\nДобавлено:"+
                "\n   1)Отображение последних открытых файлов (до 6)"+
                "\n   2)Возможность установки автосохранение файла проекта"+
                "\n   3)Возможность автоматического создания резервной копии проекта"+
                "\n   4)При сохранении графика возможность установить автоматическое наименование файла по легенде"+
                "\n   5)В настройках параметр 'PathServer' для работы вне сети"+
                "\n   6)Оформление отчета в Excel с сохранением в архив и печатью на принтер"+
                "\n   7)Справка - 'Сообщить об ошибке'"+
                "\nИзменено:"+
                "\n   1)Структура файла проекта с версии 1.2.1"+
                "\n   2)В параметрах графика добавлено поле 'Размерность'"+
                "\n   3)Данные ЛВД - отображаются режимы на графике, а также ЛВД целиком в таблице"+
                "\n   4)Окно сохранения графика (Ctrl+S) - Внешний вид"+
                "\n   5)Окно сохранения графика (Ctrl+S) - При нахождении файла с существующим именем дополнительно устанавливается счет"+
                "\n   6)Контекстное меню в окне аннотаций и графиков ('Видимость')"+
                "\n   7)В настройках - Вкладка 'Основное'"+
                "\nИсправлено:"+
                "\n   1)Оптимизирована загрузка и сохранение файла проекта и параметров графиков (уменьшено потребление ОЗУ)"+
                "\n   2)Данные (среднее значение, минимум/максимум, тренд) 'По текущему виду' не пересчитывались значения при перемещении графика"+
                "\n   3)Контроль текущего открытого проекта"+
                "\n   4)Обрезка графика - при установке 'До' значения последнего индекса появлялась ошибка и не обрезало больше одного графика"+
                "\n   5)Обрезка графика - новые графики получают информацию о размерности от исходного"+
                "\n   6)При изменении привязки оси графика в список добавлялись дубликаты",
                "Что нового?");*/
        }

        private void создатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
          /*  if (projectName != null && projectName != "")
            {
                if (rv.IsDisposed)
                    rv = new ReportView(this, rep);

                rv.Show();
            }
            else
                MessageBox.Show("Проект не открыт или не сохранен", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);*/
        }

        private void просмотрToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rep.IsDisposed)
                rep = new Reports(this);
            rep.Show();
        }

        private void дисперсияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (df.IsDisposed)
                df = new DispForm(this);

            df.Show(this);

            df.lb_ActualGraph.DataSource = m.Series.Where(q => q.IsVisible).ToList();
            df.lb_ActualGraph.DisplayMember = "Title";        
        }

        private void математическиеОперацииToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (mc.IsDisposed)
                mc = new MathCount(this);

            mc.Show(this);

            mc.lb_ActualGraph.DataSource = m.Series.Where(q => q.IsVisible).ToList();
            mc.lb_ActualGraph.DisplayMember = "Title";
        }

        #region --SelectedItemsChange--
        private void SetColorButton(object sender, EventArgs e)
        {
            Button b = sender as Button;
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                b.BackColor = cd.Color;
        }

        private void AcceptChange(object sender, EventArgs e)
        {
            Button b = sender as Button;
            bool isExistAnn = false;
            int selectedIndex = -1;
            switch (b.Name)
            {
                #region --Change Point--
                case "pp_AcceptBut":

                    selectedIndex = GetNameAnnotation(SelectedItem.point.Tag.ToString(), false);
                    isExistAnn = CheckNameAnnotation(pp_tbPointTag.Text, selectedIndex);
                    
                    if (!isExistAnn)
                    {
                        SelectedItem.point.Text = pp_tbPointText.Text;
                        SelectedItem.point.Tag = pp_tbPointTag.Text;
                        SelectedItem.point.Fill = pp_ColorButton.BackColor.ToOxyColor();
                        SelectedItem.point.TextColor = pp_bTextPointColor.BackColor.ToOxyColor();
                        SelectedItem.point.Stroke = pp_ColorStrokeButton.BackColor.ToOxyColor();

                        SelectedItem.point.StrokeThickness = Convert.ToDouble(pp_cbStrokeSize.SelectedItem.ToString());
                        SelectedItem.point.Stroke = pp_ColorStrokeButton.BackColor.ToOxyColor();

                        switch (pp_PointTypeBox.SelectedIndex)
                        {
                            case 0:
                                SelectedItem.point.Shape = MarkerType.Circle;
                                break;
                            case 1:
                                SelectedItem.point.Shape = MarkerType.Cross;
                                break;
                            case 2:
                                SelectedItem.point.Shape = MarkerType.Diamond;
                                break;
                            case 3:
                                SelectedItem.point.Shape = MarkerType.Plus;
                                break;
                            case 4:
                                SelectedItem.point.Shape = MarkerType.Square;
                                break;
                            case 5:
                                SelectedItem.point.Shape = MarkerType.Star;
                                break;
                            case 6:
                                SelectedItem.point.Shape = MarkerType.Triangle;
                                break;
                        }

                        switch (pp_cbTextPosition.SelectedIndex)
                        {
                            /*  Расположение текста вокруг точки
                             *      0   1   2
                             *      3   т   4
                             *      5   6   7
                             */
                            case 0:
                                SelectedItem.point.TextVerticalAlignment = VerticalAlignment.Bottom; SelectedItem.point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right;
                                break;
                            case 1:
                                SelectedItem.point.TextVerticalAlignment = VerticalAlignment.Bottom; SelectedItem.point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Center;
                                break;
                            case 2:
                                SelectedItem.point.TextVerticalAlignment = VerticalAlignment.Bottom; SelectedItem.point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Left;
                                break;
                            case 3:
                                SelectedItem.point.TextVerticalAlignment = VerticalAlignment.Middle; SelectedItem.point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right;
                                break;
                            case 4:
                                SelectedItem.point.TextVerticalAlignment = VerticalAlignment.Middle; SelectedItem.point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Left;
                                break;
                            case 5:
                                SelectedItem.point.TextVerticalAlignment = VerticalAlignment.Top; SelectedItem.point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right;
                                break;
                            case 6:
                                SelectedItem.point.TextVerticalAlignment = VerticalAlignment.Top; SelectedItem.point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Center;
                                break;
                            case 7:
                                SelectedItem.point.TextVerticalAlignment = VerticalAlignment.Top; SelectedItem.point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Left;
                                break;
                        }

                        SelectedItem.point.TextMargin = Convert.ToDouble(pp_tbTextMargin.Text); ;

                        SelectedItem.point.Size = Convert.ToDouble(pp_SizeBox.Text);

                        SelectedItem.point.Layer = AnnotationLayer.AboveSeries;
                        SelectedItem.point.X = Convert.ToDouble(pp_PositionXBox.Text);
                        SelectedItem.point.Y = Convert.ToDouble(pp_PositionYBox.Text);
                        SelectedItem.point.XAxisKey = pp_XAxisKeyBox.Text;
                        SelectedItem.point.YAxisKey = pp_YAxisKeyBox.Text;


                        SelectedItem.PointChange();

                        PanelPoint.Visible = false;

                    }
                    else
                    {
                        MessageBox.Show("Аннотация с таким обозначением уже существует", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    break;
                #endregion

                #region --Change Line--
                case "lp_AcceptBut":


                    selectedIndex = GetNameAnnotation(SelectedItem.line.Tag.ToString(), false);
                    isExistAnn = CheckNameAnnotation(lp_tbLineTag.Text, selectedIndex);
                    if (!isExistAnn)
                    {
                        SelectedItem.line.Text = lp_tbLineText.Text;
                        SelectedItem.line.Tag = lp_tbLineTag.Text;

                        SelectedItem.line.Color = lp_ColorButton.BackColor.ToOxyColor();
                        SelectedItem.line.TextColor = lp_bTextColor.BackColor.ToOxyColor();

                        //x.Color = ColorButton.BackColor.ToOxyColor();

                        switch (lp_OrientBox.SelectedIndex)
                        {
                            case 0:
                                SelectedItem.line.Type = LineAnnotationType.Horizontal;
                                SelectedItem.line.Y = Convert.ToDouble(lp_PositionBox.Text);
                                break;
                            case 1:
                                SelectedItem.line.Type = LineAnnotationType.Vertical;
                                SelectedItem.line.X = Convert.ToDouble(lp_PositionBox.Text);
                                break;
                            case 2:
                                SelectedItem.line.Type = LineAnnotationType.LinearEquation;
                                SelectedItem.line.Slope = Convert.ToDouble(lp_PositionBox.Text);
                                SelectedItem.line.Intercept = Convert.ToDouble(lp_textBox1.Text);
                                break;
                        }

                        switch (lp_LineTypeBox.SelectedIndex)
                        {
                            case 0:
                                SelectedItem.line.LineStyle = LineStyle.Solid;
                                break;
                            case 1:
                                SelectedItem.line.LineStyle = LineStyle.Dash;
                                break;
                            case 2:
                                SelectedItem.line.LineStyle = LineStyle.Dot;
                                break;
                            case 3:
                                SelectedItem.line.LineStyle = LineStyle.DashDot;
                                break;
                        }

                        switch (lp_cbLineTextPosition.SelectedIndex)
                        {
                            case 0: //СправаНад
                                SelectedItem.line.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right;
                                SelectedItem.line.TextVerticalAlignment = VerticalAlignment.Bottom;
                                SelectedItem.line.TextLinePosition = 1;
                                break;
                            case 1: //СправаПод
                                SelectedItem.line.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right;
                                SelectedItem.line.TextVerticalAlignment = VerticalAlignment.Top;
                                SelectedItem.line.TextLinePosition = 1;
                                break;
                            case 2: //СлеваНад
                                SelectedItem.line.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Left;
                                SelectedItem.line.TextVerticalAlignment = VerticalAlignment.Bottom;
                                SelectedItem.line.TextLinePosition = 0;
                                break;
                            case 3: //СлеваПод
                                SelectedItem.line.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Left;
                                SelectedItem.line.TextVerticalAlignment = VerticalAlignment.Top;
                                SelectedItem.line.TextLinePosition = 0;
                                break;
                        }
                        SelectedItem.line.StrokeThickness = Convert.ToDouble(lp_WidthBox.Text);
                        SelectedItem.line.TextPadding = Convert.ToDouble(lp_tbLineTextPadding.Text);

                        SelectedItem.line.XAxisKey = lp_XAxisKeyBox.Text;
                        SelectedItem.line.YAxisKey = lp_YAxisKeyBox.Text;

                        SelectedItem.LineChange(lp_OrientBox.SelectedIndex);

                        PanelLine.Visible = false;
                    }
                    else
                    {
                        MessageBox.Show("Аннотация с таким обозначением уже существует", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    break;


                #endregion

            }

            m.InvalidatePlot(true);

            //PanelMain.Dock = DockStyle.Fill;
            PanelMain.Visible = true;
            
            
        }


        #endregion

        private void lp_OrientBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (lp_OrientBox.SelectedIndex)
            {
                case 0:
                    label44.Text = "Положение Y";
                    label45.Visible = false;
                    lp_textBox1.Visible = false;

                    lp_cbLineTextPosition.Items.Clear();
                    lp_cbLineTextPosition.Items.AddRange(new string[4] { "СправаНад", "СправаПод", "СлеваНад", "СлеваПод" });
                    break;
                case 1:
                    label44.Text = "Положение X";
                    label45.Visible = false;
                    lp_textBox1.Visible = false;

                    lp_cbLineTextPosition.Items.Clear();
                    lp_cbLineTextPosition.Items.AddRange(new string[4] { "СверхуСлева", "СверхуСправа", "СнизуСлева", "СнизуСправа" });
                    break;
                case 2:
                    label44.Text = "Коэффициент m";
                    label45.Visible = true;
                    lp_textBox1.Visible = true;
                    break;
            }
        }

        private void сБазаБуферToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClipBoardForm cl = null;
            if (cl == null || cl.IsDisposed)
                cl = new ClipBoardForm(GetP);

            cl.Show();
        }

        
        private void диапазонТочекToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PointDist pd = null;
            if (pd == null || cl.IsDisposed)
                pd = new PointDist(this);

            pd.Show();
        }

        #region --Выпадающие кнопки меню--

        /// <summary>
        /// Выбор нажатия кнопки в "Открыть"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public async void OpenButton(object sender, EventArgs e)
        {
            KryptonContextMenuItem item = sender as KryptonContextMenuItem;

            switch (item.Tag.ToString())
            {
                case "Открыть файл":
                    OpenFile();
                    break;
                case "Загрузить из..":
                    LoadFileFromGraph();
                    break;
                case "Открыть проект":
                    await OpenProjectFile();
                    break;
                case "Сохранить":
                    await SaveProjectFile(sender);
                    break;
                case "Описание":
                    /*AboutProject _AboutProject = new AboutProject(this);
                    {
                        _AboutProject.Show(this);
                        _AboutProject.richTextBox1.Text = aboutProjectText;
                    }    */            
                    break;
                case "Отправить":
                    SendBat _SendBat = new SendBat(this);
                    {
                        _SendBat.Show();
                        _SendBat.tbFrom.Text = userName;
                    }
                    break;
            }
        }

        /// <summary>
        /// Выбор нажатия кнопки в "Другие окна"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OpenWindowBtn(object sender, EventArgs e)
        {
            KryptonContextMenuItem item = sender as KryptonContextMenuItem;

            switch (item.Tag.ToString())
            {
                case "Аннотация":
                    GetPoints _GetPoints = new GetPoints(this);
                    {
                        _GetPoints.Show(this);
                    }
                    break;
                case "График":
                    InfoGraphTable _InfoGraphTable = new InfoGraphTable(this);
                    {
                        _InfoGraphTable.Show(this);
                    }
                    break;
                case "Координаты":
                    CurrentLocation _CurrentLocation = new CurrentLocation();
                    {
                        _CurrentLocation.Show(this);
                    }
                    break;
                case "Лог":
                    LogViewer _LogViewer = new LogViewer();
                    {
                        _LogViewer.catalog = srv_catalog;
                        _LogViewer.Show(this);
                    }
                    break;
            }
        }

        /// <summary>
        /// Выбор нажатия кнопки в "Расчет"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OpenMathBtn(object sender, EventArgs e)
        {
            KryptonContextMenuItem item = sender as KryptonContextMenuItem;

            switch (item.Tag.ToString())
            {
                case "Разница значений":
                    MessageBox.Show("ASDASD");
                    break;
                case "Максимум/Минимум":
                    break;
                case "Среднее значение":
                    break;
                case "Тренд":
                    break;
                case "Конвертер":
                    break;
                case "Обрезать график":
                    break;
                case "Компановка файла":
                    break;
                case "Расчет курса":
                    break;
            }
        }
        #endregion


    }
}
