using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml;
using OxyPlot;
using OxyPlot.WindowsForms;
using OxyPlot.Series;
using OxyPlot.Annotations;
using OxyPlot.Axes;
using System.Threading;
using System.Drawing;
using System.Xml.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;
using System.Collections;
using System.Diagnostics;
using System.Text.RegularExpressions;
using OxyPlot.Legends;

namespace Gyro2
{
    public class XML_Project
    {
        Form2 _form2 = null;

        public XML_Project(Form2 _f2)
        {
            _form2 = _f2;
        }

        string MainVersion = Assembly.GetExecutingAssembly().GetName().Version.Major.ToString() + "." + Assembly.GetExecutingAssembly().GetName().Version.Minor.ToString() + "." + Assembly.GetExecutingAssembly().GetName().Version.Build.ToString();

        public void SaveProject(string saveCatalog, string fileName, string[] annotations, string[] axes, string[] grid, string legend, string[] graphSettings,
            string[] graphParamsX, string aboutText)
        {
            /*Process tool = new Process();
            tool.StartInfo.FileName = Path.GetFileName(saveCatalog);
            tool.StartInfo.Arguments = Path.GetFileName(saveCatalog) + " /acceptula";
            tool.StartInfo.UseShellExecute = false;
            tool.StartInfo.RedirectStandardOutput = true;
            tool.Start();
            tool.WaitForExit();
            string outputTool = tool.StandardOutput.ReadToEnd();
            string matchPattern = @"(?<=\s+pid:\s+)\b(\d+)\b(?=\s+)";

            foreach (Match match in Regex.Matches(outputTool, matchPattern))
            {
                Process.GetProcessById(int.Parse(match.Value)).Kill();
            }*/

            XmlWriter xmlWriter = XmlWriter.Create(saveCatalog);

            xmlWriter.WriteStartDocument();

            xmlWriter.WriteStartElement("Doc");
            xmlWriter.WriteElementString("Version", MainVersion);
            xmlWriter.WriteElementString("FileName", fileName);
            xmlWriter.WriteElementString("CountAnnotations", annotations.Length.ToString());
            xmlWriter.WriteElementString("CountGraph", _form2.graphic.Count.ToString());
            xmlWriter.WriteElementString("CountAxes", axes.Length.ToString());

            for (int i = 0; i < axes.Length; i++)
            {
                xmlWriter.WriteStartElement("Axes" + i);
                xmlWriter.WriteElementString("Settings", axes[i]);

                xmlWriter.WriteElementString("Grid", grid[i]);
                xmlWriter.WriteEndElement();
            }
            for (int i = 0; i < annotations.Length; i++)
            {
                xmlWriter.WriteElementString("Annotation" + i, annotations[i]);
            }
            xmlWriter.WriteElementString("Legend", legend);

            /*           for (int i = 0; i < _form2.graphic.Count; i++)
                       {
                           xmlWriter.WriteStartElement("Graph" + i);
                           string[] _s = CompareGraph(_form2.graphic[i], i);
                           xmlWriter.WriteElementString("Settings", _s[0]);
                           xmlWriter.WriteElementString("Param", _s[1]);
                           xmlWriter.WriteEndElement();
                           _form2.Invoke(new ThreadStart(delegate { _form2.lf.progressBar1.Value++; _form2.lf.label1.Text = "Сохранение графиков " + i.ToString(); }));
                       }*/


            //Экспериментальное сохранение проекта
            //Разделение данных оси X и Y графика на две части через пробел
            for (int i = 0; i < _form2.graphic.Count; i++)
            {
                xmlWriter.WriteStartElement("Graph" + i);
                string[] _s = CompareGraph(_form2.graphic[i], i);
                xmlWriter.WriteElementString("Settings", _s[0]);
                xmlWriter.WriteElementString("Time", _s[1]);
                xmlWriter.WriteElementString("Param", _s[2]);
                xmlWriter.WriteEndElement();
                _form2.Invoke(new ThreadStart(delegate { _form2.lf.progressBar1.Value++; _form2.lf.label1.Text = "Сохранение графиков " + i.ToString(); }));
            }


            /* for (int i = 0; i < graphSettings.Length; i++)
             {
                 xmlWriter.WriteStartElement("Graph" + i);
                 xmlWriter.WriteElementString("Settings", graphSettings[i]);
                 xmlWriter.WriteElementString("Param", graphParamsX[i]);
                 xmlWriter.WriteEndElement();
             }*/

            /* xmlWriter.WriteElementString("NumberIzd", comboBox1.Text);
            xmlWriter.WriteElementString("oboz", comboBox2.Text);*/

            xmlWriter.WriteElementString("About", aboutText);


            xmlWriter.WriteEndElement();
            xmlWriter.WriteEndDocument();
            xmlWriter.Close();

        }


        public bool LoadProject(string loadCatalog, PlotModel model)
        {
            try
            {
                var read = XmlReader.Create(loadCatalog);
                string version = "";
                /* read.ReadStartElement();
                 version = read.ReadOuterXml();
                 read.ReadStartElement("Axes0");
                 version = read.ReadElementString("Axes0");*/

                int ann = 0, graph = 0, axe = 0;

                string[] cAnnotation = new string[0], cGraph = new string[0], cAxe = new string[0];
                while (read.Read())
                    if (read.ReadToFollowing("Version")) { version = read.ReadString(); read.Close(); }
                    else continue;


                if (version.Length == 0 || version.Substring(0, 3) != MainVersion.Substring(0, 3))
                {
                    if (MessageBox.Show("Выбранный проект был создан в более старой версии. Целостность загрузки данных не гарантирована, продолжить?", "Внимание",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        OpenProject(model, loadCatalog, version);
                        return true;
                    }
                    else
                        return false;
                }
                else
                {
                    OpenProject(model, loadCatalog, version);
                    return true;
                }



                /*  XDocument read = XDocument.Load(loadCatalog);
                  string version = "";

                  try { version = read.Element("Doc").Element("Version").Value; }
                  catch (Exception ex) {  }

                  if (version != MainVersion)
                  {
                      if (MessageBox.Show("Выбранный проект был создан в более старой версии. Целостность загрузки данных не гарантирована, продолжить?", "Внимание",
                          MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                      {
                          OpenProject(model, read);
                          return true;
                      }
                      else
                          return false;
                  }
                  else
                  {
                      OpenProject(model, read);
                      return true;
                  }*/
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.ToString()); return false; }
        }

        private void OpenProject(PlotModel model, XDocument read)
        {
            _form2.ClearModel();
            int countAnn = -1, countGraph = -1, countAxes = -1;
            string version = "";
            //Подгрузка осей
            //_form2.m = new PlotModel();
            version = read.Element("Doc").Element("Version").Value;
            countAxes = Convert.ToInt32(read.Element("Doc").Element("CountAxes").Value);
            countGraph = Convert.ToInt32(read.Element("Doc").Element("CountGraph").Value);
            countAnn = Convert.ToInt32(read.Element("Doc").Element("CountAnnotations").Value);



            _form2.Invoke(new ThreadStart(delegate
            {
                _form2.lf.progressBar1.Maximum = countAxes + countGraph + countAnn + 1;
                _form2.lf.progressBar1.Value = 0;
            }));

            for (int i = 0; i < countAxes; i++)
            {
                try
                {
                    LinearAxis la = AddAxis(read.Element("Doc").Element("Axes" + i).Element("Settings").Value, read.Element("Doc").Element("Axes" + i).Element("Grid").Value);
                    _form2.m.Axes.Add(la);
                    _form2.ModelAxes.Add(la);
                    _form2.Invoke(new ThreadStart(delegate { _form2.lf.progressBar1.Value++; _form2.lf.label1.Text = "Загрузка осей"; }));
                }
                catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.ToString()); }
                /* la.IsZoomEnabled = true;
                 la.IsPanEnabled = true;
                 la.Minimum = double.NaN;
                 la.Maximum = double.NaN;
                 la.MajorStep = double.NaN;
                 la.MinorStep = double.NaN;
                 la.Reset();*/
            }
            //Подгрузка аннотаций
            //countAnn = Convert.ToInt32(read.Element("Doc").Element("CountAnnotations").Value);
            for (int i = 0; i < countAnn; i++)
                try
                {
                    AddPointAnnotation(model, read.Element("Doc").Element("Annotation" + i).Value);
                    _form2.Invoke(new ThreadStart(delegate { _form2.lf.progressBar1.Value++; _form2.lf.label1.Text = "Загрузка аннотаций"; }));
                }
                catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.ToString()); }

            //Подгрузка легенды
            try
            {
                AddLegend(model, read.Element("Doc").Element("Legend").Value);
                _form2.Invoke(new ThreadStart(delegate { _form2.lf.progressBar1.Value++; _form2.lf.label1.Text = "Загрузка легенды"; }));
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.ToString()); }
            //Подгрузка графиков
            //countGraph = Convert.ToInt32(read.Element("Doc").Element("CountGraph").Value);
            for (int i = 0; i < countGraph; i++)
            {
                try
                {
                    /*model.Series.Add*/
                    if (version == "1.1.1")
                        AddGraph(new LineSeries(), _form2.graphic, _form2.GL, read.Element("Doc").Element("Graph" + i).Element("Settings").Value,
                            read.Element("Doc").Element("Graph" + i).Element("Param").Value);
                    else
                        AddGraph(new LineSeries(), _form2.graphic, _form2.GL, read.Element("Doc").Element("Graph" + i).Element("Settings").Value,
                            read.Element("Doc").Element("Graph" + i).Element("Time").Value, read.Element("Doc").Element("Graph" + i).Element("Param").Value);

                    _form2.Invoke(new ThreadStart(delegate { _form2.lf.progressBar1.Value++; _form2.lf.label1.Text = "Загрузка графиков " + i.ToString(); }));
                }
                catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.ToString()); MessageBox.Show(i.ToString() + ex.ToString()); }
                //model.Series[model.Series.Count - 1].IsVisible = false;
            }
            _form2.aboutProjectText = read.Element("Doc").Element("About").Value;
            _form2.plot1.Model = model;


            _form2.Invoke(new ThreadStart(delegate { _form2.lf.Close(); }));
        }


        private void OpenProject(PlotModel model, string loadCatalog, string version)
        {
            var read = XmlReader.Create(loadCatalog);
            _form2.ClearModel();
            int ann = 0, graph = 0, axe = 0;

            string[] cAnnotation = new string[0], cGraph = new string[0], cAxe = new string[0];
            try
            {
                while (read.Read())
                {
                    if (read.ReadToFollowing("CountAnnotations")) { ann = Convert.ToInt32(read.ReadString()); cAnnotation = new string[ann]; }
                    if (read.ReadToFollowing("CountGraph")) { graph = Convert.ToInt32(read.ReadString()); cGraph = new string[graph]; }
                    if (read.ReadToFollowing("CountAxes")) { axe = Convert.ToInt32(read.ReadString()); cAxe = new string[axe]; }

                    _form2.Invoke(new ThreadStart(delegate
                    {
                        _form2.lf.progressBar1.Maximum = axe + graph + ann + 1;
                        _form2.lf.progressBar1.Value = 0;
                    }));

                    try
                    {
                        for (int i = 0; i < axe; i++)
                        {
                            string settings = "", grid = "";
                            if (read.ReadToFollowing("Axes" + i.ToString()))
                            {
                                read.ReadStartElement();
                                settings = read.ReadInnerXml();
                                //read.ReadStartElement();
                                grid = read.ReadInnerXml();

                                LinearAxis la = AddAxis(settings, grid);
                                /*if (la.IsHorizontal()) _form2.bAxis = la;
                                else _form2.lAxis = la;*/

                                _form2.m.Axes.Add(la);
                                _form2.ModelAxes.Add(la);
                                _form2.Invoke(new ThreadStart(delegate { _form2.lf.progressBar1.Value++; _form2.lf.label1.Text = "Загрузка осей"; }));
                            }
                        }
                    }
                    catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.ToString()); }

                    try
                    {
                        read.ReadEndElement();
                        for (int i = 0; i < ann; i++)
                        {
                            string settings = "";
                            //if (read.ReadToFollowing("Annotation" + i.ToString()))
                            {

                                settings = read.ReadInnerXml();

                                AddPointAnnotation(model, settings);
                                _form2.Invoke(new ThreadStart(delegate { _form2.lf.progressBar1.Value++; _form2.lf.label1.Text = "Загрузка аннотаций"; }));
                            }
                        }
                    }
                    catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.ToString()); }

                    try
                    {
                        string settings = "";
                        //if (read.ReadToFollowing("Legend"))
                        {
                            settings = read.ReadInnerXml();
                            AddLegend(model, settings);
                            _form2.Invoke(new ThreadStart(delegate { _form2.lf.progressBar1.Value++; _form2.lf.label1.Text = "Загрузка легенды"; }));
                        }
                    }
                    catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.ToString()); }


                    try
                    {
                        for (int i = 0; i < graph; i++)
                        {
                            string settings = "", time = "", param = "";

                            //  if (read.ReadToFollowing("Graph" + i.ToString()))
                            {
                                if (version == "1.1.1" || version == "")
                                {
                                    read.ReadStartElement();
                                    settings = read.ReadInnerXml();
                                    param = read.ReadInnerXml();
                                    read.ReadEndElement();
                                    AddGraph(new LineSeries(), _form2.graphic, _form2.GL, settings, param);
                                }
                                else
                                {
                                    read.ReadStartElement();
                                    settings = read.ReadInnerXml();
                                    time = read.ReadInnerXml();
                                    param = read.ReadInnerXml();
                                    read.ReadEndElement();
                                    AddGraph(new LineSeries(), _form2.graphic, _form2.GL, settings, time, param);
                                }

                                _form2.Invoke(new ThreadStart(delegate { _form2.lf.progressBar1.Value++; _form2.lf.label1.Text = "Загрузка графиков " + i.ToString(); }));
                            }
                        }
                    }
                    catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.ToString()); }

                    _form2.aboutProjectText = read.ReadInnerXml();

                    read.Close();
                    _form2.plot1.Model = model;
                    _form2.Invoke(new ThreadStart(delegate { _form2.lf.Close(); }));
                }
            }
            catch (Exception ex) { }
        }

        /// <summary>
        /// Компановка данных аннотации в строку формата
        /// </summary>
        /// <param name="ann">Аннотация в модели графиков</param>
        /// <returns>Выходная строка для записи в проект-файл</returns>
        public
            string CompareAnnotations(Annotation ann, AnnList AL)
        {
            try
            {
                string result = "";

                result += ann.GetType().Name + ";";                             //0 Type

                switch (ann.GetType().Name)
                {
                    case "PointAnnotation":
                        PointAnnotation ann1 = (PointAnnotation)ann;
                        result += ann1.Text + ";";                              //1 Text
                        //result += ann1.Fill.ToString() + ";";                   //2 Fill
                        result += AL.BackgroundColor.ToString() + ";";                   //2 Fill
                        result += ann1.Shape.ToString() + ";";                  //3 Shape
                        result += ann1.Size.ToString() + ";";                   //4 Size
                        result += ann1.X.ToString() + ";";                      //5 X
                        result += ann1.Y.ToString() + ";";                      //6 Y
                        result += ann1.XAxisKey + ";";                          //7 Привязка X
                        result += ann1.YAxisKey + ";";                           //8 Привязка Y
                        result += ann1.Tag.ToString() + ";";                          //9 Tag
                        result += AL.Index + ";";                                        //10 Index
                        result += AL.GraphName + ";";                                 //11 Привязка графика
                        result += AL.isRectVisible.ToString() + ";";                  //12 Видимость
                        result += ann1.TextColor.ToString() + ";";                  //13 Цвет текста
                        result += ann1.TextVerticalAlignment.ToString() + ";";                  //14 Привязка текста вертикальная
                        result += ann1.TextHorizontalAlignment.ToString() + ";";                 //15 Привязка текста горизонтальная
                        result += ann1.TextMargin.ToString() + ";";                       //16 Смещение текста
                        result += ann1.Stroke.ToString() + ";";                       //17 Цвет окантовки
                        result += ann1.StrokeThickness.ToString() + ";";                       //18 Размер окантовки
                        break;
                    case "LineAnnotation":
                        LineAnnotation ann2 = (LineAnnotation)ann;
                        result += ann2.Text + ";";                              //1 Text
                        //result += ann2.Color.ToString() + ";";                  //2 Color
                        result += AL.StrokeColor.ToString() + ";";
                        result += ann2.LineStyle.ToString() + ";";              //3 LineStyle
                        result += ann2.Type.ToString() + ";";                   //4 Type (Orientation)
                        result += ann2.StrokeThickness.ToString() + ";";        //5 StrokeThickness
                        result += ann2.X.ToString() + ";";                      //6 X
                        result += ann2.Y.ToString() + ";";                      //7 Y
                        result += ann2.Slope.ToString() + ";";                  //8 Коэффициент m
                        result += ann2.Intercept.ToString() + ";";              //9 Коэффициент b
                        result += ann2.XAxisKey + ";";                          //10 Привязка X
                        result += ann2.YAxisKey + ";";                           //11 Привязка Y
                        result += ann2.Tag.ToString() + ";";                          //12 Tag
                        result += AL.Index + ";";                                        //13 Index
                        result += AL.GraphName + ";";                                        //14 Привязка графика
                        result += AL.isRectVisible.ToString() + ";";                  //15 Видимость
                        result += AL.TextColor.ToString() + ";";                  //16 Цвет текста
                        result += AL.textLinePosition.ToString() + ";";                  //17 Положение текста
                        result += AL.textAligmentVert.ToString() + ";";                  //18 Привязка текста вертикальная
                        result += AL.textAligmentHor.ToString() + ";";                  //18 Привязка текста горизонтальная
                        result += AL.TextPadding.ToString();                  //20 Смещение текста
                        break;
                    case "TextAnnotation":
                        TextAnnotation ann3 = (TextAnnotation)ann;
                        result += ann3.Tag.ToString() + ";";                     //1 Tag
                        result += ann3.Text + ";";                               //2 Text
                        result += ann3.Font + ";";                               //3 Font
                        result += ann3.FontSize.ToString() + ";";                //4 FontSize
                        //result += ann3.TextColor.ToString() + ";";               //5 TextColor
                        //result += ann3.Background.ToString() + ";";              //6 BackColor
                        //result += ann3.Stroke.ToString() + ";";                   //7 StrokeColor
                        result += AL.TextColor.ToString() + ";";
                        result += AL.BackgroundColor.ToString() + ";";
                        result += AL.StrokeColor.ToString() + ";";

                        result += ann3.StrokeThickness.ToString() + ";";          //8 StrokeThikness
                        result += ann3.TextPosition.X.ToString() + ";";           //9 Position X
                        result += ann3.TextPosition.Y.ToString() + ";";           //10 Position Y
                        result += ann3.XAxisKey + ";";                            //11 Привязка X
                        result += ann3.YAxisKey + ";";                            //12 Привязка Y
                        result += ann3.TextRotation.ToString() + ";";                  //13 Rotation Text
                        result += AL.Index + ";";                                            //14 Index
                        result += AL.GraphName + ";";                                        //15 Привязка графика
                        result += AL.isRectVisible.ToString();                  //16 Видимость
                        break;
                    case "RectangleAnnotation":
                        RectangleAnnotation ann4 = (RectangleAnnotation)ann;
                        result += ann4.Tag.ToString() + ";";                     //1 Tag
                        result += ann4.Text + ";";                               //2 Text
                        result += ann4.Font + ";";                               //3 Font
                        result += ann4.FontSize.ToString() + ";";                //4 FontSize
                        //result += ann4.TextColor.ToString() + ";";               //5 TextColor
                        //result += ann4.Stroke.ToString() + ";";                  //6 StrokeColor
                        result += AL.TextColor.ToString() + ";";
                        result += AL.StrokeColor.ToString() + ";";
                        result += ann4.StrokeThickness.ToString() + ";";         //7 StrokeThikness
                        result += ann4.TextPosition.X.ToString() + ";";          //8 Position X
                        result += ann4.TextPosition.Y.ToString() + ";";          //9 Position Y
                        result += ann4.XAxisKey + ";";                           //10 Привязка X
                        result += ann4.YAxisKey + ";";                           //11 Привязка Y
                        result += ann4.TextRotation.ToString() + ";";            //12 Rotation Text
                        result += ann4.MinimumX.ToString() + ";";                //13 MinX
                        result += ann4.MaximumX.ToString() + ";";                //14 MaxX
                        result += ann4.MinimumY.ToString() + ";";                //15 MinY
                        result += ann4.MaximumY.ToString() + ";";                 //16 MaxY
                        result += AL.Index + ";";                                         //17 Index
                        result += AL.GraphName + ";";                                         //18 Привязка графика
                        result += AL.isRectVisible.ToString();                  //19 Видимость
                        break;
                }
                /* 
                 */
                return result;
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); return string.Empty; }
        }

        /// <summary>
        /// Добавление аннотации на модель графика
        /// </summary>
        /// <param name="model">Модель графика</param>
        /// <param name="input">Входная строка</param>
        public void AddPointAnnotation(PlotModel model, string input)
        {
            try
            {
                string[] str_result = input.Split(';');
                MarkerType mt = MarkerType.None;
                LineStyle ls = LineStyle.None;
                LineAnnotationType lat = LineAnnotationType.Horizontal;

                var vertAlign = VerticalAlignment.Top;
                var horAlign = OxyPlot.HorizontalAlignment.Right;

                _form2.AL.Add(new AnnList());

                switch (str_result[0])
                {
                    case "PointAnnotation":

                        //Получение типа маркера
                        switch (str_result[3])
                        {
                            case "Circle":
                                mt = MarkerType.Circle;
                                break;
                            case "Cross":
                                mt = MarkerType.Cross;
                                break;
                            case "Diamond":
                                mt = MarkerType.Diamond;
                                break;
                            case "Plus":
                                mt = MarkerType.Plus;
                                break;
                            case "Square":
                                mt = MarkerType.Square;
                                break;
                            case "Star":
                                mt = MarkerType.Star;
                                break;
                            case "Triangle":
                                mt = MarkerType.Triangle;
                                break;
                        }

                        switch (str_result[14])
                        {
                            case "Top":
                                vertAlign = VerticalAlignment.Top;
                                break;
                            case "Bottom":
                                vertAlign = VerticalAlignment.Bottom;
                                break;
                            case "Middle":
                                vertAlign = VerticalAlignment.Middle;
                                break;
                        }
                        switch (str_result[15])
                        {
                            case "Right":
                                horAlign = OxyPlot.HorizontalAlignment.Right;
                                break;
                            case "Left":
                                horAlign = OxyPlot.HorizontalAlignment.Left;
                                break;
                            case "Center":
                                horAlign = OxyPlot.HorizontalAlignment.Center;
                                break;
                        }

                        PointAnnotation pa = new PointAnnotation()
                        {
                            Text = str_result[1],
                            Fill = ColorTranslator.FromHtml(str_result[2]).ToOxyColor(),
                            Shape = mt,
                            Size = Convert.ToDouble(str_result[4]),
                            X = Convert.ToDouble(str_result[5]),
                            Y = Convert.ToDouble(str_result[6]),
                            StrokeThickness = Convert.ToDouble(str_result[18]),
                            XAxisKey = str_result[7],
                            YAxisKey = str_result[8],
                            Tag = str_result[9],
                            TextColor = ColorTranslator.FromHtml(str_result[13]).ToOxyColor(),
                            TextVerticalAlignment = vertAlign,
                            TextHorizontalAlignment = horAlign,
                            TextMargin = Convert.ToDouble(str_result[16]),
                            Stroke = ColorTranslator.FromHtml(str_result[17]).ToOxyColor()
                        };
                        _form2.AL[_form2.m.Annotations.Count].AnnText = pa.Text;
                        _form2.AL[_form2.m.Annotations.Count].AnnTag = pa.Tag.ToString();
                        _form2.AL[_form2.m.Annotations.Count].AnnX = pa.X;
                        _form2.AL[_form2.m.Annotations.Count].AnnY = pa.Y;
                        _form2.AL[_form2.m.Annotations.Count].AnnType = pa.GetType().Name;

                        _form2.AL[_form2.m.Annotations.Count].ID = _form2.m.Annotations.Count;

                        _form2.AL[_form2.m.Annotations.Count].Index = Convert.ToInt32(str_result[10]);
                        _form2.AL[_form2.m.Annotations.Count].GraphName = str_result[11];
                        _form2.AL[_form2.m.Annotations.Count].BackgroundColor = ColorTranslator.FromHtml(str_result[2]).ToOxyColor();
                        _form2.AL[_form2.m.Annotations.Count].StrokeColor = ColorTranslator.FromHtml(str_result[17]).ToOxyColor();
                        _form2.AL[_form2.m.Annotations.Count].TextColor = ColorTranslator.FromHtml(str_result[13]).ToOxyColor();
                        _form2.AL[_form2.m.Annotations.Count].textAligmentVert = pa.TextVerticalAlignment;
                        _form2.AL[_form2.m.Annotations.Count].textAligmentHor = pa.TextHorizontalAlignment;
                        _form2.AL[_form2.m.Annotations.Count].TextPadding = pa.TextMargin;
                        _form2.AL[_form2.m.Annotations.Count].isRectVisible = Convert.ToBoolean(str_result[12]);
                        _form2.AL[_form2.m.Annotations.Count].StrokeThikness = Convert.ToDouble(str_result[18]);

                        if (!Convert.ToBoolean(str_result[12]))
                        {
                            pa.Fill = Color.Transparent.ToOxyColor();
                            pa.TextColor = Color.Transparent.ToOxyColor();
                            pa.Stroke = Color.Transparent.ToOxyColor();
                        }
                        model.Annotations.Add(pa);
                        pa = null;

                        break;
                    case "LineAnnotation":

                        switch (str_result[4])
                        {
                            case "Horizontal":
                                lat = LineAnnotationType.Horizontal;
                                //PositionBox.Text = x.Y.ToString();
                                break;
                            case "Vertical":
                                lat = LineAnnotationType.Vertical;
                                //PositionBox.Text = x.X.ToString();
                                break;
                            case "LinearEquation":
                                lat = LineAnnotationType.LinearEquation;
                                break;
                        }

                        switch (str_result[3])
                        {
                            case "Solid":
                                ls = LineStyle.Solid;
                                break;
                            case "Dash":
                                ls = LineStyle.Dash;
                                break;
                            case "Dot":
                                ls = LineStyle.Dot;
                                break;
                            case "DashDot":
                                ls = LineStyle.DashDot;
                                break;
                        }

                        switch (str_result[18])
                        {
                            case "Top":
                                vertAlign = VerticalAlignment.Top;
                                break;
                            case "Bottom":
                                vertAlign = VerticalAlignment.Bottom;
                                break;
                        }
                        switch (str_result[19])
                        {
                            case "Right":
                                horAlign = OxyPlot.HorizontalAlignment.Right;
                                break;
                            case "Left":
                                horAlign = OxyPlot.HorizontalAlignment.Left;
                                break;
                        }

                        LineAnnotation la = new LineAnnotation()
                        {
                            Text = str_result[1],
                            Color = ColorTranslator.FromHtml(str_result[2]).ToOxyColor(),
                            LineStyle = ls,
                            Type = lat,
                            StrokeThickness = Convert.ToDouble(str_result[5]),
                            X = Convert.ToDouble(str_result[6]),
                            Y = Convert.ToDouble(str_result[7]),
                            Slope = Convert.ToDouble(str_result[8]),
                            Intercept = Convert.ToDouble(str_result[9]),
                            XAxisKey = str_result[10],
                            YAxisKey = str_result[11],
                            Tag = str_result[12],
                            TextColor = ColorTranslator.FromHtml(str_result[16]).ToOxyColor(),
                            TextLinePosition = Convert.ToDouble(str_result[17]),
                            TextVerticalAlignment = vertAlign,
                            TextHorizontalAlignment = horAlign,
                            TextPadding = Convert.ToDouble(str_result[20])
                        };
                        _form2.AL[_form2.m.Annotations.Count].AnnText = la.Text;
                        _form2.AL[_form2.m.Annotations.Count].AnnTag = la.Tag.ToString();
                        _form2.AL[_form2.m.Annotations.Count].StrokeColor = ColorTranslator.FromHtml(str_result[2]).ToOxyColor();
                        _form2.AL[_form2.m.Annotations.Count].TextColor = ColorTranslator.FromHtml(str_result[16]).ToOxyColor();
                        _form2.AL[_form2.m.Annotations.Count].textLinePosition = Convert.ToDouble(str_result[17]);
                        _form2.AL[_form2.m.Annotations.Count].textAligmentVert = vertAlign;
                        _form2.AL[_form2.m.Annotations.Count].textAligmentHor = horAlign;
                        _form2.AL[_form2.m.Annotations.Count].TextPadding = Convert.ToDouble(str_result[20]);

                        if (lat != LineAnnotationType.LinearEquation)
                        {
                            _form2.AL[_form2.m.Annotations.Count].AnnX = la.X;
                            _form2.AL[_form2.m.Annotations.Count].AnnY = la.Y;
                        }
                        else
                        {
                            _form2.AL[_form2.m.Annotations.Count].AnnX = la.Slope;
                            _form2.AL[_form2.m.Annotations.Count].AnnY = la.Intercept;
                        }
                        _form2.AL[_form2.m.Annotations.Count].AnnType = la.GetType().Name;

                        _form2.AL[_form2.m.Annotations.Count].ID = _form2.m.Annotations.Count;
                        _form2.AL[_form2.m.Annotations.Count].Index = str_result[13];
                        _form2.AL[_form2.m.Annotations.Count].GraphName = str_result[14];
                        _form2.AL[_form2.m.Annotations.Count].isRectVisible = Convert.ToBoolean(str_result[15]);
                        if (!Convert.ToBoolean(str_result[15]))
                        {
                            la.Color = Color.Transparent.ToOxyColor();
                            la.TextColor = Color.Transparent.ToOxyColor();
                        }

                        model.Annotations.Add(la);
                        la = null;
                        break;

                    case "TextAnnotation":

                        TextAnnotation ta = new TextAnnotation()
                        {
                            Tag = str_result[1],
                            Text = str_result[2],
                            Font = str_result[3],
                            FontSize = Convert.ToDouble(str_result[4]),
                            TextColor = ColorTranslator.FromHtml(str_result[5]).ToOxyColor(),
                            Background = ColorTranslator.FromHtml(str_result[6]).ToOxyColor(),
                            Stroke = ColorTranslator.FromHtml(str_result[7]).ToOxyColor(),
                            StrokeThickness = Convert.ToDouble(str_result[8]),
                            TextPosition = new DataPoint(Convert.ToDouble(str_result[9]), Convert.ToDouble(str_result[10])),
                            XAxisKey = str_result[11],
                            YAxisKey = str_result[12],
                            TextRotation = Convert.ToDouble(str_result[13])
                        };
                        _form2.AL[_form2.m.Annotations.Count].AnnText = ta.Text;
                        _form2.AL[_form2.m.Annotations.Count].AnnTag = ta.Tag.ToString();
                        _form2.AL[_form2.m.Annotations.Count].AnnX = Convert.ToDouble(str_result[9]);
                        _form2.AL[_form2.m.Annotations.Count].AnnY = Convert.ToDouble(str_result[10]);
                        _form2.AL[_form2.m.Annotations.Count].AnnType = ta.GetType().Name;

                        _form2.AL[_form2.m.Annotations.Count].ID = _form2.m.Annotations.Count;
                        _form2.AL[_form2.m.Annotations.Count].Index = str_result[14];
                        _form2.AL[_form2.m.Annotations.Count].TextColor = ColorTranslator.FromHtml(str_result[5]).ToOxyColor();
                        _form2.AL[_form2.m.Annotations.Count].BackgroundColor = ColorTranslator.FromHtml(str_result[6]).ToOxyColor();
                        _form2.AL[_form2.m.Annotations.Count].StrokeColor = ColorTranslator.FromHtml(str_result[7]).ToOxyColor();
                        _form2.AL[_form2.m.Annotations.Count].GraphName = str_result[15];
                        _form2.AL[_form2.m.Annotations.Count].isRectVisible = Convert.ToBoolean(str_result[16]);
                        if (!Convert.ToBoolean(str_result[16]))
                        {
                            ta.Stroke = Color.Transparent.ToOxyColor();
                            ta.TextColor = Color.Transparent.ToOxyColor();
                            ta.Background = Color.Transparent.ToOxyColor();
                        }

                        model.Annotations.Add(ta);
                        ta = null;
                        break;

                    case "RectangleAnnotation":

                        RectangleAnnotation ra = new RectangleAnnotation()
                        {
                            Tag = str_result[1],
                            Text = str_result[2],
                            Font = str_result[3],
                            FontSize = Convert.ToDouble(str_result[4]),
                            TextColor = ColorTranslator.FromHtml(str_result[5]).ToOxyColor(),
                            Stroke = ColorTranslator.FromHtml(str_result[6]).ToOxyColor(),
                            Fill = Color.Transparent.ToOxyColor(),
                            StrokeThickness = Convert.ToDouble(str_result[7]),
                            TextPosition = new DataPoint(Convert.ToDouble(str_result[8]), Convert.ToDouble(str_result[9])),
                            XAxisKey = str_result[10],
                            YAxisKey = str_result[11],
                            TextRotation = Convert.ToDouble(str_result[12]),
                            MinimumX = Convert.ToDouble(str_result[13]),
                            MaximumX = Convert.ToDouble(str_result[14]),
                            MinimumY = Convert.ToDouble(str_result[15]),
                            MaximumY = Convert.ToDouble(str_result[16])
                        };
                        _form2.AL[_form2.m.Annotations.Count].AnnText = ra.Text;
                        _form2.AL[_form2.m.Annotations.Count].AnnTag = ra.Tag.ToString();
                        _form2.AL[_form2.m.Annotations.Count].AnnX = Convert.ToDouble(str_result[8]);
                        _form2.AL[_form2.m.Annotations.Count].AnnY = Convert.ToDouble(str_result[9]);
                        _form2.AL[_form2.m.Annotations.Count].AnnType = ra.GetType().Name;

                        _form2.AL[_form2.m.Annotations.Count].ID = _form2.m.Annotations.Count;
                        _form2.AL[_form2.m.Annotations.Count].Index = str_result[17];
                        _form2.AL[_form2.m.Annotations.Count].StrokeColor = ColorTranslator.FromHtml(str_result[6]).ToOxyColor();
                        _form2.AL[_form2.m.Annotations.Count].TextColor = ColorTranslator.FromHtml(str_result[5]).ToOxyColor();
                        _form2.AL[_form2.m.Annotations.Count].GraphName = str_result[18];
                        _form2.AL[_form2.m.Annotations.Count].isRectVisible = Convert.ToBoolean(str_result[19]);
                        if (!Convert.ToBoolean(str_result[19]))
                        {
                            ra.Stroke = Color.Transparent.ToOxyColor();
                            ra.TextColor = Color.Transparent.ToOxyColor();
                        }

                        model.Annotations.Add(ra);
                        ta = null;
                        break;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }


        }

        /// <summary>
        /// Компановка данных легенды
        /// </summary>
        /// <param name="model">Модель с легендой</param>
        /// <returns>Выходная строка для записи в проект-файл</returns>
        public string CompareLegend(PlotModel model)
        {
            try
            {
                string result = "";

                LegendPosition lp = LegendPosition.TopRight;

                result += model.Legends[0].LegendTitle + ";";                                    //0
                result += model.Legends[0].LegendFont + ";";                                     //1
                result += model.Legends[0].LegendFontSize + ";";                                 //2
                result += model.Legends[0].LegendPosition + ";";                                 //3
                result += model.Legends[0].LegendOrientation + ";";                              //4
                result += model.Legends[0].LegendBorderThickness + ";";                          //5
                result += model.Legends[0].LegendBorder.ToString() + ";";                        //6
                result += model.Legends[0].LegendBackground.ToString() + ";";                    //7
                result += model.Legends[0].IsLegendVisible;                                      //8
                return result;
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); return string.Empty; }
        }

        /// <summary>
        /// Изменение легенды на графике
        /// </summary>
        /// <param name="model">Модель с легендой</param>
        /// <param name="input">Входная строка данных</param>
        public void AddLegend(PlotModel model, string input)
        {
            try
            {
                string[] str_result = input.Split(';');

                model.Legends[0].LegendTitle = str_result[0];                                                                  //0
                model.Legends[0].LegendFont = str_result[1];                                                                   //1
                model.Legends[0].LegendFontSize = Convert.ToDouble(str_result[2]);                                             //2

                switch (str_result[3])                                                                              //3
                {
                    case "TopCenter":
                        model.Legends[0].LegendPosition = LegendPosition.TopCenter;
                        break;
                    case "TopLeft":
                        model.Legends[0].LegendPosition = LegendPosition.TopLeft;
                        break;
                    case "TopRight":
                        model.Legends[0].LegendPosition = LegendPosition.TopRight;
                        break;
                    case "BottomCenter":
                        model.Legends[0].LegendPosition = LegendPosition.BottomCenter;
                        break;
                    case "BottomLeft":
                        model.Legends[0].LegendPosition = LegendPosition.BottomLeft;
                        break;
                    case "BottomRight":
                        model.Legends[0].LegendPosition = LegendPosition.BottomRight;
                        break;
                    case "LeftMiddle":
                        model.Legends[0].LegendPosition = LegendPosition.LeftMiddle;
                        break;
                    case "RightMiddle":
                        model.Legends[0].LegendPosition = LegendPosition.RightMiddle;
                        break;
                }


                switch (str_result[4])                                                                              //4
                {
                    case "Horizontal": model.Legends[0].LegendOrientation = LegendOrientation.Horizontal;
                        break;
                    case "Vertical": model.Legends[0].LegendOrientation = LegendOrientation.Vertical;
                        break;
                }

                model.Legends[0].LegendBorderThickness = Convert.ToDouble(str_result[5]);                                      //5
                model.Legends[0].LegendBorder = ColorTranslator.FromHtml(str_result[6]).ToOxyColor();                          //6
                model.Legends[0].LegendBackground = ColorTranslator.FromHtml(str_result[7]).ToOxyColor();                      //7
                model.IsLegendVisible = Convert.ToBoolean(str_result[8]);                                           //8
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        /// <summary>
        /// Компановка осей и сетки
        /// </summary>
        /// <param name="ax">Заданая ось</param>
        /// <returns>Выходная строка для записи в проект-файл</returns>
        public string[] CompareAxis(LinearAxis ax)
        {
            try
            {
                string[] result = new string[2];
                //Ось
                result[0] = ax.Title + ";";                         //0
                result[0] += ax.Key + ";";                           //1
                result[0] += ax.FontSize.ToString() + ";";           //2
                result[0] += ax.TitleFontSize.ToString() + ";";      //3
                result[0] += ax.AxislineStyle.ToString() + ";";      //4
                result[0] += ax.Position.ToString() + ";";           //5
                result[0] += ax.PositionTier.ToString() + ";";       //6
                result[0] += ax.MajorStep.ToString() + ";";          //7
                result[0] += ax.MinorStep.ToString() + ";";          //8
                result[0] += ax.AxislineColor.ToString() + ";";      //9
                result[0] += ax.IsAxisVisible.ToString() + ";";            //10
                result[0] += ax.Minimum.ToString() + ";";            //11
                result[0] += ax.Maximum.ToString() + ";";            //12
                result[0] += ax.IsPanEnabled.ToString() + ";";            //13
                result[0] += ax.IsZoomEnabled.ToString() + ";";            //14
                result[0] += ax.StringFormat + ";";            //15
                result[0] += ax.GetType().Name;            //16
                //Сетка
                result[1] = ax.MajorGridlineStyle.ToString() + ";";         //0
                result[1] += ax.MajorGridlineThickness.ToString() + ";";     //1
                result[1] += ax.MajorGridlineColor.ToString() + ";";         //2
                result[1] += ax.MinorGridlineStyle.ToString() + ";";         //3
                result[1] += ax.MinorGridlineThickness.ToString() + ";";     //4
                result[1] += ax.MinorGridlineColor.ToString();               //5

                return result;
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); return null; }
        }

        /// <summary>
        /// Изменение осей и сетки на графике
        /// </summary>
        /// <param name="ax">Ось</param>
        /// <param name="input">Входной массив строк с осью и сеткой</param>
        public LinearAxis AddAxis(string inputAxe, string inputGrid)//LinearAxis x,
        {
            try
            {
                string[] ax = inputAxe.Split(';');
                string[] grid = inputGrid.Split(';');
                var x = new LinearAxis();
                try
                {
                    if (ax[16] == "LinearAxis")
                        x = new LinearAxis();
                    else
                        x = new DateTimeAxis();
                }
                catch (Exception ex) { }

                x.Title = ax[0];
                x.Key = ax[1];
                x.FontSize = Convert.ToDouble(ax[2]);
                x.TitleFontSize = Convert.ToDouble(ax[3]);
                try
                {
                    x.StringFormat = ax[15];
                }
                catch (Exception ex) { }
                switch (ax[4])
                {
                    case "Solid":
                        x.AxislineStyle = LineStyle.Solid;
                        break;
                    case "Dash":
                        x.AxislineStyle = LineStyle.Dash;
                        break;
                    case "Dot":
                        x.AxislineStyle = LineStyle.Dot;
                        break;
                    case "DashDot":
                        x.AxislineStyle = LineStyle.DashDot;
                        break;
                }

                switch (ax[5])
                {
                    case "Bottom":
                        x.Position = AxisPosition.Bottom;
                        break;
                    case "Left":
                        x.Position = AxisPosition.Left;
                        break;
                    case "Right":
                        x.Position = AxisPosition.Right;
                        break;
                    case "Top":
                        x.Position = AxisPosition.Top;
                        break;
                }

                x.PositionTier = Convert.ToInt32(ax[6]);
                x.MajorStep = Convert.ToDouble(ax[7]);
                x.MinorStep = Convert.ToDouble(ax[8]);

                x.AxislineColor = ColorTranslator.FromHtml(ax[9]).ToOxyColor();
                x.IsAxisVisible = Convert.ToBoolean(ax[10]);
                x.Minimum = Convert.ToDouble(ax[11]);
                x.Maximum = Convert.ToDouble(ax[12]);
                x.IsPanEnabled = Convert.ToBoolean(ax[13]);
                x.IsZoomEnabled = Convert.ToBoolean(ax[14]);

                x.MajorGridlineColor = ColorTranslator.FromHtml(grid[2]).ToOxyColor();
                x.MajorGridlineThickness = Convert.ToDouble(grid[1]);

                switch (grid[0])
                {
                    case "Solid":
                        x.MajorGridlineStyle = LineStyle.Solid;
                        break;
                    case "Dash":
                        x.MajorGridlineStyle = LineStyle.Dash;
                        break;
                    case "Dot":
                        x.MajorGridlineStyle = LineStyle.Dot;
                        break;
                    case "DashDot":
                        x.MajorGridlineStyle = LineStyle.DashDot;
                        break;
                    case "None":
                        x.MajorGridlineStyle = LineStyle.None;
                        break;
                }


                x.MinorGridlineColor = ColorTranslator.FromHtml(grid[5]).ToOxyColor();
                x.MinorGridlineThickness = Convert.ToDouble(grid[4]);

                switch (grid[3])
                {
                    case "Solid":
                        x.MinorGridlineStyle = LineStyle.Solid;
                        break;
                    case "Dash":
                        x.MinorGridlineStyle = LineStyle.Dash;
                        break;
                    case "Dot":
                        x.MinorGridlineStyle = LineStyle.Dot;
                        break;
                    case "DashDot":
                        x.MinorGridlineStyle = LineStyle.DashDot;
                        break;
                    case "None":
                        x.MinorGridlineStyle = LineStyle.None;
                        break;
                }

                return x;
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); return null; }
        }

        public string[] CompareGraph(LineSeries s, int indexGraph)
        {
            try
            {
                string[] result = new string[3];
                //Настройки
                //0 - Наименование
                result[0] = s.Title + ";";
                //1 - Цвет
                result[0] += s.Color.ToString() + ";";
                //2 - Стиль линии
                result[0] += s.LineStyle.ToString() + ";";
                //3 - Толщина линии
                result[0] += s.StrokeThickness.ToString() + ";";
                //4 - Привязка по оси X
                result[0] += s.XAxisKey + ";";
                //5 - Привязка по оси Y
                result[0] += s.YAxisKey + ";";
                //6 - Видимость графика
                result[0] += s.IsVisible.ToString() + ";";
                //7 - Формат времени
                result[0] += _form2.GL[indexGraph].TimeFormat + ";";
                //8 - Из какого файла (путь к файлу)
                result[0] += _form2.GL[indexGraph].filePath + ";";
                //9 - Единицы измерения параметра
                result[0] += _form2.GL[indexGraph].unit + ";";
                //10 - Заголовок оси X
                result[0] += _form2.GL[indexGraph].xTitle + ";";
                //11 - Заголовок оси Y
                result[0] += _form2.GL[indexGraph].yTitle;
                //Данные
                //Для экспериментального                result[1] = String.Join(";", s.Points);

                //Экспериментальное сохранение данных графика
                //Разделение данных на два массива

                result[1] = String.Join(" ", s.Points.Select(q => q.X));
                result[2] = String.Join(" ", s.Points.Select(q => q.Y));

                return result;
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); return null; }

        }

        public LineSeries AddGraph(LineSeries f, IList<LineSeries> graphList, IList<GraphList> gl, string _settings, string iParam)
        {
            try
            {
                string[] settings = _settings.Split(';');
                string[] _param = iParam.Split(';');
                double del = Convert.ToDouble(Properties.Settings.Default.FormatFileIndex);

                gl.Add(new GraphList());
                f = new LineSeries()
                {
                    Title = settings[0],
                    Tag = settings[0],
                    Color = ColorTranslator.FromHtml(settings[1]).ToOxyColor(),
                    StrokeThickness = Convert.ToDouble(settings[3]),
                    XAxisKey = settings[4],
                    YAxisKey = settings[5],
                    IsVisible = Convert.ToBoolean(settings[6])
                };

                switch (settings[2])
                {
                    case "Solid":
                        f.LineStyle = LineStyle.Solid;
                        break;
                    case "Dash":
                        f.LineStyle = LineStyle.Dash;
                        break;
                    case "Dot":
                        f.LineStyle = LineStyle.Dot;
                        break;
                    case "DashDot":
                        f.LineStyle = LineStyle.DashDot;
                        break;
                    case "None":
                        f.LineStyle = LineStyle.None;
                        break;
                }
                graphList.Add(f);
                _form2.Invoke(new ThreadStart(delegate
                { _form2.checkedListBox1.Items.Add(f.Title, f.IsVisible); }));

                for (int i = 0; i < _param.Length; i++)
                {
                    //              string[] _s = _param[i].Split(' ');
                    //Убрал для экономии памяти
                    //              gl[gl.Count - 1].DList.Add(Convert.ToDouble(_s[1]));
                    //              gl[gl.Count - 1].DTList.Add(Convert.ToDouble(_s[0]));// / del);

                    graphList[gl.Count - 1].Points.Add(new DataPoint(Convert.ToDouble(_param[i].Split(' ')[0]), Convert.ToDouble(_param[i].Split(' ')[1])));
                    //               graphList[gl.Count - 1].Points.Add(new DataPoint(Convert.ToDouble(_s[0]), Convert.ToDouble(_s[1])));

                    //             gl[gl.Count - 1].D0List.Add((gl[gl.Count - 1].DList[i] - gl[gl.Count - 1].Last));

                }

                _form2.m.Series.Add(graphList[graphList.Count - 1]);
                try { gl[gl.Count - 1].Name = f.Title; }
                catch (Exception ex) { }
                try { gl[gl.Count - 1].Last = Convert.ToDouble(_param[_param.Length - 1].Split(' ')[1]); }
                catch (Exception ex) { }
                try { gl[gl.Count - 1].TimeFormat = settings[7]; }
                catch (Exception ex) { }
                try { gl[gl.Count - 1].filePath = settings[8]; }
                catch (Exception ex) { }
                try { gl[gl.Count - 1].unit = settings[9]; }
                catch (Exception ex) { }
                try { gl[gl.Count - 1].xTitle = settings[10]; }
                catch (Exception ex) { }
                try { gl[gl.Count - 1].yTitle = settings[11]; }
                catch (Exception ex) { }

                /*Task _t = Task.Factory.StartNew(() =>
                {*/

                //_form2.m.Series[gl.Count - 1].IsVisible = true;//Convert.ToBoolean(settings[6]);
                /* });
                 if (_t.IsFaulted)
                     _form2.Log(Form2.LogType.Err, "Ошибка загрузки данных проекта");*/
                GC.Collect();
                settings = new string[0];
                _param = new string[0];
                return graphList[graphList.Count - 1];
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.ToString()); return null; }
        }

        public LineSeries AddGraph(LineSeries f, IList<LineSeries> graphList, IList<GraphList> gl, string _settings, string Time, string Param)
        {
            try
            {
                string[] settings = _settings.Split(';');
                string[] _param = Param.Split(' ');
                string[] _time = Time.Split(' ');

                double del = Convert.ToDouble(Properties.Settings.Default.FormatFileIndex);

                gl.Add(new GraphList());
                f = new LineSeries()
                {
                    Title = settings[0],
                    Tag = settings[0],
                    Color = ColorTranslator.FromHtml(settings[1]).ToOxyColor(),
                    StrokeThickness = Convert.ToDouble(settings[3]),
                    XAxisKey = settings[4],
                    YAxisKey = settings[5],
                    IsVisible = Convert.ToBoolean(settings[6])
                };

                switch (settings[2])
                {
                    case "Solid":
                        f.LineStyle = LineStyle.Solid;
                        break;
                    case "Dash":
                        f.LineStyle = LineStyle.Dash;
                        break;
                    case "Dot":
                        f.LineStyle = LineStyle.Dot;
                        break;
                    case "DashDot":
                        f.LineStyle = LineStyle.DashDot;
                        break;
                    case "None":
                        f.LineStyle = LineStyle.None;
                        break;
                }
                graphList.Add(f);
                _form2.Invoke(new ThreadStart(delegate
                { _form2.checkedListBox1.Items.Add(f.Title, f.IsVisible); }));

                for (int i = 0; i < _param.Length; i++)
                {
                    //              string[] _s = _param[i].Split(' ');
                    //Убрал для экономии памяти
                    //              gl[gl.Count - 1].DList.Add(Convert.ToDouble(_s[1]));
                    //              gl[gl.Count - 1].DTList.Add(Convert.ToDouble(_s[0]));// / del);

                    graphList[gl.Count - 1].Points.Add(new DataPoint(Convert.ToDouble(_time[i]), Convert.ToDouble(_param[i])));
                    //               graphList[gl.Count - 1].Points.Add(new DataPoint(Convert.ToDouble(_s[0]), Convert.ToDouble(_s[1])));

                    //             gl[gl.Count - 1].D0List.Add((gl[gl.Count - 1].DList[i] - gl[gl.Count - 1].Last));

                }

                _form2.m.Series.Add(graphList[graphList.Count - 1]);

                gl[gl.Count - 1].Name = f.Title;
                gl[gl.Count - 1].Last = Convert.ToDouble(_param[_param.Length - 1]);
                gl[gl.Count - 1].TimeFormat = settings[7];
                gl[gl.Count - 1].filePath = settings[8];
                gl[gl.Count - 1].unit = settings[9];

                settings = new string[0];
                _param = new string[0];
                return graphList[graphList.Count - 1];
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.ToString()); return null; }
        }

    }
}
