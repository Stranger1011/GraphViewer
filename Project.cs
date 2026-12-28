using Gyro2.Graph;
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
using System.Reflection;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.Win32;
using ScottPlot.WinForms;
using System.Xml;
using System.Xml.Linq;
using ScottPlot.MultiplotLayouts;
using Krypton.Toolkit;
using System.Threading;

namespace Gyro2.GraphViewer
{
    [Serializable]
    public class Project
    {

        /// <summary>
        /// Наименование проекта
        /// </summary>
        public string ProjectName { get; set; }
        /// <summary>
        /// Описание проекта
        /// </summary>
        public string ProjectAbout { get; set; }
        /// <summary>
        /// Версия, в которой сохранен проект
        /// </summary>
        public string ProjectVersion { get; set; }
        /// <summary>
        /// Используемое поле графиков
        /// </summary>
        public FormsPlot Plot { get; set; }
        /// <summary>
        /// Хранение настроек рабочего Plot
        /// </summary>
        public Plot _Plot { get; set; }
        /// <summary>
        /// Обьект главной формы
        /// </summary>
        public MainGraph Main { get; set; }
        /// <summary>
        /// Словарь параметров поля
        /// </summary>
        List<Dictionary<string, string>> Fields = new List<Dictionary<string, string>>();
        /// <summary>
        /// Словарь параметров области
        /// </summary>
        List<Dictionary<string, string>> Regions = new List<Dictionary<string, string>>();
        /// <summary>
        /// Словарь параметров графика
        /// </summary>
        List<Dictionary<string, string>> Series = new List<Dictionary<string, string>>();
        /// <summary>
        /// Словарь параметров маркера
        /// </summary>
        List<Dictionary<string, string>> Markers = new List<Dictionary<string, string>>();
        /// <summary>
        /// Словарь параметров текста
        /// </summary>
        List<Dictionary<string, string>> Texts = new List<Dictionary<string, string>>();
        /// <summary>
        /// Словарь параметров линии
        /// </summary>
        List<Dictionary<string, string>> Lines = new List<Dictionary<string, string>>();
        /// <summary>
        /// Словарь параметров диапазона
        /// </summary>
        List<Dictionary<string, string>> Spans = new List<Dictionary<string, string>>();
        /// <summary>
        /// Словарь параметров комментария
        /// </summary>
        List<Dictionary<string, string>> ToolTips = new List<Dictionary<string, string>>();
        /// <summary>
        /// Словарь параметров линейки
        /// </summary>
        List<Dictionary<string, string>> Brackets = new List<Dictionary<string, string>>();

        public Project(MainGraph g, FormsPlot p)
        {
            Main = g;
            Plot = p;
        }
        //////////////////////////////////////////////////////////////////////

        #region Поля
        /// <summary>
        /// Сохранение полей в файл
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="plot"></param>
        /// <param name="ShareX"></param>
        /// <param name="ShareY"></param>
        public int SaveField(XmlWriter writer, FormsPlot plot, bool ShareX, bool ShareY)
        {
            int count = 0;
            try
            {                
                writer.WriteStartElement("Fields");
                writer.WriteAttributeString("Count", plot.Multiplot.Count().ToString());
                writer.WriteAttributeString("Layout", plot.Multiplot.Layout.GetType().Name);
                writer.WriteAttributeString("ShareX", ShareX.ToString());
                writer.WriteAttributeString("ShareY", ShareY.ToString());

                for (int i = 0; i < plot.Multiplot.Subplots.GetPlots().Length; i++)
                {
                    writer.WriteStartElement("Field_" + (i + 1).ToString());

                    writer.WriteElementString("Title", plot.Multiplot.GetPlot(i).Axes.Title.Label.Text);
                    writer.WriteElementString("FontSize", plot.Multiplot.GetPlot(i).Axes.Title.Label.FontSize.ToString());

                    writer.WriteElementString("Leg_FontSize", plot.Multiplot.GetPlot(i).Legend.FontSize.ToString());
                    writer.WriteElementString("Leg_Alignment", plot.Multiplot.GetPlot(i).Legend.Alignment.ToString());

                    writer.WriteElementString("AxeLeft_Label", plot.Multiplot.GetPlot(i).Axes.Left.Label.Text);
                    writer.WriteElementString("AxeBottom_Label", plot.Multiplot.GetPlot(i).Axes.Bottom.Label.Text);
                    writer.WriteElementString("Axe_FontSize", plot.Multiplot.GetPlot(i).Axes.Left.Label.FontSize.ToString());
                    writer.WriteElementString("Axe_Bold", plot.Multiplot.GetPlot(i).Axes.Left.Label.Bold.ToString());
                    writer.WriteElementString("Axe_Italic", plot.Multiplot.GetPlot(i).Axes.Left.Label.Italic.ToString());
                    writer.WriteElementString("Axe_ForeColor", plot.Multiplot.GetPlot(i).Axes.Left.Label.ForeColor.ARGB.ToString());
                    writer.WriteElementString("Axe_BackgroundColor", plot.Multiplot.GetPlot(i).Axes.Left.Label.BackgroundColor.ARGB.ToString());

                    writer.WriteElementString("AxeLeft_Min", plot.Multiplot.GetPlot(i).Axes.Left.Min.ToString());
                    writer.WriteElementString("AxeLeft_Max", plot.Multiplot.GetPlot(i).Axes.Left.Max.ToString());
                    writer.WriteElementString("AxeBottom_Min", plot.Multiplot.GetPlot(i).Axes.Bottom.Min.ToString());
                    writer.WriteElementString("AxeBottom_Max", plot.Multiplot.GetPlot(i).Axes.Bottom.Max.ToString());

                    var x = Main.LayoutParam[plot.Multiplot.GetPlot(i)];
                    string _x = "";
                    for (int g = 0; g < x.Length; g++)
                    {
                        if (g == x.Length - 1)
                            _x += x[g];
                        else
                            _x += x[g] + ",";
                    }
                    writer.WriteElementString("CustomGrid", _x);

                    writer.WriteEndElement();
                    count++;
                }
                writer.WriteEndElement();

                return count;
            }
            catch (Exception ex)
            {
                Main.iw.ErrorInformation($"Сохранение поля {count + 1}", ex.ToString(), false);
                return count;
            }
        }
        /// <summary>
        /// Добавление данных поля в список словаря
        /// </summary>
        /// <param name="el"></param>
        void PrepareField(XElement el)
        {
            int filedsCount = Convert.ToInt32(el.Attribute("Count").Value);

            for (int i = 0; i < filedsCount; i++)
            {
                Fields.Add(new Dictionary<string, string>()
                {
                    {"Title",""},
                    {"FontSize",""},
                    {"Leg_FontSize",""},
                    {"Leg_Alignment",""},
                    {"AxeLeft_Label",""},
                    {"AxeBottom_Label",""},
                    {"Axe_FontSize",""},
                    {"Axe_Bold",""},
                    {"Axe_Italic",""},
                    {"Axe_ForeColor",""},
                    {"Axe_BackgroundColor",""},
                    {"AxeLeft_Min",""},
                    {"AxeLeft_Max",""},
                    {"AxeBottom_Min",""},
                    {"AxeBottom_Max",""},
                    {"CustomGrid",""}
                });
            }
        }
        /// <summary>
        /// Создание полей
        /// </summary>
        /// <param name="count">Количество полей</param>
        /// <param name="Layout">Схема расположения</param>
        /// <param name="ShareX">Совмещенная ось X</param>
        /// <param name="ShareY">Совмещенная ось Y</param>
        private void CreateFields(int count, string Layout, string ShareX, string ShareY)
        {
            //Plot.Multiplot.AddPlots(count);
            //Plot.Multiplot.Reset();

            int x = 0;
            ScottPlot.MultiplotLayouts.CustomGrid w = new ScottPlot.MultiplotLayouts.CustomGrid();

            //for(int i = 0; i < count; i++)
            switch (Layout)
            {
                case "Rows": Plot.Multiplot.Layout = new Rows(); break;
                case "Columns": Plot.Multiplot.Layout = new Columns(); break;
                    //case "CustomGrid": break;
            }

            /* if (Plot.Multiplot.GetPlots().Length <= count)
             {
                 count -= Plot.Multiplot.GetPlots().Length;
                 Plot.Multiplot.AddPlots(count);

             }

             if (Plot.Multiplot.GetPlots().Length > count)
             {
                 while (Plot.Multiplot.GetPlots().Length != count)
                     Plot.Multiplot.RemovePlot(Plot.Multiplot.GetPlots().Reverse().First());
             }*/

            Plot.Multiplot.AddPlots(count);

            /*for (int i = 0; i < count; i++)
            {
                ScottPlot.Plot _newPlot = new Plot();
                _newPlot.Legend = new Legend(_newPlot);
                _newPlot.Legend.FontSize = 12;
                _newPlot.Legend.Alignment = Alignment.LowerRight;
                Plot.Multiplot.Subplots.Add(_newPlot);
            }*/

            //  for (int i = 0; i < count;i++)
            foreach (Plot p in Plot.Multiplot.GetPlots())
            {
                p.Axes.Title.Label.Text = Fields[x]["Title"];
                p.Axes.Title.Label.FontSize = Convert.ToSingle(Fields[x]["FontSize"]);
                
                //p.Legend = new Legend(p);
                p.Legend.FontSize = Convert.ToSingle(Fields[x]["Leg_FontSize"]);
                switch (Fields[x]["Leg_Alignment"])
                {
                    case "UpperLeft": p.Legend.Alignment = Alignment.UpperLeft; break;
                    case "UpperCenter": p.Legend.Alignment = Alignment.UpperCenter; break;
                    case "UpperRight": p.Legend.Alignment = Alignment.UpperRight; break;
                    case "MiddleLeft": p.Legend.Alignment = Alignment.MiddleLeft; break;
                    case "MiddleCenter": p.Legend.Alignment = Alignment.MiddleCenter; break;
                    case "MiddleRight": p.Legend.Alignment = Alignment.MiddleRight; break;
                    case "LowerLeft": p.Legend.Alignment = Alignment.LowerLeft; break;
                    case "LowerCenter": p.Legend.Alignment = Alignment.LowerCenter; break;
                    case "LowerRight": p.Legend.Alignment = Alignment.LowerRight; break;
                }

                p.Axes.Left.Label.Text = Fields[x]["AxeLeft_Label"];
                p.Axes.Bottom.Label.Text = Fields[x]["AxeBottom_Label"];
                p.Axes.Left.Label.FontSize = Convert.ToSingle(Fields[x]["Axe_FontSize"]);
                p.Axes.Bottom.Label.FontSize = Convert.ToSingle(Fields[x]["Axe_FontSize"]);
                p.Axes.Left.Label.Bold = Convert.ToBoolean(Fields[x]["Axe_Bold"]);
                p.Axes.Bottom.Label.Bold = Convert.ToBoolean(Fields[x]["Axe_Bold"]);
                p.Axes.Left.Label.Italic = Convert.ToBoolean(Fields[x]["Axe_Italic"]);
                p.Axes.Bottom.Label.Italic = Convert.ToBoolean(Fields[x]["Axe_Italic"]);
                p.Axes.Left.Label.ForeColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(Fields[x]["Axe_ForeColor"]));
                p.Axes.Bottom.Label.ForeColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(Fields[x]["Axe_ForeColor"]));
                p.Axes.Left.Label.BackgroundColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(Fields[x]["Axe_BackgroundColor"]));
                p.Axes.Bottom.Label.BackgroundColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(Fields[x]["Axe_BackgroundColor"]));
                p.Axes.Left.Min = Convert.ToDouble(Fields[x]["AxeLeft_Min"]);
                p.Axes.Bottom.Min = Convert.ToDouble(Fields[x]["AxeBottom_Min"]);
                p.Axes.Left.Max = Convert.ToDouble(Fields[x]["AxeLeft_Max"]);
                p.Axes.Bottom.Max = Convert.ToDouble(Fields[x]["AxeBottom_Max"]);

                string[] q = Fields[x]["CustomGrid"].Split(',');
                
                w.Set(p, new GridCell(Convert.ToInt32(q[0]), Convert.ToInt32(q[1]), Convert.ToInt32(q[2]),
                    Convert.ToInt32(q[3]), Convert.ToInt32(q[4]), Convert.ToInt32(q[5])));

                //Plot.Multiplot.Subplots.Add(p);

                Main.UpdateLayouts(p, new int[] { Convert.ToInt32(q[0]), Convert.ToInt32(q[1]), Convert.ToInt32(q[2]),
                    Convert.ToInt32(q[3]), Convert.ToInt32(q[4]), Convert.ToInt32(q[5])});
                
                x++;

                Properties.Settings.Default.GridRow = Convert.ToInt32(q[2]);
                Properties.Settings.Default.GridCol = Convert.ToInt32(q[3]);

                Main.TreeData.Nodes.Add("Поле" + x.ToString(), "Поле" + x.ToString());
                Main.graph.Add(new List<ScottSeries>());

            }
                
            
            Plot.Multiplot.Layout = w;

            if (Convert.ToBoolean(ShareX))
            {
                Plot.Multiplot.SharedAxes.ShareX(Plot.Multiplot.GetPlots());
                Main.ShareX = true;
            }
            if (Convert.ToBoolean(ShareY))
            {
                Plot.Multiplot.SharedAxes.ShareY(Plot.Multiplot.GetPlots());
                Main.ShareY = true;
            }
        }

        #endregion

        #region Области
        // <summary>
        /// Сохранение маркеров в файл
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="plot"></param>
        public int SaveRegions(XmlWriter writer)
        {
            int indTT = 0, indField = 0;
            try
            {
                foreach (Area p in Main.regions.Values)
                {
                     indTT++;                    
                }
                writer.WriteStartElement("Regions");
                writer.WriteAttributeString("Count", indTT.ToString());
                indTT = 0;

                    foreach (Area p in Main.regions.Values)
                    {
                        writer.WriteStartElement("Region_" + (indTT + 1).ToString());
                        writer.WriteElementString("Name", p.Name);
                        writer.WriteElementString("FieldIndex", p.fieldIndex.ToString());
                        writer.WriteElementString("Xmin", p.Xmin.ToString());
                        writer.WriteElementString("Xmax", p.Xmax.ToString());
                        writer.WriteElementString("Ymin", p.Ymin.ToString());
                        writer.WriteElementString("Ymax", p.Ymax.ToString());
                        writer.WriteEndElement();
                        indTT++;
                    }                   
                
                writer.WriteEndElement();
                return indTT;
            }
            catch (Exception ex)
            {
                Main.iw.ErrorInformation($"Сохранение региона {indTT + 1}", ex.ToString(), false);
                return indTT;
            }
        }

        /// <summary>
        /// Добавление данных комментария в список словаря
        /// </summary>
        /// <param name="el"></param>
        void PrepareRegions(XElement el)
        {
            int ttCount = Convert.ToInt32(el.Attribute("Count").Value);

            for (int i = 0; i < ttCount; i++)
            {
                Regions.Add(new Dictionary<string, string>()
                {
                    {"Name",""},
                    {"FieldIndex",""},
                    {"Xmin",""},
                    {"Xmax",""},
                    {"Ymin",""},
                    {"Ymax",""}
                });
            }
        }

        /// <summary>
        /// Создание графиков
        /// </summary>
        private void CreateRegions()
        {
            foreach (var t in Regions.Reverse<Dictionary<string, string>>())
            {
                Area s = new Area();
                
                s.Name = t["Name"];
                s.fieldIndex = Convert.ToInt32(t["FieldIndex"]);
                s.Xmin = Convert.ToDouble(t["Xmin"]);
                s.Xmax = Convert.ToDouble(t["Xmax"]);
                s.Ymin = Convert.ToDouble(t["Ymin"]);
                s.Ymax = Convert.ToDouble(t["Ymax"]);

                Main.regions.Add(s.Name, s);
            }
        }
        #endregion

        #region Графики
        // <summary>
        /// Сохранение графиков в файл
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="plot"></param>
        /// <param name="ShareX"></param>
        /// <param name="ShareY"></param>
        public int SaveSeries(XmlWriter writer, FormsPlot plot)
        {
            int indGraph = 0, indField = 0;
            try
            {
                foreach (var p in Main.graph)
                {
                    foreach (ScottSeries series in p)
                    {
                        indGraph++;
                    }
                }
                /*
                foreach (Plot p in Plot.Multiplot.GetPlots())
                {
                    foreach (ScottSeries series in p.GetPlottables<ScottSeries>())
                    {
                        indGraph++;
                    }
                }*/
                writer.WriteStartElement("Series");
                writer.WriteAttributeString("Count", indGraph.ToString());
                indGraph = 0;

                foreach (var p in Main.graph)
                {
                    foreach (ScottSeries series in p)
                    {
                        /*foreach (Plot p in Plot.Multiplot.GetPlots())
                        {
                            foreach (ScottSeries series in p.GetPlottables<ScottSeries>())
                            {*/
                        writer.WriteStartElement("Series_" + (indGraph + 1).ToString());

                        writer.WriteElementString("TreePath", series.TreePath);
                        writer.WriteElementString("FieldIndex", indField.ToString());
                        writer.WriteElementString("XOffset", series.Data.XOffset.ToString());
                        writer.WriteElementString("YOffset", series.Data.YOffset.ToString());
                        writer.WriteElementString("UnitX", series.UnitX);
                        writer.WriteElementString("UnitY", series.Unit);
                        writer.WriteElementString("LegendText", series.LegendText);
                        writer.WriteElementString("FullPathToFile", series.FullPathToFile);
                        writer.WriteElementString("IsVisible", series.IsVisible.ToString());
                        writer.WriteElementString("LinePattern", series.LinePattern.Name);
                        writer.WriteElementString("LineWidth", series.LineWidth.ToString());
                        writer.WriteElementString("LineColor", series.LineColor.ARGB.ToString());
                        writer.WriteElementString("MarkerShape", ((int)series.MarkerShape).ToString());
                        writer.WriteElementString("MarkerSize", series.MarkerSize.ToString());
                        writer.WriteElementString("MarkerFillColor", series.MarkerFillColor.ARGB.ToString());
                        writer.WriteElementString("xs", String.Join(" ", series._xs.Select(q => q)));
                        writer.WriteElementString("ys", String.Join(" ", series._ys.Select(q => q)));
                        writer.WriteEndElement();
                        indGraph++;
                    }
                    indField++;
                }
                writer.WriteEndElement();
                return indGraph;
            }
            catch (Exception ex)
            {
                Main.iw.ErrorInformation($"Сохранение графика {indGraph + 1}", ex.ToString(), false);
                return indGraph;
            }
        }
        /// <summary>
        /// Добавление данных поля в список словаря
        /// </summary>
        /// <param name="el"></param>
        void PrepareSeries(XElement el)
        {
            int seriesCount = Convert.ToInt32(el.Attribute("Count").Value);

            for (int i = 0; i < seriesCount; i++)
            {
                Series.Add(new Dictionary<string, string>()
                {
                    {"TreePath",""},
                    {"FieldIndex",""},
                    {"XOffset",""},
                    {"YOffset",""},
                    {"UnitX",""},
                    {"UnitY",""},
                    {"LegendText",""},
                    {"FullPathToFile",""},
                    {"IsVisible",""},
                    {"LinePattern",""},
                    {"LineWidth",""},
                    {"LineColor",""},
                    {"MarkerShape",""},
                    {"MarkerSize",""},
                    {"MarkerFillColor",""},
                    {"xs",""},
                    {"ys",""}
                });
            }
        }
        /// <summary>
        /// Создание графиков
        /// </summary>
        private void CreateSeries()
        {
            Main.TreeData.BeginUpdate();
            foreach (var t in Series)
            {
                ScottSeries s = new ScottSeries();

                s.TreePath = t["TreePath"];
                s._xs = t["xs"].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(q => double.Parse(q))
                    .ToList();
                s._ys = t["ys"].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(q => double.Parse(q))
                    .ToList();
                s.UpdateDataSource();

                s.Data.XOffset = Convert.ToDouble(t["XOffset"]);
                s.Data.YOffset = Convert.ToDouble(t["YOffset"]);
                s.UnitX = t["UnitX"];
                s.Unit = t["UnitY"];
                s.LegendText = t["LegendText"];
                s.FullPathToFile = t["FullPathToFile"];
                s.IsVisible = Convert.ToBoolean(t["IsVisible"]);
                switch (t["LinePattern"])
                {
                    case "Solid":
                        s.LinePattern = LinePattern.Solid;
                        break;

                    case "Dashed":
                        s.LinePattern = LinePattern.Dashed;
                        break;

                    case "Dotted":
                        s.LinePattern = LinePattern.Dotted;
                        break;

                    case "DenselyDashed":
                        s.LinePattern = LinePattern.DenselyDashed;
                        break;
                }
                s.LineWidth = Convert.ToSingle(t["LineWidth"]);
                s.LineColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LineColor"]));
                s.MarkerShape = (MarkerShape)Convert.ToInt32(t["MarkerShape"]);
                s.MarkerSize = Convert.ToSingle(t["MarkerSize"]);
                s.MarkerFillColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["MarkerFillColor"]));

                Main.graph[Convert.ToInt32(t["FieldIndex"])].Add(s);
                Plot.Multiplot.GetPlots()[Convert.ToInt32(t["FieldIndex"])].PlottableList.Add(Main.graph[Convert.ToInt32(t["FieldIndex"])][Main.graph[Convert.ToInt32(t["FieldIndex"])].Count-1]);
                AddPathToTreeView(s.TreePath, Main.TreeData, s);
                
            }
            Main.TreeData.EndUpdate();


        }

        #endregion

        #region Маркеры
        // <summary>
        /// Сохранение маркеров в файл
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="plot"></param>
        public int SaveMarkers(XmlWriter writer, FormsPlot plot)
        {
            int indMarker = 0, indField = 0;
            try
            {
                foreach (Plot p in Plot.Multiplot.GetPlots())
                {
                    foreach (MarkerText series in p.GetPlottables<MarkerText>())
                    {
                        indMarker++;
                    }
                }
                writer.WriteStartElement("Markers");
                writer.WriteAttributeString("Count", indMarker.ToString());
                indMarker = 0;

                foreach (Plot p in Plot.Multiplot.GetPlots())
                {
                    foreach (MarkerText marker in p.GetPlottables<MarkerText>())
                    {
                        writer.WriteStartElement("Marker_" + (indMarker + 1).ToString());
                        writer.WriteElementString("Name", marker.MarkerName.ToString());
                        writer.WriteElementString("Tag", marker.Tag1.ToString());
                        writer.WriteElementString("SpecTag", marker.SpecTag.ToString());
                        writer.WriteElementString("FieldIndex", indField.ToString());

                        writer.WriteElementString("Shape", ((int)marker.MarkerShape).ToString());
                        writer.WriteElementString("Size", marker.MarkerSize.ToString());
                        writer.WriteElementString("TextSize", marker.text.LabelFontSize.ToString());
                        writer.WriteElementString("LineWidth", marker.MarkerLineWidth.ToString());
                        writer.WriteElementString("FillColor", marker.MarkerFillColor.ARGB.ToString());
                        writer.WriteElementString("LineColor", marker.MarkerLineColor.ARGB.ToString());

                        writer.WriteElementString("X", marker.X.ToString());
                        writer.WriteElementString("Y", marker.Y.ToString());
                        if(marker.GraphName != null)
                            writer.WriteElementString("GraphName", marker.GraphName.ToString());
                        else
                            writer.WriteElementString("GraphName", "");
                        writer.WriteElementString("GraphIndex", marker.GraphIndex.ToString());
                        writer.WriteElementString("IsVisible", marker.IsVisible.ToString());
                        writer.WriteElementString("IsVisibleCoord", marker.isVisibleCoord.ToString());
                        writer.WriteEndElement();
                        indMarker++;
                    }

                   /* foreach (MText marker in p.GetPlottables<MText>())
                    {
                        writer.WriteStartElement("MText_" + (indMarker + 1).ToString());
                        writer.WriteElementString("LabelFontSize", marker.LabelFontSize.ToString());
                        writer.WriteElementString("LabelFontColor", marker.LabelFontColor.ARGB.ToString());
                        writer.WriteElementString("LabelOffsetY", marker.LabelOffsetY.ToString());
                        writer.WriteElementString("LabelAlignment", marker.LabelAlignment.ToString());

                        writer.WriteElementString("X", marker.Location.X.ToString());
                        writer.WriteElementString("Y", marker.Location.Y.ToString());
                        
                        writer.WriteEndElement();
                    }*/

                    
                    indField++;
                }
                writer.WriteEndElement();
                return indMarker;
            }
            catch (Exception ex)
            {
                Main.iw.ErrorInformation($"Сохранение маркера {indMarker + 1}", ex.ToString(), false);
                return indMarker;
            }
        }

        /// <summary>
        /// Добавление данных маркера в список словаря
        /// </summary>
        /// <param name="el"></param>
        void PrepareMarkers(XElement el)
        {
            int markersCount = Convert.ToInt32(el.Attribute("Count").Value);

            for (int i = 0; i < markersCount; i++)
            {
                Markers.Add(new Dictionary<string, string>()
                {
                    {"Name",""},
                    {"Tag",""},
                    {"SpecTag",""},
                    {"FieldIndex",""},
                    {"Shape",""},
                    {"Size",""},
                    {"LineWidth",""},
                    {"FillColor",""},
                    {"LineColor",""},
                    {"X",""},
                    {"Y",""},
                    {"GraphName",""},
                    {"GraphIndex",""},
                    {"IsVisible",""},
                    {"IsVisibleCoord",""},
                    {"TextSize",""}/*,
                    {"LabelOffsetY",""},
                    {"LabelAlignment",""},
                    {"X",""},
                    {"Y",""}*/
                });
            }
        }

        /// <summary>
        /// Создание графиков
        /// </summary>
        private void CreateMarkers()
        {

            foreach (var t in Markers.Reverse<Dictionary<string, string>>())
            {
                MarkerText s = new MarkerText();

                s.MarkerName = t["Name"];
                s.Tag1 = t["Tag"];
                s.SpecTag = t["SpecTag"];
                s.MarkerShape = (MarkerShape)Convert.ToInt32(t["Shape"]);
                s.MarkerSize = Convert.ToSingle(t["Size"]);
                s.MarkerLineWidth = Convert.ToSingle(t["LineWidth"]);
                s.MarkerFillColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["FillColor"]));
                s.MarkerLineColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LineColor"]));
                s.X = Convert.ToDouble(t["X"]);
                s.Y = Convert.ToDouble(t["Y"]);
                if(t["GraphName"] == "")
                    s.GraphName = null;
                else
                    s.GraphName = t["GraphName"];
                s.GraphIndex = Convert.ToInt32(t["GraphIndex"]);
                s.IsVisible = Convert.ToBoolean(t["IsVisible"]);
                s.isVisibleCoord = Convert.ToBoolean(t["IsVisibleCoord"]);
                s.text = new MText(s);
                s.text.LabelFontSize = Convert.ToSingle(t["TextSize"]);
                /*MText text = new MText(s);
                text.LabelFontSize = Convert.ToSingle(t["LabelFontSize"]);
                text.LabelFontColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LabelFontColor"]));*/


                Plot.Multiplot.GetPlots()[Convert.ToInt32(t["FieldIndex"])].PlottableList.Add(s);
                s.SetText(Plot.Multiplot.GetPlots()[Convert.ToInt32(t["FieldIndex"])]);
            }



        }
        #endregion

        #region Текст
        // <summary>
        /// Сохранение маркеров в файл
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="plot"></param>
        public int SaveText(XmlWriter writer, FormsPlot plot)
        {
            int indText = 0, indField = 0;
            try
            {
                foreach (Plot p in Plot.Multiplot.GetPlots())
                {
                    foreach (Text series in p.GetPlottables<Text>())
                    {
                        if(series.GetType().Name != "MText") indText++;
                    }
                }
                writer.WriteStartElement("Texts");
                writer.WriteAttributeString("Count", indText.ToString());
                indText = 0;

                foreach (Plot p in Plot.Multiplot.GetPlots())
                {
                    foreach (Text text in p.GetPlottables<Text>())
                    {
                        if (text.GetType().Name != "MText")
                        {
                            writer.WriteStartElement("Text_" + (indText + 1).ToString());
                            writer.WriteElementString("Text", text.LabelText.ToString());
                            writer.WriteElementString("Alignment", text.Alignment.ToString());
                            writer.WriteElementString("FieldIndex", indField.ToString());
                            writer.WriteElementString("FontSize", text.LabelFontSize.ToString());
                            writer.WriteElementString("Bold", text.LabelBold.ToString());
                            writer.WriteElementString("Italic", text.LabelItalic.ToString());

                            writer.WriteElementString("BorderRadius", text.LabelBorderRadius.ToString());
                            writer.WriteElementString("BorderWidth", text.LabelBorderWidth.ToString());
                            writer.WriteElementString("ColorFill", text.LabelBackgroundColor.ARGB.ToString());
                            writer.WriteElementString("ColorText", text.LabelFontColor.ARGB.ToString());
                            writer.WriteElementString("BorderColor", text.LabelBorderColor.ARGB.ToString());

                            writer.WriteElementString("X", text.Location.X.ToString());
                            writer.WriteElementString("Y", text.Location.Y.ToString());
                            writer.WriteElementString("IsVisible", text.IsVisible.ToString());
                            writer.WriteEndElement();
                            indText++;
                        }
                    }
                    indField++;
                }
                writer.WriteEndElement();
                return indText;
            }
            catch (Exception ex)
            {
                Main.iw.ErrorInformation($"Сохранение текста {indText + 1}", ex.ToString(), false);
                return indText;
            }
        }

        /// <summary>
        /// Добавление данных маркера в список словаря
        /// </summary>
        /// <param name="el"></param>
        void PrepareText(XElement el)
        {
            int textCount = Convert.ToInt32(el.Attribute("Count").Value);

            for (int i = 0; i < textCount; i++)
            {
                Texts.Add(new Dictionary<string, string>()
                {
                    {"Text",""},
                    {"Alignment",""},
                    {"FieldIndex",""},
                    {"FontSize",""},
                    {"Bold",""},
                    {"Italic",""},
                    {"BorderRadius",""},
                    {"BorderWidth",""},
                    {"ColorFill",""},
                    {"ColorText",""},
                    {"BorderColor",""},
                    {"X",""},
                    {"Y",""},
                    {"IsVisible",""}
                });
            }
        }

        /// <summary>
        /// Создание графиков
        /// </summary>
        private void CreateText()
        {

            foreach (var t in Texts.Reverse<Dictionary<string, string>>())
            {
                Text s = new Text();

                s.LabelText = t["Text"];
                switch (t["Alignment"])
                {
                    case "LowerCenter": s.Alignment = Alignment.LowerCenter; break;
                    case "LowerLeft": s.Alignment = Alignment.LowerLeft; break;
                    case "LowerRight": s.Alignment = Alignment.LowerRight; break;
                    case "MiddleCenter": s.Alignment = Alignment.MiddleCenter; break;
                    case "MiddleLeft": s.Alignment = Alignment.MiddleLeft; break;
                    case "MiddleRight": s.Alignment = Alignment.MiddleRight; break;
                    case "UpperCenter": s.Alignment = Alignment.UpperCenter; break;
                    case "UpperLeft": s.Alignment = Alignment.UpperLeft; break;
                    case "UpperRight": s.Alignment = Alignment.UpperRight; break;
                }
                s.LabelFontSize = Convert.ToSingle(t["FontSize"]);
                s.LabelBold = Convert.ToBoolean(t["Bold"]);
                s.LabelItalic = Convert.ToBoolean(t["Italic"]);
                s.LabelBorderRadius = Convert.ToSingle(t["BorderRadius"]);
                s.LabelBorderWidth = Convert.ToSingle(t["BorderWidth"]);
                s.LabelBackgroundColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["ColorFill"]));
                s.LabelFontColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["ColorText"]));
                s.LabelBorderColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["BorderColor"]));
                s.Location = new Coordinates(Convert.ToDouble(t["X"]), Convert.ToDouble(t["Y"]));
                s.IsVisible = Convert.ToBoolean(t["IsVisible"]);

                Plot.Multiplot.GetPlots()[Convert.ToInt32(t["FieldIndex"])].PlottableList.Add(s);
            }



        }
        #endregion

        #region Линии
        // <summary>
        /// Сохранение линий в файл
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="plot"></param>
        public int SaveLines(XmlWriter writer, FormsPlot plot)
        {
            int indLine = 0, indField = 0;
            try
            {
                foreach (Plot p in Plot.Multiplot.GetPlots())
                {
                    foreach (VertLine series in p.GetPlottables<VertLine>())
                    {
                        indLine++;
                    }
                    foreach (HorizLine series in p.GetPlottables<HorizLine>())
                    {
                        indLine++;
                    }
                }
                writer.WriteStartElement("Lines");
                writer.WriteAttributeString("Count", indLine.ToString());
                indLine = 0;

                foreach (Plot p in Plot.Multiplot.GetPlots())
                {
                    foreach (VertLine line in p.GetPlottables<VertLine>())
                    {
                        writer.WriteStartElement("Line_" + (indLine + 1).ToString());

                        writer.WriteElementString("Name", line.Text);
                        writer.WriteElementString("Type", line.GetType().Name);
                        writer.WriteElementString("FieldIndex", indField.ToString());
                        writer.WriteElementString("LineTag", line.LineTag.ToString());

                        writer.WriteElementString("LabelFontName", line.LabelFontName.ToString());
                        writer.WriteElementString("LabelFontSize", line.LabelFontSize.ToString());
                        writer.WriteElementString("LabelBold", line.LabelBold.ToString());
                        writer.WriteElementString("LabelItalic", line.LabelItalic.ToString());
                        writer.WriteElementString("LinePattern", line.LinePattern.Name);
                        writer.WriteElementString("LineWidth", line.LineWidth.ToString());
                        writer.WriteElementString("LineColor", line.LineColor.ARGB.ToString());
                        writer.WriteElementString("LabelBackgroundColor", line.LabelBackgroundColor.ARGB.ToString());
                        writer.WriteElementString("LabelFontColor", line.LabelFontColor.ARGB.ToString());
                        writer.WriteElementString("Position", line.Position.ToString());
                        writer.WriteElementString("LabelOffsetX", line.LabelOffsetX.ToString());
                        writer.WriteElementString("LabelOffsetY", line.LabelOffsetY.ToString());
                        writer.WriteElementString("LabelRotation", line.LabelRotation.ToString());
                        writer.WriteElementString("LabelOppositeAxis", line.LabelOppositeAxis.ToString());
                        writer.WriteElementString("IsDraggable", line.IsDraggable.ToString());
                        writer.WriteElementString("IsVisible", line.IsVisible.ToString());
                        writer.WriteEndElement();
                        indLine++;
                    }
                    foreach (HorizLine line in p.GetPlottables<HorizLine>())
                    {
                        writer.WriteStartElement("Line_" + (indLine + 1).ToString());

                        writer.WriteElementString("Name", line.Text);
                        writer.WriteElementString("Type", line.GetType().Name);
                        writer.WriteElementString("FieldIndex", indField.ToString());
                        writer.WriteElementString("LineTag", line.LineTag.ToString());

                        writer.WriteElementString("LabelFontName", line.LabelFontName.ToString());
                        writer.WriteElementString("LabelFontSize", line.LabelFontSize.ToString());
                        writer.WriteElementString("LabelBold", line.LabelBold.ToString());
                        writer.WriteElementString("LabelItalic", line.LabelItalic.ToString());
                        writer.WriteElementString("LinePattern", line.LinePattern.Name);
                        writer.WriteElementString("LineWidth", line.LineWidth.ToString());
                        writer.WriteElementString("LineColor", line.LineColor.ARGB.ToString());
                        writer.WriteElementString("LabelBackgroundColor", line.LabelBackgroundColor.ARGB.ToString());
                        writer.WriteElementString("LabelFontColor", line.LabelFontColor.ARGB.ToString());
                        writer.WriteElementString("Position", line.Position.ToString());
                        writer.WriteElementString("LabelOffsetX", line.LabelOffsetX.ToString());
                        writer.WriteElementString("LabelOffsetY", line.LabelOffsetY.ToString());
                        writer.WriteElementString("LabelRotation", line.LabelRotation.ToString());
                        writer.WriteElementString("LabelOppositeAxis", line.LabelOppositeAxis.ToString());
                        writer.WriteElementString("IsDraggable", line.IsDraggable.ToString());
                        writer.WriteElementString("IsVisible", line.IsVisible.ToString());
                        writer.WriteEndElement();
                        indLine++;
                    }
                    indField++;
                }
                writer.WriteEndElement();
                return indLine;
            }
            catch (Exception ex)
            {
                Main.iw.ErrorInformation($"Сохранение линии {indLine + 1}", ex.ToString(), false);
                return indLine;
            }
        }

        /// <summary>
        /// Добавление данных маркера в список словаря
        /// </summary>
        /// <param name="el"></param>
        void PrepareLines(XElement el)
        {
            int linesCount = Convert.ToInt32(el.Attribute("Count").Value);

            for (int i = 0; i < linesCount; i++)
            {
                Lines.Add(new Dictionary<string, string>()
                {
                    {"Name",""},
                    {"Type",""},
                    {"FieldIndex",""},
                    {"LineTag",""},
                    {"LabelFontName",""},
                    {"LabelFontSize",""},
                    {"LabelBold",""},
                    {"LabelItalic",""},
                    {"LinePattern",""},
                    {"LineWidth",""},
                    {"LineColor",""},
                    {"LabelBackgroundColor",""},
                    {"LabelFontColor",""},
                    {"Position",""},
                    {"LabelOffsetX",""},
                    {"LabelOffsetY",""},
                    {"LabelRotation",""},
                    {"LabelOppositeAxis",""},
                    {"IsDraggable",""},
                    {"IsVisible",""}
                });
            }
        }

        /// <summary>
        /// Создание линий
        /// </summary>
        private void CreateLines()
        {
            foreach (var t in Lines.Reverse<Dictionary<string, string>>())
            {
                if (t["Type"] == "VertLine")
                {
                    VertLine line = new VertLine();
                    line.Text = t["Name"];
                    line.LineTag = t["LineTag"];
                    line.LabelFontName = t["LabelFontName"];
                    line.LabelFontSize = Convert.ToSingle(t["LabelFontSize"]);
                    line.LabelBold = Convert.ToBoolean(t["LabelBold"]);
                    line.LabelItalic = Convert.ToBoolean(t["LabelItalic"]);
                    switch (t["LinePattern"])
                    {
                        case "Solid":
                            line.LinePattern = LinePattern.Solid;
                            break;

                        case "Dashed":
                            line.LinePattern = LinePattern.Dashed;
                            break;

                        case "Dotted":
                            line.LinePattern = LinePattern.Dotted;
                            break;

                        case "DenselyDashed":
                            line.LinePattern = LinePattern.DenselyDashed;
                            break;
                    }
                    line.LineWidth = Convert.ToSingle(t["LineWidth"]);
                    line.LineColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LineColor"]));
                    line.LabelBackgroundColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LabelBackgroundColor"]));
                    line.LabelFontColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LabelFontColor"]));
                    line.Position = Convert.ToDouble(t["Position"]);
                    line.LabelOffsetX = Convert.ToSingle(t["LabelOffsetX"]);
                    line.LabelOffsetY = Convert.ToSingle(t["LabelOffsetY"]);
                    line.LabelRotation = Convert.ToSingle(t["LabelRotation"]);
                    line.LabelOppositeAxis = Convert.ToBoolean(t["LabelOppositeAxis"]);
                    line.IsVisible = Convert.ToBoolean(t["IsVisible"]);
                    line.IsDraggable = Convert.ToBoolean(t["IsDraggable"]);

                    Plot.Multiplot.GetPlots()[Convert.ToInt32(t["FieldIndex"])].PlottableList.Add(line);
                }
                else if (t["Type"] == "HorizLine")
                {
                    HorizLine line = new HorizLine();
                    line.Text = t["Name"];
                    line.LineTag = t["LineTag"];
                    line.LabelFontName = t["LabelFontName"];
                    line.LabelFontSize = Convert.ToSingle(t["LabelFontSize"]);
                    line.LabelBold = Convert.ToBoolean(t["LabelBold"]);
                    line.LabelItalic = Convert.ToBoolean(t["LabelItalic"]);
                    switch (t["LinePattern"])
                    {
                        case "Solid":
                            line.LinePattern = LinePattern.Solid;
                            break;

                        case "Dashed":
                            line.LinePattern = LinePattern.Dashed;
                            break;

                        case "Dotted":
                            line.LinePattern = LinePattern.Dotted;
                            break;

                        case "DenselyDashed":
                            line.LinePattern = LinePattern.DenselyDashed;
                            break;
                    }
                    line.LineWidth = Convert.ToSingle(t["LineWidth"]);
                    line.LineColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LineColor"]));
                    line.LabelBackgroundColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LabelBackgroundColor"]));
                    line.LabelFontColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LabelFontColor"]));
                    line.Position = Convert.ToDouble(t["Position"]);
                    line.LabelOffsetX = Convert.ToSingle(t["LabelOffsetX"]);
                    line.LabelOffsetY = Convert.ToSingle(t["LabelOffsetY"]);
                    line.LabelRotation = Convert.ToSingle(t["LabelRotation"]);
                    line.LabelOppositeAxis = Convert.ToBoolean(t["LabelOppositeAxis"]);
                    line.IsVisible = Convert.ToBoolean(t["IsVisible"]);
                    line.IsDraggable = Convert.ToBoolean(t["IsDraggable"]);

                    Plot.Multiplot.GetPlots()[Convert.ToInt32(t["FieldIndex"])].PlottableList.Add(line);
                }
            }
        }
        #endregion

        #region Диапазон
        // <summary>
        /// Сохранение линий в файл
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="plot"></param>
        public int SaveSpans(XmlWriter writer, FormsPlot plot)
        {
            int indSpan = 0, indField = 0;
            try
            {
                foreach (Plot p in Plot.Multiplot.GetPlots())
                {
                    foreach (HorizontalSpan series in p.GetPlottables<HorizontalSpan>())
                    {
                        indSpan++;
                    }
                    foreach (VerticalSpan series in p.GetPlottables<VerticalSpan>())
                    {
                        indSpan++;
                    }
                }
                writer.WriteStartElement("Spans");
                writer.WriteAttributeString("Count", indSpan.ToString());
                indSpan = 0;

                foreach (Plot p in Plot.Multiplot.GetPlots())
                {
                    foreach (VerticalSpan line in p.GetPlottables<VerticalSpan>())
                    {
                        writer.WriteStartElement("Span_" + (indSpan + 1).ToString());

                        writer.WriteElementString("Type", line.GetType().Name);
                        writer.WriteElementString("FieldIndex", indField.ToString());

                        writer.WriteElementString("LinePattern", line.LinePattern.Name);
                        writer.WriteElementString("LineWidth", line.LineWidth.ToString());
                        writer.WriteElementString("LineColor", line.LineColor.ARGB.ToString());
                        writer.WriteElementString("Alpha", Math.Round((double)line.FillColor.Alpha * 100 / 255).ToString());
                        writer.WriteElementString("FillColor", line.FillColor.ARGB.ToString());
                        writer.WriteElementString("X1", line.GetAxisLimits().Top.ToString());
                        writer.WriteElementString("X2", line.GetAxisLimits().Bottom.ToString());

                        writer.WriteElementString("IsResizable", line.IsResizable.ToString());
                        writer.WriteElementString("IsDraggable", line.IsDraggable.ToString());
                        writer.WriteElementString("IsVisible", line.IsVisible.ToString());

                        writer.WriteEndElement();
                        indSpan++;
                    }
                    foreach (HorizontalSpan line in p.GetPlottables<HorizontalSpan>())
                    {
                        writer.WriteStartElement("Span_" + (indSpan + 1).ToString());

                        writer.WriteElementString("Type", line.GetType().Name);
                        writer.WriteElementString("FieldIndex", indField.ToString());

                        writer.WriteElementString("LinePattern", line.LinePattern.Name);
                        writer.WriteElementString("LineWidth", line.LineWidth.ToString());
                        writer.WriteElementString("LineColor", line.LineColor.ARGB.ToString());
                        writer.WriteElementString("Alpha", Math.Round((double)line.FillColor.Alpha * 100 / 255).ToString());
                        writer.WriteElementString("FillColor", line.FillColor.ARGB.ToString());
                        writer.WriteElementString("X1", line.GetAxisLimits().Left.ToString());
                        writer.WriteElementString("X2", line.GetAxisLimits().Right.ToString());

                        writer.WriteElementString("IsResizable", line.IsResizable.ToString());
                        writer.WriteElementString("IsDraggable", line.IsDraggable.ToString());
                        writer.WriteElementString("IsVisible", line.IsVisible.ToString());

                        writer.WriteEndElement();
                        indSpan++;
                    }
                    indField++;
                }
                writer.WriteEndElement();
                return indSpan;
            }
            catch (Exception ex)
            {
                Main.iw.ErrorInformation($"Сохранение диапазона {indSpan + 1}", ex.ToString(), false);
                return indSpan;
            }
        }

        /// <summary>
        /// Добавление данных диапазона в список словаря
        /// </summary>
        /// <param name="el"></param>
        void PrepareSpans(XElement el)
        {
            int linesCount = Convert.ToInt32(el.Attribute("Count").Value);

            for (int i = 0; i < linesCount; i++)
            {
                Spans.Add(new Dictionary<string, string>()
                {
                    {"Type",""},
                    {"FieldIndex",""},
                    {"LinePattern",""},
                    {"LineWidth",""},
                    {"LineColor",""},
                    {"Alpha",""},
                    {"FillColor",""},
                    {"X1",""},
                    {"X2",""},
                    {"IsResizable",""},
                    {"IsDraggable",""},
                    {"IsVisible",""}
                });
            }
        }

        /// <summary>
        /// Создание линий
        /// </summary>
        private void CreateSpans()
        {
            foreach (var t in Spans.Reverse<Dictionary<string, string>>())
            {
                if (t["Type"] == "VerticalSpan")
                {
                    VerticalSpan span = new VerticalSpan();
                    switch (t["LinePattern"])
                    {
                        case "Solid":
                            span.LinePattern = LinePattern.Solid;
                            break;

                        case "Dashed":
                            span.LinePattern = LinePattern.Dashed;
                            break;

                        case "Dotted":
                            span.LinePattern = LinePattern.Dotted;
                            break;

                        case "DenselyDashed":
                            span.LinePattern = LinePattern.DenselyDashed;
                            break;
                    }
                    span.LineWidth = Convert.ToSingle(t["LineWidth"]);
                    span.LineColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LineColor"]));
                    span.FillColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["FillColor"])).WithAlpha(Convert.ToByte(Math.Round(Convert.ToDouble(t["Alpha"]) * 255 / 100)));
                    span.Y1 = Convert.ToDouble(t["X1"]);
                    span.Y2 = Convert.ToDouble(t["X2"]);
                    span.IsResizable = Convert.ToBoolean(t["IsResizable"]);
                    span.IsVisible = Convert.ToBoolean(t["IsVisible"]);
                    span.IsDraggable = Convert.ToBoolean(t["IsDraggable"]);

                    Plot.Multiplot.GetPlots()[Convert.ToInt32(t["FieldIndex"])].PlottableList.Add(span);
                }
                else if (t["Type"] == "HorizontalSpan")
                {
                    HorizontalSpan span = new HorizontalSpan();
                    switch (t["LinePattern"])
                    {
                        case "Solid":
                            span.LinePattern = LinePattern.Solid;
                            break;

                        case "Dashed":
                            span.LinePattern = LinePattern.Dashed;
                            break;

                        case "Dotted":
                            span.LinePattern = LinePattern.Dotted;
                            break;

                        case "DenselyDashed":
                            span.LinePattern = LinePattern.DenselyDashed;
                            break;
                    }
                    span.LineWidth = Convert.ToSingle(t["LineWidth"]);
                    span.LineColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LineColor"]));
                    span.FillColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["FillColor"])).WithAlpha(Convert.ToByte(Math.Round(Convert.ToDouble(t["Alpha"]) * 255 / 100)));
                    span.X1 = Convert.ToDouble(t["X1"]);
                    span.X2 = Convert.ToDouble(t["X2"]);
                    span.IsResizable = Convert.ToBoolean(t["IsResizable"]);
                    span.IsVisible = Convert.ToBoolean(t["IsVisible"]);
                    span.IsDraggable = Convert.ToBoolean(t["IsDraggable"]);

                    Plot.Multiplot.GetPlots()[Convert.ToInt32(t["FieldIndex"])].PlottableList.Add(span);
                }
            }
        }
        #endregion

        #region Комментарии
        // <summary>
        /// Сохранение маркеров в файл
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="plot"></param>
        public int SaveTooltips(XmlWriter writer, FormsPlot plot)
        {
            int indTT = 0, indField = 0;
            try
            {
                foreach (Plot p in Plot.Multiplot.GetPlots())
                {
                    foreach (Tooltip series in p.GetPlottables<Tooltip>())
                    {
                        indTT++;
                    }
                }
                writer.WriteStartElement("Tooltips");
                writer.WriteAttributeString("Count", indTT.ToString());
                indTT = 0;

                foreach (Plot p in Plot.Multiplot.GetPlots())
                {
                    foreach (Tooltip tt in p.GetPlottables<Tooltip>())
                    {
                        writer.WriteStartElement("Tooltip_" + (indTT + 1).ToString());
                        writer.WriteElementString("LabelText", tt.LabelText.ToString());
                        writer.WriteElementString("FieldIndex", indField.ToString());
                        writer.WriteElementString("LabelAlignment", tt.LabelAlignment.ToString());
                        writer.WriteElementString("LinePattern", tt.LinePattern.Name);
                        writer.WriteElementString("LineWidth", tt.LineWidth.ToString());
                        writer.WriteElementString("LabelBorderRadius", tt.LabelBorderRadius.ToString());
                        writer.WriteElementString("TailWidthPercentage", ((double)tt.TailWidthPercentage * 100).ToString());
                        writer.WriteElementString("LineColor", tt.LineColor.ARGB.ToString());
                        writer.WriteElementString("LabelFontColor", tt.LabelFontColor.ARGB.ToString());
                        writer.WriteElementString("LabelBackgroundColor", tt.LabelBackgroundColor.ARGB.ToString());
                        writer.WriteElementString("LabelFontSize", tt.LabelFontSize.ToString());
                        writer.WriteElementString("LabelBold", tt.LabelBold.ToString());
                        writer.WriteElementString("LabelItalic", tt.LabelItalic.ToString());
                        writer.WriteElementString("LX", tt.LabelLocation.X.ToString());
                        writer.WriteElementString("LY", tt.LabelLocation.Y.ToString());
                        writer.WriteElementString("TX", tt.TipLocation.X.ToString());
                        writer.WriteElementString("TY", tt.TipLocation.Y.ToString());
                        writer.WriteElementString("IsVisible", tt.IsVisible.ToString());
                        writer.WriteEndElement();
                        indTT++;
                    }
                    indField++;
                }
                writer.WriteEndElement();
                return indTT;
            }
            catch (Exception ex)
            {
                Main.iw.ErrorInformation($"Сохранение комментария {indTT + 1}", ex.ToString(), false);
                return indTT;
            }
        }

        /// <summary>
        /// Добавление данных комментария в список словаря
        /// </summary>
        /// <param name="el"></param>
        void PrepareTooltips(XElement el)
        {
            int ttCount = Convert.ToInt32(el.Attribute("Count").Value);

            for (int i = 0; i < ttCount; i++)
            {
                ToolTips.Add(new Dictionary<string, string>()
                {
                    {"LabelText",""},
                    {"LabelAlignment",""},
                    {"LinePattern",""},
                    {"LineWidth",""},
                    {"LabelBorderRadius",""},
                    {"TailWidthPercentage",""},
                    {"LineColor",""},
                    {"LabelFontColor",""},
                    {"LabelBackgroundColor",""},
                    {"LabelFontSize",""},
                    {"LabelBold",""},
                    {"LabelItalic",""},
                    {"LX",""},
                    {"LY",""},
                    {"TX",""},
                    {"TY",""},
                    {"IsVisible",""}
                });
            }
        }

        /// <summary>
        /// Создание графиков
        /// </summary>
        private void CreateToolTips()
        {

            foreach (var t in ToolTips.Reverse<Dictionary<string, string>>())
            {
                Tooltip s = new Tooltip();
                s.LabelText = t["LabelText"];
                switch (t["LinePattern"])
                {
                    case "Solid":
                        s.LinePattern = LinePattern.Solid;
                        break;

                    case "Dashed":
                        s.LinePattern = LinePattern.Dashed;
                        break;

                    case "Dotted":
                        s.LinePattern = LinePattern.Dotted;
                        break;

                    case "DenselyDashed":
                        s.LinePattern = LinePattern.DenselyDashed;
                        break;
                }
                switch (t["LabelAlignment"])
                {
                    case "LowerCenter": s.LabelAlignment = Alignment.LowerCenter; break;
                    case "LowerLeft": s.LabelAlignment = Alignment.LowerLeft; break;
                    case "LowerRight": s.LabelAlignment = Alignment.LowerRight; break;
                    case "MiddleCenter": s.LabelAlignment = Alignment.MiddleCenter; break;
                    case "MiddleLeft": s.LabelAlignment = Alignment.MiddleLeft; break;
                    case "MiddleRight": s.LabelAlignment = Alignment.MiddleRight; break;
                    case "UpperCenter": s.LabelAlignment = Alignment.UpperCenter; break;
                    case "UpperLeft": s.LabelAlignment = Alignment.UpperLeft; break;
                    case "UpperRight": s.LabelAlignment = Alignment.UpperRight; break;
                }
                s.LineWidth = Convert.ToSingle(t["LineWidth"]);
                s.LabelBorderRadius = Convert.ToSingle(t["LabelBorderRadius"]);
                s.TailWidthPercentage = Convert.ToDouble(t["TailWidthPercentage"])/100;
                s.LineColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LineColor"]));
                s.LabelFontColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LabelFontColor"]));
                s.LabelBackgroundColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LabelBackgroundColor"]));
                s.LabelFontSize = Convert.ToSingle(t["LabelFontSize"]);
                s.LabelBold = Convert.ToBoolean(t["LabelBold"]);
                s.LabelItalic = Convert.ToBoolean(t["LabelItalic"]);
                s.LabelLocation = new Coordinates(Convert.ToDouble(t["LX"]), Convert.ToDouble(t["LY"]));
                s.TipLocation = new Coordinates(Convert.ToDouble(t["TX"]), Convert.ToDouble(t["TY"]));
                s.IsVisible = Convert.ToBoolean(t["IsVisible"]);

                Plot.Multiplot.GetPlots()[Convert.ToInt32(t["FieldIndex"])].PlottableList.Add(s);
            }
        }
        #endregion
        
        #region Линейки
        // <summary>
        /// Сохранение линейки в файл
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="plot"></param>
        public int SaveBrackets(XmlWriter writer, FormsPlot plot)
        {
            int indTT = 0, indField = 0;
            try
            {
                foreach (Plot p in Plot.Multiplot.GetPlots())
                {
                    foreach (Bracket series in p.GetPlottables<Bracket>())
                    {
                        indTT++;
                    }
                }
                writer.WriteStartElement("Brackets");
                writer.WriteAttributeString("Count", indTT.ToString());
                indTT = 0;

                foreach (Plot p in Plot.Multiplot.GetPlots())
                {
                    foreach (Bracket br in p.GetPlottables<Bracket>())
                    {
                        writer.WriteStartElement("Bracket_" + (indTT + 1).ToString());
                        writer.WriteElementString("LabelText", br.Text.ToString());
                        writer.WriteElementString("FieldIndex", indField.ToString());
                        writer.WriteElementString("LinePattern", br.LineStyle.Pattern.Name);
                        writer.WriteElementString("LineWidth", br.LineStyle.Width.ToString());
                        writer.WriteElementString("LabelBorderRadius", br.LabelStyle.BorderRadius.ToString());
                        writer.WriteElementString("LabelBorderWidth", br.LabelStyle.BorderWidth.ToString());
                        writer.WriteElementString("LineColor", br.LineStyle.Color.ARGB.ToString());
                        writer.WriteElementString("LabelForeColor", br.LabelStyle.ForeColor.ARGB.ToString());
                        writer.WriteElementString("LabelBackgroundColor", br.LabelStyle.BackgroundColor.ARGB.ToString());
                        writer.WriteElementString("LabelBorderColor", br.LabelStyle.BorderColor.ARGB.ToString());
                        writer.WriteElementString("LabelFontSize", br.LabelStyle.FontSize.ToString());
                        writer.WriteElementString("LabelBold", br.LabelStyle.Bold.ToString());
                        writer.WriteElementString("LabelItalic", br.LabelStyle.Italic.ToString());
                        writer.WriteElementString("LabelOffsetX", br.LabelStyle.OffsetX.ToString());
                        writer.WriteElementString("LabelOffsetY", br.LabelStyle.OffsetY.ToString());
                        writer.WriteElementString("LabelRotation", br.LabelStyle.Rotation.ToString());
                        writer.WriteElementString("X1", br.Point1.X.ToString());
                        writer.WriteElementString("Y1", br.Point1.Y.ToString());
                        writer.WriteElementString("X2", br.Point2.X.ToString());
                        writer.WriteElementString("Y2", br.Point2.Y.ToString());
                        writer.WriteElementString("IsVisible", br.IsVisible.ToString());
                        writer.WriteEndElement();
                        indTT++;
                    }
                    indField++;
                }
                writer.WriteEndElement();
                return indTT;
            }
            catch (Exception ex)
            {
                Main.iw.ErrorInformation($"Сохранение линейки {indTT + 1}", ex.ToString(), false);
                return indTT;
            }
        }

        /// <summary>
        /// Добавление данных линейки в список словаря
        /// </summary>
        /// <param name="el"></param>
        void PrepareBrackets(XElement el)
        {
            int brCount = Convert.ToInt32(el.Attribute("Count").Value);

            for (int i = 0; i < brCount; i++)
            {
                Brackets.Add(new Dictionary<string, string>()
                {
                    {"LabelText",""},
                    {"FieldIndex",""},
                    {"LinePattern",""},
                    {"LineWidth",""},
                    {"LabelBorderRadius",""},
                    {"LabelBorderWidth",""},
                    {"LineColor",""},
                    {"LabelFontColor",""},
                    {"LabelBackgroundColor",""},
                    {"LabelBorderColor",""},
                    {"LabelForeSize",""},
                    {"LabelBold",""},
                    {"LabelItalic",""},
                    {"LabelOffsetX",""},
                    {"LabelOffsetY",""},
                    {"LabelRotation",""},
                    {"X1",""},
                    {"Y1",""},
                    {"X2",""},
                    {"Y2",""},
                    {"IsVisible",""}
                });
            }
        }

        /// <summary>
        /// Создание линейки
        /// </summary>
        private void CreateBrackets()
        {

            foreach (var t in Brackets.Reverse<Dictionary<string, string>>())
            {
                Bracket s = new Bracket();
                s.Text = t["LabelText"];
                switch (t["LinePattern"])
                {
                    case "Solid":
                        s.LineStyle.Pattern = LinePattern.Solid;
                        break;

                    case "Dashed":
                        s.LineStyle.Pattern = LinePattern.Dashed;
                        break;

                    case "Dotted":
                        s.LineStyle.Pattern = LinePattern.Dotted;
                        break;

                    case "DenselyDashed":
                        s.LineStyle.Pattern = LinePattern.DenselyDashed;
                        break;
                }
                
                s.LineStyle.Width = Convert.ToSingle(t["LineWidth"]);
                s.LabelStyle.BorderRadius = Convert.ToSingle(t["LabelBorderRadius"]);
                s.LabelStyle.BorderWidth = Convert.ToSingle(t["LabelBorderWidth"]);
                s.LineStyle.Color = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LineColor"]));
                s.LabelStyle.ForeColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LabelForeColor"]));
                s.LabelStyle.BackgroundColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LabelBackgroundColor"]));
                s.LabelStyle.BorderColor = ScottPlot.Color.FromARGB(Convert.ToUInt32(t["LabelBorderColor"]));
                s.LabelStyle.FontSize = Convert.ToSingle(t["LabelFontSize"]);
                s.LabelStyle.Bold = Convert.ToBoolean(t["LabelBold"]);
                s.LabelStyle.Italic = Convert.ToBoolean(t["LabelItalic"]);
                s.LabelStyle.OffsetX = Convert.ToSingle(t["LabelOffsetX"]);
                s.LabelStyle.OffsetY = Convert.ToSingle(t["LabelOffsetY"]);
                s.LabelStyle.Rotation = Convert.ToSingle(t["LabelRotation"]);
                s.Point1 = new Coordinates(Convert.ToDouble(t["X1"]), Convert.ToDouble(t["Y1"]));
                s.Point2 = new Coordinates(Convert.ToDouble(t["X2"]), Convert.ToDouble(t["Y2"]));
                s.IsVisible = Convert.ToBoolean(t["IsVisible"]);

                Plot.Multiplot.GetPlots()[Convert.ToInt32(t["FieldIndex"])].PlottableList.Add(s);
            }
        }
        #endregion
        
        /// <summary>
        /// Заполнение дерева нодами по пути
        /// </summary>
        /// <param name="path"></param>
        /// <param name="treeView"></param>
        private void AddPathToTreeView(string path, KryptonTreeView treeView, ScottSeries s)
        {
            string[] parts = path.Split('\\');
            int partInd = 0;
            TreeNode currentNode = null;

            foreach (string part in parts)
            {
                if (string.IsNullOrWhiteSpace(part))
                    continue;

                TreeNodeCollection nodes = (currentNode == null)
                    ? treeView.Nodes : currentNode.Nodes;

                TreeNode existingNode = nodes.Cast<TreeNode>().FirstOrDefault(n => n.Text == part);

                if (existingNode != null)
                    currentNode = existingNode;
                else
                {
                    //TreeNode newNode = new TreeNode(part);
                    switch (partInd)
                    {
                        case 0:
                            currentNode = nodes.Add(part, part);
                            break;
                        case 1:
                            currentNode = nodes.Add(part, part, 15, 15);
                            break;
                        case 2:
                            if(s.IsVisible) currentNode = nodes.Add(part, part, 13, 13);
                            else currentNode = nodes.Add(part, part, 14, 14);
                            break;
                    }
                    
                }

                partInd++;
            }
        }


        public async Task SaveProject(string filePath)
        {
            LoadForm lf = new LoadForm(Main);
            if (lf.IsDisposed)
                lf = new LoadForm(Main);
            lf.Show(Main);

            /*CancellationToken ct = new CancellationToken();
            CancellationTokenSource cts = new CancellationTokenSource();
                        
            Task _t = Task.Factory.StartNew((System.Action)(() =>
            {
                ct = cts.Token;*/
                try
                {
                    lf.BeginInvoke(new ThreadStart(delegate
                    {
                        lf.progressBar1.Maximum = 80;
                        lf.progressBar1.Value = 0;
                    }));

                    XmlWriterSettings settings = new XmlWriterSettings()
                    {
                        Indent = true,
                        IndentChars = "  ",
                        NewLineChars = Environment.NewLine,
                        NewLineHandling = NewLineHandling.Replace,
                        Encoding = Encoding.UTF8,
                        OmitXmlDeclaration = false
                    };

                    XmlWriter xmlWriter = XmlWriter.Create(filePath, settings);

                    xmlWriter.WriteStartDocument();

                    xmlWriter.WriteStartElement("Doc");
                    xmlWriter.WriteElementString("ProjectName", ProjectName);
                    xmlWriter.WriteElementString("ProjectAbout", ProjectAbout);
                    xmlWriter.WriteElementString("Version", Application.ProductVersion);

                    int c_fields = SaveField(xmlWriter, Plot, Main.ShareX, Main.ShareY);
                    lf.BeginInvoke(new ThreadStart(delegate { lf.progressBar1.Value = 10; }));
                int c_regions = SaveRegions(xmlWriter);
                    lf.BeginInvoke(new ThreadStart(delegate { lf.progressBar1.Value = 10; }));
                int c_graph = SaveSeries(xmlWriter, Plot);
                    lf.BeginInvoke(new ThreadStart(delegate { lf.progressBar1.Value = 20; }));
                int c_markers = SaveMarkers(xmlWriter, Plot);
                    lf.BeginInvoke(new ThreadStart(delegate { lf.progressBar1.Value = 30; }));
                int c_text = SaveText(xmlWriter, Plot);
                    lf.BeginInvoke(new ThreadStart(delegate { lf.progressBar1.Value = 40; }));
                int c_lines = SaveLines(xmlWriter, Plot);
                    lf.BeginInvoke(new ThreadStart(delegate { lf.progressBar1.Value = 50; }));
                int c_spans = SaveSpans(xmlWriter, Plot);
                    lf.BeginInvoke(new ThreadStart(delegate { lf.progressBar1.Value = 60; }));
                int c_tooltips = SaveTooltips(xmlWriter, Plot);
                    lf.BeginInvoke(new ThreadStart(delegate { lf.progressBar1.Value = 70; }));
                int c_brackets = SaveBrackets(xmlWriter, Plot);
                    lf.BeginInvoke(new ThreadStart(delegate { lf.progressBar1.Value = 80; }));
                xmlWriter.WriteEndElement();
                    xmlWriter.WriteEndDocument();
                    xmlWriter.Close();
                int c_full = c_fields + c_regions + c_graph + c_markers + c_text + c_lines + c_spans + c_tooltips + c_brackets;
                    lf.Invoke(new ThreadStart(delegate { lf.Close();
                        Main.iw.CommonInformation("Сохранение проекта", String.Format($"Проект {ProjectName} успешно сохранен.\n" +
                        $"Количество сохраненных данных ({c_full}):" +
                        $"\n\tПоля:{c_fields}\n\tОбласти:{c_regions}\n\tГрафики:{c_graph}\n\tМаркеры:{c_markers}\n\tТекст:{c_text}\n\tЛинии:{c_lines}\n\tДиапазоны:{c_spans}" +
                        $"\n\tКомментарии:{c_tooltips}\n\tЛинейки:{c_brackets}"), true);
                    }));
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }

                /*cts = new CancellationTokenSource();
                ct = cts.Token;
            }), ct);*/

            /*XmlWriterSettings settings = new XmlWriterSettings()
            {
                Indent = true,
                IndentChars = "  ",
                NewLineChars = Environment.NewLine,
                NewLineHandling = NewLineHandling.Replace,
                Encoding = Encoding.UTF8,
                OmitXmlDeclaration = false
            };

            XmlWriter xmlWriter = XmlWriter.Create(filePath, settings);

            xmlWriter.WriteStartDocument();

            xmlWriter.WriteStartElement("Doc");
            xmlWriter.WriteElementString("ProjectName", ProjectName);
            xmlWriter.WriteElementString("ProjectAbout", ProjectAbout);
            xmlWriter.WriteElementString("Version", Application.ProductVersion);

            SaveField(xmlWriter, Plot, Main.ShareX, Main.ShareY);

            SaveSeries(xmlWriter, Plot);

            SaveMarkers(xmlWriter, Plot);

            SaveText(xmlWriter, Plot);

            SaveLines(xmlWriter, Plot);

            SaveSpans(xmlWriter, Plot);

            SaveTooltips(xmlWriter, Plot);

            xmlWriter.WriteEndElement();
            xmlWriter.WriteEndDocument();
            xmlWriter.Close();*/
        }

        

        /// <summary>
        /// Очистка всего проекта
        /// </summary>
        void ClearProject()
        {
            //_Plot = Plot.Multiplot.GetPlot(0);
            foreach (Plot p in Plot.Multiplot.GetPlots().Reverse())
            {
                p.PlottableList.Clear();
                //Plot.Multiplot.Subplots.Remove(p);                
            }
            Plot.Multiplot = new Multiplot();
            //Main.LayoutParam.Clear();
            Fields.Clear();
            Regions.Clear();
            Series.Clear();
            Markers.Clear();
            Texts.Clear();
            Lines.Clear();
            Spans.Clear();
            ToolTips.Clear();
            Brackets.Clear();

            Main.graph.Clear();
            Main.regions.Clear();
            Main.TreeData.Nodes.Clear();
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        /// <summary>
        /// Загрузка проекта
        /// </summary>
        /// <param name="filePath"></param>
        public void LoadProject(string filePath)
        {
            LoadForm lf = new LoadForm(Main);
            if (lf.IsDisposed)
                lf = new LoadForm(Main);

            CancellationToken ct = new CancellationToken();
            CancellationTokenSource cts = new CancellationTokenSource();

            lf.Show(Main);
            /*Task _t = Task.Factory.StartNew((System.Action)(() =>
            {
                ct = cts.Token;*/
                try
                {
                    
                        lf.progressBar1.Maximum = 0;
                        lf.progressBar1.Value = 0;
                bool isError = false;
                    var read = XDocument.Load(filePath);
                int c_fields = 0, c_regions = 0, c_graph = 0, c_markers = 0, c_text = 0, c_lines = 0, c_spans = 0, c_tooltips = 0, c_brackets = 0, c_full = 0;
                    ClearProject();

                    ProjectName = read.Root.Element("ProjectName").Value;
                    ProjectAbout = read.Root.Element("ProjectAbout").Value;
                    ProjectVersion = read.Root.Element("Version").Value;

                #region Поля
                try
                {
                    ///Чтение и создание данных полей
                    var fieldsElement = read.Root.Element("Fields");
                    if (fieldsElement != null)
                    {
                        int fieldsCount = Convert.ToInt32(fieldsElement.Attribute("Count").Value);
                        c_full = fieldsCount;
                        lf.progressBar1.Maximum += fieldsCount;

                        PrepareField(fieldsElement);

                        int k = 0;
                        foreach (var field in fieldsElement.Elements())
                        {
                            foreach (var paramElement in field.Elements())
                            {
                                Fields[k][paramElement.Name.LocalName] = paramElement.Value;
                            }
                            k++;
                            c_fields = k;
                            lf.progressBar1.Value = k;
                        }
                        CreateFields(fieldsCount, fieldsElement.Attribute("Layout").Value, fieldsElement.Attribute("ShareX").Value, fieldsElement.Attribute("ShareY").Value);

                    }
                    else { isError = true; }
                }
                catch (Exception ex)
                {
                    Main.iw.ErrorInformation("Загрузка полей", ex.ToString(), false);
                }

                #endregion

                #region Области
                try
                {
                    ///Чтение и создание данных полей
                    var fieldsElement = read.Root.Element("Regions");
                    if (fieldsElement != null)
                    {
                        int fieldsCount = Convert.ToInt32(fieldsElement.Attribute("Count").Value);
                        c_full += fieldsCount;
                        lf.progressBar1.Maximum += fieldsCount;

                        PrepareRegions(fieldsElement);

                        int k = 0;
                        foreach (var field in fieldsElement.Elements())
                        {
                            foreach (var paramElement in field.Elements())
                            {
                                Regions[k][paramElement.Name.LocalName] = paramElement.Value;
                            }
                            k++;
                            c_regions = k;
                            lf.progressBar1.Value = k;
                        }
                        CreateRegions();
                    }
                    else { isError = true; }
                }
                catch (Exception ex)
                {
                    Main.iw.ErrorInformation("Загрузка областей", ex.ToString(), false);
                }

                #endregion

                #region Графики
                try
                {
                    var seriesElement = read.Root.Element("Series");
                    if (seriesElement != null)
                    {
                        int seriesCount = Convert.ToInt32(seriesElement.Attribute("Count").Value);
                        lf.progressBar1.Maximum += seriesCount;
                        c_full += seriesCount;
                        PrepareSeries(seriesElement);
                        int k = 0;
                        foreach (var series in seriesElement.Elements())
                        {
                            foreach (var paramElement in series.Elements())
                            {
                                Series[k][paramElement.Name.LocalName] = paramElement.Value;
                            }
                            k++;
                            c_graph = k;
                            lf.progressBar1.Value = k;
                        }
                        CreateSeries();
                        /*if (k > 0) CreateSeries();
                        else AddPathToTreeView("Поле1", Main.TreeData, null);*/
                    }
                    else { isError = true; }
                }
                catch (Exception ex)
                {
                    Main.iw.ErrorInformation("Загрузка графиков", ex.ToString(), false);
                }
                #endregion

                #region Маркеры
                try
                {
                    var markerElement = read.Root.Element("Markers");
                    if (markerElement != null)
                    {
                        int markerCount = Convert.ToInt32(markerElement.Attribute("Count").Value);
                        lf.progressBar1.Maximum += markerCount;
                        c_full += markerCount;
                        PrepareMarkers(markerElement);
                        int k = 0;
                        foreach (var markers in markerElement.Elements())
                        {
                            foreach (var paramElement in markers.Elements())
                            {
                                Markers[k][paramElement.Name.LocalName] = paramElement.Value;
                            }
                            k++;
                            c_markers = k;
                            lf.progressBar1.Value = k;
                        }
                        CreateMarkers();
                    }
                    else { isError = true; }
                }
                catch (Exception ex)
                {
                    Main.iw.ErrorInformation("Загрузка маркеров", ex.ToString(), false);
                }
                #endregion

                #region Текст
                try
                {
                    var textElement = read.Root.Element("Texts");
                    if (textElement != null)
                    {
                        int textCount = Convert.ToInt32(textElement.Attribute("Count").Value);
                        lf.progressBar1.Maximum += textCount; ;
                        c_full += textCount;
                        PrepareText(textElement);
                        int k = 0;
                        foreach (var text in textElement.Elements())
                        {
                            foreach (var paramElement in text.Elements())
                            {
                                Texts[k][paramElement.Name.LocalName] = paramElement.Value;
                            }
                            k++;
                            c_text = k;
                            lf.progressBar1.Value = k;
                        }
                        CreateText();
                    }
                    else { isError = true; }
                }
                catch (Exception ex)
                {
                    Main.iw.ErrorInformation("Загрузка текста", ex.ToString(), false);
                }
                #endregion

                #region Линии
                try
                {
                    var lineElement = read.Root.Element("Lines");
                    if (lineElement != null)
                    {
                        int lineCount = Convert.ToInt32(lineElement.Attribute("Count").Value);
                        lf.progressBar1.Maximum += lineCount;
                        c_full += lineCount;
                        PrepareLines(lineElement);
                        int k = 0;
                        foreach (var line in lineElement.Elements())
                        {
                            foreach (var paramElement in line.Elements())
                            {
                                Lines[k][paramElement.Name.LocalName] = paramElement.Value;
                            }
                            k++;
                            c_lines = k;
                            lf.progressBar1.Value = k;
                        }
                        CreateLines();
                    }
                    else { isError = true; }
                }
                catch (Exception ex)
                {
                    Main.iw.ErrorInformation("Загрузка линий", ex.ToString(), false);
                }
                #endregion

                #region Диапазон
                try
                {
                    var spanElement = read.Root.Element("Spans");
                    if (spanElement != null)
                    {
                        int spanCount = Convert.ToInt32(spanElement.Attribute("Count").Value);
                        lf.progressBar1.Maximum += spanCount;
                        c_full += spanCount;
                        PrepareSpans(spanElement);
                        int k = 0;
                        foreach (var span in spanElement.Elements())
                        {
                            foreach (var paramElement in span.Elements())
                            {
                                Spans[k][paramElement.Name.LocalName] = paramElement.Value;
                            }
                            k++;
                            c_spans = k;
                            lf.progressBar1.Value = k;
                        }
                        CreateSpans();
                    }
                    else { isError = true; }
                }
                catch (Exception ex)
                {
                    Main.iw.ErrorInformation("Загрузка диапазонов", ex.ToString(), false);
                }
                    #endregion

                #region Комментарии
                    try
                    {
                        var ttElement = read.Root.Element("Tooltips");
                        if (ttElement != null)
                        {
                            int ttCount = Convert.ToInt32(ttElement.Attribute("Count").Value);
                            lf.progressBar1.Maximum += ttCount;
                            c_full += ttCount;
                            PrepareTooltips(ttElement);
                            int k = 0;
                            foreach (var tt in ttElement.Elements())
                            {
                                foreach (var paramElement in tt.Elements())
                                {
                                    ToolTips[k][paramElement.Name.LocalName] = paramElement.Value;
                                }
                                k++;
                                c_tooltips = k;
                                lf.progressBar1.Value = k;
                            }
                            CreateToolTips();
                    }
                    else { isError = true; }
                }
                    catch (Exception ex)
                    {
                    Main.iw.ErrorInformation("Загрузка комментариев", ex.ToString(), false);
                    }
                #endregion

                #region Линейки
                try
                {
                    var brElement = read.Root.Element("Brackets");
                    if (brElement != null)
                    {
                        int brCount = Convert.ToInt32(brElement.Attribute("Count").Value);
                        lf.progressBar1.Maximum += brCount;
                        c_full += brCount;
                        PrepareBrackets(brElement);
                        int k = 0;
                        foreach (var br in brElement.Elements())
                        {
                            foreach (var paramElement in br.Elements())
                            {
                                Brackets[k][paramElement.Name.LocalName] = paramElement.Value;
                            }
                            k++;
                            c_brackets = k;
                            lf.progressBar1.Value = k;
                        }
                        CreateBrackets();
                    }
                    else { isError = true; }
                }
                catch (Exception ex)
                {
                    Main.iw.ErrorInformation("Загрузка линеек", ex.ToString(), false);
                }
                #endregion

                if(isError) Main.iw.SystemInformation("Загрузка проекта", "Ваш проект сохранен в более старой версии программы, пересохраните данный проект", true);

                Plot.Refresh();
                Properties.Settings.Default.Save();
                lf.Close();
                Main.iw.CommonInformation("Загрузка проекта", String.Format($"Проект {ProjectName} успешно загружен.\n" +
                    $"Количество загруженных данных ({c_full}):"+
                    $"\n\tПоля:{c_fields}\n\tОбласти:{c_regions}\n\tГрафики:{c_graph}\n\tМаркеры:{c_markers}\n\tТекст:{c_text}\n\tЛинии:{c_lines}\n\tДиапазоны:{c_spans}" +
                    $"\n\tКомментарии:{c_tooltips}\n\tЛинейки:{c_brackets}"), true);
                //Main.SetInfo($"Файл {ProjectName} успешно загружен");

            }
                catch (Exception ex) { }

               /* cts = new CancellationTokenSource();
                ct = cts.Token;
            }), ct);*/

            /*
            var read = XDocument.Load(filePath);

            ClearProject();

            ProjectName = read.Root.Element("ProjectName").Value;
            ProjectAbout = read.Root.Element("ProjectAbout").Value;
            ProjectVersion = read.Root.Element("Version").Value;

            #region Поля
            try
            {
                ///Чтение и создание данных полей
                var fieldsElement = read.Root.Element("Fields");
                int fieldsCount = Convert.ToInt32(fieldsElement.Attribute("Count").Value);
                PrepareField(fieldsElement);

                int k = 0;
                foreach (var field in fieldsElement.Elements())
                {
                    foreach (var paramElement in field.Elements())
                    {
                        Fields[k][paramElement.Name.LocalName] = paramElement.Value;
                    }
                    k++;
                }
                CreateFields(fieldsCount, fieldsElement.Attribute("Layout").Value, fieldsElement.Attribute("ShareX").Value, fieldsElement.Attribute("ShareY").Value);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Поле " + ex.Message);
            }

            #endregion

            #region Графики
            try
            {
                var seriesElement = read.Root.Element("Series");
                int seriesCount = Convert.ToInt32(seriesElement.Attribute("Count").Value);
                PrepareSeries(seriesElement);
                int k = 0;
                foreach (var series in seriesElement.Elements())
                {
                    foreach (var paramElement in series.Elements())
                    {
                        Series[k][paramElement.Name.LocalName] = paramElement.Value;
                    }
                    k++;
                }
                CreateSeries();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Графики " + ex.Message);
            }
            #endregion

            #region Маркеры
            try
            {
                var markerElement = read.Root.Element("Markers");
                int markerCount = Convert.ToInt32(markerElement.Attribute("Count").Value);
                PrepareMarkers(markerElement);
                int k = 0;
                foreach (var markers in markerElement.Elements())
                {
                    foreach (var paramElement in markers.Elements())
                    {
                        Markers[k][paramElement.Name.LocalName] = paramElement.Value;
                    }
                    k++;
                }
                CreateMarkers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Маркеры " + ex.Message);
            }
            #endregion

            #region Текст
            try
            {
                var textElement = read.Root.Element("Texts");
                //int textCount = Convert.ToInt32(textElement.Attribute("Count").Value);
                PrepareText(textElement);
                int k = 0;
                foreach (var text in textElement.Elements())
                {
                    foreach (var paramElement in text.Elements())
                    {
                        Texts[k][paramElement.Name.LocalName] = paramElement.Value;
                    }
                    k++;
                }
                CreateText();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Текст " + ex.Message);
            }
            #endregion

            #region Линии
            try
            {
                var lineElement = read.Root.Element("Lines");
                //int textCount = Convert.ToInt32(textElement.Attribute("Count").Value);
                PrepareLines(lineElement);
                int k = 0;
                foreach (var line in lineElement.Elements())
                {
                    foreach (var paramElement in line.Elements())
                    {
                        Lines[k][paramElement.Name.LocalName] = paramElement.Value;
                    }
                    k++;
                }
                CreateLines();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Линии " + ex.Message);
            }
            #endregion

            #region Диапазон
            try
            {
                var spanElement = read.Root.Element("Spans");
                //int textCount = Convert.ToInt32(textElement.Attribute("Count").Value);
                PrepareSpans(spanElement);
                int k = 0;
                foreach (var span in spanElement.Elements())
                {
                    foreach (var paramElement in span.Elements())
                    {
                        Spans[k][paramElement.Name.LocalName] = paramElement.Value;
                    }
                    k++;
                }
                CreateSpans();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Диапазон " + ex.Message);
            }
            #endregion

            #region Комментарии
            try
            {
                var ttElement = read.Root.Element("Tooltips");
                //int textCount = Convert.ToInt32(textElement.Attribute("Count").Value);
                PrepareTooltips(ttElement);
                int k = 0;
                foreach (var tt in ttElement.Elements())
                {
                    foreach (var paramElement in tt.Elements())
                    {
                        ToolTips[k][paramElement.Name.LocalName] = paramElement.Value;
                    }
                    k++;
                }
                CreateToolTips();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Комментарии " + ex.Message);
            }
            #endregion

            Plot.Refresh();*/
        }

    }
}
