using Gyro2.Graph;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ScottAnnotation;
using ScottPlot.Interactivity;
using ScottPlot;
using ScottPlot.Plottables;
using ScottPlot.DataSources;
using Krypton.Ribbon;
using System.Reflection;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.Win32;
using ScottPlot.WinForms;
using ScottPlot.MultiplotLayouts;

using IntelHexFormatReader;
using IntelHexFormatReader.Model;
using Newtonsoft.Json;
using System.Collections.Concurrent;
using SkiaSharp;

namespace Gyro2.GraphViewer
{
    public partial class MainGraph : KryptonForm
    {
        public string[] allCatalog = Properties.Settings.Default.AllPath.Split('|');
        public string catalogGraph = Properties.Settings.Default.PathGraph;//"I:/03 2С/02 Графики испытаний/";
        public string catalog = Properties.Settings.Default.PathSystem;//"I:/03 2С/01 Программное обеспечение/Ivanov2/Gyro/Gyro/";
        public string catalogTemp = "", tempFile = "", catalogSave = "", srv_catalog = @"\\srv-share3\\Sector-222";
        public Dictionary<string, string> lastOpenedFiles = new Dictionary<string, string>(5);

        public Dictionary<string, Area> regions = new Dictionary<string, Area>();

        public Dictionary<Plot, int[]> LayoutParam = new Dictionary<Plot, int[]>();
        /// <summary>
        /// Наименование открытого проекта
        /// </summary>
        public string projectName = "";
        /// <summary>
        /// Полный путь к загруженному файлу данных
        /// </summary>
        public string fullPathToFile = "";
        public string fullPathToConfig = "";

        AxisLine PlottableBeingDragged = null;
        AxisSpanUnderMouse SpanBeingDragged = null;
        MarkerText MarkerBeingDragged = null;
        Text TextBeingDragged = null;
        Tooltip TooltipBeingDragged = null; string CoordTooltip = "";
        Bracket BracketUnderMouse = null; string CoordBracketPoints = ""; bool isBracket = false;
        ScottSeries SignalSelected = null, prevSignal = null; ScottPlot.DataPoint SignalDataPoint = new DataPoint();
        public List<List<ScottSeries>> graph = new List<List<ScottSeries>>();
        public Plot ActualPlot;
        public int ActualPlotIndex = -1;
        public Project project; public string AboutProject = "";
        /// <summary>
        /// Признак фиксации перекрестия
        /// </summary>
        public bool isCrossFix = false;
        public double ActualXmin = 0, ActualXmax = 0, ActualYmin = 0, ActualYmax = 0;


        public KryptonManager kryptonManager = new KryptonManager();
        public InformationWindow iw;
        public MainGraph()
        {
            InitializeComponent();
        }
        public MainGraph(string ff)
        {
            InitializeComponent();

            if (ff != null)
            {
                
                fullPathToFile = ff;
                kryptonRibbonGroupButton1.PerformClick();
                MessageBox.Show(fullPathToFile);
            }
            MessageBox.Show(ff);
        }

        private void MainGraph_Load(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.SetVersion < 1)
            {
                Properties.Settings.Default.Upgrade();
                Properties.Settings.Default.Save();
            }

            this.TextExtra = String.Format("Версия:{0}", Assembly.GetExecutingAssembly().GetName().Version.ToString());// (Для получения справки используйте 'F1')
            iw = new InformationWindow(this);

            Init();
            //UpdateLayouts(ActualPlot, new int[] { 0, 0, 1, 1, 1, 1 });
            
        }

        PlotManager manager;
        TabSeries tab;

        #region MyRegion
        const uint SHCNE_ASSOCCHANGED = 0x8000000;//08000000;
        const uint SHCNF_IDLIST = 0x0000;

        /*const long SHCNE_ASSOCCHANGED = 0x8000000L;
        const uint SHCNF_IDLIST = 0x0U;*/
        [DllImport("Kernel32.dll")]
        private static extern uint GetShortPathName(string lpszLongPath, [Out] StringBuilder lpszShortPath, uint cchBuffer);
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
        #endregion

        private void Init()
        {


            #region --Инициализация папок--
            try
            {
                catalog = allCatalog[1];//"I:/03 2С/01 Программное обеспечение/Ivanov2/Gyro/Gyro/";
                catalogGraph = allCatalog[3];//"I:/03 2С/02 Графики испытаний/";           
                catalogTemp = "C:/gv_temp"; //allCatalog[5];
                catalogSave = allCatalog[7];
                srv_catalog = allCatalog[9];

                if (!Directory.Exists(srv_catalog))
                    srv_catalog = "C:/GraphViewer";
            }
            catch (Exception ex) { Log(LogType.Err, ex.ToString()); }

            try
            {
                Directory.GetFiles(srv_catalog);
            }
            catch (Exception ex)
            {
                /* srv_catalog = catalog; lv.catalog = catalog; Properties.Settings.Default.PathServer = catalog; Properties.Settings.Default.Save();
                 отправитьToolStripMenuItem.Enabled = false;*/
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

                File.Copy(srv_catalog +/*@"\\srv-share3\\Sector-222*/@"\\chm\\GraphViewer 2.chm", catalog + @"\\GraphViewer 2.chm", true);
            }
            catch (Exception ex) { Log(LogType.Err, ex.ToString()); }
            #endregion

            AddUnits();
            Plot.BackColor = System.Drawing.Color.White;
            infoPanel.Tag = PanelSize.small;
            kryptonSplitContainer1.SplitterDistance = Properties.Settings.Default.Splitter;
            #region --Инициализация поля графиков--
            project = new Project(this, Plot);

            Plot.Plot.Legend.FontSize = 12;
            //Plot.Plot.Legend.SymbolWidth = 20;
            pbMouseIndicator.Image = Properties.Resources.cursor_32px;
            pbMirrorInd.Image = Properties.Resources.unlink_32px;
            mmCursor.Checked = true;
            TreeData.Nodes.Add("Поле1", "Поле1");
            graph.Add(new List<ScottSeries>());
            ActualPlot = Plot.Plot;

            ScottPlot.MultiplotLayouts.CustomGrid d = new ScottPlot.MultiplotLayouts.CustomGrid();

            int[] c = new int[] { 0, 0, Properties.Settings.Default.GridRow, Properties.Settings.Default.GridCol, 
                Properties.Settings.Default.GridCol, Properties.Settings.Default.GridRow };
            d.Set(ActualPlot, UpdateLayouts(Plot.Multiplot.GetPlot(0), c));
            Plot.Multiplot.Layout = d;

            for (int i = 0; i < Plot.Multiplot.GetPlots().Length; i++)
            {
                if (Plot.Multiplot.GetPlot(i) == ActualPlot)
                {
                    kryptonPanel3.StateCommon.Image = imgFieldsNum.Images[i];
                    break;
                }
            }
            DefaultMode();



            #endregion

            #region --Системные настройки--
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
                    //MessageBox.Show(dom.SetupInformation.ActivationArguments.ActivationData[0].ToString());

                    if (dom.SetupInformation.ActivationArguments != null)
                    {
                        /*Task _t = Task.Factory.StartNew((Action)(() =>
                        {*/
                        //MessageBox.Show(dom.SetupInformation.ActivationArguments.ActivationData[0]);
                        if (Path.GetExtension(dom.SetupInformation.ActivationArguments.ActivationData[0]) == ".grv")
                        {
                            //MessageBox.Show("IF0");
                            Uri fileUri = new Uri(dom.SetupInformation.ActivationArguments.ActivationData[0]);
                            string file = Uri.UnescapeDataString(dom.SetupInformation.ActivationArguments.ActivationData[0]);//fileUri.AbsolutePath);

                            file = file.Replace("file:///", ""); ;

                            project.LoadProject(file);

                            this.Text = "GraphViewer - " + project.ProjectName;
                            AboutProject = project.ProjectAbout;
                        }

                        if (Path.GetExtension(dom.SetupInformation.ActivationArguments.ActivationData[0]) == ".csv")
                        {
                            //MessageBox.Show("IF1");
                            Uri fileUri = new Uri(dom.SetupInformation.ActivationArguments.ActivationData[0]);
                            string file = Uri.UnescapeDataString(dom.SetupInformation.ActivationArguments.ActivationData[0]);

                            fullPathToFile = file.Replace("file:///", "");

                            try
                            {
                                this.Invoke((Action)(() =>
                                {
                                    Properties.Settings.Default.GraphSplitter = "\" \"";
                                    Properties.Settings.Default.Save();
                                    LoadFileData l = new LoadFileData(this);
                                    {
                                        l.GetLastOpened(fullPathToFile);
                                        l.Show();
                                    }
                                }));
                            }
                            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
                            // this.Text = "GraphViewer - " + Path.GetFileName(file);
                        }
                        else
                        if (Path.GetExtension(dom.SetupInformation.ActivationArguments.ActivationData[0]) == ".dat")
                        {
                            //MessageBox.Show("IF1");
                            Uri fileUri = new Uri(dom.SetupInformation.ActivationArguments.ActivationData[0]);
                            string file = Uri.UnescapeDataString(dom.SetupInformation.ActivationArguments.ActivationData[0]);

                            fullPathToFile = file.Replace("file:///", "");

                            try
                            {
                                this.Invoke((Action)(() =>
                                {
                                    Properties.Settings.Default.GraphSplitter = "\"    \"";
                                    Properties.Settings.Default.Save();
                                    LoadFileData l = new LoadFileData(this);
                                    {
                                        l.GetLastOpened(fullPathToFile);
                                        l.Show();
                                    }
                                }));
                            }
                            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
                            // this.Text = "GraphViewer - " + Path.GetFileName(file);
                        }
                        /*
                        OpenProjectFile(dom.SetupInformation.ActivationArguments.ActivationData[0]);

                        UpdateSettings();
                        byte[] byt = Encoding.Default.GetBytes(Path.GetFileName(dom.SetupInformation.ActivationArguments.ActivationData[0]));


                        this.Text = "GraphViewer - " + Encoding.ASCII.GetString(byt);*/
                        //}));
                    }
                }
            }
            catch (Exception ex) { /*Постоянная ошибка "Ссылка на объект не указывает на экземпляр объекта"*/ }
            #endregion

            /*if (Properties.Settings.Default.isInfoPanel)
            {
                InfoPanel ip = new InfoPanel();
                ip.Show();
            }*/
            /* using (InfoPanel ip = new InfoPanel())
             {
                 ip.ShowDialog();
             };*/
            //Plot.ContextMenuStrip = contextMenuStrip1;

            /*manager = null;//new PlotManager(plotView1);

            //Инициализация контроллера графиков
            PlotController contr = new PlotController();
            contr.UnbindMouseDown(OxyMouseButton.Left);
            contr.UnbindMouseDown(OxyMouseButton.Middle);

            contr.BindMouseDown(OxyMouseButton.Left, PlotCommands.ZoomRectangle);
            contr.BindMouseDown(OxyMouseButton.Left, OxyModifierKeys.None, 2, PlotCommands.ResetAt);
            contr.BindMouseDown(OxyMouseButton.Middle, PlotCommands.PointsOnlyTrack);
            //plotView1.Controller = contr;
            */

            //Инициализация кнопки "Открыть"
            foreach (KryptonContextMenuItems t in kryptonContextMenu1.Items.Where(q => q.GetType().Name == "KryptonContextMenuItems"))
                if (t.GetType().Name == "KryptonContextMenuItems")
                {

                    foreach (KryptonContextMenuItem t1 in t.Items)
                        ((KryptonContextMenuItem)t1).Click += OpenButton;
                }

            /*//Инициализация кнопки "Другие окна"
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
                }*/
        }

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

        public LinePattern GetLinePattern(string patternName)
        {
            switch (patternName)
            {
                case "Solid": return LinePattern.Solid;
                case "Dotted": return LinePattern.Dotted;
                case "Dashed": return LinePattern.Dashed;
                case "DenselyDashed": return LinePattern.DenselyDashed;
            }

            return LinePattern.Solid;
        }

        public MarkerShape GetMarkerShape(string markerShape)
        {
            switch (markerShape)
            {
                //case "Solid": return MarkerShape.;
                case "Dotted": return MarkerShape.Cross;
                case "Dashed": return MarkerShape.Cross;
                case "DenselyDashed": return MarkerShape.Cross;
            }
            return MarkerShape.Cross;
        }
        #region --Лог и информация--
        #region --Лог--
        public void Log(LogType lt, string s)
        {
            string text = "";
            string str = String.Format("[{0}][{1}]{2}: {3}\n", lt.ToString(), DateTime.Now, Environment.MachineName, s);
            File.AppendAllText(srv_catalog + @"\\log.txt", str);
            //lv.RefreshLog();
        }
        public enum LogType
        {
            Info,
            Warn,
            Err,
            Sys
        }

        private void kryptonRibbonGroupButton44_Click(object sender, EventArgs e)
        {
            using (LogViewer log = new LogViewer())
            {
                log.catalog = srv_catalog;
                log.RefreshLog();
                log.ShowDialog(this);
            };
        }
        #endregion

        #region --Справка--
        private void MainGraph_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                try
                {
                    if (File.Exists(catalog + @"\GraphViewer 2.chm"))
                        Process.Start(catalog + @"\GraphViewer 2.chm");
                    else
                        MessageBox.Show("Файл справки отсутствует. Попробуйте перезагрузить программу.");
                }
                catch (Exception ex) { }
            }
        }

        private void kryptonRibbonGroupButton47_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(catalog + @"\GraphViewer 2.chm"))
                    Process.Start(catalog + @"\GraphViewer 2.chm");
                else
                    MessageBox.Show("Файл справки отсутствует. Попробуйте перезагрузить программу.");
            }
            catch (Exception ex) { }
        }
        #endregion

        #region --Обратная связь--
        private void kryptonRibbonGroupButton49_Click(object sender, EventArgs e)
        {
            using (TheBat bat = new TheBat(this))
            {
                bat.ShowDialog();
            }
        }
        #endregion

        #region --О программе--
        private void kryptonRibbonGroupButton48_Click(object sender, EventArgs e)
        {
            using (AboutBox1 a = new AboutBox1())
            {
                a.ShowDialog();



            };
        }


        #endregion

        #region --Информационное поле--
        public void SetInfo(string s)
        {
            rtbInfo.AppendText(String.Format("\n[{0}]: {1}", DateTime.Now, s));
            rtbInfo.ScrollToCaret();
        }
        #endregion
        #endregion

        #region --Выпадающие кнопки меню--

        /// <summary>
        /// Выбор нажатия кнопки в "Открыть"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void OpenButton(object sender, EventArgs e)
        {
            KryptonContextMenuItem item = sender as KryptonContextMenuItem;

            switch (item.Tag.ToString())
            {
                case "Сохранить":
                    using (SaveFileDialog s = new SaveFileDialog())
                    {
                        s.Filter = "Png|*.png";
                        if (s.ShowDialog() == DialogResult.OK)
                        {
                            SavePNG(0, s.FileName);
                            iw.CommonInformation("Сохранение картинки", $"Текущий вид успешно сохранен в файл {s.FileName}", "Открыть файл", s.FileName, true);
                        }
                    }
                    break;
                case "Сохранить1":
                    using (SaveFileDialog s = new SaveFileDialog())
                    {
                        s.Filter = "Png|*.png";
                        if (s.ShowDialog() == DialogResult.OK)
                        {
                            SavePNG(1, s.FileName);
                            iw.CommonInformation("Сохранение картинки", $"Вид активного поля успешно сохранен в файл {s.FileName}", "Открыть файл", s.FileName, true);
                        }
                    }
                    break;
                case "Печать":
                    if (File.Exists(catalogTemp + "/temp_print.png")) File.Delete(catalogTemp + "/temp_print.png");
                    SavePNG(0, catalogTemp + "/temp_print.png"); PrintGraph();

                    break;
                case "Печать1":
                    if (File.Exists(catalogTemp + "/temp_print.png")) File.Delete(catalogTemp + "/temp_print.png");
                    SavePNG(1, catalogTemp + "/temp_print.png"); PrintGraph();
                    break;
            }
        }

        /// <summary>
        /// Сохранение картинки полей
        /// </summary>
        /// <param name="view">0 - полный текущий вид (все поля), 1 - текущий активный вид</param>
        private void SavePNG(int view, string path)
        {
            switch (view)
            {
                case 0:
                    /*
                    SKImageInfo info = new SKImageInfo(1680, 1050, SKColorType.Rgba8888, SKAlphaType.Premul);

                    IntPtr pixelBuffer = Marshal.AllocHGlobal(1680 * 1050 * 4);

                    SKSurface sur = SKSurface.Create(info, pixelBuffer, 1680 * 4);
                    SKCanvas canvas = sur.Canvas;

                    canvas.Clear(SKColors.White);
                    RenderPack rp = new RenderPack(plot: ActualPlot, figureRect: new PixelRect(0, 0, 1680, 1050), canvas: canvas);
                    canvas.Flush();

                    SKImage im = sur.Snapshot();
                    SKData phg = im.Encode(SKEncodedImageFormat.Png, 100);
                    File.WriteAllBytes(path, phg.ToArray());

                    Marshal.FreeHGlobal(pixelBuffer);
                    sur.Dispose();
                    im.Dispose();
                    */
                    Plot.Multiplot.SavePng(path, 1680, 1050);
                    break;
                case 1:
                    ActualPlot.SavePng(path, 1680, 1050);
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
                    MessageBox.Show("ASDASD");
                    break;
                case "График":
                    break;
                case "Координаты":
                    break;
                case "Лог":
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


        #region --Обработка мыши в поле графиков--

        /// <summary>
        /// Режимы работы мыши
        /// </summary>
        enum MouseMode
        {
            Default,
            Point,
            Count,
            Coordinates
        }

        MouseMode mouseMode = MouseMode.Default;
        MarkerText markerUnderMouse = null;
        AxisLine lineUnderMouse = null;
        AxisSpanUnderMouse spanUnderMouse = null;
        Text textUnderMouse = null;
        Bracket bracket = null; bool isBracketSet = false;
        Tooltip tooltipUnderMouse = null;


        void ChangeMode()
        {
            if (mmCursor.Checked)
            {
                mouseMode = MouseMode.Default;
                DefaultMode();
            }
            if (mmSelectObject.Checked)
            {
                mouseMode = MouseMode.Point;
                //PointMode();
            }
            if (bMouseModeCount.Checked)
            {
                mouseMode = MouseMode.Count;
                CountMode();
            }
        }

        private void Plot_MouseDown(object sender, MouseEventArgs e)
        {
            FormsPlot sd = sender as FormsPlot;
            //Plot sd = sender as Plot;

            Plot.MouseClick += (s, e1) =>
            {
                (var signalUnderMouse, ScottPlot.DataPoint dp) = GetSignalUnderMouse(ActualPlot, e.X, e.Y);
                if (signalUnderMouse != null)
                {
                    SignalSelected = signalUnderMouse;
                    SignalSelected.LineColor = SignalSelected.LineColor.Darken(0.5);

                    if (prevSignal != null)
                    {
                        prevSignal.LineColor = SignalSelected.LineColor.Darken(0);
                        prevSignal = SignalSelected;
                    }

                    //Plot.UserInputProcessor.Disable();
                }

            };
            
            Pixel pixel = new Pixel(e.X, e.Y);

            ActualPlot = sd.GetPlotAtPixel(pixel);//Plot.Multiplot.Subplots.GetPlot(1);//

            if (ActualPlot != null)
            {
                for (int i = 0; i < Plot.Multiplot.GetPlots().Length; i++)
                {
                    if (Plot.Multiplot.GetPlot(i) == sd.GetPlotAtPixel(pixel))
                    {
                        kryptonPanel3.StateCommon.Image = imgFieldsNum.Images[i];
                        ActualPlotIndex = i;
                        break;
                    }
                }

                //ActualPlot = Plot.Multiplot.Subplots.GetPlot(ActualPlotIndex);//

                //_plot = Plot.Multiplot.GetPlotAtPixel(pixel);

                if (mouseMode == MouseMode.Default && e.Button == MouseButtons.Left && mmCrosshair.Checked)
                {
                    (var signalUnderMouse, ScottPlot.DataPoint dp) = GetSignalUnderMouse(ActualPlot, e.X, e.Y);
                    int indexMarker = -1;
                    if (isCrossFix)
                    {
                        isCrossFix = !isCrossFix;
                        foreach (Plot p in Plot.Multiplot.GetPlots())
                        {
                            if (p.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").Count() > 0)
                                p.Remove(p.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").Reverse().First());
                        }
                        Plot.Refresh();
                    }

                    if (signalUnderMouse != null)
                    {
                        SignalSelected = signalUnderMouse;
                        if (!isCrossFix)
                        {
                            Crosshair c = ActualPlot.GetPlottables<Crosshair>().First();
                            MarkerText marker = new MarkerText(dp.X, dp.Y, signalUnderMouse);
                            marker.SpecTag = "Crosshair";
                            marker.GraphIndex = signalUnderMouse.GetNearest(new Coordinates(dp.X, dp.Y), ActualPlot.LastRender).Index;
                            indexMarker = marker.GraphIndex;
                            ActualPlot.PlottableList.Add(marker);
                            isCrossFix = !isCrossFix;
                            Annotation x = ActualPlot.GetPlottables<Annotation>().First();
                            x.IsVisible = true;
                            //x.Alignment = Alignment.MiddleCenter;

                            ActualPlot.MoveToTop(x);
                            x.Text = String.Format("График:{0}\nX:{1}\nY:{2}\nИндекс:{3}", signalUnderMouse.LegendText, dp.X, dp.Y, signalUnderMouse.GetNearest(new Coordinates(dp.X, dp.Y), ActualPlot.LastRender).Index);
                            Plot.Refresh();

                        }
                        else
                        {

                        }
                    }

                    foreach (Plot p in Plot.Multiplot.GetPlots().Where(q => q != ActualPlot))
                    {
                        //(var signalUnderMouse, ScottPlot.DataPoint dp) = GetSignalUnderMouse(p, e.X, e.Y);
                        /*if (isCrossFix)
                        {
                            isCrossFix = !isCrossFix;
                            ActualPlot.Remove(ActualPlot.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").Reverse().First());
                            Plot.Refresh();
                        }

                        if (signalUnderMouse != null)
                        {
                            SignalSelected = signalUnderMouse;
                            if (!isCrossFix)
                            {*/
                        if (p.GetPlottables<ScottSeries>().Where(q => q.IsVisible == true).Count() > 0)
                        {
                            ScottSeries s = p.GetPlottables<ScottSeries>().Where(q => q.IsVisible == true).First();
                            if (s != null && ActualPlot.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").Count() > 0 &&
                                s._xs.Count >= indexMarker)
                            {
                                Crosshair c = p.GetPlottables<Crosshair>().First();
                                MarkerText marker = new MarkerText(s._xs[indexMarker], s._ys[indexMarker], s);
                                marker.SpecTag = "Crosshair";

                                marker.GraphIndex = indexMarker;
                                p.PlottableList.Add(marker);
                                isCrossFix = true;
                                Annotation x = p.GetPlottables<Annotation>().First();
                                x.IsVisible = true;
                                //x.Alignment = Alignment.MiddleCenter;

                                p.MoveToTop(x);
                                x.Text = String.Format("График:{0}\nX:{1}\nY:{2}\nИндекс:{3}", s.LegendText, marker.X, marker.Y, s.GetNearest(new Coordinates(marker.X, marker.Y), p.LastRender).Index);
                                Plot.Refresh();
                            }
                        }
                        /* }
                     }*/
                    }

                    Plot.Refresh();
                }

                if (mouseMode == MouseMode.Default && e.Button == MouseButtons.Left)
                {
                    //tooltipUnderMouse.LabelLocation = new Coordinates(pixel);
                }

                if (mouseMode == MouseMode.Point && e.Button == MouseButtons.Left)
                {
                    #region --Перемещение линии--
                    lineUnderMouse = GetLineUnderMouse(e.X, e.Y);
                    if (lineUnderMouse != null)
                    {
                        PlottableBeingDragged = lineUnderMouse;
                        //AddLineTab(new TabLine(Plot.Plot, PlottableBeingDragged), PlottableBeingDragged);
                        Plot.UserInputProcessor.Disable();
                        // disable panning while dragging
                        /* Plot.KeyDown += (sender1, e1) =>
                         {
                             if (e1.KeyData == Keys.Delete)
                             {
                                 ActualPlot.PlottableList.Remove(lineUnderMouse);
                                 Plot.Refresh();
                             }
                         };*/
                    }
                    #endregion

                    #region --Перемещение точки--

                    markerUnderMouse = GetMarkerUnderMouse(e.X, e.Y); //(MarkerText)GetObjectUnderLine(e.X, e.Y);// GetMarkerUnderMouse(e.X, e.Y);
                    if (markerUnderMouse != null && string.IsNullOrEmpty(markerUnderMouse.GraphName))
                    {
                        MarkerBeingDragged = markerUnderMouse;

                        //AddMarkerTab(new TabMarker(Plot.Plot, MarkerBeingDragged), MarkerBeingDragged);
                        Plot.UserInputProcessor.Disable();
                        /*Plot.KeyDown += (sender1, e1) =>
                        {
                            if (e1.KeyData == Keys.Delete)
                            {
                                ActualPlot.PlottableList.Remove(markerUnderMouse);
                                Plot.Refresh();
                            }
                        };*/
                    }

                    #endregion

                    #region --Перемещение текста--
                    textUnderMouse = GetTextUnderMouse(e.X, e.Y);
                    if (textUnderMouse != null && textUnderMouse.GetType().Name == "Text")
                    {
                        TextBeingDragged = textUnderMouse;
                        Plot.UserInputProcessor.Disable();
                        /* Plot.KeyDown += (sender1, e1) =>
                         {
                             if (e1.KeyData == Keys.Delete)
                             {
                                 ActualPlot.PlottableList.Remove(textUnderMouse);
                                 Plot.Refresh();
                             }
                         };*/
                    }

                    #endregion

                    #region --Перемещение графика--
                    (var signalUnderMouse, ScottPlot.DataPoint dp) = GetSignalUnderMouse(ActualPlot, e.X, e.Y);
                    SignalDataPoint = dp;
                    if (signalUnderMouse != null)
                    {
                        SignalSelected = signalUnderMouse;
                        //SignalSelected.LineWidth += 1;

                        if (prevSignal != null)
                        {
                            // prevSignal.LineWidth -= 1;
                            prevSignal = SignalSelected;
                        }

                        Plot.UserInputProcessor.Disable();
                    }

                    #endregion

                    #region --Перемещение диапазона--
                    spanUnderMouse = GetSpanUnderMouse(e.X, e.Y);
                    if (spanUnderMouse != null)
                    {
                        SpanBeingDragged = spanUnderMouse;
                        //AddLineTab(new TabLine(Plot.Plot, PlottableBeingDragged), PlottableBeingDragged);
                        Plot.UserInputProcessor.Disable();
                        // disable panning while dragging
                        /* Plot.KeyDown += (sender1, e1) =>
                         {
                             if (e1.KeyData == Keys.Delete)
                             {
                                 if (spanUnderMouse != null)
                                 {
                                     ActualPlot.PlottableList.Remove(spanUnderMouse.Span);
                                     spanUnderMouse = null;
                                 }
                                 Plot.Refresh();
                             }
                         };*/
                    }
                    #endregion

                    #region --Перемещение комментария--
                    var x = GetTooltipUnderMouse(e.X, e.Y);
                    tooltipUnderMouse = x.tooltip;
                    CoordTooltip = x.coord;
                    //(var tooltipUnderMouse, string coord) = GetTooltipUnderMouse(e.X, e.Y);
                    if (tooltipUnderMouse != null)
                    {
                        TooltipBeingDragged = tooltipUnderMouse;
                        //CoordTooltip = coord;
                        Plot.UserInputProcessor.Disable();
                        /* Plot.KeyDown += (sender1, e1) =>
                         {
                             if (e1.KeyData == Keys.Delete)
                             {
                                 ActualPlot.PlottableList.Remove(tooltipUnderMouse);
                                 Plot.Refresh();
                             }
                         };*/
                    }
                    #endregion

                    #region --Перемещение линейки--
                    var x1 = GetBracketUnderMouse(e.X, e.Y);
                    bracket = x1.tooltip;
                    CoordBracketPoints = x1.coord;
                    //(var bracketUnderMouse, string coord1) = GetBracketUnderMouse(e.X, e.Y);
                    if (bracket != null)
                    {
                        BracketUnderMouse = bracket;
                        //CoordBracketPoints = coord1;
                        Plot.UserInputProcessor.Disable();
                        /*Plot.KeyDown += (sender1, e1) =>
                        {
                            if (e1.KeyData == Keys.Delete)
                            {
                                ActualPlot.PlottableList.Remove(bracket);
                                Plot.Refresh();
                            }
                        };*/
                    }
                    #endregion

                    Plot.Refresh();
                }

                if (mouseMode == MouseMode.Default && e.Button == MouseButtons.Left && mmRuler.Checked)
                {
                    #region --Линейка--
                    /*if (bracket == null)
                    {
                        Coordinates c1 = ActualPlot.GetCoordinates(e.X, e.Y);
                        Coordinates c2 = ActualPlot.GetCoordinates(e.X + 10, e.Y + 10);
                        bracket = ActualPlot.Add.Bracket(c1, c2, "asd");

                        if (Properties.Settings.Default.BrackerLineStyle != null)
                            bracket.LineStyle = Properties.Settings.Default.BrackerLineStyle;
                        if (Properties.Settings.Default.BrackerTextStyle != null)
                            bracket.LabelStyle = Properties.Settings.Default.BrackerTextStyle;
                    }
                    else
                    {
                        if (!isBracketSet)
                        {


                            if (Control.ModifierKeys == Keys.Shift)
                            {
                                Coordinates c2 = ActualPlot.GetCoordinates(e.X, e.Y);
                                c2.X = bracket.Point1.X;
                                bracket.Point2 = c2;
                            }

                            if (Control.ModifierKeys == Keys.Control)
                            {
                                Coordinates c2 = ActualPlot.GetCoordinates(e.X, e.Y);
                                c2.Y = bracket.Point1.Y;
                                bracket.Point2 = c2;
                            }

                            //isBracketSet = true;
                            bracket = null;
                        }
                    }*/
                    #endregion

                }
                if (mouseMode == MouseMode.Default && e.Button == MouseButtons.Right && mmRuler.Checked && bracket != null)
                {
                    /* ActualPlot.PlottableList.Remove(bracket);
                     bracket = null;*/
                }

                if (mouseMode == MouseMode.Point && e.Button == MouseButtons.Left && e.Clicks == 2)
                {
                    (var signalUnderMouse, ScottPlot.DataPoint dp) = GetSignalUnderMouse(ActualPlot, e.X, e.Y);
                    if (signalUnderMouse != null)
                    {
                        signalUnderMouse.Data.XOffset = 0;
                        signalUnderMouse.Data.YOffset = 0;

                        foreach (MarkerText m in ActualPlot.GetPlottables<MarkerText>().Where(q => q.GraphName == SignalSelected.LegendText && q.GraphIndex != -1))
                        {
                            m.SetPosition(SignalSelected._xs[m.GraphIndex] + SignalSelected.Data.XOffset, SignalSelected._ys[m.GraphIndex] + SignalSelected.Data.YOffset);
                            /*m.Y = SignalSelected._ys[m.GraphIndex] + SignalSelected.Data.YOffset;
                            m.X = SignalSelected._xs[m.GraphIndex] + SignalSelected.Data.XOffset;*/
                        }

                        if (MainMenu.RibbonTabs.Contains(MainMenu.RibbonTabs["График*"]))
                        {
                            ((TabSignal)MainMenu.RibbonTabs["График*"]).tbOffX.Text = SignalSelected.Data.XOffset.ToString();
                            ((TabSignal)MainMenu.RibbonTabs["График*"]).tbOffY.Text = SignalSelected.Data.YOffset.ToString();
                        }
                    }
                }

                if (mouseMode == MouseMode.Point && e.Button == MouseButtons.Right)
                {
                    #region --Перемещение линии--
                    lineUnderMouse = GetLineUnderMouse(e.X, e.Y);
                    if (lineUnderMouse != null)
                    {
                        TabLine tab = new TabLine(this, Plot, lineUnderMouse);
                        AddLineTab(tab, lineUnderMouse);
                        /*Plot.KeyDown += (sender1, e1) =>
                        {
                            if (e1.KeyData == Keys.Delete)
                            {
                                MainMenu.RibbonTabs.Remove(tab);
                                ActualPlot.PlottableList.Remove(lineUnderMouse);
                                Plot.Refresh();
                            }
                        };*/
                        // disable panning while dragging
                    }
                    #endregion

                    #region --Перемещение точки--
                    markerUnderMouse = GetMarkerUnderMouse(e.X, e.Y);
                    if (markerUnderMouse != null)
                    {
                        TabMarker tab = new TabMarker(this, Plot, markerUnderMouse);
                        AddMarkerTab(tab, markerUnderMouse);
                        /* Plot.KeyDown += (sender1, e1) =>
                         {
                             if (e1.KeyData == Keys.Delete)
                             {
                                 MainMenu.RibbonTabs.Remove(tab);
                                 //Plot.Plot.PlottableList.GetClosestIndex(markerUnderMouse, new IndexRange(0, Plot.Plot.PlottableList.Count), IComparer<Marker>);
                                 //foreach (Marker m in Plot.Plot.GetPlottables<Marker>().Reverse())
                                 {
                                     //if(m.Equals(markerUnderMouse))
                                     ActualPlot.PlottableList.Remove(markerUnderMouse);
                                 }

                                 markerUnderMouse = null;
                                 Plot.Refresh();
                             }
                         };*/
                    }

                    #endregion

                    #region --Перемещение текста--

                    textUnderMouse = GetTextUnderMouse(e.X, e.Y);
                    if (textUnderMouse != null && textUnderMouse.GetType().Name == "Text")
                    {
                        TabText tab = new TabText(this, Plot, textUnderMouse);
                        AddTextTab(tab, textUnderMouse);
                        /* Plot.KeyDown += (sender1, e1) =>
                         {
                             if (e1.KeyData == Keys.Delete)
                             {
                                 MainMenu.RibbonTabs.Remove(tab);
                                 ActualPlot.PlottableList.Remove(textUnderMouse);
                                 Plot.Refresh();
                             }
                         };*/
                    }

                    #endregion

                    #region --Линейка--
                    var x = GetBracketUnderMouse(e.X, e.Y);
                    bracket = x.tooltip;
                    CoordBracketPoints = x.coord;
                    //(var bracketUnderMouse, string coord1) = GetBracketUnderMouse(e.X, e.Y);
                    if (bracket != null)
                    {
                        TabBracket tab = new TabBracket(this, Plot, bracket);
                        AddBrackesTab(tab, bracket);

                        /* Plot.KeyDown += (sender1, e1) =>
                         {
                             if (e1.KeyData == Keys.Delete)
                             {
                                 MainMenu.RibbonTabs.Remove(tab);
                                 ActualPlot.PlottableList.Remove(bracket);
                                 Plot.Refresh();
                             }
                         };*/
                    }
                    #endregion

                    #region --Перемещение диапазона--
                    spanUnderMouse = GetSpanUnderMouse(e.X, e.Y);
                    if (spanUnderMouse != null)
                    {
                        TabSpan tab = new TabSpan(this, Plot, spanUnderMouse.Span);
                        AddSpanTab(tab, spanUnderMouse.Span);

                        /*  Plot.KeyDown += (sender1, e1) =>
                          {
                              if (e1.KeyData == Keys.Delete)
                              {
                                  MainMenu.RibbonTabs.Remove(tab);
                                  //Plot.Plot.PlottableList.GetClosestIndex(markerUnderMouse, new IndexRange(0, Plot.Plot.PlottableList.Count), IComparer<Marker>);
                                  //foreach (Marker m in Plot.Plot.GetPlottables<Marker>().Reverse())
                                  if (spanUnderMouse != null)
                                  {
                                      ActualPlot.PlottableList.Remove(spanUnderMouse.Span);
                                      spanUnderMouse = null;
                                  }

                                  spanUnderMouse = null;
                                  Plot.Refresh();
                              }
                          };*/
                    }
                    #endregion

                    #region --Перемещение комментария--
                    (var tooltipUnderMouse, string coord) = GetTooltipUnderMouse(e.X, e.Y);
                    if (tooltipUnderMouse != null)
                    {
                        TabTooltip tab = new TabTooltip(this, Plot, tooltipUnderMouse);
                        AddTooltipTab(tab, tooltipUnderMouse);
                        /* Plot.KeyDown += (sender1, e1) =>
                         {
                             if (e1.KeyData == Keys.Delete)
                             {
                                 MainMenu.RibbonTabs.Remove(tab);
                                 ActualPlot.PlottableList.Remove(tooltipUnderMouse);
                                 Plot.Refresh();
                             }
                         };*/
                    }
                    #endregion

                    #region --Перемещение графика--
                    (var signalUnderMouse, ScottPlot.DataPoint dp) = GetSignalUnderMouse(ActualPlot, e.X, e.Y);
                    SignalDataPoint = dp;
                    if (signalUnderMouse != null)
                    {
                        SignalSelected = signalUnderMouse;
                        //SignalSelected.LineWidth += 1;
                        TabSignal tab = new TabSignal(Plot, signalUnderMouse, TreeData);
                        AddTabSignal(tab, signalUnderMouse);
                        if (prevSignal != null)
                        {
                            // prevSignal.LineWidth -= 1;
                            prevSignal = SignalSelected;
                        }

                        Plot.UserInputProcessor.Disable();
                    }
                    #endregion

                }

                if (mouseMode == MouseMode.Default && (Control.ModifierKeys == Keys.Control && e.Button == MouseButtons.Left) && !isBracket && !mmCrosshair.Checked)
                {
                    #region --Установка маркера на график--
                    (var signalUnderMouse, ScottPlot.DataPoint dp) = GetSignalUnderMouse(ActualPlot, e.X, e.Y);
                    if (signalUnderMouse != null)
                    {
                        //if (signalUnderMouse.Data.XOffset == 0 && signalUnderMouse.Data.YOffset == 0)
                        {
                            MarkerText marker = new MarkerText(dp.X, dp.Y, signalUnderMouse);
                            marker.GraphIndex = signalUnderMouse.GetNearest(new Coordinates(dp.X, dp.Y), ActualPlot.LastRender).Index;

                            marker.MarkerShape = MarkerShape.FilledCircle;
                            marker.Tag1 = 0;
                            marker.MarkerFillColor = Colors.Red;
                            marker.MarkerSize = 6;
                            marker.MarkerName = "CMarker " + ActualPlot.GetPlottables<MarkerText>().Count().ToString();
                            marker.text = new MText(marker);
                            ActualPlot.PlottableList.Add(marker);
                            marker.SetText(ActualPlot);
                            Plot.Refresh();
                        }
                       /* else
                        {
                            MessageBox.Show("График был сдвинут, маркер по индексу не может быть установлен.\nДля сброса смещения графика в режиме 'Выбора' дважды нажмите ЛКМ",
                                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }*/
                    }
                    #endregion

                }

                if (mouseMode == MouseMode.Default && (Control.ModifierKeys == Keys.Shift && e.Button == MouseButtons.Left) && !isBracket && !mmCrosshair.Checked)
                {
                    #region --Установка маркера с Shift--               


                    Coordinates coord = ActualPlot.GetCoordinates(new Pixel(e.X, e.Y));

                    MarkerText m = new MarkerText(coord, null);
                    m.MarkerFillColor = Colors.Red;
                    m.MarkerSize = 6f;
                    m.MarkerShape = MarkerShape.FilledCircle;
                    m.Tag1 = 0;
                    //m.LegendText = "ASD" + Plot.Plot.GetPlottables<MarkerText>().Count().ToString();
                    m.MarkerName = "SMakrer " + ActualPlot.GetPlottables<MarkerText>().Count().ToString();
                    m.text = new MText(m);

                    /*Marker marker1 = new Marker()
                    {
                        Position = coord,
                        MarkerShape = MarkerShape.FilledCircle,
                        MarkerFillColor = Colors.Red,
                        MarkerSize = 6
                    };*/

                    ActualPlot.PlottableList.Add(m);
                    m.SetText(ActualPlot);
                    // ActualPlot.PlottableList.Add(m.text);
                    Plot.Refresh();

                    #endregion

                }
            }
        }
        private void Plot_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == (Keys.S | Keys.Control))
                using (SaveFileDialog s = new SaveFileDialog())
                {
                    s.Filter = "Jpeg|*.jpeg";
                    if (s.ShowDialog() == DialogResult.OK)
                    {
                        Plot.Plot.SaveJpeg(s.FileName, 1680, 1050, 100);
                    }
                };


            if (e.KeyData == Keys.NumPad4 || e.KeyData == Keys.Left)
            {
                foreach (Plot p in Plot.Multiplot.GetPlots())
                {
                    if (p.GetPlottables<Crosshair>().Count() > 0)
                    {
                        Crosshair c = p.GetPlottables<Crosshair>().First();
                        if (p.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").Count() > 0)
                        {
                            if (p.GetPlottables<ScottSeries>().Where(q => q.IsVisible == true).Count() > 0 &&
                                p.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").First().GraphIndex != -1)
                            {
                                if (p.GetPlottables<ScottSeries>().Where(q => q.IsVisible == true).Count() > 0)
                                {
                                    ScottSeries s = p == ActualPlot ? SignalSelected : p.GetPlottables<ScottSeries>().Where(q => q.IsVisible == true).First();

                                    MarkerText marker = p.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").Reverse().First();
                                    if (marker.GraphIndex != 0)
                                    {
                                        marker.GraphIndex--;
                                        marker.Coordinates = new Coordinates(s._xs[marker.GraphIndex] + s.Data.XOffset, s._ys[marker.GraphIndex] + s.Data.YOffset);
                                        c.X = s._xs[marker.GraphIndex] + s.Data.XOffset;
                                        c.Y = s._ys[marker.GraphIndex] + s.Data.YOffset;
                                        Annotation x = p.GetPlottables<Annotation>().First();
                                        x.IsVisible = true;
                                        p.MoveToTop(x);
                                        x.Text = String.Format("График:{0}\nX:{1}\nY:{2}\nИндекс:{3}", s.LegendText, s._xs[marker.GraphIndex] + s.Data.XOffset,
                                            s._ys[marker.GraphIndex] + s.Data.YOffset, s.GetNearest(new Coordinates(s._xs[marker.GraphIndex] + s.Data.XOffset,
                                            s._ys[marker.GraphIndex] + s.Data.YOffset), p.LastRender).Index);

                                        Plot.Refresh();
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (e.KeyData == Keys.NumPad6 || e.KeyData == Keys.Right)
            {
                foreach (Plot p in Plot.Multiplot.GetPlots())
                {
                    if (p.GetPlottables<Crosshair>().Count() > 0)
                    {
                        Crosshair c = p.GetPlottables<Crosshair>().First();
                        if (p.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").Count() > 0)
                        {
                            if (p.GetPlottables<ScottSeries>().Where(q => q.IsVisible == true).Count() > 0 &&
                                  p.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").First().GraphIndex != -1)
                            {
                                if (p.GetPlottables<ScottSeries>().Where(q => q.IsVisible == true).Count() > 0)
                                {
                                    ScottSeries s = p == ActualPlot ? SignalSelected : p.GetPlottables<ScottSeries>().Where(q => q.IsVisible == true).First();
                                    MarkerText marker = p.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").Reverse().First();
                                    if (marker.GraphIndex < s.Data.Count - 1)
                                    {
                                        marker.GraphIndex++;
                                        marker.Coordinates = new Coordinates(s._xs[marker.GraphIndex] + s.Data.XOffset, s._ys[marker.GraphIndex] + s.Data.YOffset);
                                        c.X = s._xs[marker.GraphIndex] + s.Data.XOffset;
                                        c.Y = s._ys[marker.GraphIndex] + s.Data.YOffset;
                                        Annotation x = p.GetPlottables<Annotation>().First();
                                        x.IsVisible = true;
                                        p.MoveToTop(x);
                                        x.Text = String.Format("График:{0}\nX:{1}\nY:{2}\nИндекс:{3}", s.LegendText, s._xs[marker.GraphIndex] + s.Data.XOffset,
                                            s._ys[marker.GraphIndex] + s.Data.YOffset, s.GetNearest(new Coordinates(s._xs[marker.GraphIndex] + s.Data.XOffset,
                                            s._ys[marker.GraphIndex] + s.Data.YOffset), p.LastRender).Index);

                                        Plot.Refresh();
                                    }
                                }
                            }
                        }
                    }
                }


            }

            if (e.KeyData == Keys.Enter || e.KeyData == Keys.NumPad5)
            {
                //if (SignalSelected.Data.XOffset == 0 && SignalSelected.Data.YOffset == 0)
                {
                    if (ActualPlot.GetPlottables<Crosshair>().Count() > 0)
                    {
                        if (ActualPlot.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").Count() > 0)
                        {
                            if (ActualPlot.GetPlottables<ScottSeries>().Where(q => q.IsVisible == true).Count() > 0 &&
                                  ActualPlot.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").First().GraphIndex != -1)
                            {
                                MarkerText marker1 = ActualPlot.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").Reverse().First();
                                MarkerText marker = new MarkerText(SignalSelected._xs[marker1.GraphIndex] + SignalSelected.Data.XOffset, 
                                    SignalSelected._ys[marker1.GraphIndex] + SignalSelected.Data.YOffset, SignalSelected);
                                marker.GraphIndex = marker1.GraphIndex;

                                marker.MarkerShape = MarkerShape.FilledCircle;
                                marker.Tag1 = 0;
                                marker.MarkerFillColor = Colors.Red;
                                marker.MarkerSize = 6;
                                marker.MarkerName = "CMarker " + ActualPlot.GetPlottables<MarkerText>().Count().ToString();

                                ActualPlot.PlottableList.Add(marker);
                                Plot.Refresh();
                            }
                        }
                    }
                }
            }

            if (e.KeyData == Keys.NumPad8)
            {
                //if (SignalSelected.Data.XOffset == 0 && SignalSelected.Data.YOffset == 0)
                {
                    if (ActualPlot.GetPlottables<Crosshair>().Count() > 0)
                    {
                        if (ActualPlot.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").Count() > 0)
                        {
                            if (ActualPlot.GetPlottables<ScottSeries>().Where(q => q.IsVisible == true).Count() > 0 &&
                                  ActualPlot.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").First().GraphIndex != -1)
                            {
                                MarkerText marker1 = ActualPlot.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").Reverse().First();
                                MarkerText marker = new MarkerText(SignalSelected._xs[marker1.GraphIndex] + SignalSelected.Data.XOffset,
                                    SignalSelected._ys[marker1.GraphIndex] + SignalSelected.Data.YOffset, SignalSelected);
                                marker.GraphIndex = marker1.GraphIndex;

                                string info = String.Format("\nКоордината X:{0}, Индекс:{1}\n", SignalSelected._xs[marker.GraphIndex], marker.GraphIndex);
                                bool isOffset = false;
                                foreach (var t in graph)
                                {
                                    if (t.Where(q => q.IsVisible == true && marker.GraphIndex >= 0 && marker.GraphIndex < q._xs.Count).Count() > 0)
                                    {
                                        info += "Поле" + (graph.IndexOf(t) + 1) + "\n";
                                        foreach (ScottSeries r in t.Where(q => q.IsVisible == true && marker.GraphIndex >= 0 && marker.GraphIndex < q._xs.Count).ToList())
                                        {
                                            if (r.Data.XOffset != 0 || r.Data.YOffset != 0)
                                            {
                                                isOffset = true;
                                                info += String.Format("\t*График:{0,-25}\t\t\t*Координата Y:{1}\n", r.LegendText, r._ys[marker.GraphIndex]);
                                            }
                                            else
                                            {
                                                info += String.Format("\tГрафик:{0,-25}\t\t\tКоордината Y:{1}\n", r.LegendText, r._ys[marker.GraphIndex]);
                                            }
                                        }
                                    }
                                }
                                if(isOffset) info += String.Format("*График смещен, координаты указаны без учета смещения");

                                SetInfo(info);
                            }
                        }
                    }
                    /*marker.MarkerShape = MarkerShape.FilledCircle;
                    marker.Tag1 = 0;
                    marker.MarkerFillColor = Colors.Red;
                    marker.MarkerSize = 6;
                    marker.MarkerName = "CMarker " + ActualPlot.GetPlottables<MarkerText>().Count().ToString();

                    ActualPlot.PlottableList.Add(marker);
                    Plot.Refresh();*/
                }
            }

            if (e.KeyData == Keys.Delete)
            {
                if (lineUnderMouse != null)
                {
                    if (MainMenu.RibbonTabs.Select(q => q).Where(q => q.GetType().Name == "TabLine").Count() > 0)
                    {
                        TabLine tab = (TabLine)MainMenu.RibbonTabs.Select(q => q).Where(q => q.GetType().Name == "TabLine").First();
                        MainMenu.RibbonTabs.Remove(tab);
                    }
                    ActualPlot.PlottableList.Remove(lineUnderMouse);
                    Plot.Refresh();
                }

                if (markerUnderMouse != null)
                {
                    if (MainMenu.RibbonTabs.Select(q => q).Where(q => q.GetType().Name == "TabMarker").Count() > 0)
                    {
                        TabMarker tab = (TabMarker)MainMenu.RibbonTabs.Select(q => q).Where(q => q.GetType().Name == "TabMarker").First();

                        MainMenu.RibbonTabs.Remove(tab);
                    }
                    ActualPlot.PlottableList.Remove(markerUnderMouse.text);
                    ActualPlot.PlottableList.Remove(markerUnderMouse);
                    Plot.Refresh();
                }

                if (textUnderMouse != null && textUnderMouse.GetType().Name == "Text")
                {
                    if (MainMenu.RibbonTabs.Select(q => q).Where(q => q.GetType().Name == "TabText").Count() > 0)
                    {
                        TabText tab = (TabText)MainMenu.RibbonTabs.Select(q => q).Where(q => q.GetType().Name == "TabText").First();
                        MainMenu.RibbonTabs.Remove(tab);
                    }
                    ActualPlot.PlottableList.Remove(textUnderMouse);
                    Plot.Refresh();
                }

                if (spanUnderMouse != null)
                {
                    if (MainMenu.RibbonTabs.Select(q => q).Where(q => q.GetType().Name == "TabSpan").Count() > 0)
                    {
                        TabSpan tab = (TabSpan)MainMenu.RibbonTabs.Select(q => q).Where(q => q.GetType().Name == "TabSpan").First();
                        MainMenu.RibbonTabs.Remove(tab);
                    }
                    ActualPlot.PlottableList.Remove(spanUnderMouse.Span);
                    Plot.Refresh();
                }

                if (tooltipUnderMouse != null)
                {
                    if (MainMenu.RibbonTabs.Select(q => q).Where(q => q.GetType().Name == "TabTooltip").Count() > 0)
                    {
                        TabTooltip tab = (TabTooltip)MainMenu.RibbonTabs.Select(q => q).Where(q => q.GetType().Name == "TabTooltip").First();
                        MainMenu.RibbonTabs.Remove(tab);
                    }
                    ActualPlot.PlottableList.Remove(tooltipUnderMouse);
                    Plot.Refresh();
                }

                if (bracket != null)
                {
                    if (MainMenu.RibbonTabs.Select(q => q).Where(q => q.GetType().Name == "TabBracket").Count() > 0)
                    {
                        TabBracket tab = (TabBracket)MainMenu.RibbonTabs.Select(q => q).Where(q => q.GetType().Name == "TabBracket").First();
                        MainMenu.RibbonTabs.Remove(tab);
                    }
                    ActualPlot.PlottableList.Remove(bracket);
                    Plot.Refresh();
                }

                

            }

            /*  if (e.KeyData == (Keys.D1 | Keys.Control))
              {
                  mmSelectObject.Checked = false;
                  ChangeMode();
                  if (!mmCursor.Checked)
                      mmCursor.Checked = true;

                  SetInfo("Включен режим 'Курсор'\n\tДля установки маркера зажмите Shift и нажмите ЛКМ\n\tДля установки маркера по координатам графика зажмите Ctrl и нажмите ЛКМ");
              }

              if (e.KeyData == (Keys.D2 | Keys.Control))
              {
                  mmCursor.Checked = false;
                  ChangeMode();
                  if (!mmSelectObject.Checked)
                      mmSelectObject.Checked = true;

                  SetInfo("Включен режим 'Выбор'\n\tДля перемещения маркеров и линий используйте ЛКМ" +
                      "\n\tДля перемещения графиков по оси X используйте Ctrl + ЛКМ" +
                      "\n\tДля перемещения графиков по оси Y используйте Shift + ЛКМ" +
                      "\n\tДля открытия параметров нажмите ПКМ\n\tДля удаления выберите объект и нажмите 'Delete'\n");
              }*/
        }


        private void Plot_MouseMove(object sender, MouseEventArgs e)
        {
            FormsPlot sd = sender as FormsPlot;

            Pixel pixel = new Pixel(e.X, e.Y);

            //SetInfo(e.X + " " + e.Y);
            /*ActualPlot = sd.GetPlotAtPixel(pixel);//Plot.Multiplot.Subplots.GetPlot(1);//

            if (ActualPlot != null)
            {
                for (int i = 0; i < Plot.Multiplot.GetPlots().Length; i++)
                {
                    if (Plot.Multiplot.GetPlot(i) == sd.GetPlotAtPixel(pixel))
                    {
                        kryptonPanel3.StateCommon.Image = imgFieldsNum.Images[i];
                        ActualPlotIndex = i;
                        break;
                    }
                }
            }*/

                if (ActualPlot != null)
            {

                ActualXmin = ActualPlot.Axes.Bottom.Min;
                ActualXmax = ActualPlot.Axes.Bottom.Max;
                ActualYmin = ActualPlot.Axes.Left.Min;
                ActualYmax = ActualPlot.Axes.Left.Max;

                if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabRegions").Count() > 0)
                {
                    TabRegions t = (TabRegions)MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabRegions").First();
                    t.tbXmin.Text = ActualPlot.Axes.Bottom.Min.ToString();
                    t.tbXmax.Text = ActualPlot.Axes.Bottom.Max.ToString();
                    t.tbYmin.Text = ActualPlot.Axes.Left.Min.ToString();
                    t.tbYmax.Text = ActualPlot.Axes.Left.Max.ToString();
                }


                if (mmCrosshair.Checked)
                {
                    ActualPlot = sd.GetPlotAtPixel(pixel);//Plot.Multiplot.Subplots.GetPlot(1);//

                    if (ActualPlot != null)
                    {
                        for (int i = 0; i < Plot.Multiplot.GetPlots().Length; i++)
                        {
                            if (Plot.Multiplot.GetPlot(i) == sd.GetPlotAtPixel(pixel))
                            {
                                kryptonPanel3.StateCommon.Image = imgFieldsNum.Images[i];
                                ActualPlotIndex = i;
                                break;
                            }
                        }
                    }

                    foreach (Plot p in Plot.Multiplot.GetPlots())
                    {
                        if (p.GetPlottables<Crosshair>().Count() > 0)
                        {
                            Crosshair c = p.GetPlottables<Crosshair>().First();
                            if (!isCrossFix)
                            {
                                c.Position = p.GetCoordinates(e.X, e.Y);
                                //Annotation x = p.GetPlottables<Annotation>().First();
                                //x.PixelOffset = new PixelOffset((float)e.X, 0);

                                c.HorizontalLine.Text = $"{c.Y:0.0000}";
                                c.VerticalLine.Text = $"{c.X:0.0000}";
                                c.HorizontalLine.LabelStyle.IsVisible = true;
                                c.VerticalLine.LabelStyle.IsVisible = true;
                            }
                            else
                            {
                                c.HorizontalLine.LabelStyle.IsVisible = false;
                                c.VerticalLine.LabelStyle.IsVisible = false;
                            }
                            (var signalUnderMouse, ScottPlot.DataPoint dp) = GetSignalUnderMouse(p, e.X, e.Y);
                            if (signalUnderMouse != null)
                            {
                                Annotation x = ActualPlot.GetPlottables<Annotation>().First();
                                x.IsVisible = true;
                                p.MoveToTop(x);
                                if (!isCrossFix) x.Text = String.Format("График:{0}\nX:{1}\nY:{2}\nИндекс:{3}", signalUnderMouse.LegendText, dp.X + signalUnderMouse.Data.XOffset,
                                    dp.Y + signalUnderMouse.Data.YOffset, signalUnderMouse.GetNearest(new Coordinates(dp.X + signalUnderMouse.Data.XOffset,
                                    dp.Y + signalUnderMouse.Data.YOffset), p.LastRender).Index);

                            }
                        }
                    }
                    Plot.Refresh();
                }

                if (mouseMode == MouseMode.Point)
                {
                    #region --Перемещение линии--
                    CoordinateRect rect = ActualPlot.GetCoordinateRect(e.X, e.Y, radius: 10);

                    if (PlottableBeingDragged is null)
                    {
                        // set cursor based on what's beneath the plottable
                        var lineUnderMouse = GetLineUnderMouse(e.X, e.Y);
                        if (lineUnderMouse is null) Cursor = Cursors.Hand;
                        else if (lineUnderMouse.IsDraggable && lineUnderMouse is VertLine) Cursor = Cursors.SizeWE;
                        else if (lineUnderMouse.IsDraggable && lineUnderMouse is HorizLine) Cursor = Cursors.SizeNS;
                    }
                    else
                    {
                        // update the position of the plottable being dragged
                        if (PlottableBeingDragged is HorizLine hl)
                        {
                            if (hl.LineTag.ToString() == "Coord")
                            {
                                hl.Y = rect.VerticalCenter;
                                hl.Text = $"{hl.Y:0.000}";
                            }
                            else if (hl.LineTag.ToString() != "LVD")
                            {
                                hl.Y = rect.VerticalCenter;
                            }

                        }
                        else if (PlottableBeingDragged is VertLine vl)
                        {
                            if (vl.LineTag.ToString() == "Coord")
                            {
                                vl.X = rect.HorizontalCenter;
                                vl.Text = $"{vl.X:0.000}";
                            }
                            else if (vl.LineTag.ToString() != "LVD")
                            {
                                vl.X = rect.HorizontalCenter;
                            }
                        }
                        Plot.Refresh();
                    }
                    #endregion

                    #region --Перемещение точки--
                    //rect = Plot.Plot.GetCoordinateRect(e.X, e.Y, radius: 10);

                    if (MarkerBeingDragged is null)
                    {
                        /* if(string.IsNullOrEmpty(MarkerBeingDragged.GraphName))
                             Cursor = Cursors.SizeAll;*/
                        // set cursor based on what's beneath the plottable
                        markerUnderMouse = GetMarkerUnderMouse(e.X, e.Y);//(MarkerText)GetObjectUnderLine(e.X, e.Y);// 
                        if (markerUnderMouse is null || !string.IsNullOrEmpty(markerUnderMouse.GraphName)) Cursor = Cursors.Hand;
                        else { Cursor = Cursors.SizeAll; }
                    }
                    else
                    {
                        // update the position of the plottable being dragged
                        if (MarkerBeingDragged is MarkerText hl)
                        {
                            hl.SetPosition(rect.HorizontalCenter, rect.VerticalCenter);
                            if (hl.isVisibleCoord)
                            {
                                hl.text.LabelText = hl.MarkerName + String.Format("\nx:{0}\ny:{1}", rect.HorizontalCenter, rect.VerticalCenter);

                            }
                            else
                            {
                                hl.text.LabelText = hl.MarkerName;
                            }
                        }
                        Plot.Refresh();
                    }
                    #endregion

                    #region --Перемещение текста--
                    //rect = Plot.Plot.GetCoordinateRect(e.X, e.Y, radius: 10);

                    if (TextBeingDragged is null)
                    {
                        // set cursor based on what's beneath the plottable
                        var textUnderMouse = GetTextUnderMouse(e.X, e.Y);
                        if (textUnderMouse is null) Cursor = Cursors.Default;
                        else Cursor = Cursors.SizeAll;
                    }
                    else
                    {
                        // update the position of the plottable being dragged
                        if (TextBeingDragged is Text hl)
                        {
                            hl.Location = new Coordinates(rect.HorizontalCenter, rect.VerticalCenter);
                            //hl.Location.Y = rect.VerticalCenter;
                            //hl.Location.X = rect.HorizontalCenter;
                        }
                        Plot.Refresh();
                    }

                    #endregion

                    #region --Перемещение графика--

                    if (SignalSelected is null)
                    {
                        (var signalUnderMouse, ScottPlot.DataPoint dp) = GetSignalUnderMouse(ActualPlot, e.X, e.Y);
                        SignalDataPoint = dp;
                        if (signalUnderMouse is null) Cursor = Cursors.Hand;
                        else
                        {
                            if (Control.ModifierKeys == Keys.Control) Cursor = Cursors.SizeWE;
                            if (Control.ModifierKeys == Keys.Shift) Cursor = Cursors.SizeNS;
                        }
                        // Cursor = Cursors.SizeAll;
                    }
                    else
                    {
                        if (Control.ModifierKeys == Keys.Shift && SignalDataPoint.Index != -1 && e.Button == MouseButtons.Left)
                        {
                            SignalSelected.Data.YOffset = rect.VerticalCenter - SignalSelected._ys[SignalDataPoint.Index];
                            //SignalSelected.Data.XOffset = rect.HorizontalCenter - SignalSelected._xs[SignalDataPoint.Index];

                            foreach (MarkerText m in ActualPlot.GetPlottables<MarkerText>().Where(q => q.GraphName == SignalSelected.LegendText && q.GraphIndex != -1))
                            {
                                m.SetPosition(m.X, SignalSelected._ys[m.GraphIndex] + SignalSelected.Data.YOffset);
                                //    m.Y = SignalSelected._ys[m.GraphIndex] + SignalSelected.Data.YOffset;

                                    //m.X = SignalSelected._xs[m.GraphIndex] + SignalSelected.Data.XOffset;
                                
                               // m.Y = SignalSelected._ys[m.GraphIndex] + SignalSelected.Data.YOffset;
                                //m.X = SignalSelected._xs[m.GraphIndex] + SignalSelected.Data.XOffset;

                            }


                        }
                        if (Control.ModifierKeys == Keys.Control && SignalDataPoint.Index != -1 && e.Button == MouseButtons.Left)
                        {
                            SignalSelected.Data.XOffset = rect.HorizontalCenter - SignalSelected._xs[SignalDataPoint.Index];
                            foreach (MarkerText m in ActualPlot.GetPlottables<MarkerText>().Where(q => q.GraphName == SignalSelected.LegendText && q.GraphIndex != -1))
                            {
                                m.SetPosition(SignalSelected._xs[m.GraphIndex] + SignalSelected.Data.XOffset, m.Y);
                                //m.X = SignalSelected._xs[m.GraphIndex] + SignalSelected.Data.XOffset;
                                //m.X = SignalSelected._xs[m.GraphIndex] + SignalSelected.Data.XOffset;
                            }
                        }

                        if (MainMenu.RibbonTabs.Contains(MainMenu.RibbonTabs["График*"]))
                        {
                            ((TabSignal)MainMenu.RibbonTabs["График*"]).tbOffX.Text = SignalSelected.Data.XOffset.ToString();
                            ((TabSignal)MainMenu.RibbonTabs["График*"]).tbOffY.Text = SignalSelected.Data.YOffset.ToString();
                        }

                        Plot.Refresh();
                    }
                    #endregion

                    #region --Перемещение диапазона--
                    if (SpanBeingDragged != null)
                    {
                        Coordinates mouseNow = ActualPlot.GetCoordinates(e.X, e.Y);
                        SpanBeingDragged.DragTo(mouseNow);
                        Plot.Refresh();
                    }
                    else
                    {
                        var spanUnderMouse = GetSpanUnderMouse(e.X, e.Y);
                        if (spanUnderMouse is null) Cursor = Cursors.Hand;
                        else if (spanUnderMouse.IsResizingHorizontally) Cursor = Cursors.SizeWE;
                        else if (spanUnderMouse.IsResizingVertically) Cursor = Cursors.SizeNS;
                        else if (spanUnderMouse.IsMoving) Cursor = Cursors.SizeAll;
                    }

                    #endregion

                    #region --Перемещение комментария--
                    //rect = Plot.Plot.GetCoordinateRect(e.X, e.Y, radius: 10);

                    if (TooltipBeingDragged is null)
                    {
                        // set cursor based on what's beneath the plottable
                        (var tooltipUnderMouse, string coord) = GetTooltipUnderMouse(e.X, e.Y);
                        if (tooltipUnderMouse is null) Cursor = Cursors.Default;
                        else Cursor = Cursors.SizeAll;
                    }
                    else
                    {
                        // update the position of the plottable being dragged
                        if (TooltipBeingDragged is Tooltip hl)
                        {
                            if (CoordTooltip == "label")
                            {
                                hl.LabelLocation = new Coordinates(rect.HorizontalCenter, rect.VerticalCenter);
                            }
                            if (CoordTooltip == "tool")
                            {
                                hl.TipLocation = new Coordinates(rect.HorizontalCenter, rect.VerticalCenter);
                            }
                            //hl.Location.Y = rect.VerticalCenter;
                            //hl.Location.X = rect.HorizontalCenter;
                        }
                        Plot.Refresh();
                    }

                    #endregion

                    #region --Линейка--
                    if (BracketUnderMouse is null)
                    {
                        // set cursor based on what's beneath the plottable
                        var x = GetBracketUnderMouse(e.X, e.Y);
                        bracket = x.tooltip;

                        //(var bracket, string coord) = GetBracketUnderMouse(e.X, e.Y);
                        if (bracket is null) Cursor = Cursors.Default;
                        else Cursor = Cursors.SizeAll;
                    }
                    else
                    {
                        if (Control.ModifierKeys == Keys.Control)
                        {
                            if (CoordBracketPoints == "point1")
                            {
                                BracketUnderMouse.Point1 = new Coordinates(rect.HorizontalCenter, BracketUnderMouse.Point2.Y);
                                double x = Math.Sqrt(Math.Pow(BracketUnderMouse.Point2.Y - BracketUnderMouse.Point1.Y, 2) + Math.Pow(BracketUnderMouse.Point2.X - BracketUnderMouse.Point1.X, 2));
                                BracketUnderMouse.Text = $"{x:0.0000}";
                            }
                            if (CoordBracketPoints == "point2")
                            {
                                BracketUnderMouse.Point2 = new Coordinates(rect.HorizontalCenter, BracketUnderMouse.Point1.Y);
                                double x = Math.Sqrt(Math.Pow(BracketUnderMouse.Point2.Y - BracketUnderMouse.Point1.Y, 2) + Math.Pow(BracketUnderMouse.Point2.X - BracketUnderMouse.Point1.X, 2));
                                BracketUnderMouse.Text = $"{x:0.0000}";
                            }
                        }
                        else
                        if (Control.ModifierKeys == Keys.Shift)
                        {
                            if (CoordBracketPoints == "point1")
                            {
                                BracketUnderMouse.Point1 = new Coordinates(BracketUnderMouse.Point2.X, rect.VerticalCenter);
                                double x = Math.Sqrt(Math.Pow(BracketUnderMouse.Point2.Y - BracketUnderMouse.Point1.Y, 2) + Math.Pow(BracketUnderMouse.Point2.X - BracketUnderMouse.Point1.X, 2));
                                BracketUnderMouse.Text = $"{x:0.0000}";
                            }
                            if (CoordBracketPoints == "point2")
                            {
                                BracketUnderMouse.Point2 = new Coordinates(BracketUnderMouse.Point1.X, rect.VerticalCenter);
                                double x = Math.Sqrt(Math.Pow(BracketUnderMouse.Point2.Y - BracketUnderMouse.Point1.Y, 2) + Math.Pow(BracketUnderMouse.Point2.X - BracketUnderMouse.Point1.X, 2));
                                BracketUnderMouse.Text = $"{x:0.0000}";
                            }
                        }
                        else
                        {
                            if (CoordBracketPoints == "point1")
                            {
                                BracketUnderMouse.Point1 = new Coordinates(rect.HorizontalCenter, rect.VerticalCenter);
                                double x = Math.Sqrt(Math.Pow(BracketUnderMouse.Point2.Y - BracketUnderMouse.Point1.Y, 2) + Math.Pow(BracketUnderMouse.Point2.X - BracketUnderMouse.Point1.X, 2));
                                BracketUnderMouse.Text = $"{x:0.0000}";
                            }
                            if (CoordBracketPoints == "point2")
                            {
                                BracketUnderMouse.Point2 = new Coordinates(rect.HorizontalCenter, rect.VerticalCenter);
                                double x = Math.Sqrt(Math.Pow(BracketUnderMouse.Point2.Y - BracketUnderMouse.Point1.Y, 2) + Math.Pow(BracketUnderMouse.Point2.X - BracketUnderMouse.Point1.X, 2));
                                BracketUnderMouse.Text = $"{x:0.0000}";
                            }
                        }


                        Plot.Refresh();
                    }
                    #endregion
                }

                if (mouseMode == MouseMode.Default)// && mmRuler.Checked)
                {
                    #region --Линейка--
                    if (bracket != null && e.Button != MouseButtons.Left)
                    {
                        if (Control.ModifierKeys == Keys.Control)
                        {
                            Coordinates c = Plot.Plot.GetCoordinates(e.X, e.Y);
                            c.Y = bracket.Point1.Y;
                            bracket.Point2 = c;
                            bracket.Text = $"{(bracket.Point2.X - bracket.Point1.X):0.0000}";
                        }
                        else
                        if (Control.ModifierKeys == Keys.Shift)
                        {
                            Coordinates c = Plot.Plot.GetCoordinates(e.X, e.Y);
                            c.X = bracket.Point1.X;
                            bracket.Point2 = c;
                            bracket.Text = $"{(bracket.Point2.Y - bracket.Point1.Y):0.0000}";
                        }
                        else
                        {
                            Coordinates c = Plot.Plot.GetCoordinates(e.X, e.Y);
                            bracket.Point2 = c;
                            double x = Math.Sqrt(Math.Pow(bracket.Point2.Y - bracket.Point1.Y, 2) + Math.Pow(bracket.Point2.X - bracket.Point1.X, 2));
                            bracket.Text = $"{x:0.0000}";
                        }


                        Plot.Refresh();
                    }
                    #endregion

                }
            }
        }

        private void Plot_MouseUp(object sender, MouseEventArgs e)
        {
            if (mouseMode == MouseMode.Point)
            {
                PlottableBeingDragged = null;
                MarkerBeingDragged = null;
                TextBeingDragged = null;
                SignalSelected = null;
                SpanBeingDragged = null;
                TooltipBeingDragged = null;
                BracketUnderMouse = null;
                // update the plot
                Plot.UserInputProcessor.Enable();
                Plot.Refresh();
            }
        }

        /// <summary>
        /// Режим мыши "Курсор" (стандартный)
        /// </summary>
        public Plot DefaultMode()
        {
            Plot.UserInputProcessor.IsEnabled = true;
            Plot.UserInputProcessor.UserActionResponses.Clear();

            var panButton = StandardMouseButtons.Right;
            var panResponse = new ScottPlot.Interactivity.UserActionResponses.MouseDragPan(panButton);
            Plot.UserInputProcessor.UserActionResponses.Add(panResponse);

            var zoomButton = StandardMouseButtons.Left;
            var zoomResponse = new ScottPlot.Interactivity.UserActionResponses.MouseDragZoomRectangle(zoomButton);
            Plot.UserInputProcessor.UserActionResponses.Add(zoomResponse);

            var zoomButton1 = StandardMouseButtons.Left;
            Action<ScottPlot.IPlotControl, ScottPlot.Pixel> autoscaleAction = (Plot1, pixel) =>
            {
                if(ActualPlot != null) ActualPlot.Axes.AutoScale();

                //Plot1.Plot.Axes.AutoScale();
                Plot1.Refresh();
            };
            var zoomResponse1 = new ScottPlot.Interactivity.UserActionResponses.DoubleClickResponse(zoomButton1, autoscaleAction);
            Plot.UserInputProcessor.UserActionResponses.Add(zoomResponse1);

            var zoomButton2 = StandardMouseButtons.Wheel;
            var zoomResponse2 = new ScottPlot.Interactivity.UserActionResponses.MouseWheelZoom(horizontalLockKey: new Key(), verticalLockKey: new Key());
            Plot.UserInputProcessor.UserActionResponses.Add(zoomResponse2);

            mouseMode = MouseMode.Default;
            return Plot.Plot;
        }


        /// <summary>
        /// Режим перекрестия
        /// </summary>
        private void CrosshairMode()
        {
            foreach (Plot p in Plot.Multiplot.GetPlots())
            {
                if (mmCrosshair.Checked)
                {
                    if (p.GetPlottables<Crosshair>().Count() == 0)
                    {
                        Crosshair c = new Crosshair()
                        {
                            LineColor = ScottPlot.Color.FromColor(Properties.Settings.Default.CrossLineColor),
                            EnableAutoscale = true,
                            LineWidth = Properties.Settings.Default.CrossLineWidth,
                            LinePattern = GetLinePattern(Properties.Settings.Default.CrossLineStyle)
                        };

                        c.HorizontalLine.LabelFontColor = ScottPlot.Color.FromColor(Properties.Settings.Default.CrossTextColor);
                        c.HorizontalLine.LabelBackgroundColor = ScottPlot.Color.FromColor(Properties.Settings.Default.CrossTextBackground);
                        c.HorizontalLine.LabelFontSize = Properties.Settings.Default.CrossTextSize;
                        c.HorizontalLine.LabelFontName = Properties.Settings.Default.CrossTextFont;

                        c.VerticalLine.LabelFontColor = ScottPlot.Color.FromColor(Properties.Settings.Default.CrossTextColor);
                        c.VerticalLine.LabelBackgroundColor = ScottPlot.Color.FromColor(Properties.Settings.Default.CrossTextBackground);
                        c.VerticalLine.LabelFontSize = Properties.Settings.Default.CrossTextSize;
                        c.VerticalLine.LabelFontName = Properties.Settings.Default.CrossTextFont;

                        p.PlottableList.Add(c);
                        //Plot.Plot.Axes.AutoScale();

                        Annotation x = p.Add.Annotation("", Alignment.LowerLeft);
                        x.IsVisible = false;
                        p.MoveToTop(x);

                        SetInfo("Включен режим 'Перекрестия':" +
                        "\n\tДля полчения точечной информации нажмите ЛКМ на график" +
                        "\n\tДля перемещения перекрестия используйте клавиши 4 и 6 на цифровой панеле клавиатуры(NumPad)" +
                        "\n\tДля установки маркера используйте клавишу 5 на цифровой панеле клавиатуры(NumPad)" +
                        "\n\tДля получения информации по всем видимым графикам используйте клавишу 8 на цифровой панеле клавиатуры(NumPad)\n");
                    }
                }
                else
                {
                    if (p.GetPlottables<Crosshair>().Count() == 1)
                    {
                        try
                        {
                            p.PlottableList.Remove(p.GetPlottables<Crosshair>().Reverse().First());
                            p.PlottableList.Remove(p.GetPlottables<Annotation>().Reverse().First());
                            p.PlottableList.Remove(p.GetPlottables<MarkerText>().Where(q => q.SpecTag == "Crosshair").Reverse().First());
                            isCrossFix = false;
                        }
                        catch (Exception ex) { }
                    }
                }
            }

            Plot.Refresh();
        }
        /// <summary>
        /// Режим линейки
        /// </summary>
        private void RulerMode()
        {
            if (mmRuler.Checked)
            {
                if (ActualPlot.GetPlottables<Bracket>().Count() == 0)
                {
                    /*Bracket c = new Bracket()
                    {
                        LineStyle = Properties.Settings.Default.BrackerLineStyle,


                    };



                    ActualPlot.PlottableList.Add(c);
                    ActualPlot.Axes.AutoScale();*/
                }
            }
            else
            {
                /*if (ActualPlot.GetPlottables<Bracket>().Count() == 1)
                {
                    ActualPlot.PlottableList.Remove(ActualPlot.GetPlottables<Bracket>().First());
                }*/
            }

            Plot.Refresh();
        }
        /// <summary>
        /// Режим мыши "Маркер" (установка точки по умолчанию)
        /// </summary>
        void PointMode()
        {
            Plot.UserInputProcessor.IsEnabled = true;
            Plot.UserInputProcessor.UserActionResponses.Clear();

            var panButton = StandardMouseButtons.Right;
            var panResponse = new ScottPlot.Interactivity.UserActionResponses.MouseDragPan(panButton);
            Plot.UserInputProcessor.UserActionResponses.Add(panResponse);

            var zoomButton2 = StandardMouseButtons.Wheel;
            var zoomResponse2 = new ScottPlot.Interactivity.UserActionResponses.MouseWheelZoom(horizontalLockKey: new Key(), verticalLockKey: new Key());
            Plot.UserInputProcessor.UserActionResponses.Add(zoomResponse2);

            /*var zoomButton = StandardMouseButtons.Left;
            var zoomResponse = new ScottPlot.Interactivity.UserActionResponses.MouseDragZoomRectangle(zoomButton);
            Plot.UserInputProcessor.UserActionResponses.Add(zoomResponse);*/

            var zoomButton1 = StandardMouseButtons.Left;
            Action<ScottPlot.IPlotControl, ScottPlot.Pixel> autoscaleAction = (Plot, pixel) =>
            {
                double[] x = { 0, 1, 2, 3, 4 };
                double[] y = { 2, 4, 6, 8, 10 };

                SignalXY s = ActualPlot.Add.SignalXY(x, y, ScottPlot.Color.FromColor(System.Drawing.Color.Green));
                s.LineWidth = 3;
                s.Label = "QWE";
                s.LegendText = "@#!";
                s.MarkerShape = MarkerShape.HashTag;
                /*
                                RandomDataGenerator randomData = new RandomDataGenerator(10);
                                Plot.Plot.Add.Signal(randomData.RandomWalk(1500000), 1, Colors.Red);
                                Plot.Plot.Add.Signal(randomData.RandomWalk(1500000), 1, Colors.Blue);
                                Plot.Plot.Add.Signal(randomData.RandomWalk(1500000), 1, Colors.Green);
                                Plot.Plot.Add.Signal(randomData.RandomWalk(1500000), 1, Colors.Pink);*/

                Plot.Refresh();


            };
            var zoomResponse1 = new ScottPlot.Interactivity.UserActionResponses.SingleClickResponse(zoomButton1, autoscaleAction);
            Plot.UserInputProcessor.UserActionResponses.Add(zoomResponse1);
        }

        void CountMode()
        {
            Plot.UserInputProcessor.IsEnabled = true;
            Plot.UserInputProcessor.UserActionResponses.Clear();

            var panButton = StandardMouseButtons.Right;
            var panResponse = new ScottPlot.Interactivity.UserActionResponses.MouseDragPan(panButton);
            Plot.UserInputProcessor.UserActionResponses.Add(panResponse);

            var zoomButton = StandardMouseButtons.Left;
            var zoomResponse = new ScottPlot.Interactivity.UserActionResponses.MouseDragZoomRectangle(zoomButton);
            Plot.UserInputProcessor.UserActionResponses.Add(zoomResponse);

            var zoomButton1 = StandardMouseButtons.Left;
            Action<ScottPlot.IPlotControl, ScottPlot.Pixel> autoscaleAction = (Plot, pixel) =>
            {

                Plot.Refresh();
            };
            var zoomResponse1 = new ScottPlot.Interactivity.UserActionResponses.DoubleClickResponse(zoomButton1, autoscaleAction);
            Plot.UserInputProcessor.UserActionResponses.Add(zoomResponse1);

            var zoomButton2 = StandardMouseButtons.Wheel;
            var zoomResponse2 = new ScottPlot.Interactivity.UserActionResponses.MouseWheelZoom(horizontalLockKey: new Key(), verticalLockKey: new Key());
            Plot.UserInputProcessor.UserActionResponses.Add(zoomResponse2);
        }

        void CoordinateMode(TabText tab)
        {
            var zoomButton1 = StandardMouseButtons.Left;
            Action<ScottPlot.IPlotControl, ScottPlot.Pixel> autoscaleAction = (Plot, pixel) =>
            {
                tab.tbX.Text = ActualPlot.GetCoordinates(pixel).X.ToString();
                tab.tbY.Text = ActualPlot.GetCoordinates(pixel).Y.ToString();
                Plot.Refresh();
            };
            var zoomResponse1 = new ScottPlot.Interactivity.UserActionResponses.SingleClickResponse(zoomButton1, autoscaleAction);
            Plot.UserInputProcessor.UserActionResponses.Add(zoomResponse1);
        }

        void CoordinateMode(TabMarker tab)
        {
            var zoomButton1 = StandardMouseButtons.Left;
            Action<ScottPlot.IPlotControl, ScottPlot.Pixel> autoscaleAction = (Plot, pixel) =>
            {
                if (string.IsNullOrEmpty(tab.GraphName))
                {
                    tab.tbX.Text = ActualPlot.GetCoordinates(pixel).X.ToString();
                    tab.tbY.Text = ActualPlot.GetCoordinates(pixel).Y.ToString();
                    Plot.Refresh();
                }
            };
            var zoomResponse1 = new ScottPlot.Interactivity.UserActionResponses.SingleClickResponse(zoomButton1, autoscaleAction);
            Plot.UserInputProcessor.UserActionResponses.Add(zoomResponse1);
        }
               
        void CoordinateMode(TabLine tab)
        {
            var zoomButton1 = StandardMouseButtons.Left;
            Action<ScottPlot.IPlotControl, ScottPlot.Pixel> autoscaleAction = (Plot, pixel) =>
            {
                //if (tab.cbLineType.SelectedItem != null)
                {
                    string lineType = tab.rbHorLine.Checked ? "Горизонтальная" : "Вертикальная";
                    switch (lineType)
                    {
                        case "Горизонтальная":
                            tab.tbX.Text = ActualPlot.GetCoordinates(pixel).Y.ToString();// Plot.Plot.GetCoordinates(pixel).Y.ToString();
                            break;
                        case "Вертикальная":
                            tab.tbX.Text = ActualPlot.GetCoordinates(pixel).X.ToString();
                            break;
                        default: break;
                    }
                    Plot.Refresh();
                }
            };
            var zoomResponse1 = new ScottPlot.Interactivity.UserActionResponses.SingleClickResponse(zoomButton1, autoscaleAction);
            Plot.UserInputProcessor.UserActionResponses.Add(zoomResponse1);
        }

        void CoordinateMode(TabSpan tab)
        {
            var zoomButton1 = StandardMouseButtons.Left;
            Action<ScottPlot.IPlotControl, ScottPlot.Pixel> autoscaleAction = (Plot, pixel) =>
            {
                //if (tab.cbLineType.SelectedItem != null)
                {
                    string lineType = tab.rbHorLine.Checked ? "Горизонтальный" : "Вертикальный";
                    switch (lineType)
                    {
                        case "Горизонтальная":
                            tab.tbX1.Text = ActualPlot.GetCoordinates(pixel).Y.ToString();// Plot.Plot.GetCoordinates(pixel).Y.ToString();
                            break;
                        case "Вертикальная":
                            tab.tbX2.Text = ActualPlot.GetCoordinates(pixel).X.ToString();
                            break;
                        default: break;
                    }
                    Plot.Refresh();
                }
            };
            var zoomResponse1 = new ScottPlot.Interactivity.UserActionResponses.SingleClickResponse(zoomButton1, autoscaleAction);
            Plot.UserInputProcessor.UserActionResponses.Add(zoomResponse1);
        }

        void CoordinateMode(TabTooltip tab)
        {
            var zoomButton1 = StandardMouseButtons.Left;
            Action<ScottPlot.IPlotControl, ScottPlot.Pixel> autoscaleAction = (Plot, pixel) =>
            {
                tab.tbToolX.Text = ActualPlot.GetCoordinates(pixel).X.ToString();
                tab.tbToolY.Text = ActualPlot.GetCoordinates(pixel).Y.ToString();
                Plot.Refresh();
            };
            var zoomResponse1 = new ScottPlot.Interactivity.UserActionResponses.SingleClickResponse(zoomButton1, autoscaleAction);
            Plot.UserInputProcessor.UserActionResponses.Add(zoomResponse1);
        }

        void CoordinateMode(TabBracket tab)
        {
            var zoomButton1 = StandardMouseButtons.Left;
            Action<ScottPlot.IPlotControl, ScottPlot.Pixel> autoscaleAction = (Plot, pixel) =>
            {
                tab.tbX1.Text = ActualPlot.GetCoordinates(pixel).X.ToString();
                tab.tbY1.Text = ActualPlot.GetCoordinates(pixel).Y.ToString();
                Plot.Refresh();
            };
            var zoomResponse1 = new ScottPlot.Interactivity.UserActionResponses.SingleClickResponse(zoomButton1, autoscaleAction);
            Plot.UserInputProcessor.UserActionResponses.Add(zoomResponse1);
        }

        #region --Получение объектов под мышью--

        /// <summary>
        /// Получение линии под мышью
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        private AxisLine GetLineUnderMouse(float x, float y)
        {
            CoordinateRect rect = ActualPlot.GetCoordinateRect(x, y, radius: 10);

            foreach (AxisLine axLine in ActualPlot.GetPlottables<AxisLine>().Reverse())
            {
                if (axLine.IsUnderMouse(rect))
                {
                    markerUnderMouse = null;
                    textUnderMouse = null;
                    bracket = null;
                    spanUnderMouse = null;
                    tooltipUnderMouse = null;
                    return axLine;
                }
            }

            return null;
        }

        /// <summary>
        /// Получение маркера под мышью
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        private MarkerText GetMarkerUnderMouse(float x, float y)
        {
            CoordinateRect rect = ActualPlot.GetCoordinateRect(x, y, radius: 5);//ActualPlot.GetCoordinates(x, y);//

            foreach (MarkerText marker in ActualPlot.GetPlottables<MarkerText>().Reverse())
            {
                if (marker.X >= rect.Left && marker.X <= rect.Right)
                {
                    lineUnderMouse = null;
                    if(textUnderMouse!= null&&textUnderMouse.GetType().Name == "MText") textUnderMouse = null;
                    bracket = null;
                    spanUnderMouse = null;
                    tooltipUnderMouse = null;

                    return marker;
                }
            }

            return null;
        }
               
        /// <summary>
        /// Получение диапазона под мышью
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        private AxisSpanUnderMouse GetSpanUnderMouse(float x, float y)
        {
            CoordinateRect rect = ActualPlot.GetCoordinateRect(x, y, radius: 5);

            foreach (AxisSpan span in ActualPlot.GetPlottables<AxisSpan>().Reverse())
            {
                AxisSpanUnderMouse spanUnderMouse = span.UnderMouse(rect);

                if (spanUnderMouse != null)
                {
                    lineUnderMouse = null;
                    textUnderMouse = null;
                    markerUnderMouse = null;
                    tooltipUnderMouse = null;
                    return spanUnderMouse;
                }
            }

            return null;
        }

        /// <summary>
        /// Получение текста под мышью
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        private Text GetTextUnderMouse(float x, float y)
        {
            CoordinateRect rect = ActualPlot.GetCoordinateRect(x, y, radius: 5);

            foreach (Text text in ActualPlot.GetPlottables<Text>().Reverse())
            {
                if (text.Location.X >= rect.Left && text.Location.X <= rect.Right)
                {
                    if(text.GetType().Name == "Text") markerUnderMouse = null;
                    lineUnderMouse = null;
                    spanUnderMouse = null;
                    tooltipUnderMouse = null;
                    return text;
                }
            }

            return null;
        }
        /// <summary>
        /// Получение сигнала под мышью
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        private (ScottSeries signalXY, ScottPlot.DataPoint point) GetSignalUnderMouse(Plot p, float x, float y)
        {
            if (p != null)
            {
                CoordinateRect rect = p.GetCoordinateRect(x, y, radius: 5);
                Pixel mouse = new Pixel(x, y);

                foreach (ScottSeries signal in p.GetPlottables<ScottSeries>().Reverse())
                {
                    if (signal.Axes.XAxis != null && signal.IsVisible)
                    {
                        Coordinates mouseLocation = signal.Axes.GetCoordinates(mouse);
                        ScottPlot.DataPoint nearest = signal.GetNearest(mouseLocation, p.LastRender);

                        if (nearest.IsReal)
                        {
                            return (signal, nearest);
                        }
                    }
                }
            }
            return (null, ScottPlot.DataPoint.None);
        }

        /// <summary>
        /// Получение текста под мышью
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        private (Tooltip tooltip, string coord) GetTooltipUnderMouse(float x, float y)
        {
            CoordinateRect rect = ActualPlot.GetCoordinateRect(x, y, radius: 10);

            foreach (Tooltip text in ActualPlot.GetPlottables<Tooltip>().Reverse())
            {
                if (text.LabelLocation.X >= rect.Left && text.LabelLocation.X <= rect.Right &&
                    (text.LabelLocation.Y >= rect.Bottom && text.LabelLocation.Y <= rect.Top))
                {
                    markerUnderMouse = null;
                    lineUnderMouse = null;
                    spanUnderMouse = null;
                    textUnderMouse = null;
                    bracket = null;

                    return (text, "label");
                }

                if (text.TipLocation.X >= rect.Left && text.TipLocation.X <= rect.Right &&
                    (text.TipLocation.Y >= rect.Bottom && text.TipLocation.Y <= rect.Top))
                {
                    markerUnderMouse = null;
                    lineUnderMouse = null;
                    spanUnderMouse = null;
                    textUnderMouse = null;
                    bracket = null;
                    return (text, "tool");
                }
            }

            return (null, "");
        }

        /// <summary>
        /// Получение линейки под мышью
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        private (Bracket tooltip, string coord) GetBracketUnderMouse(float x, float y)
        {
            CoordinateRect rect = ActualPlot.GetCoordinateRect(x, y, radius: 10);

            foreach (Bracket bracket in ActualPlot.GetPlottables<Bracket>().Reverse())
            {
                if (bracket.Point1.X >= rect.Left && bracket.Point1.X <= rect.Right &&
                    (bracket.Point1.Y >= rect.Bottom && bracket.Point1.Y <= rect.Top))
                {
                    markerUnderMouse = null;
                    lineUnderMouse = null;
                    spanUnderMouse = null;
                    textUnderMouse = null;
                    this.bracket = null;

                    return (bracket, "point1");
                }

                if (bracket.Point2.X >= rect.Left && bracket.Point2.X <= rect.Right &&
                    (bracket.Point2.Y >= rect.Bottom && bracket.Point2.Y <= rect.Top))
                {
                    markerUnderMouse = null;
                    lineUnderMouse = null;
                    spanUnderMouse = null;
                    textUnderMouse = null;
                    this.bracket = null;
                    return (bracket, "point2");
                }

                //if(rect.XRange)
            }

            return (null, "");
        }

        #endregion

        private void mmCursor_Click(object sender, EventArgs e)
        {
            KryptonRibbonGroupButton b = sender as KryptonRibbonGroupButton;

            switch (b.Tag.ToString())
            {
                case "Cursor":
                    mmSelectObject.Checked = false;
                    mmRuler.Enabled = true;
                    ChangeMode();
                    if (!mmCursor.Checked)
                        mmCursor.Checked = true;

                    Cursor = Cursors.Default;

                    pbMouseIndicator.Image = Properties.Resources.cursor_32px;
                    SetInfo("Включен режим 'Курсор'\n\tДля установки маркера зажмите Shift и нажмите ЛКМ\n\tДля установки маркера по координатам графика зажмите Ctrl и нажмите ЛКМ");
                    break;

                case "Select":
                    mmCursor.Checked = false;
                    mmRuler.Checked = false;
                    mmRuler.Enabled = false;
                    ChangeMode();
                    if (!mmSelectObject.Checked)
                        mmSelectObject.Checked = true;

                    Cursor = Cursors.Hand;

                    pbMouseIndicator.Image = Properties.Resources.invert_files_selection_32px;
                    SetInfo("Включен режим 'Выбор'\n\tДля перемещения маркеров и линий используйте ЛКМ" +
                        "\n\tДля перемещения графиков по оси X используйте Ctrl + ЛКМ" +
                        "\n\tДля перемещения графиков по оси Y используйте Shift + ЛКМ" +
                        "\n\tДля открытия параметров нажмите ПКМ\n\tДля удаления выберите объект и нажмите 'Delete'\n");
                    break;

                case "Crosshair":
                    CrosshairMode();
                    SetInfo("Включен режим 'Перекрестия'\n\tДля получения точных значений точки по оси X и Y наведите курсор на точку графика" +
                        "\n\tДля установки фиксированнго перекрестия наведите курсор на точку графика и нажмите ЛКМ" +
                        "\n\t\tДля перемещения курсора используйте клавиши NumPad4 и NumPad6 на цифровой части клавиатуры" +
                        "\n\t\tДля установки маркера по точке нажмите клавишу NumPad5"+"" +
                        "\n\t\tДля получения данных по осям всех отображенных графиков нажмите клавишу NumPad8\n");
                    break;

                case "Ruler":
                    if (mmRuler.Checked)
                    {
                        mmSelectObject.Checked = false;
                        mmSelectObject.Enabled = false;
                        mmCursor.Checked = true;

                        TabBracket tab = new TabBracket(this, Plot);
                        AddBrackesTab(tab, null);

                    }
                    else
                    {
                        mmSelectObject.Enabled = true;
                        /*foreach (Bracket br in ActualPlot.GetPlottables<Bracket>().Reverse())
                        {
                            ActualPlot.PlottableList.Remove(br);
                        }
                        Plot.Refresh();*/
                    }
                    break;
            }
        }


        #endregion

        #region --Открытие дополнительных вкладок--
        /// <summary>
        /// Вкладка маркера
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void kryptonRibbonGroupButton38_Click(object sender, EventArgs e)
        {
            AddMarkerTab(new TabMarker(this, Plot), null);
            SetInfo("Настройка нового маркера. Для получения координат нажмите ЛКМ в области графиков");
        }

        private void AddMarkerTab(TabMarker _tab, MarkerText _marker)
        {
            //if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabMarker").Count() == 0)
            {
                TabMarker tab = _tab;
                {
                    if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabMarker").Count() == 1)
                        MainMenu.RibbonTabs.Remove(MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabMarker").First());

                    if (_marker != null && !string.IsNullOrEmpty(_marker.GraphName))
                    {
                        tab.tbX.ReadOnly = true;
                        tab.tbY.ReadOnly = true;
                    }
                    else
                    {
                        tab.tbX.ReadOnly = false;
                        tab.tbY.ReadOnly = false;
                    }

                    MainMenu.RibbonTabs.Add(tab);
                    MainMenu.SelectedTab = tab;
                    CoordinateMode(tab);

                    tab.ggMarkerType.SelectedIndexChanged += (sender1, e1) =>
                    {
                        tab.ggMarkerType.ImageLarge = tab.imagesAlignment.Images[tab.ggMarkerType.SelectedIndex];
                    };

                    if (_marker == null) { tab.ggMarkerType.SelectedIndex = 0; tab.Text += "(новый)";
                        tab.cbMarkerSize.SelectedItem = 6;
                        tab.cbMarkerLineW.SelectedItem = 2;
                        tab.ggMarkerType.DropMinItemWidth = 2;
                    }

                    tab.bGetCoord.Click += (sender1, e1) =>
                    {
                        // mouseMode = MouseMode.Coordinates;
                        //CoordinateMode(tab);
                    };
                    tab.bCancel.Click += (sender1, e1) => { MainMenu.RibbonTabs.Remove(tab); MainMenu.SelectedTab = MainMenu.RibbonTabs["Инструменты"]; };
                    tab.bAccept.Click += (sender1, e1) =>
                    {
                        try
                        {
                            if (_marker == null)
                            {
                                //MarkerShape shape = ((MarkerItem)(((MarkerComboBox)tab.comboBox.CustomControl).ComboBox.SelectedItem)).Style;

                                MarkerShape shape = (MarkerShape)(tab.ggMarkerType.SelectedIndex + 1);

                                double c = 0;
                                string[] ss = tab.tbY.Text.Split(' ');

                                if (ss.Length == 1)
                                    c = double.Parse(ss[0]);
                                else if (ss.Length == 2)
                                    c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60;
                                else if (ss.Length == 3)
                                    c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60 + double.Parse(ss[2]) / 3600;
                                else c = 0;

                                MarkerText marker = new MarkerText(Convert.ToDouble(tab.tbX.Text), c);
                                marker.MarkerShape = shape;
                                marker.Tag1 = tab.ggMarkerType.SelectedIndex;
                                marker.MarkerSize = Convert.ToSingle(tab.cbMarkerSize.SelectedItem);
                                marker.MarkerFillColor = ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor);


                                // text = Plot.Plot.Add.Text(tab.tbText.Text, Convert.ToDouble(tab.tbX.Text), Convert.ToDouble(tab.tbY.Text));
                                marker.MarkerLineColor = ScottPlot.Color.FromColor(tab.bColorLine.SelectedColor);
                                marker.MarkerLineWidth = Convert.ToSingle(tab.cbMarkerLineW.SelectedItem);
                                marker.MarkerName = tab.tbText.Text;
                                marker.text = new MText(marker);
                                
                                if (tab.cbVisibleCoord.Checked)
                                {
                                    marker.text.LabelText = marker.text.Text + marker.text.CoordText;
                                    marker.text.LabelOffsetY = marker.MarkerSize / 2 + 30;
                                }
                                else
                                {
                                    marker.text.LabelText = marker.text.Text;
                                    marker.text.LabelOffsetY = marker.MarkerSize / 2 + 12;
                                }



                                marker.isVisibleCoord = tab.cbVisibleCoord.Checked;
                                marker.text.LabelFontSize = (int)tab.cbFontSize.SelectedItem;
                                ActualPlot.PlottableList.Add(marker);
                                marker.SetText(ActualPlot);
                            }
                            /* else
                             {
                                 //MarkerShape shape = ((MarkerItem)(((MarkerComboBox)tab.comboBox.CustomControl).ComboBox.SelectedItem)).Style;
                                 MarkerShape shape = (MarkerShape)(tab.ggMarkerType.SelectedIndex + 1);
                                 _marker.X = Convert.ToDouble(tab.tbX.Text);
                                 _marker.Y = Convert.ToDouble(tab.tbY.Text);
                                 _marker.MarkerShape = shape;
                                 _marker.Tag1 = tab.ggMarkerType.SelectedIndex;
                                 _marker.MarkerSize = Convert.ToSingle(tab.cbMarkerSize.SelectedItem);
                                 _marker.MarkerFillColor = ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor);
                                 // text = Plot.Plot.Add.Text(tab.tbText.Text, Convert.ToDouble(tab.tbX.Text), Convert.ToDouble(tab.tbY.Text));
                                 _marker.MarkerLineColor = ScottPlot.Color.FromColor(tab.bColorLine.SelectedColor);
                                 _marker.MarkerLineWidth = Convert.ToSingle(tab.cbMarkerLineW.SelectedItem);
                                 _marker.MarkerName = tab.tbText.Text;
                             }*/

                            Plot.Refresh();
                            //MainMenu.RibbonTabs.Remove(tab);
                        }
                        catch (Exception ex) { MessageBox.Show("Ошибка при добавлении текста:" + ex.ToString()); }
                    };


                }
            }
            /* else
                 MainMenu.SelectedTab = MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabMarker").First();*/
        }

        /// <summary>
        /// Вкладка текста
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void kryptonRibbonGroupButton39_Click(object sender, EventArgs e)
        {
            AddTextTab(new TabText(this, Plot), null);
            SetInfo("Настройка нового текста. Для получения координат нажмите ЛКМ в области графиков");
        }

        private void AddTextTab(TabText _tab, Text _text)
        {
            //if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabText").Count() == 0)
            {
                TabText tab = _tab;
                {
                    if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabText").Count() == 1)
                        MainMenu.RibbonTabs.Remove(MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabText").First());
                    MainMenu.RibbonTabs.Add(tab);
                    MainMenu.SelectedTab = tab;
                    CoordinateMode(tab);

                    if (_text == null)
                    {
                        tab.Text += "(новый)";
                    }
                    tab.bGetCoord.Click += (sender1, e1) =>
                {
                        // mouseMode = MouseMode.Coordinates;
                        //if(tab.bGetCoord.Checked)


                    };
                    tab.bCancel.Click += (sender1, e1) => { MainMenu.RibbonTabs.Remove(tab); MainMenu.SelectedTab = MainMenu.RibbonTabs["Инструменты"]; };
                    tab.bAccept.Click += (sender1, e1) =>
                    {
                        try
                        {
                            if (_text == null)
                            {
                                Text text = ActualPlot.Add.Text(tab.tbText.Text, Convert.ToDouble(tab.tbX.Text), Convert.ToDouble(tab.tbY.Text));

                                text.LabelBold = tab.bColorBold.Checked;
                                text.LabelItalic = tab.bColorItalic.Checked;

                                //text.LabelFontName = tab.cbFont.SelectedText;
                                text.LabelFontSize = Convert.ToSingle(tab.cbFontSize.SelectedItem);
                                text.LabelFontColor = ScottPlot.Color.FromColor(tab.bColorText.SelectedColor);
                                text.Alignment = Alignment.MiddleCenter;
                                text.LabelBackgroundColor = ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor);
                                text.LabelBorderColor = ScottPlot.Color.FromColor(tab.bBorderColor.SelectedColor);
                                text.LabelBorderWidth = Convert.ToSingle(tab.cbBorderWidth.SelectedItem);
                                text.LabelBorderRadius = Convert.ToSingle(tab.cbBorderRadius.SelectedItem);
                                text.LabelPadding = 5;
                            }
                            /* else
                             {
                                 text.LabelBold = tab.bColorBold.Checked;
                                 text.LabelItalic = tab.bColorItalic.Checked;

                                 //text.LabelFontName = tab.cbFont.SelectedText;
                                 text.LabelFontSize = Convert.ToSingle(tab.cbFontSize.SelectedItem);
                                 text.LabelFontColor = ScottPlot.Color.FromColor(tab.bColorText.SelectedColor);
                                 text.LabelBackgroundColor = ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor);
                                 text.LabelBorderColor = ScottPlot.Color.FromColor(tab.bBorderColor.SelectedColor);
                                 text.LabelBorderWidth = Convert.ToSingle(tab.cbBorderWidth.SelectedItem);
                                 text.LabelBorderRadius = Convert.ToSingle(tab.cbBorderRadius.SelectedItem);
                                 text.LabelText = tab.tbText.Text;

                             }*/

                            Plot.Refresh();
                            //MainMenu.RibbonTabs.Remove(tab);
                        }
                        catch (Exception ex) { MessageBox.Show("Ошибка при добавлении текста:" + ex.ToString()); }
                    };

                }
            }
            // else
            //     MainMenu.SelectedTab = MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabText").First();
        }

        /// <summary>
        /// Вкладка линии
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void kryptonRibbonGroupButton40_Click(object sender, EventArgs e)
        {
            AddLineTab(new TabLine(this, Plot), null);
            SetInfo("Настройка новой линии. Для получения координат нажмите ЛКМ в области графиков");
        }

        private void AddLineTab(TabLine _tab, AxisLine _line)
        {
            //if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabLine").Count() == 0)
            {
                TabLine tab = _tab;
                {
                    if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabLine").Count() == 1)
                        MainMenu.RibbonTabs.Remove(MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabLine").First());
                    MainMenu.RibbonTabs.Add(tab);
                    MainMenu.SelectedTab = tab;
                    CoordinateMode(tab);

                    if (_line == null)
                    {
                        tab.Text += "(новый)";
                    }

                    tab.bGetCoord.Click += (sender1, e1) =>
                    {
                        // mouseMode = MouseMode.Coordinates;
                        //CoordinateMode(tab);
                    };
                    tab.bCancel.Click += (sender1, e1) => { MainMenu.RibbonTabs.Remove(tab); MainMenu.SelectedTab = MainMenu.RibbonTabs["Инструменты"]; };
                    tab.bAccept.Click += (sender1, e1) =>
                    {
                        try
                        {
                            LinePattern pat = new LinePattern();
                            switch (tab.cbLinePattern.SelectedItem.ToString())
                            {
                                case "Solid":
                                    pat = LinePattern.Solid;
                                    break;

                                case "Dashed":
                                    pat = LinePattern.Dashed;
                                    break;

                                case "Dotted":
                                    pat = LinePattern.Dotted;
                                    break;

                                case "DenselyDashed":
                                    pat = LinePattern.DenselyDashed;
                                    break;

                            }
                            if (_line == null)
                            {
                                string lineType = tab.rbHorLine.Checked ? "Горизонтальная" : "Вертикальная";
                                switch (lineType)
                                {
                                    case "Горизонтальная":
                                        /*HorizontalLine line = Plot.Plot.Add.HorizontalLine(Convert.ToDouble(tab.tbX.Text), Convert.ToSingle(tab.cbLineWidth.SelectedItem),
                                            ScottPlot.Color.FromColor(tab.bColorLine.SelectedColor), pat);*/

                                        double c = 0;
                                        string[] ss = tab.tbX.Text.Split(' ');

                                        if (ss.Length == 1)
                                            c = double.Parse(ss[0]);
                                        else if (ss.Length == 2)
                                            c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60;
                                        else if (ss.Length == 3)
                                            c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60 + double.Parse(ss[2]) / 3600;
                                        else c = 0;

                                        HorizLine line = new HorizLine(Convert.ToDouble(c), tab.tbText.Text == "$Координата" ? $"{Convert.ToDouble(c):0.000}" : tab.tbText.Text);

                                        line.LinePattern = pat;
                                        line.LineWidth = Convert.ToSingle(tab.cbLineWidth.SelectedItem);
                                        line.LineColor = ScottPlot.Color.FromColor(tab.bColorLine.SelectedColor);
                                        //line.LabelAlignment = Alignment.MiddleLeft;

                                        line.LabelFontSize = (int)tab.cbFontSize.SelectedItem;
                                        //line.LabelFontName = tab.cbFont.SelectedItem.ToString();
                                        line.LabelBold = tab.bColorBold.Checked;
                                        line.LabelItalic = tab.bColorItalic.Checked;
                                        line.LabelFontColor = ScottPlot.Color.FromColor(tab.bColorText.SelectedColor);
                                        line.LabelBackgroundColor = ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor);

                                        if (tab.tbText.Text == "$Координата")
                                        {
                                            line.Text = $"{Convert.ToDouble(c):0.000}";
                                            line.LineTag = "Coord";
                                        }
                                        else
                                        {
                                            line.Text = tab.tbText.Text;
                                            line.LineTag = "";
                                        }

                                        if (tab.rbTextOppBottom.Checked)
                                            line.LabelOppositeAxis = false;
                                        else
                                            line.LabelOppositeAxis = true;


                                        line.LabelOffsetX = tab.tbOffX.Value;
                                        line.LabelOffsetY = tab.tbOffY.Value;
                                        line.LabelRotation = tab.tbRotateText.Value;
                                        line.IsDraggable = true;
                                        ActualPlot.Add.Plottable(line);

                                        break;
                                    case "Вертикальная":
                                        /*VerticalLine line1 = Plot.Plot.Add.VerticalLine(Convert.ToDouble(tab.tbX.Text), Convert.ToSingle(tab.cbLineWidth.SelectedItem),
                                            ScottPlot.Color.FromColor(tab.bColorLine.SelectedColor), pat);*/
                                        double c1 = 0;
                                        string[] ss1 = tab.tbX.Text.Split(' ');

                                        if (ss1.Length == 1)
                                            c1 = double.Parse(ss1[0]);
                                        else if (ss1.Length == 2)
                                            c1 = double.Parse(ss1[0]) + double.Parse(ss1[1]) / 60;
                                        else if (ss1.Length == 3)
                                            c1 = double.Parse(ss1[0]) + double.Parse(ss1[1]) / 60 + double.Parse(ss1[2]) / 3600;
                                        else c1 = 0;

                                        VertLine line1 = new VertLine(Convert.ToDouble(c1), tab.tbText.Text == "$Координата" ? $"{Convert.ToDouble(c1):0.000}" : tab.tbText.Text);

                                        line1.LinePattern = pat;
                                        line1.LineWidth = Convert.ToSingle(tab.cbLineWidth.SelectedItem);
                                        line1.LineColor = ScottPlot.Color.FromColor(tab.bColorLine.SelectedColor);

                                        line1.LabelFontSize = (int)tab.cbFontSize.SelectedItem;
                                        //line1.LabelFontName = tab.cbFont.SelectedItem.ToString();
                                        line1.LabelBold = tab.bColorBold.Checked;
                                        line1.LabelItalic = tab.bColorItalic.Checked;
                                        line1.LabelFontColor = ScottPlot.Color.FromColor(tab.bColorText.SelectedColor);

                                        if (tab.tbText.Text == "$Координата")
                                        {
                                            line1.Text = $"{Convert.ToDouble(c1):0.000}";
                                            line1.LineTag = "Coord";
                                        }
                                        else
                                        {
                                            line1.Text = tab.tbText.Text;
                                            line1.LineTag = "";
                                        }

                                        line1.LabelBackgroundColor = ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor);
                                        if (tab.rbTextOppBottom.Checked)
                                            line1.LabelOppositeAxis = false;
                                        else
                                            line1.LabelOppositeAxis = true;
                                        line1.LabelOffsetX = tab.tbOffX.Value;
                                        line1.LabelOffsetY = tab.tbOffY.Value;
                                        line1.LabelRotation = tab.tbRotateText.Value;
                                        line1.IsDraggable = true;
                                        ActualPlot.Add.Plottable(line1);
                                        break;
                                }
                            }
                            /*else
                            {                                
                                string lineType1 = tab.rbHorLine.Checked ? "Горизонтальная" : "Вертикальная";
                                switch (lineType1)
                                {
                                    case "Горизонтальная":
                                        HorizLine _line11 = _line as HorizLine;
                                        _line11.Position = Convert.ToDouble(tab.tbX.Text);
                                        _line11.LineWidth = Convert.ToSingle(tab.cbLineWidth.SelectedItem);
                                        _line11.LineColor = ScottPlot.Color.FromColor(tab.bColorLine.SelectedColor);
                                        _line11.LinePattern = pat;


                                        _line11.LabelFontSize = (int)tab.cbFontSize.SelectedItem;
                                        //_line.LabelFontName = tab.cbFont.SelectedItem.ToString();
                                        _line11.LabelBold = tab.bColorBold.Checked;
                                        _line11.LabelItalic = tab.bColorItalic.Checked;
                                        _line11.LabelFontColor = ScottPlot.Color.FromColor(tab.bColorText.SelectedColor);
                                        _line11.LabelBackgroundColor = ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor);

                                        if (tab.tbText.Text == "$Координата")
                                        {
                                            _line11.Text = $"{Convert.ToDouble(tab.tbX.Text):0.000}";
                                            _line11.LineTag = "Coord";
                                        }
                                        else
                                        {
                                            _line11.Text = tab.tbText.Text;
                                            _line11.LineTag = "";
                                        }

                                        if (tab.rbTextOppBottom.Checked)
                                            _line11.LabelOppositeAxis = false;
                                        else
                                            _line11.LabelOppositeAxis = true;
                                        _line11.LabelOffsetX = tab.tbOffX.Value;
                                        _line11.LabelOffsetY = tab.tbOffY.Value;
                                        _line11.LabelRotation = tab.tbRotateText.Value;
                                        _line11.IsDraggable = true;

                                        break;
                                    case "Вертикальная":
                                        VertLine _line1 = _line as VertLine;
                                        _line1.Position = Convert.ToDouble(tab.tbX.Text);
                                        _line1.LineWidth = Convert.ToSingle(tab.cbLineWidth.SelectedItem);
                                        _line1.LineColor = ScottPlot.Color.FromColor(tab.bColorLine.SelectedColor);
                                        _line1.LinePattern = pat;

                                        _line1.LabelFontSize = (int)tab.cbFontSize.SelectedItem;
                                        //_line.LabelFontName = tab.cbFont.SelectedItem.ToString();
                                        _line1.LabelBold = tab.bColorBold.Checked;
                                        _line1.LabelItalic = tab.bColorItalic.Checked;
                                        _line1.LabelFontColor = ScottPlot.Color.FromColor(tab.bColorText.SelectedColor);
                                        _line1.LabelBackgroundColor = ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor);

                                        if (tab.tbText.Text == "$Координата")
                                        {
                                            _line1.Text = $"{Convert.ToDouble(tab.tbX.Text):0.000}";
                                            _line1.LineTag = "Coord";
                                        }
                                        else
                                        {
                                            _line1.Text = tab.tbText.Text;
                                            _line1.LineTag = "";
                                        }

                                        if (tab.rbTextOppBottom.Checked)
                                            _line1.LabelOppositeAxis = false;
                                        else
                                            _line1.LabelOppositeAxis = true;
                                        _line1.LabelOffsetX = tab.tbOffX.Value;
                                        _line1.LabelOffsetY = tab.tbOffY.Value;
                                        _line1.LabelRotation = tab.tbRotateText.Value;

                                        _line1.IsDraggable = true;
                                        break;
                                }
                            }*/

                            Plot.Refresh();
                            //MainMenu.RibbonTabs.Remove(tab);
                        }
                        catch (Exception ex) { MessageBox.Show("Ошибка при добавлении линии:" + ex.ToString()); }
                    };

                }
            }
            /*else
                MainMenu.SelectedTab = MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabLine").First();*/
        }


        private void kryptonRibbonGroupButton52_Click(object sender, EventArgs e)
        {
            AddSpanTab(new TabSpan(this, Plot), null);
            //SetInfo("Настройка нового диапазона. Для получения координат нажмите ЛКМ в области графиков");
        }

        private void AddSpanTab(TabSpan _tab, AxisSpan _span)
        {
            TabSpan tab = _tab;
            {
                if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabSpan").Count() == 1)
                    MainMenu.RibbonTabs.Remove(MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabSpan").First());
                MainMenu.RibbonTabs.Add(tab);
                MainMenu.SelectedTab = tab;

                if (_span == null)
                {
                    tab.Text += "(новый)";
                }

                CoordinateMode(tab);

                tab.bCancel.Click += (sender1, e1) => { MainMenu.RibbonTabs.Remove(tab); MainMenu.SelectedTab = MainMenu.RibbonTabs["Инструменты"]; };
                tab.bAccept.Click += (sender1, e1) =>
                {
                    try
                    {
                        LinePattern pat = new LinePattern();
                        switch (tab.cbLinePattern.SelectedItem.ToString())
                        {
                            case "Solid":
                                pat = LinePattern.Solid;
                                break;

                            case "Dashed":
                                pat = LinePattern.Dashed;
                                break;

                            case "Dotted":
                                pat = LinePattern.Dotted;
                                break;

                            case "DenselyDashed":
                                pat = LinePattern.DenselyDashed;
                                break;

                        }
                        if (_span == null)
                        {
                            string lineType = tab.rbHorLine.Checked ? "Горизонтальный" : "Вертикальный";
                            switch (lineType)
                            {
                                case "Горизонтальный":
                                    HorizontalSpan span = ActualPlot.Add.HorizontalSpan(Convert.ToDouble(tab.tbX1.Text), Convert.ToDouble(tab.tbX2.Text), ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor));
                                    span.LinePattern = pat;
                                    span.LineWidth = Convert.ToSingle(tab.cbLineWidth.SelectedItem);
                                    span.LineColor = ScottPlot.Color.FromColor(tab.bColorLine.SelectedColor);
                                    byte x = (byte)Math.Round((double)tab.tbAlpha.Value * 255 / 100);
                                    span.FillColor = ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor).WithAlpha(x);
                                    span.IsDraggable = true;
                                    span.IsResizable = true;


                                    break;
                                case "Вертикальный":

                                    double c = 0, c1 = 0;
                                    string[] ss = tab.tbX1.Text.Split(' '), ss1 = tab.tbX2.Text.Split(' ');

                                    if (ss.Length == 1)
                                        c = double.Parse(ss[0]);
                                    else if (ss.Length == 2)
                                        c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60;
                                    else if (ss.Length == 3)
                                        c = double.Parse(ss[0]) + double.Parse(ss[1]) / 60 + double.Parse(ss[2]) / 3600;
                                    else c = 0;

                                    if (ss1.Length == 1)
                                        c1 = double.Parse(ss1[0]);
                                    else if (ss1.Length == 2)
                                        c1 = double.Parse(ss1[0]) + double.Parse(ss1[1]) / 60;
                                    else if (ss1.Length == 3)
                                        c1 = double.Parse(ss1[0]) + double.Parse(ss1[1]) / 60 + double.Parse(ss1[2]) / 3600;
                                    else c1 = 0;

                                    VerticalSpan span1 = ActualPlot.Add.VerticalSpan(c, c1, ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor));
                                    span1.LinePattern = pat;
                                    span1.LineWidth = Convert.ToSingle(tab.cbLineWidth.SelectedItem);
                                    span1.LineColor = ScottPlot.Color.FromColor(tab.bColorLine.SelectedColor);

                                    byte _x = (byte)Math.Round((double)tab.tbAlpha.Value * 255 / 100);
                                    span1.FillColor = ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor).WithAlpha(_x);
                                    span1.IsDraggable = true;
                                    span1.IsResizable = true;
                                    break;
                            }
                        }
                        /*else
                        {
                            string lineType1 = tab.rbHorLine.Checked ? "Горизонтальный" : "Вертикальный";
                            switch (lineType1)
                            {
                                case "Горизонтальный":
                                    _span.LinePattern = pat;
                                    _span.LineWidth = Convert.ToSingle(tab.cbLineWidth.SelectedItem);
                                    _span.LineColor = ScottPlot.Color.FromColor(tab.bColorLine.SelectedColor);
                                    byte _x = (byte)Math.Round((double)tab.tbAlpha.Value * 255 / 100);
                                    _span.FillColor = ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor).WithAlpha(_x);
                                    _span.IsDraggable = true;
                                    _span.IsResizable = true;

                                    //_span.GetAxisLimits().Expanded(Convert.ToDouble(tab.tbX1.Text), Convert.ToDouble(tab.tbX2.Text));
                                    //_span.Axes.XAxis.Range.Min = Convert.ToDouble(tab.tbX1.Text);
                                    //_span.Axes.XAxis.Range.Max = Convert.ToDouble(tab.tbX2.Text);
                                    //.SetSpanX(Convert.ToDouble(tab.tbX1.Text));
                                    //_span.Axes.SetSpanY(Convert.ToDouble(tab.tbX2.Text));
                                    //_span.DragTo(new AxisSpanUnderMouse() { Span = _span }, new Coordinates(Convert.ToDouble(tab.tbX1.Text), Convert.ToDouble(tab.tbX2.Text));

                                    break;
                                case "Вертикальный":
                                    _span.LinePattern = pat;
                                    _span.LineWidth = Convert.ToSingle(tab.cbLineWidth.SelectedItem);
                                    _span.LineColor = ScottPlot.Color.FromColor(tab.bColorLine.SelectedColor);
                                    byte x = (byte)Math.Round((double)tab.tbAlpha.Value * 255 / 100);
                                    _span.FillColor = ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor).WithAlpha(x);
                                    _span.IsDraggable = true;
                                    _span.IsResizable = true;

                                    //_span.Axes.SetSpanX(Convert.ToDouble(tab.tbX1.Text));
                                    //_span.Axes.SetSpanY(Convert.ToDouble(tab.tbX2.Text));

                                    break;
                            }
                        }*/

                        Plot.Refresh();
                        //MainMenu.RibbonTabs.Remove(tab);
                    }
                    catch (Exception ex) { MessageBox.Show("Ошибка при добавлении линии:" + ex.ToString()); }
                };

            }
        }

        private void kryptonRibbonGroupButton46_Click_1(object sender, EventArgs e)
        {
            AddTooltipTab(new TabTooltip(this, Plot), null);
        }
        private void AddTooltipTab(TabTooltip _tab, Tooltip tool)
        {
            TabTooltip tab = _tab;
            {
                bool isCallout = false;

                if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabTooltip").Count() == 1)
                    MainMenu.RibbonTabs.Remove(MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabTooltip").First());
                MainMenu.RibbonTabs.Add(tab);
                MainMenu.SelectedTab = tab;
                CoordinateMode(tab);
                if (tool == null)
                {
                    tab.Text += "(новый)";
                }

                tab.bCancel.Click += (sender1, e1) => { MainMenu.RibbonTabs.Remove(tab); MainMenu.SelectedTab = MainMenu.RibbonTabs["Инструменты"]; };
                tab.bAccept.Click += (sender1, e1) =>
                {
                    try
                    {
                        LinePattern pat = new LinePattern();
                        switch (tab.cbLinePattern.SelectedItem.ToString())
                        {
                            case "Solid":
                                pat = LinePattern.Solid;
                                break;

                            case "Dashed":
                                pat = LinePattern.Dashed;
                                break;

                            case "Dotted":
                                pat = LinePattern.Dotted;
                                break;

                            case "DenselyDashed":
                                pat = LinePattern.DenselyDashed;
                                break;

                        }
                        if (tool == null)
                        {
                            tool = new Tooltip();

                            tool.LabelAlignment = Alignment.MiddleCenter;
                            tool.LinePattern = pat;
                            tool.LineWidth = Convert.ToSingle(tab.cbLineWidth.SelectedItem);
                            tool.LineColor = ScottPlot.Color.FromColor(tab.bColorLine.SelectedColor);
                            tool.LabelFontSize = (int)tab.cbFontSize.SelectedItem;
                            tool.LabelBold = tab.bColorBold.Checked;
                            tool.LabelItalic = tab.bColorItalic.Checked;
                            tool.LabelFontColor = ScottPlot.Color.FromColor(tab.bColorText.SelectedColor);
                            tool.LabelBackgroundColor = ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor);
                            tool.LabelText = tab.tbText.Text;
                            tool.TailWidthPercentage = (double)tab.trTail.Value / 100;

                            tool.TipLocation = new Coordinates(Convert.ToDouble(tab.tbToolX.Text), Convert.ToDouble(tab.tbToolY.Text));

                            ActualPlot.Add.Plottable(tool);
                            isCallout = true;

                            Plot.MouseMove += (s, ee) =>
                            {
                                if (isCallout)
                                {
                                    CoordinateRect rect = ActualPlot.GetCoordinateRect(ee.X, ee.Y, radius: 3);
                                    tool.LabelLocation = new Coordinates(rect.HorizontalCenter, rect.VerticalCenter);
                                    Plot.Refresh();


                                    Plot.MouseDown += (s1, e2) =>
                                    {
                                        isCallout = false;
                                        tool = null;
                                    };
                                }
                            };
                        }

                        Plot.Refresh();
                        //MainMenu.RibbonTabs.Remove(tab);
                    }
                    catch (Exception ex) { MessageBox.Show("Ошибка при добавлении линии:" + ex.ToString()); }
                };


            };
        }
        /// <summary>
        /// Вкладка основных параметров поля графиков
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void kryptonRibbonGroupButton33_Click(object sender, EventArgs e)
        {
            if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabGeneral").Count() == 0)
            {
                TabGeneral tab = new TabGeneral(this, Plot, ActualPlot);
                {
                    MainMenu.RibbonTabs.Add(tab);
                    MainMenu.SelectedTab = tab;
                    Legend ll = ActualPlot.Legend;

                    switch (ll.Alignment)
                    {
                        case Alignment.UpperLeft:
                            ll.Alignment = Alignment.UpperLeft;
                            tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[0];
                            break;
                        case Alignment.UpperCenter:
                            ll.Alignment = Alignment.UpperCenter;
                            tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[1];
                            break;
                        case Alignment.UpperRight:
                            ll.Alignment = Alignment.UpperRight;
                            tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[2];
                            break;
                        case Alignment.MiddleLeft:
                            ll.Alignment = Alignment.MiddleLeft;
                            tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[3];
                            break;
                        case Alignment.MiddleCenter:
                            ll.Alignment = Alignment.MiddleCenter;
                            tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[4];
                            break;
                        case Alignment.MiddleRight:
                            ll.Alignment = Alignment.MiddleRight;
                            tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[5];
                            break;
                        case Alignment.LowerLeft:
                            ll.Alignment = Alignment.LowerLeft;
                            tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[6];
                            break;
                        case Alignment.LowerCenter:
                            ll.Alignment = Alignment.LowerCenter;
                            tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[7];
                            break;
                        case Alignment.LowerRight:
                            ll.Alignment = Alignment.LowerRight;
                            tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[8];
                            break;
                    }

                    tab.LAlignment.SelectedIndexChanged += (sender1, e1) =>
                    {
                        switch (tab.LAlignment.SelectedIndex)
                        {
                            case 0:
                                tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[9];
                                break;
                            case 1:
                                tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[10];
                                break;
                            case 2:
                                tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[11];
                                break;
                            case 3:
                                tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[12];
                                break;
                            case 4:
                                tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[13];
                                break;
                            case 5:
                                tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[14];
                                break;
                            case 6:
                                tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[15];
                                break;
                            case 7:
                                tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[16];
                                break;
                            case 8:
                                tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[17];
                                break;
                        }
                    };

                    tab.bCancel.Click += (sender1, e1) => { MainMenu.RibbonTabs.Remove(tab); MainMenu.SelectedTab = MainMenu.RibbonTabs["Инструменты"]; };
                    tab.bAccept.Click += (sender1, e1) =>
                    {
                        try
                        {
                            ActualPlot.Title(tab.tbText.Text, Convert.ToSingle(tab.cbFontSize.SelectedItem));


                            //ll.Alignment = Alignment.UpperRight;

                            switch (tab.cbLOrientation.SelectedItem.ToString())
                            {
                                case "Вертикально":
                                    ll.Orientation = ScottPlot.Orientation.Vertical;
                                    break;
                                case "Горизонтально":
                                    ll.Orientation = ScottPlot.Orientation.Horizontal;
                                    break;
                            }

                            switch (tab.LAlignment.SelectedIndex)
                            {
                                case 0:
                                    ll.Alignment = Alignment.UpperLeft;
                                    tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[0];
                                    break;
                                case 1:
                                    ll.Alignment = Alignment.UpperCenter;
                                    tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[1];
                                    break;
                                case 2:
                                    ll.Alignment = Alignment.UpperRight;
                                    tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[2];
                                    break;
                                case 3:
                                    ll.Alignment = Alignment.MiddleLeft;
                                    tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[3];
                                    break;
                                case 4:
                                    ll.Alignment = Alignment.MiddleCenter;
                                    tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[4];
                                    break;
                                case 5:
                                    ll.Alignment = Alignment.MiddleRight;
                                    tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[5];
                                    break;
                                case 6:
                                    ll.Alignment = Alignment.LowerLeft;
                                    tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[6];
                                    break;
                                case 7:
                                    ll.Alignment = Alignment.LowerCenter;
                                    tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[7];
                                    break;
                                case 8:
                                    ll.Alignment = Alignment.LowerRight;
                                    tab.LAlignment.ImageLarge = tab.imagesAlignment.Images[8];
                                    break;
                            }

                            ll.FontSize = Convert.ToSingle(tab.cbLFontSize.SelectedItem);
                            ActualPlot.Legend = ll;


                            Plot.Refresh();
                            // MainMenu.RibbonTabs.Remove(tab);
                        }
                        catch (Exception ex) { MessageBox.Show("Ошибка при добавлении линии:" + ex.ToString()); }
                    };

                }
            }
            else
                MainMenu.SelectedTab = MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabGeneral").First();
        }

        int selectedSignal = -1;
        private void AddTabSignal(TabSignal _tab, SignalXY signal)
        {
            //if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabLine").Count() == 0)
            {
                TabSignal tab = _tab;
                {
                    if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabSignal").Count() == 1)
                        MainMenu.RibbonTabs.Remove(MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabSignal").First());
                    MainMenu.RibbonTabs.Add(tab);
                    MainMenu.SelectedTab = tab;
                    tab.cbUnitY.DataSource = Units.ToList();
                    tab.cbUnitY.DisplayMember = "Value";

                    selectedSignal = GetLeafIndex(TreeData.SelectedNode);

                    tab.bCancel.Click += (sender1, e1) =>
                    {
                        //MainMenu.RibbonTabs.Remove(tab)
                        TreeNode parentNode = TreeData.SelectedNode;
                        while (parentNode.Parent != null)
                            parentNode = parentNode.Parent;

                        int t = TreeData.Nodes.IndexOf(parentNode);

                        foreach (MarkerText m in Plot.Multiplot.GetPlot(t).GetPlottables<MarkerText>().Where(q => q.GraphName == SignalSelected.LegendText).Reverse())
                        {
                            Plot.Multiplot.GetPlot(t).PlottableList.Remove(m);
                        }
                        graph[t].RemoveAt(graph[t].IndexOf(SignalSelected));
                        Plot.Multiplot.GetPlot(t).PlottableList.Remove(SignalSelected);
                        //TreeNode t = new TreeNode(SignalSelected.LegendText);
                        TreeData.Nodes.Remove(TreeData.SelectedNode);
                        //TreeData.Nodes.Remove(TreeData.Nodes.Find(SignalSelected.LegendText, true).First());
                        MainMenu.RibbonTabs.Remove(MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabSignal").First());

                        //graph.RemoveAt(selectedSignal);
                        //graph.Remove(SignalSelected);

                        //PlotList.Items.RemoveAt(selectedSignal);
                        Plot.Refresh();
                    };
                    tab.bAccept.Click += (sender1, e1) =>
                    {
                        try
                        {
                            LinePattern pat = new LinePattern();
                            switch (tab.cbLinePattern.SelectedItem.ToString())
                            {
                                case "Solid":
                                    pat = LinePattern.Solid;
                                    break;

                                case "Dashed":
                                    pat = LinePattern.Dashed;
                                    break;

                                case "Dotted":
                                    pat = LinePattern.Dotted;
                                    break;

                                case "DenselyDashed":
                                    pat = LinePattern.DenselyDashed;
                                    break;

                            }
                            if (signal != null)
                            {
                                TreeNode parentNode = TreeData.SelectedNode;
                                while (parentNode.Parent != null)
                                    parentNode = parentNode.Parent;

                                int t1 = TreeData.Nodes.IndexOf(parentNode);

                                TreeNode node = new TreeNode(tab.tbText.Text);
                                bool err = false;
                                foreach (TreeNode t in TreeData.Nodes)
                                    if (t.Nodes.Find(tab.tbText.Text, true).Length == 0)
                                    {
                                        err = false;
                                    }
                                    else //if(t.Nodes.Find(tab.tbText.Text, true).First() != null)
                                    {
                                        if (t.Nodes.Find(tab.tbText.Text, true).First() != TreeData.SelectedNode)
                                        {
                                            MessageBox.Show("Параметр с таким именем уже существует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            err = true;
                                            break;
                                        }
                                        else
                                            err = false;
                                    }
                                //if(TreeData.Nodes.Find(tab.tbText.Text, true).FirstOrDefault() != node)// TreeData.SelectedNode)
                                if (!err)
                                {
                                    signal.LinePattern = pat;
                                    signal.LineWidth = Convert.ToSingle(tab.cbLineWidth.SelectedItem);
                                    signal.LineColor = ScottPlot.Color.FromColor(tab.bColorLine.SelectedColor);
                                    //signal.Label = tab.tbText.Text;
                                    signal.LegendText = tab.tbText.Text;
                                    TreeData.SelectedNode.Text = signal.LegendText;
                                    TreeData.SelectedNode.Name = signal.LegendText;
                                    if (Properties.Settings.Default.VisibleInfoBar.Split(';')[0] == "1") TreeData.SelectedNode.ForeColor = signal.LineColor.ToSDColor();

                                    signal.Data.XOffset = double.Parse(tab.tbOffX.Text, System.Globalization.NumberStyles.Any);
                                    signal.Data.YOffset = double.Parse(tab.tbOffY.Text, System.Globalization.NumberStyles.Any);

                                    //MainMenu.RibbonTabs.Remove(tab);
                                    //PlotList.Items[selectedSignal] = signal.LegendText;

                                    Plot.Refresh();
                                    // tab.Text = "График";
                                }

                                // MainMenu.RibbonTabs.Remove(MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabSignal").First());
                            }


                        }
                        catch (Exception ex) { MessageBox.Show("Ошибка при добавлении линии:" + ex.ToString()); }
                    };

                }
            }

        }

        private void kryptonRibbonGroupButton69_Click(object sender, EventArgs e)
        {
            if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabAxes").Count() == 0)
            {
                TabAxes tab = new TabAxes(this, Plot, ActualPlot);
                {
                    MainMenu.RibbonTabs.Add(tab);
                    MainMenu.SelectedTab = tab;
                    Legend ll = ActualPlot.Legend;


                    tab.bCancel.Click += (sender1, e1) => { MainMenu.RibbonTabs.Remove(tab); MainMenu.SelectedTab = MainMenu.RibbonTabs["Инструменты"]; };

                }
            }
            else
                MainMenu.SelectedTab = MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabAxes").First();
        }

        private void kryptonRibbonGroupButton34_Click(object sender, EventArgs e)
        {
            FormGridEditor eg = new FormGridEditor(this);
            eg.Show();
            /*
            if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabField").Count() == 0)
            {
                TabField tab = new TabField(this, Plot);
                {
                    MainMenu.RibbonTabs.Add(tab);
                    MainMenu.SelectedTab = tab;


                    tab.bCancel.Click += (sender1, e1) => { MainMenu.RibbonTabs.Remove(tab); MainMenu.SelectedTab = MainMenu.RibbonTabs["Инструменты"]; };
                    tab.bAddField.Click += (sender1, e1) =>
                    {
                        try
                        {
                            ScottPlot.Plot _newPlot = new Plot();
                            _newPlot.Legend = new Legend(_newPlot);
                            _newPlot.Legend.FontSize = 12;
                            _newPlot.Legend.Alignment = Alignment.LowerRight;

                            //newPlot.Legend.FontSize = 10;
                            Plot.Multiplot.Subplots.Add(_newPlot);
                            //Plot.Multiplot.AddPlot(_newPlot);
                            //Plot.Multiplot.SharedAxes.ShareX(Plot.Multiplot.GetPlots());

                            
                            TreeData.Nodes.Add("Поле" + Plot.Multiplot.Subplots.Count, "Поле" + Plot.Multiplot.Subplots.Count);
                            //TreeData.Nodes.Add("Поле" + Plot.Multiplot.GetPlots().Length, "Поле" + Plot.Multiplot.GetPlots().Length);
                            graph.Add(new List<ScottSeries>());

                            tab.bDelField.ContextMenuStrip = tab.fields;

                            if (tab.chShareX.Checked)
                            {
                                Plot.Multiplot.SharedAxes.ShareY(Plot.Multiplot.GetPlots()); ShareX = true;
                            }
                            else
                            {
                                Plot.Multiplot.SharedAxes.ShareY(new ScottPlot.Multiplot().GetPlots()); ShareX = false;
                            }

                            if (tab.chShareY.Checked)
                            {
                                Plot.Multiplot.SharedAxes.ShareY(Plot.Multiplot.GetPlots()); ShareY = true;
                            }
                            else
                            {
                                Plot.Multiplot.SharedAxes.ShareY(new ScottPlot.Multiplot().GetPlots()); ShareY = false;
                            }

                            Plot.Refresh();
                        }
                        catch (Exception ex) { MessageBox.Show("Ошибка при добавлении линии:" + ex.ToString()); }
                    };

                    tab.bDelField.Click += (sender1, e1) =>
                    {
                        tab.fields.Show();
                    };

                }
            }
            else
                MainMenu.SelectedTab = MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabField").First();*/
        }
        /// <summary>
        /// Вкладка области
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void kryptonRibbonGroupButton26_Click(object sender, EventArgs e)
        {
            try
            {
                if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabRegions").Count() == 0)
                {
                    TabRegions tab = new TabRegions(this, Plot);
                    {
                        MainMenu.RibbonTabs.Add(tab);
                        MainMenu.SelectedTab = tab;
                    }

                    tab.bCancel.Click += (sender1, e1) => { MainMenu.RibbonTabs.Remove(tab); MainMenu.SelectedTab = MainMenu.RibbonTabs["Инструменты"]; };
                    tab.bDelField.Click += (sender1, e1) =>
                    {
                        if (tab.cbRegions.SelectedIndex != -1)
                        {
                            regions.Remove(tab.cbRegions.Text);
                            tab.cbRegions.Items.RemoveAt(tab.cbRegions.SelectedIndex);
                            SetInfo($"Область '{tab.tbName.Text}' успешно удалена");
                        }
                    };

                    tab.bAddField.Click += (sender1, e1) =>
                    {
                        try
                        {
                            if (string.IsNullOrEmpty(tab.tbName.Text))
                            {
                                MessageBox.Show("Наименование области не может быть пустым");
                            }
                            else if (regions.ContainsKey(tab.tbName.Text))
                            {
                                MessageBox.Show("Область с таким наименованием уже существует");
                            }
                            else
                            {
                                regions.Add(tab.tbName.Text, new Area()
                                {
                                    fieldIndex = ActualPlotIndex,
                                    Name = tab.tbName.Text,
                                    Xmin = double.Parse(tab.tbXmin.Text),
                                    Xmax = double.Parse(tab.tbXmax.Text),
                                    Ymin = double.Parse(tab.tbYmin.Text),
                                    Ymax = double.Parse(tab.tbYmax.Text),
                                });

                                /*tab.cbRegions.BindingContext = new BindingContext();
                                tab.cbRegions.DataSource = new BindingSource(regions, null);
                                tab.cbRegions.DisplayMember = "Key";
                                tab.cbRegions.ValueMember = "Value";*/

                                tab.cbRegions.Items.Clear();
                                foreach (var t in regions)
                                {
                                    tab.cbRegions.Items.Add(t.Value);
                                    tab.cbRegions.DisplayMember = "Name";
                                }

                                SetInfo($"Область '{tab.tbName.Text}' успешно добавлена");
                            }

                        }
                        catch (Exception ex) { MessageBox.Show(ex.Message); }
                    };
                }
                else
                    MainMenu.SelectedTab = MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabRegions").First();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void kryptonRibbonGroupButton28_Click(object sender, EventArgs e)
        {
            AddBrackesTab(new TabBracket(this, Plot), null);
        }
        private void AddBrackesTab(TabBracket _tab, Bracket _bracket)
        {
            //if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabText").Count() == 0)
            {
                TabBracket tab = _tab;
                {
                    bool isCallout = false;

                    if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabBracket").Count() == 1)
                        MainMenu.RibbonTabs.Remove(MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabBracket").First());
                    MainMenu.RibbonTabs.Add(tab);
                    MainMenu.SelectedTab = tab;
                    CoordinateMode(tab);

                    if (_bracket == null)
                    {
                        tab.Text += "(новый)";
                    }
                    tab.bGetCoord.Click += (sender1, e1) =>
                    {
                        // mouseMode = MouseMode.Coordinates;
                        //if(tab.bGetCoord.Checked)


                    };
                    tab.bCancel.Click += (sender1, e1) => { MainMenu.RibbonTabs.Remove(tab); MainMenu.SelectedTab = MainMenu.RibbonTabs["Инструменты"]; };
                    tab.bAccept.Click += (sender1, e1) =>
                    {
                        try
                        {
                            LinePattern pat = new LinePattern();
                            switch (tab.cbLinePattern.SelectedItem.ToString())
                            {
                                case "Solid":
                                    pat = LinePattern.Solid;
                                    break;

                                case "Dashed":
                                    pat = LinePattern.Dashed;
                                    break;

                                case "Dotted":
                                    pat = LinePattern.Dotted;
                                    break;

                                case "DenselyDashed":
                                    pat = LinePattern.DenselyDashed;
                                    break;

                            }

                            if (_bracket == null)
                            {
                                Bracket bracket = new Bracket();
                                bracket.Point1 = new Coordinates(Convert.ToDouble(tab.tbX1.Text), Convert.ToDouble(tab.tbY1.Text));
                                //bracket.Point2 = new Coordinates(Convert.ToDouble(tab.tbX2.Text), Convert.ToDouble(tab.tbY2.Text));

                                bracket.Text = tab.tbText.Text;
                                bracket.LabelStyle.Bold = tab.bColorBold.Checked;
                                bracket.LabelStyle.Italic = tab.bColorItalic.Checked;
                                bracket.LabelStyle.FontSize = Convert.ToSingle(tab.cbFontSize.SelectedItem);
                                bracket.LabelStyle.ForeColor = ScottPlot.Color.FromColor(tab.bColorText.SelectedColor);
                                bracket.LabelStyle.BackgroundColor = ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor);
                                bracket.LabelStyle.BorderColor = ScottPlot.Color.FromColor(tab.bBorderColor.SelectedColor);
                                bracket.LabelStyle.BorderWidth = Convert.ToSingle(tab.cbBorderWidth.SelectedItem);
                                bracket.LabelStyle.BorderRadius = Convert.ToSingle(tab.cbBorderRadius.SelectedItem);
                                bracket.LabelStyle.OffsetX = Convert.ToSingle(tab.tbOffX.Value);
                                bracket.LabelStyle.OffsetY = Convert.ToSingle(tab.tbOffY.Value);
                                bracket.LabelStyle.Rotation = Convert.ToSingle(tab.tbRotateText.Value);

                                bracket.LineStyle.Pattern = pat;
                                bracket.LineStyle.Width = Convert.ToSingle(tab.cbLineWidth.Text);
                                bracket.LineStyle.Color = ScottPlot.Color.FromColor(tab.bColorLine.SelectedColor);

                                ActualPlot.Add.Plottable(bracket);
                                isCallout = true;

                                Plot.MouseMove += (s, ee) =>
                                {
                                    if (isCallout)
                                    {
                                        isBracket = true;
                                        CoordinateRect rect = ActualPlot.GetCoordinateRect(ee.X, ee.Y, radius: 3);

                                        if (bracket != null && ee.Button != MouseButtons.Left)
                                        {
                                            if (Control.ModifierKeys == Keys.Control)
                                            {
                                                Coordinates c = ActualPlot.GetCoordinates(ee.X, ee.Y);
                                                c.Y = bracket.Point1.Y;
                                                bracket.Point2 = c;
                                                bracket.Text = $"{(bracket.Point2.X - bracket.Point1.X):0.0000}";
                                            }
                                            else
                                            if (Control.ModifierKeys == Keys.Shift)
                                            {
                                                Coordinates c = ActualPlot.GetCoordinates(ee.X, ee.Y);
                                                c.X = bracket.Point1.X;
                                                bracket.Point2 = c;
                                                bracket.Text = $"{(bracket.Point2.Y - bracket.Point1.Y):0.0000}";
                                            }
                                            else
                                            {
                                                Coordinates c = ActualPlot.GetCoordinates(ee.X, ee.Y);
                                                bracket.Point2 = c;
                                                double x = Math.Sqrt(Math.Pow(bracket.Point2.Y - bracket.Point1.Y, 2) + Math.Pow(bracket.Point2.X - bracket.Point1.X, 2));
                                                bracket.Text = $"{x:0.0000}";
                                            }


                                            Plot.Refresh();
                                        }
                                        Plot.Refresh();


                                        Plot.MouseDown += (s1, e2) =>
                                        {
                                            isCallout = false;
                                            isBracket = false;
                                            bracket = null;
                                        };
                                    }
                                };
                            }
                            /* else
                             {
                                 text.LabelBold = tab.bColorBold.Checked;
                                 text.LabelItalic = tab.bColorItalic.Checked;

                                 //text.LabelFontName = tab.cbFont.SelectedText;
                                 text.LabelFontSize = Convert.ToSingle(tab.cbFontSize.SelectedItem);
                                 text.LabelFontColor = ScottPlot.Color.FromColor(tab.bColorText.SelectedColor);
                                 text.LabelBackgroundColor = ScottPlot.Color.FromColor(tab.bColorFill.SelectedColor);
                                 text.LabelBorderColor = ScottPlot.Color.FromColor(tab.bBorderColor.SelectedColor);
                                 text.LabelBorderWidth = Convert.ToSingle(tab.cbBorderWidth.SelectedItem);
                                 text.LabelBorderRadius = Convert.ToSingle(tab.cbBorderRadius.SelectedItem);
                                 text.LabelText = tab.tbText.Text;

                             }*/

                            Plot.Refresh();
                            //MainMenu.RibbonTabs.Remove(tab);
                        }
                        catch (Exception ex) { MessageBox.Show("Ошибка при добавлении текста:" + ex.ToString()); }
                    };

                }
            }
            // else
            //     MainMenu.SelectedTab = MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabText").First();
        }

        //Зеркало
        private void kryptonRibbonGroupButton37_Click_1(object sender, EventArgs e)
        {
            if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabField").Count() == 0)
            {
                TabField tab = new TabField(this, Plot);
                {
                    MainMenu.RibbonTabs.Add(tab);
                    MainMenu.SelectedTab = tab;


                    tab.bCancel.Click += (sender1, e1) => {

                        Plot.Multiplot.SharedAxes.ShareX(Array.Empty<ScottPlot.Plot>()); ShareX = false;
                        Plot.Multiplot.SharedAxes.ShareY(Array.Empty<ScottPlot.Plot>()); ShareY = false;
                        pbMirrorInd.Image = Properties.Resources.unlink_32px;
                        toolTip1.SetToolTip(pbMirrorInd, "'Зеркало' (выключено)");

                        MainMenu.RibbonTabs.Remove(tab); MainMenu.SelectedTab = MainMenu.RibbonTabs["Инструменты"]; };

                    tab.bAddField.Click += (sender1, e1) =>
                    {
                        switch (tab.bAddField.Checked)
                        {
                            case true:
                                if (tab.chShareX.Checked)
                                {
                                    Plot.Multiplot.SharedAxes.ShareX(new[] { Plot.Multiplot.GetPlot(tab.cbFirstField.SelectedIndex),
                                        Plot.Multiplot.GetPlot(tab.cbSecondField.SelectedIndex) }); ShareX = true;
                                    tab.bAddField.ImageLarge = Properties.Resources.unlink_32px;
                                    pbMirrorInd.Image = Properties.Resources.link_32px;
                                    toolTip1.SetToolTip(pbMirrorInd, "'Зеркало' (включено)");
                                }
                                else
                                {
                                    Plot.Multiplot.SharedAxes.ShareX(Array.Empty<ScottPlot.Plot>()); ShareX = false;
                                }

                                if (tab.chShareY.Checked)
                                {
                                    Plot.Multiplot.SharedAxes.ShareY(new[] { Plot.Multiplot.GetPlot(tab.cbFirstField.SelectedIndex),
                                        Plot.Multiplot.GetPlot(tab.cbSecondField.SelectedIndex) }); ShareY = true;
                                    tab.bAddField.ImageLarge = Properties.Resources.unlink_32px;
                                    pbMirrorInd.Image = Properties.Resources.link_32px;
                                    toolTip1.SetToolTip(pbMirrorInd, "'Зеркало' (включено)");
                                }
                                else
                                {
                                    Plot.Multiplot.SharedAxes.ShareY(Array.Empty<ScottPlot.Plot>()); ShareY = false;
                                }

                                if (!tab.chShareX.Checked && !tab.chShareY.Checked)
                                {
                                    tab.bAddField.ImageLarge = Properties.Resources.link_32px;
                                    pbMirrorInd.Image = Properties.Resources.unlink_32px;
                                    toolTip1.SetToolTip(pbMirrorInd, "'Зеркало' (выключено)");
                                }

                                if (tab.chWithData.Checked)
                                {
                                    int indFir = tab.cbFirstField.SelectedIndex;
                                    int indSec = tab.cbSecondField.SelectedIndex;

                                    Dictionary<int, ScottSeries> series = new Dictionary<int, ScottSeries>();

                                    for (int i = 0; i < Plot.Multiplot.GetPlot(indFir).GetPlottables<ScottSeries>().Count(); i++)
                                    {
                                        if (Plot.Multiplot.GetPlot(indFir).GetPlottables<ScottSeries>().ToList()[i].IsVisible)
                                            series.Add(i, Plot.Multiplot.GetPlot(indFir).GetPlottables<ScottSeries>().ToList()[i]);
                                    }

                                    foreach (var t in series.Values)
                                    {
                                        if (!Plot.Multiplot.GetPlot(indSec).GetPlottables<ScottSeries>().Any(q => q.LegendText == t.LegendText))
                                        {
                                            graph[indSec].Add(new ScottSeries()
                                            {
                                                LegendText = t.LegendText,//splitData[i],
                                                LineColor = t.LineColor,
                                                FullPathToFile = t.FullPathToFile,
                                                LineWidth = t.LineWidth,
                                                Width = t.Width,
                                                _xs = t._xs,
                                                _ys = t._ys,
                                                Unit = t.Unit,
                                                UnitX = t.UnitX,
                                                IsVisible = t.IsVisible
                                            });
                                            graph[indSec][graph[indSec].Count - 1].UpdateDataSource();

                                            Plot.Multiplot.GetPlot(indSec).PlottableList.Add(graph[indSec][graph[indSec].Count - 1]);



                                            string FullPathToFile = graph[indSec][graph[indSec].Count - 1].FullPathToFile;

                                            if (!TreeData.Nodes[indSec].Nodes.ContainsKey(Path.GetFileName(FullPathToFile)))
                                            {
                                                TreeData.Nodes[indSec].Nodes.Add(Path.GetFileName(graph[indSec][graph[indSec].Count - 1].FullPathToFile), Path.GetFileName(graph[indSec][graph[indSec].Count - 1].FullPathToFile), 15, 15);
                                            }

                                            int imIndex = graph[indSec][graph[indSec].Count - 1].IsVisible ? imIndex = 13 : imIndex = 14;


                                            TreeNode treePath = TreeData.Nodes[indSec].Nodes[Path.GetFileName(graph[indSec][graph[indSec].Count - 1].FullPathToFile)].Nodes.Add(graph[indSec][graph[indSec].Count - 1].LegendText, graph[indSec][graph[indSec].Count - 1].LegendText, imIndex, imIndex);
                                            graph[indSec][graph[indSec].Count - 1].TreePath = treePath.FullPath;
                                        }
                                    }
                                }

                                Plot.Refresh();
                                break;

                            case false:
                                Plot.Multiplot.SharedAxes.ShareX(Array.Empty<ScottPlot.Plot>()); ShareX = false;
                                Plot.Multiplot.SharedAxes.ShareY(Array.Empty<ScottPlot.Plot>()); ShareY = false;
                                pbMirrorInd.Image = Properties.Resources.unlink_32px;
                                toolTip1.SetToolTip(pbMirrorInd, "'Зеркало' (выключено)");
                                tab.bAddField.ImageLarge = Properties.Resources.unlink_32px;
                                break;
                        }
                    };

                    tab.bDelField.Click += (sender1, e1) =>
                    {
                        tab.fields.Show();
                    };

                }
            }
            else
                MainMenu.SelectedTab = MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabField").First();
        }


        private void PlotList_KeyDown(object sender, EventArgs e)
        {

        }
        #endregion

        private void PlotList_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*if (PlotList.SelectedIndex != -1)
            {
                selectedSignal = PlotList.SelectedIndex;
                SignalSelected = graph[PlotList.SelectedIndex];
                AddTabSignal(new TabSignal(Plot, graph[PlotList.SelectedIndex], TreeData), SignalSelected);                
            }*/
        }
        
        /// <summary>
        /// Обновление данных расположения полей
        /// </summary>
        /// <param name="plot">Поле</param>
        /// <param name="grid">Сетка расположения</param>
        public GridCell UpdateLayouts(Plot plot, int[] grid)
        {
            try
            {
                if (LayoutParam.ContainsKey(plot))
                    LayoutParam[plot] = grid;
                else
                    LayoutParam.Add(plot, grid);

                return new GridCell(grid[0], grid[1], grid[2], grid[3], grid[4], grid[5]);
            }
            catch (Exception ex)
            {
                iw.ErrorInformation("Ошибка", "Ошибка записи данных положения полей:\n" + ex.ToString(), true);
                return null;
            }
        }

        



















        private void kryptonRibbonGroupButton2_Click(object sender, EventArgs e)
        {
            manager = null;// new PlotManager(plotView1);
            manager.Legend.DefaultLegend();
            manager.Legend.SetTitle("ASDADS");
            manager.Legend.AddLegend();

            manager.Axes.Add("Время", new CustomAxes(manager.Model, "Время", OxyPlot.Axes.AxisPosition.Bottom));
            manager.Axes.Add("Параметр", new CustomAxes(manager.Model, "Параметр", OxyPlot.Axes.AxisPosition.Left));
            //manager.Axes["Параметр"].

            CustomSeries ser = new CustomSeries(manager.Model, "1");
            CustomSeries ser1 = new CustomSeries(manager.Model, "2");

            manager.Series.Add(ser);
            manager.Series.Add(ser1);
            //manager.Series["1"].SetPoints(

            /*List<DataPoint> point = new List<DataPoint>();
            List<DataPoint> point1 = new List<DataPoint>();
            for (int i = 0; i < 100; i++)
            {
                point.Add(new DataPoint((double)i, Math.Sin(i / 2)));
                point1.Add(new DataPoint((double)i, Math.Sin(i)));
            }
            manager.Series[manager.GetSeriesIndex(ser)].SetPoints(point);
            manager.Series[manager.GetSeriesIndex(ser)].SetColorLine(Color.Pink);
            manager.Series[manager.GetSeriesIndex(ser)].SetLineStyle(LineStyle.Dash);
            manager.Series[manager.GetSeriesIndex(ser)].Unit = manager.Units["рад/с"];

            manager.Series[manager.GetSeriesIndex(ser1)].SetPoints(point1);
            manager.Series[manager.GetSeriesIndex(ser1)].SetColorLine(Color.Pink);
            manager.Series[manager.GetSeriesIndex(ser1)].SetLineStyle(LineStyle.Dash);*/



            //for (int i = 0; i < manager.Series.Count; i++)
            {


                // PlotList.Items.Add(manager.Series[i].GetTitle());
                UpdatePlotList();

            }




            //plotView1.InvalidatePlot(true);
            //manager.RefreshPlot();
            /* tab = new TabSeries(MainMenu, manager, PlotList);
             MainMenu.RibbonTabs.Add(tab);
             MainMenu.SelectedTab = tab;*/
        }

        private void UpdatePlotList()
        {
            if (manager != null)
            {
                PlotList.ListBox.DataSource = manager.Series;
                PlotList.ListBox.DisplayMember = "Title";
            }
        }

        private void PlotList_MouseDown(object sender, MouseEventArgs e)
        {
            /* KryptonCheckedListBox ch = sender as KryptonCheckedListBox;
             if (e.Button == System.Windows.Forms.MouseButtons.Right)
             {
                 ch.SelectedIndex = ch.IndexFromPoint(e.Location);
             }
             else
                 if (e.Button == System.Windows.Forms.MouseButtons.Left)
             {
                 if (ch.IndexFromPoint(e.Location) == -1)
                 {
                     selectedSignal = PlotList.SelectedIndex;
                     AddTabSignal(new TabSignal(Plot, graph[PlotList.SelectedIndex], TreeData), graph[PlotList.SelectedIndex]);
                 }
             }*/
        }

        private void kryptonRibbonGroupButton10_Click(object sender, EventArgs e)
        {
            /* tab = new TabSeries(MainMenu, manager, PlotList);
             System.Windows.Forms.MainMenu.RibbonTabs.Add(tab);
             System.Windows.Forms.MainMenu.SelectedTab = tab;*/
        }

        bool isAnn = false;

        private void kryptonRibbonGroupButton58_Click(object sender, EventArgs e)
        {
            using (MainSettings ms = new MainSettings(this))
            {
                ms.ShowDialog();
            };
        }


        #region --Работа с инфопанелью--
        enum PanelSize
        {
            big,
            small
        }
        private void bInfoPanel_Click(object sender, EventArgs e)
        {
            switch ((PanelSize)infoPanel.Tag)
            {
                case PanelSize.big:
                    bInfoPanel.ToolTipValues.Heading = "Развернуть информациофнную панель";
                    infoPanel.SendToBack();//.BringToFront();
                    infoPanel.Height = 75;
                    infoPanel.Tag = PanelSize.small;
                    bInfoPanel.Values.Image = Properties.Resources.sort_up_16;
                    rtbInfo.SelectionStart = rtbInfo.Text.Length;
                    rtbInfo.ScrollToCaret();
                    rtbInfo.Refresh();
                    break;
                case PanelSize.small:
                    bInfoPanel.ToolTipValues.Heading = "Свернуть информациофнную панель";
                    infoPanel.Height = 250;
                    infoPanel.BringToFront();
                    infoPanel.Tag = PanelSize.big;
                    bInfoPanel.Values.Image = Properties.Resources.sort_down_16;
                    rtbInfo.SelectionStart = rtbInfo.Text.Length;
                    rtbInfo.ScrollToCaret();
                    rtbInfo.Refresh();
                    break;
            }
        }

        private void bClearInfoPanel_Click(object sender, EventArgs e)
        {
            rtbInfo.Text = "";
        }









        #endregion


        private void PlotList_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void PlotList_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            ScottSeries signal = Plot.Plot.GetPlottables<ScottSeries>().Where(q => q.LegendText == PlotList.SelectedItem.ToString()).First();

            if (e.NewValue == CheckState.Checked)
            {
                signal.IsVisible = true;
                foreach (MarkerText marker in Plot.Plot.GetPlottables<MarkerText>().Where(q => q.GraphName == signal.LegendText))
                {
                    marker.IsVisible = true;
                }
            }
            else
            {
                signal.IsVisible = false;
                foreach (MarkerText marker in Plot.Plot.GetPlottables<MarkerText>().Where(q => q.GraphName == signal.LegendText))
                {
                    marker.IsVisible = false;
                }
            }


            /*if (e.NewValue == CheckState.Checked)
                Plot.Plot.PlottableList.Add(graph[e.Index]);
            else
                Plot.Plot.PlottableList.Remove(graph[e.Index]);*/


            Plot.Refresh();
        }
        private void TreeData_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            try
            {
                if (TreeData.SelectedNode != null)
                {
                    TreeNode parentNode = TreeData.SelectedNode;
                    while (parentNode.Parent != null)
                        parentNode = parentNode.Parent;

                    int t = TreeData.Nodes.IndexOf(parentNode);
                    ScottSeries signal = Plot.Multiplot.GetPlot(t).GetPlottables<ScottSeries>().Where(q => q.LegendText == TreeData.SelectedNode.Text).First();//null;

                    //if (Plot.Multiplot.GetPlot(t).GetPlottables<ScottSeries>().Where(q => q.LegendText == TreeData.SelectedNode.Text).Count() == 0)
                    //    signal = graph[t][TreeData.SelectedNode.Index];// Plot.Multiplot.GetPlot(t).GetPlottables<ScottSeries>().Where(q => q.LegendText == TreeData.SelectedNode.Text).First();
                    //if (e.Button == MouseButtons.Left && signal != null)
                    if (e.Button == MouseButtons.Left && !signal.IsVisible)
                    {
                        /*ActualPlot.Add.Plottable(signal);
                        signal.IsVisible = true;
                        TreeData.SelectedNode.ImageIndex = 13;
                        TreeData.SelectedNode.SelectedImageIndex = 13;*/
                        signal.IsVisible = true;
                        Plot.Multiplot.GetPlot(t).MoveToTop(signal);
                        TreeData.SelectedNode.ImageIndex = 13;
                        TreeData.SelectedNode.SelectedImageIndex = 13;
                        if (Properties.Settings.Default.VisibleInfoBar.Split(';')[0] == "1") TreeData.SelectedNode.ForeColor = signal.LineColor.ToSDColor();
                        foreach (MarkerText marker in Plot.Multiplot.GetPlot(t).GetPlottables<MarkerText>().Where(q => q.GraphName == signal.LegendText))
                        {
                            marker.IsVisible = true;
                            if (marker.text != null)
                                marker.text.IsVisible = true;
                            /*Plot.Multiplot.GetPlot(t).MoveToTop(marker);
                            Plot.Multiplot.GetPlot(t).MoveToTop(marker.text);*/
                        }
                    }
                    else
                    {
                        if (e.Button == MouseButtons.Left && signal.IsVisible)
                        {
                            signal.IsVisible = false;

                            TreeData.SelectedNode.ImageIndex = 14;
                            TreeData.SelectedNode.SelectedImageIndex = 14;
                            if (Properties.Settings.Default.VisibleInfoBar.Split(';')[0] == "1") TreeData.SelectedNode.ForeColor = System.Drawing.Color.Black;
                            foreach (MarkerText marker in Plot.Multiplot.GetPlot(t).GetPlottables<MarkerText>().Where(q => q.GraphName == signal.LegendText))
                            {
                                marker.IsVisible = false;
                                if(marker.text != null)
                                    marker.text.IsVisible = false;

                            }
                        }
                    }

                    Plot.Refresh();
                }
            }
            catch (Exception ex) { }
        }

        private void TreeData_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                KryptonTreeView ch = sender as KryptonTreeView;

                if (e.Button == System.Windows.Forms.MouseButtons.Left)
                {
                    if (TreeData.SelectedNode != null)
                    {
                        /* TreeNode parentNode = TreeData.SelectedNode;
                         while (parentNode.Parent != null)
                             parentNode = parentNode.Parent;

                         int t = TreeData.Nodes.IndexOf(parentNode);
                         //selectedSignal = GetLeafIndex(e.Node);
                         ScottSeries x = null;
                         if (graph[t]!= null)
                         {
                             x = graph[t][TreeData.SelectedNode.Index];//.Where(q => q.LegendText == e.Node.Text).First();

                             SignalSelected = x;
                             AddTabSignal(new TabSignal(Plot, x, TreeData), x);
                         }*/
                        /*if (graph[t][TreeData.SelectedNode.Index] != null)
                        {
                            x = graph[t][TreeData.SelectedNode.Index];

                            SignalSelected = x;
                            AddTabSignal(new TabSignal(Plot, x, TreeData), x);
                        }*/


                        //selectedSignal = e.Node.Index;
                        /* ScottSeries x = null;
                         if (graph.Where(q => q.LegendText == e.Node.Text).First() != null)
                         {
                             x = graph.Where(q => q.LegendText == e.Node.Text).First();

                             SignalSelected = x;
                             AddTabSignal(new TabSignal(Plot, x, TreeData), x);
                         }*/
                    }
                }
            }
            catch (Exception ex) { }
        }


        private void TreeData_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            try
            {
                KryptonTreeView ch = sender as KryptonTreeView;

                if (e.Button == System.Windows.Forms.MouseButtons.Left)
                {
                    if (e.Node != null)
                    {
                        TreeNode parentNode = e.Node;
                        TreeData.SelectedNode = e.Node;
                        while (parentNode.Parent != null)
                            parentNode = parentNode.Parent;

                        int t = TreeData.Nodes.IndexOf(parentNode);
                        //selectedSignal = GetLeafIndex(e.Node);
                        ScottSeries x = null;
                        if (graph[t] != null && e.Node.Level > 1)
                        {
                            x = graph[t][GetLeafIndex(e.Node, t)];//.Where(q => q.LegendText == e.Node.Text).First();

                            SignalSelected = x;
                            AddTabSignal(new TabSignal(Plot, x, TreeData), x);
                        }
                        else
                        {
                            if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabSignal").Count() == 1)
                                MainMenu.RibbonTabs.Remove(MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabSignal").First());
                        }
                    }
                }

                if (e.Button == MouseButtons.Right)
                {
                    TreeData.SelectedNode = e.Node;
                }
            }
            catch (Exception ex) { }
        }

        private int GetLeafIndex(TreeNode targetNode)
        {
            if (targetNode == null || targetNode.TreeView == null)
                return -1;

            int index = 0;
            bool found = false;

            foreach (TreeNode node in targetNode.TreeView.Nodes)
            {
                if (TraverseLeaves(node, targetNode, ref index, out found))
                    break;
            }

            return found ? index : -1;
        }
        private int GetLeafIndex(TreeNode targetNode, int indField)
        {
            if (targetNode == null || targetNode.TreeView == null)
                return -1;

            int index = 0;
            bool found = false;

            foreach (TreeNode node in targetNode.TreeView.Nodes[indField].Nodes)
            {
                if (TraverseLeaves(node, targetNode, ref index, out found))
                    break;
            }

            return found ? index : -1;
        }

        private bool TraverseLeaves(TreeNode node, TreeNode target, ref int index, out bool found)
        {
            found = false;

            if (node.Nodes.Count == 0 && node.Level > 1)
            {
                if (node == target)
                {
                    found = true;
                    return true;

                }
                index++;
            }
            else
            {
                foreach (TreeNode child in node.Nodes)
                {
                    if (TraverseLeaves(child, target, ref index, out found))
                        return true;
                }
            }
            return false;
        }

        private void TreeData_KeyDown(object sender, KeyEventArgs e)
        {
            KryptonTreeView node = sender as KryptonTreeView;

            if (e.KeyData == Keys.F2 && node.SelectedNode.Level == 1)
            {
                node.LabelEdit = true;
                node.SelectedNode.BeginEdit();
                TreeData.AfterLabelEdit += (s, e1) =>
                {

                };
            }
        }

        private void contextMenuStrip2_Opening(object sender, CancelEventArgs e)
        {
            дублироватьToolStripMenuItem.DropDownItems.Clear();
            переместитьToolStripMenuItem.DropDownItems.Clear();
            if (Plot.Multiplot.GetPlots().Length > 1)
            {


                //foreach (Plot t in Plot.Multiplot.GetPlots())
                {
                    TreeNode parentNode = TreeData.SelectedNode;
                    while (parentNode.Parent != null)
                        parentNode = parentNode.Parent;

                    int index = TreeData.Nodes.IndexOf(parentNode);

                    foreach (TreeNode tr in TreeData.Nodes)
                        if (tr != parentNode)
                        {
                            ToolStripMenuItem item = new ToolStripMenuItem()
                            {
                                Text = tr.Text,
                                Visible = true
                            };

                            item.Click += (s, ex) =>
                            {
                                try
                                {
                                    if (TreeData.SelectedNode != null)
                                    {
                                        ScottSeries signal = Plot.Multiplot.GetPlot(index).GetPlottables<ScottSeries>().Where(q => q.LegendText == TreeData.SelectedNode.Text).First();

                                        ScottSeries sig = new ScottSeries(signal._xs.ToArray(), signal._ys.ToArray());
                                        // Plot.Multiplot.GetPlot(1).Add.SignalXY(signal._xs, signal._ys, signal.LineColor);
                                        sig.LegendText = signal.LegendText;
                                        sig.LinePattern = signal.LinePattern;
                                        sig.LineWidth = signal.LineWidth;
                                        sig.LineColor = signal.LineColor;
                                        sig.MarkerShape = signal.MarkerShape;
                                        sig.MarkerSize = signal.MarkerSize;
                                        sig.MarkerFillColor = signal.MarkerFillColor;
                                        sig.Unit = signal.Unit;
                                        sig.UnitX = signal.UnitX;
                                        sig.Data.XOffset = signal.Data.XOffset;
                                        sig.Data.YOffset = signal.Data.YOffset;
                                        sig.IsVisible = signal.IsVisible;
                                        sig.FullPathToFile = signal.FullPathToFile;
                                        if (Plot.Multiplot.GetPlot(TreeData.Nodes[item.Text].Index).GetPlottables<ScottSeries>().Where(q => q.LegendText == sig.LegendText).Any())
                                            sig.LegendText += "1";
                                        Plot.Multiplot.GetPlot(TreeData.Nodes[item.Text].Index).Add.Plottable(sig);
                                        graph[TreeData.Nodes[item.Text].Index].Add(sig);
                                        if (!TreeData.Nodes[item.Text].Nodes.ContainsKey(Path.GetFileName(sig.FullPathToFile)))
                                        {
                                            TreeData.Nodes[item.Text].Nodes.Add(Path.GetFileName(sig.FullPathToFile), Path.GetFileName(sig.FullPathToFile), 15, 15);
                                        }
                                        TreeNode node = TreeData.Nodes[item.Text].Nodes[Path.GetFileName(sig.FullPathToFile)].Nodes.Add(sig.LegendText, sig.LegendText, 14, 14);
                                        sig.TreePath = node.FullPath;
                                        Plot.Refresh();


                                    }
                                }
                                catch (Exception ex1) { }
                            };

                            дублироватьToolStripMenuItem.DropDownItems.Add(item);// tr.Text);
                            //переместитьToolStripMenuItem.DropDownItems.Add(item);
                        }

                }
            }
        }

        private void дублироватьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /*try
            {
                if (TreeData.SelectedNode != null)
                {
                    ScottSeries signal = ActualPlot.GetPlottables<ScottSeries>().Where(q => q.LegendText == TreeData.SelectedNode.Text).First();

                    ScottSeries sig = new ScottSeries(signal._xs.ToArray(), signal._ys.ToArray());
                    // Plot.Multiplot.GetPlot(1).Add.SignalXY(signal._xs, signal._ys, signal.LineColor);
                    sig.LegendText = signal.LegendText;
                    sig.LinePattern = signal.LinePattern;
                    sig.LineWidth = signal.LineWidth;
                    sig.Unit = signal.Unit;
                    sig.FullPathToFile = sig.FullPathToFile;
                    Plot.Multiplot.GetPlot(1).Add.Plottable(sig);
                    TreeData.Nodes[""].Nodes[sig.FullPathToFile].Nodes.Add(sig.LegendText);
                    Plot.Refresh();
                }
            }
            catch (Exception ex) { }*/
        }

        private void переместитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /*try
            {
                if (TreeData.SelectedNode != null)
                {
                    ScottSeries signal = ActualPlot.GetPlottables<ScottSeries>().Where(q => q.LegendText == TreeData.SelectedNode.Text).First();

                    ScottSeries sig = new ScottSeries(signal._xs.ToArray(), signal._ys.ToArray());
                    // Plot.Multiplot.GetPlot(1).Add.SignalXY(signal._xs, signal._ys, signal.LineColor);
                    sig.LegendText = signal.LegendText;
                    sig.LinePattern = signal.LinePattern;
                    sig.LineWidth = signal.LineWidth;
                    sig.Unit = signal.Unit;
                    sig.FullPathToFile = sig.FullPathToFile;
                    Plot.Multiplot.GetPlot(1).Add.Plottable(sig);
                    TreeData.Nodes[""].Nodes[sig.FullPathToFile].Nodes.Add(sig.LegendText);
                    Plot.Refresh();
                }
            }
            catch (Exception ex) { }*/
        }
        private void kryptonRibbonGroupButton36_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.ChoiseVersion = 0;
            Properties.Settings.Default.Save();

            Application.Restart();
        }

        private void xxx()
        {

            OpenFileDialog o = new OpenFileDialog();
            o.Filter = "ASD|*.trace";
            int k = 0;
            if (o.ShowDialog() == DialogResult.OK)
            {
                FileStream fs = new FileStream(o.FileName, FileMode.Open);
                StreamReader sr = new StreamReader(fs);
                BinaryReader br = new BinaryReader(fs);

                TraceData trace = new TraceData();

                char c = ' ';
                string res = "";
                int count = 0;
                while (br.PeekChar() > -1)
                {
                    byte[] mso = br.ReadBytes(2);
                    byte temp = mso[0];
                    /* b[0] = b[1];????????????????
                     b[1] = temp;*/
                    int countBlock = mso[1] >> 2;

                    byte[] bb = new byte[countBlock * 2];

                    byte[] timeMKS = br.ReadBytes(4);

                    for (int i = 0; i < bb.Length; i = i + 2)
                    {
                        byte[] b = br.ReadBytes(2);
                        temp = b[0];
                        b[0] = b[1];
                        b[1] = temp;

                        bb[i] = b[0];
                        bb[i + 1] = b[1];
                    }
                    //while (br.)
                    byte[] timeUTC = br.ReadBytes(8);
                    byte[] countWord = br.ReadBytes(2);
                    //Array.Reverse(timeUTC);
                    /*temp = timeUTC[7];
                    timeUTC[7] = timeUTC[0];
                    timeUTC[0] = temp;

                    temp = timeUTC[6];
                    timeUTC[6] = timeUTC[1];
                    timeUTC[1] = temp;

                    temp = timeUTC[5];
                    timeUTC[5] = timeUTC[2];
                    timeUTC[2] = temp;

                    temp = timeUTC[4];
                    timeUTC[4] = timeUTC[3];
                    timeUTC[3] = temp;
                    br.ReadBytes(2);*/
                    DateTime date = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                    date.AddSeconds(BitConverter.ToUInt32(timeUTC, 0));
                    //res = String.Format("МСО:{0}\nВремя:{1}\nКС:{2}\nСД:{3}\nОС:{4}", );
                    //res += br.ReadByte();
                    k++;
                    trace.AddBlock(mso, timeMKS, bb, timeUTC, countWord);

                    if (k == 350)
                        k = 0;

                }
                this.Text = res;

            }
        }

        private void kryptonRibbonGroupButton35_Click(object sender, EventArgs e)
        {
            ActualPlot.Grid.MajorLineColor = Colors.Blue;
            ActualPlot.Grid.MajorLineWidth = 2.5f;
            ActualPlot.Grid.MinorLineColor = Colors.LightGray;
            ActualPlot.Grid.MinorLineWidth = 1;
            Plot.Refresh();
        }
        private void kryptonRibbonGroupButton56_Click_1(object sender, EventArgs e)
        {
            Project pr = new Project(this, Plot);
            pr.LoadProject(@"D:\test.grv");
        }

        private void PerformSearch(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                TreeData.SelectedNode = null;
                return;
            }

            TreeNode foundNode = null;

            foreach (TreeNode parent in TreeData.Nodes)
            {
                foundNode = FindChildren(parent.Nodes, searchText);
                if (foundNode != null)
                    break;
            }

            if (foundNode != null)
            {
                TreeData.SelectedNode = foundNode;
                foundNode.EnsureVisible();
                TreeData.Focus();
            }
            else
            {
                TreeData.SelectedNode = null;
            }
        }

        private TreeNode FindChildren(TreeNodeCollection nodes, string searchText)
        {
            foreach (TreeNode child in nodes)
            {
                if (child.Text.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return child;
                }
            }
            return null;
        }

        private void PlotList_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void kryptonRibbonGroupButton37_Click(object sender, EventArgs e)
        {
            LVDGrid2 lvd = new LVDGrid2(this);
            {
                lvd.Show();
            }
        }

        #region --Печать графика--
        private void kryptonRibbonGroupButton27_Click(object sender, EventArgs e)
        {
            PrintGraph();
        }
        void PrintGraph()
        {
            try
            {
                //File.Delete(catalogTemp + "/temp_print.png");

                PrintDocument Document = new PrintDocument();

                Document.PrintPage += new PrintPageEventHandler(Document_PrintPage);

                if (printDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    Document.PrinterSettings = printDialog1.PrinterSettings;
                    Document.PrinterSettings.PrintToFile = true;
                    Document.Print();
                    iw.SystemInformation("Печать", "Печать:" + printDialog1.PrinterSettings.PrinterName + " " + printDialog1.PrinterSettings.Copies.ToString() + " " + printDialog1.PrinterSettings.LandscapeAngle, true);
                    //Log(LogType.Sys, "Печать:" + printDialog1.PrinterSettings.PrinterName + " " + printDialog1.PrinterSettings.Copies.ToString() + " " + printDialog1.PrinterSettings.LandscapeAngle);
                    SetInfo("Отправлено на печать");
                }
            }
            catch (Exception ex) { Log(LogType.Err, ex.ToString()); }
        }



        void Document_PrintPage(object sender, PrintPageEventArgs e)
        {
            //FileStream str = new FileStream(catalogTemp + "/temp_print.png", FileMode.CreateNew, FileAccess.Write);
            try
            {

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

                Log(LogType.Sys, "Создан временный файл для печати");

                System.Drawing.Image img = System.Drawing.Image.FromStream(File.OpenRead(catalogTemp + "/temp_print.png"));//@"I:/Ivanov2/Gyro/temp_print.png"
                img.RotateFlip(RotateFlipType.Rotate90FlipNone);

                //e.Graphics.DrawImage(img, 0,0, new Rectangle(new Point(0,0), new Size(2067, 2922)), GraphicsUnit.Document);
                //            e.Graphics.DrawImage(img, e.MarginBounds);
                e.Graphics.DrawImage(img, 0, 0, 768, 1100);
                //e.Graphics.ScaleTransform(2, 2);
                e.HasMorePages = false;
            }
            catch (Exception ex) { Log(LogType.Err, ex.ToString()); }
        }


        #endregion

        #region --Различные расчеты--

        #region --Среднее значение--
        private void kryptonRibbonGroupButton45_Click(object sender, EventArgs e)
        {
            TabMiddle tab = new TabMiddle(ActualPlot, ActualPlot.GetPlottables<MarkerText>());

            if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabMiddle").Count() == 1)
                MainMenu.RibbonTabs.Remove(MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabMiddle").First());

            MainMenu.RibbonTabs.Add(tab);
            MainMenu.SelectedTab = tab;

            tab.bCancel.Click += (sender1, e1) => { MainMenu.RibbonTabs.Remove(tab); MainMenu.SelectedTab = MainMenu.RibbonTabs["Данные"]; };
            tab.bAccept.Click += (sender1, e1) =>
            {
                try
                {
                    string s = "";
                    if (tab.rbView.Checked)
                    {
                        s = "Расчет среднего значения (по текущему виду):\n";
                        s += String.Format("Текущий диапазон:{0} - {1}\n", ActualPlot.Axes.Bottom.Min, ActualPlot.Axes.Bottom.Min);
                        foreach (ScottSeries ser in ActualPlot.GetPlottables<ScottSeries>())
                        {
                            if (ser.IsVisible)
                            {
                                double mid = -1;
                                int count = 0;
                                (mid, count) = ser.GetMiddle(ActualPlot.Axes.Bottom.Min, ActualPlot.Axes.Bottom.Max,
                               ActualPlot.Axes.Left.Min, ActualPlot.Axes.Left.Max);
                                if (mid != -1)
                                {
                                    s += String.Format("\t{0}\t-\t{1} ({2})\n", ser.LegendText, mid, count);
                                }
                            }
                        }
                        SetInfo(s);
                    }

                    if (tab.rbMarkers.Checked)
                    {
                        if (tab.cbFirstMarker.SelectedItem != null && tab.cbSecondMarker.SelectedItem != null)
                        {
                            s = "Расчет среднего значения (по маркерам):\n";
                            int index1 = ((MarkerText)tab.cbFirstMarker.SelectedItem).GraphIndex;
                            int index2 = ((MarkerText)tab.cbSecondMarker.SelectedItem).GraphIndex;
                            s += String.Format("Текущий диапазон:{0} ({1}) - {2} ({3})\n", ((MarkerText)tab.cbFirstMarker.SelectedItem).X, ((MarkerText)tab.cbFirstMarker.SelectedItem).GraphIndex,
                                ((MarkerText)tab.cbSecondMarker.SelectedItem).X, ((MarkerText)tab.cbSecondMarker.SelectedItem).GraphIndex);
                            foreach (ScottSeries ser in ActualPlot.GetPlottables<ScottSeries>())
                            {
                                double mid1 = -1;

                                if (ser.IsVisible && ser._ys.Count >= index1 && ser._ys.Count >= index2)
                                {
                                    mid1 = ser.GetMiddle(index1, index2, ActualPlot.Axes.Bottom.Min, ActualPlot.Axes.Bottom.Max,
                           ActualPlot.Axes.Left.Min, ActualPlot.Axes.Left.Max);

                                    if (mid1 != -1)
                                    {
                                        s += String.Format("\t{0}\t-\t{1} ({2})\n", ser.LegendText, mid1, index2 - index1);
                                    }
                                    else
                                    {
                                        s += String.Format("\t{0}\t-\t{1}\n", ser.LegendText, "Выход за диапазон расчета");
                                    }
                                }


                                
                            }
                            SetInfo(s);
                        }
                    }

                    switch (tab.cbTypeCount.SelectedIndex)
                    {
                        case 0:

                            break;
                        case 1:
                            break;
                    }
                }
                catch (Exception ex) { iw.ErrorInformation("Ошибка расчета среднего значения", ex.ToString(), true); }
            };

            /*string s = "Расчет среднего значения:\n";
            foreach (ScottSeries ser in Plot.Plot.GetPlottables<ScottSeries>())
            {
                double mid = -1;
                int count = 0;
                (mid, count) = ser.GetMiddle(Plot.Plot.Axes.Bottom.Min, Plot.Plot.Axes.Bottom.Max,
               Plot.Plot.Axes.Left.Min, Plot.Plot.Axes.Left.Max);
                if (mid != -1)
                {
                    s += String.Format("\t{0}\t-\t{1} ({2})\n", ser.LegendText, mid, count);
                }
            }

            SetInfo(s);*/
        }
        #endregion

        #region --Минимум/Максимум--
        private void kryptonRibbonGroupButton62_Click(object sender, EventArgs e)
        {
            IEnumerable<ScottSeries> series = ActualPlot.GetPlottables<ScottSeries>().Where(q => q.IsVisible);

            TabMinMax tab = new TabMinMax(ActualPlot, series, ActualPlot.GetPlottables<MarkerText>());

            if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabMinMax").Count() == 1)
                MainMenu.RibbonTabs.Remove(MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabMinMax").First());

            MainMenu.RibbonTabs.Add(tab);
            MainMenu.SelectedTab = tab;

            tab.bCancel.Click += (sender1, e1) => { MainMenu.RibbonTabs.Remove(tab); MainMenu.SelectedTab = MainMenu.RibbonTabs["Данные"]; };
            tab.bAccept.Click += (sender1, e1) =>
            {
                try
                {
                    string s = "";
                    if (tab.rbView.Checked)
                    {
                        s = "Расчет минимума/максимума (по текущему виду):\n";
                        s += String.Format("Текущий диапазон:{0} - {1}\n", ActualPlot.Axes.Bottom.Min, ActualPlot.Axes.Bottom.Max);
                        foreach (ScottSeries ser in series)
                        {
                            double[] mid = new double[2];
                            int[] count = new int[2];
                            (mid, count) = ser.GetMinMax(ActualPlot.Axes.Bottom.Min, ActualPlot.Axes.Bottom.Max,
                           ActualPlot.Axes.Left.Min, ActualPlot.Axes.Left.Max);


                            /* ser.GetMiddle(Plot.Plot.Axes.Bottom.Min, Plot.Plot.Axes.Bottom.Max,
                            Plot.Plot.Axes.Left.Min, Plot.Plot.Axes.Left.Max);*/
                            if (mid[0] != -1)
                            {
                                s += String.Format("\t{0}\t-\tМин:{1}[{2}] | Макс:{3}[{4}]\n", ser.LegendText, mid[0], count[0], mid[1], count[1]);
                            }
                        }
                        SetInfo(s);
                    }

                    if (tab.rbMarkers.Checked)
                    {
                        if (tab.cbFirstMarker.SelectedItem != null && tab.cbSecondMarker.SelectedItem != null)
                        {
                            s = "Расчет минимума/максимума (по маркерам):\n";
                            int index1 = ((MarkerText)tab.cbFirstMarker.SelectedItem).GraphIndex;
                            int index2 = ((MarkerText)tab.cbSecondMarker.SelectedItem).GraphIndex;
                            s += String.Format("Текущий диапазон:{0} ({1}) - {2} ({3})\n", ((MarkerText)tab.cbFirstMarker.SelectedItem).X, ((MarkerText)tab.cbFirstMarker.SelectedItem).GraphIndex,
                                ((MarkerText)tab.cbSecondMarker.SelectedItem).X, ((MarkerText)tab.cbSecondMarker.SelectedItem).GraphIndex);
                            foreach (ScottSeries ser in series)
                            {

                                double[] mid = new double[2] { -1, -1};
                                int[] count = new int[2];

                                if (ser.IsVisible && ser._ys.Count >= index1 && ser._ys.Count >= index2)
                                {
                                    (mid, count) = ser.GetMinMax(index1, index2, ActualPlot.Axes.Bottom.Min, ActualPlot.Axes.Bottom.Max,
                               ActualPlot.Axes.Left.Min, ActualPlot.Axes.Left.Max);
                                }
                                if (mid[0] != -1)
                                {
                                    s += String.Format("\t{0}\t-\tМин:{1}[{2}] | Макс:{3}[{4}]\n", ser.LegendText, mid[0], count[0], mid[1], count[1]);
                                }
                                else
                                {
                                    s += String.Format("\t{0}\t-\t{1}\n", ser.LegendText, "Выход за диапазон расчета");
                                }
                            }
                            SetInfo(s);
                        }
                    }
                }
                catch (Exception ex) { iw.ErrorInformation("Ошибка расчета минимума/максимума", ex.ToString(), true); }
            };


        }



        #endregion

        #region --Разница значений--
        private void kryptonRibbonGroupButton46_Click(object sender, EventArgs e)
        {
            TabDifference tab = new TabDifference(ActualPlot, ActualPlot.GetPlottables<MarkerText>());

            if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabDifference").Count() == 1)
                MainMenu.RibbonTabs.Remove(MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabDifference").First());

            MainMenu.RibbonTabs.Add(tab);
            MainMenu.SelectedTab = tab;

            tab.bCancel.Click += (sender1, e1) => { MainMenu.RibbonTabs.Remove(tab); MainMenu.SelectedTab = MainMenu.RibbonTabs["Данные"]; };
            tab.bAccept.Click += (sender1, e1) =>
            {
                try
                {
                    string s = "";
                    s = "Расчет разницы значений:\n";
                    MarkerText m1 = ((MarkerText)tab.cbFirstMarker.SelectedItem);
                    MarkerText m2 = ((MarkerText)tab.cbSecondMarker.SelectedItem);
                    s += String.Format("Маркер 1: {0} ({1} | {2})\n", m1.LegendText, m1.X, m1.Y);
                    s += String.Format("Маркер 2: {0} ({1} | {2})\n", m2.LegendText, m2.X, m2.Y);
                    s += String.Format("\tПо оси X: {0}\n", Math.Abs(m2.X - m1.X));
                    s += String.Format("\tПо оси Y: {0}\n", Math.Abs(m2.Y - m1.Y));

                    SetInfo(s);
                }
                catch (Exception ex) { iw.ErrorInformation("Ошибка расчета разницы значений", ex.ToString(), true); }
            };
        }



        public bool ShareX = false, ShareY = false;

        private void kryptonPanel3_Click(object sender, EventArgs e)
        {
            contexCurrentImgFields.Items.Clear();
            imgFieldsNumCur.Images.Clear();
            var item = new KryptonContextMenuImageSelect();
            item.ImageIndexStart = 0;

            for (int i = 0; i < Plot.Multiplot.GetPlots().Length; i++)
            {
                // var item = new KryptonContextMenuImageSelect();
                //item.ImageList = imgFieldsNumCur;
                imgFieldsNumCur.Images.Add(imgFieldsNum.Images[Convert.ToInt32(TreeData.Nodes[i].Text[TreeData.Nodes[i].Text.Length - 1].ToString()) - 1]);
            }
            item.ImageList = imgFieldsNumCur;
            item.ImageIndexEnd = imgFieldsNum.Images.Count - 1;
            item.SelectedIndexChanged += (s, e1) =>
            {
                kryptonPanel3.StateCommon.Image = item.ImageList.Images[item.SelectedIndex];
                ActualPlot = Plot.Multiplot.Subplots.GetPlot(item.SelectedIndex);//Plot.Multiplot.GetPlot(item.SelectedIndex);
                //imgFieldsNum.Images[0]
            };

            contexCurrentImgFields.Items.Add(item);
            contexCurrentImgFields.Show(contexCurrentImgFields);
        }


        private void kryptonRibbonGroupButton55_Click_1(object sender, EventArgs e)
        {
            FormTrace ft = new FormTrace(this);
            {
                ft.Show();
            };
        }

        private void kryptonRibbonGroupButton68_Click(object sender, EventArgs e)
        {
            TraceAnaliz ft = new TraceAnaliz(this);
            {
                ft.Show();
            };
        }

        private void kryptonRibbonGroupButton71_Click(object sender, EventArgs e)
        {
            MathOperation mo = new MathOperation(this);
            {
                mo.Show();
            }
        }

        private void kryptonRibbonGroupButton45_Click_2(object sender, EventArgs e)
        {
            ExportData ft = new ExportData(this);
            {
                ft.Show();
            };
        }

        private void kryptonRibbonGroupButton34_Click_1(object sender, EventArgs e)
        {
            PlottablesList pl = new PlottablesList(this);
            pl.Show();
        }

        #region Проект
        private void grvProjectOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog o = new OpenFileDialog())
            {
                o.Filter = "GraphViewer Project|*.grv";

                if (o.ShowDialog() == DialogResult.OK)
                {
                    Project pr = new Project(this, Plot);

                    pr.LoadProject(o.FileName);
                    this.Text = "GraphViewer - " + pr.ProjectName;
                    AboutProject = pr.ProjectAbout;
                }
            }
        }

       
        private void grvProjectSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog o = new SaveFileDialog())
            {
                o.Filter = "GraphViewer Project|*.grv";

                if (o.ShowDialog() == DialogResult.OK)
                {
                    Project pr = new Project(this, Plot);
                    pr.ProjectAbout = AboutProject;
                    pr.ProjectName = Path.GetFileNameWithoutExtension(o.FileName);
                    pr.SaveProject(o.FileName);
                    this.Text = "GraphViewer - " + pr.ProjectName;

                }
            }
        }

        private void grvProjectAbout_Click(object sender, EventArgs e)
        {
            AboutProject ab = new AboutProject(this);
            ab.Show();
            ab.richTextBox1.Text = AboutProject;

        }
        #endregion


        private void kryptonSplitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {
            Properties.Settings.Default.Splitter = kryptonSplitContainer1.SplitterDistance;
            Properties.Settings.Default.Save();
        }

        private void bAddGraphField_Click(object sender, EventArgs e)
        {

        }




        #endregion

        #region --Конвертер--
        private void kryptonRibbonGroupButton56_Click(object sender, EventArgs e)
        {
            TabConvertor tab = new TabConvertor(this, ActualPlot, ActualPlot.GetPlottables<ScottSeries>());

            if (MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabConvertor").Count() == 1)
                MainMenu.RibbonTabs.Remove(MainMenu.RibbonTabs.Where(q => q.GetType().Name == "TabConvertor").First());

            MainMenu.RibbonTabs.Add(tab);
            MainMenu.SelectedTab = tab;

            tab.bCancel.Click += (sender1, e1) => { MainMenu.RibbonTabs.Remove(tab); MainMenu.SelectedTab = MainMenu.RibbonTabs["Данные"]; };
            tab.bAccept.Click += (sender1, e1) =>
            {
                try
                {
                    string s = "";


                    ScottSeries ser = ((ScottSeries)tab.cbGraph.SelectedItem);
                    List<double> newY = new List<double>();
                    string un = "";
                    switch (tab.cbUnit.SelectedItem.ToString())
                    {
                        case "м/с":
                            //м/с -> км/ч
                            for (int i = 0; i < ser._ys.Count; i++)
                            {
                                newY.Add(ConvertingValues.fromKMH_toMS(ser._ys[i]));
                            }
                            ser._ys = newY;
                            ser.UpdateDataSource();
                            un = ser.Unit;
                            ser.Unit = "м/с";
                            s = String.Format("Перевод параметра {0} из '{1}' в '{2}'", ser.LegendText, un, ser.Unit);
                            break;
                        case "км/ч":
                            for (int i = 0; i < ser._ys.Count; i++)
                            {
                                newY.Add(ConvertingValues.fromMS_toKMH(ser._ys[i]));
                            }
                            ser._ys = newY;
                            ser.UpdateDataSource();
                            un = ser.Unit;
                            ser.Unit = "км/ч";
                            s = String.Format("Перевод параметра {0} из '{1}' в '{2}'", ser.LegendText, un, ser.Unit);


                            break;
                        case "м":
                            for (int i = 0; i < ser._ys.Count; i++)
                            {
                                newY.Add(ConvertingValues.fromKM_toM(ser._ys[i]));
                            }
                            ser._ys = newY;
                            ser.UpdateDataSource();
                            un = ser.Unit;
                            ser.Unit = "м";
                            s = String.Format("Перевод параметра {0} из '{1}' в '{2}'", ser.LegendText, un, ser.Unit);

                            break;
                        case "км":
                            for (int i = 0; i < ser._ys.Count; i++)
                            {
                                newY.Add(ConvertingValues.fromM_toKM(ser._ys[i]));
                            }
                            ser._ys = newY;
                            ser.UpdateDataSource();
                            un = ser.Unit;
                            ser.Unit = "км";
                            s = String.Format("Перевод параметра {0} из '{1}' в '{2}'", ser.LegendText, un, ser.Unit);

                            break;
                        case "⁰":
                            switch (ser.Unit)
                            {
                                case "рад":
                                    for (int i = 0; i < ser._ys.Count; i++)
                                    {
                                        newY.Add(ConvertingValues.fromRad_toGr(ser._ys[i]));
                                    }
                                    ser._ys = newY;
                                    ser.UpdateDataSource();
                                    un = ser.Unit;
                                    ser.Unit = "⁰";
                                    s = String.Format("Перевод параметра {0} из '{1}' в '{2}'", ser.LegendText, un, ser.Unit);

                                    break;
                            }

                            /* toBox.Items.Add(_form2.Units["км"]);
                             toBox.Items.Add(_form2.Units["м"]);*/
                            break;
                        case "рад":
                            for (int i = 0; i < ser._ys.Count; i++)
                            {
                                newY.Add(ConvertingValues.fromGr_toRad(ser._ys[i]));
                            }
                            ser._ys = newY;
                            ser.UpdateDataSource();
                            un = ser.Unit;
                            ser.Unit = "рад";
                            s = String.Format("Перевод параметра {0} из '{1}' в '{2}'", ser.LegendText, un, ser.Unit);

                            break;
                        /////////////////////Добавить

                        case "рад/с":
                            for (int i = 0; i < ser._ys.Count; i++)
                            {
                                newY.Add(ConvertingValues.fromGrS_toRad(ser._ys[i]));
                            }
                            ser._ys = newY;
                            ser.UpdateDataSource();
                            un = ser.Unit;
                            ser.Unit = "рад/с";
                            s = String.Format("Перевод параметра {0} из '{1}' в '{2}'", ser.LegendText, un, ser.Unit);

                            break;
                        case "⁰/с":
                            for (int i = 0; i < ser._ys.Count; i++)
                            {
                                newY.Add(ConvertingValues.fromRadS_toGrs(ser._ys[i]));
                            }
                            ser._ys = newY;
                            ser.UpdateDataSource();
                            un = ser.Unit;
                            ser.Unit = "⁰/с";
                            s = String.Format("Перевод параметра {0} из '{1}' в '{2}'", ser.LegendText, un, ser.Unit);
                            break;
                    }





                    SetInfo(s);
                }
                catch (Exception ex) { iw.ErrorInformation("Ошибка конвертации величин", ex.ToString(), true); }
            };
        }
        #endregion

        #region --Погрешность--
        private void kryptonRibbonGroupButton45_Click_1(object sender, EventArgs e)
        {
            ErrorCounter err = new ErrorCounter(this);
            {
                err.Show();
            }
        }
        #endregion


        #endregion

        private void kryptonRibbonGroupButton4_Click(object sender, EventArgs e)
        {
            if (kryptonRibbonGroupButton4.Checked)
            {
                manager.Annotation.Add("test", new CustomAnnotation(manager.Model, "test", CustomAnnotation.Type.Point));
                isAnn = true;
            }
            else
            {
                isAnn = false;
            }
        }

        private void kryptonRibbonGroupButton1_Click(object sender, EventArgs e)
        {
            LoadFileData l = new LoadFileData(this);
            {
                l.ShowDialog();
            }
        }
    }
    public class InformationWindow
    {
        MainGraph f;
        KryptonTaskDialog td = new KryptonTaskDialog();
        public InformationWindow(MainGraph _f)
        {
            f = _f;
        }

        /// <summary>
        /// Обычная информация
        /// </summary>
        /// <param name="caption">Заголовок</param>
        /// <param name="info">Текст</param>
        /// <param name="setInfo">Отображать текст в информационном поле?</param>
        public void CommonInformation(string caption, string info, bool setInfo)
        {
            td = new KryptonTaskDialog();
            
            td.CommonButtons = TaskDialogButtons.OK;
            td.Icon = MessageBoxIcon.Information;
            td.Content = info;
            td.MainInstruction = caption;
            f.Log(MainGraph.LogType.Info, info);
            if (setInfo) f.SetInfo(caption + ": " + info);
            td.ShowDialog();
        }

        /// <summary>
        /// Обычная информация
        /// </summary>
        /// <param name="caption">Заголовок</param>
        /// <param name="info">Текст</param>
        /// <param name="footText">Текст ссылки</param>
        /// <param name="footLink">Ссылка на папку/файл</param>
        /// <param name="setInfo">Отображать текст в информационном поле?</param>
        public void CommonInformation(string caption, string info, string footText, string footLink, bool setInfo)
        {
            td = new KryptonTaskDialog();
            td.CommonButtons = TaskDialogButtons.OK;
            td.Icon = MessageBoxIcon.Information;
            td.Content = info;
            td.MainInstruction = caption;
            td.FooterHyperlink = footText;
            td.FooterHyperlinkClicked += (s, e) => { Process.Start(footLink); };
            f.Log(MainGraph.LogType.Info, info);
            if (setInfo) f.SetInfo(caption + ": " + info);
            td.ShowDialog();
        }

        /// <summary>
        /// Сиситемная информация
        /// </summary>
        /// <param name="caption">Заголовок</param>
        /// <param name="info">Текст</param>
        /// <param name="setInfo">Отображать текст в информационном поле?</param>
        public void SystemInformation(string caption, string info, bool setInfo)
        {
            td = new KryptonTaskDialog();
            td.CommonButtons = TaskDialogButtons.OK;
            td.Icon = MessageBoxIcon.Information;
            td.Content = info;
            td.MainInstruction = caption;
            f.Log(MainGraph.LogType.Sys, info);
            if (setInfo) f.SetInfo(caption + ": " + info);
            td.ShowDialog();
        }

        /// <summary>
        /// Ошибки
        /// </summary>
        /// <param name="caption">Заголовок</param>
        /// <param name="info">Текст</param>
        /// <param name="setInfo">Отображать текст в информационном поле?</param>
        public void ErrorInformation(string caption, string info, bool setInfo)
        {
            td = new KryptonTaskDialog();
            td.CommonButtons = TaskDialogButtons.OK;
            td.Icon = MessageBoxIcon.Error;
            td.Content = info;
            td.MainInstruction = caption;
            f.Log(MainGraph.LogType.Err, info);
            if (setInfo) f.SetInfo(caption + ": " + info);

            td.FooterHyperlink = "Сообщить об ошибке";
            td.FooterHyperlinkClicked += (s, e) => {
                using (TheBat b = new TheBat(f))
                {
                    b.Show();
                    b.rtbMailBody.Text = caption + ": " + info;
                    b.tbEmail.Text = Environment.MachineName + "@elprib.ru";
                    b.bSend.PerformClick();
                }
                //CommonInformation("Отчет об отправке", "Сообщение об ошибке успешно отправлено", true);
                
            };
            td.ShowDialog();
        }

        /// <summary>
        /// Справочная информация информация
        /// </summary>
        /// <param name="caption">Заголовок</param>
        /// <param name="info">Текст</param>
        /// <param name="topic">Раздел</param>
        /// <param name="setInfo">Отображать текст в информационном поле?</param>
        public void HelpInformation(string caption, string info, string topic, bool setInfo)
        {
            td = new KryptonTaskDialog();
            td.CommonButtons = TaskDialogButtons.OK;
            td.Icon = MessageBoxIcon.Information;
            td.Content = info;
            td.MainInstruction = caption;
            td.TextExtra = topic;
            td.FooterHyperlink = "Дополнительная справка";
            td.FooterHyperlinkClicked += (s, e) => { Process.Start(f.catalog + @"\GraphViewer 2.chm"); };
            if (setInfo) f.SetInfo(caption + ": " + info);
            td.ShowDialog();
        }
    }
        
}
