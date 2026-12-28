using OxyPlot;
using OxyPlot.Annotations;
using OxyPlot.Axes;
using OxyPlot.Series;
using OxyPlot.WindowsForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gyro2.Graph
{
    class CustomSeries : ListViewItem
    {
        private readonly PlotModel model;
        private LineSeries _series;

        public string Title { get; set; }
        public string FilePath { get; set; }
        private Dictionary<string, object> Annotations;

       
        /// <summary>
        /// Размерность параметра
        /// </summary>
        public string Unit;

        public CustomSeries(string key)
        {
            Unit = "";
            _series = new LineSeries()
            {
                Tag = key,
                Title = key,
                Color = Color.Red.ToOxyColor(),
                LineStyle = LineStyle.Solid,
                StrokeThickness = 2
            };

            Title = _series.Title;

            Annotations = new Dictionary<string, object>();
        }

        public CustomSeries(PlotModel _model, string key)
        {
            model = _model;
            Unit = "";
            _series = new LineSeries()
            {
                Tag = key,
                Title = key,
                Color = Color.Red.ToOxyColor(),
                LineStyle = LineStyle.Solid,
                StrokeThickness = 2
            };

            Title = _series.Title;

            Annotations = new Dictionary<string, object>();
            model.Series.Add(_series);
        }

        public LineSeries GetSeries() { return _series; }

        public void AddSeries(LineSeries series) { model.Series.Add(_series); }
        #region --Внешний вид графика--
        /// <summary>
        /// Наименование графика
        /// </summary>
        /// <param name="title"></param>
        public void SetTitle(string title) { _series.Title = title; Title = title; }
        /// <summary>
        /// Обозначение графика
        /// </summary>
        /// <param name="tag"></param>
        public void SetTag(string tag) { _series.Tag = tag; }
        /// <summary>
        /// Цвет линии графика
        /// </summary>
        /// <param name="col"></param>
        public void SetColorLine(Color col) { _series.Color = col.ToOxyColor(); }
        /// <summary>
        /// Тип линии
        /// </summary>
        /// <param name="style"></param>
        public void SetLineStyle(LineStyle style) { _series.LineStyle = style; }
        /// <summary>
        /// Толщина линии
        /// </summary>
        /// <param name="thick"></param>
        public void SetThickness(double thick) { _series.StrokeThickness = thick; }

        /// <summary>
        /// Наименование графика
        /// </summary>
        /// <param name="title"></param>
        public string GetTitle() { return _series.Title; }
        /// <summary>
        /// Обозначение графика
        /// </summary>
        /// <param name="tag"></param>
        public string GetTag() { return _series.Tag.ToString(); }
        /// <summary>
        /// Цвет линии графика
        /// </summary>
        /// <param name="col"></param>
        public Color GetColorLine() { return _series.Color.ToColor(); }
        /// <summary>
        /// Тип линии
        /// </summary>
        /// <param name="style"></param>
        public LineStyle GetLineStyle() { return _series.LineStyle; }
        /// <summary>
        /// Толщина линии
        /// </summary>
        /// <param name="thick"></param>
        public double GetThickness() { return _series.StrokeThickness; }
        /// <summary>
        /// Установка видимости графика
        /// </summary>
        /// <param name="vis"></param>
        public void SetVisible(bool vis) { _series.IsVisible = vis; }
        /// <summary>
        /// Получение текущей видимости графика
        /// </summary>
        /// <returns></returns>
        public bool GetVisible() { return _series.IsVisible; }
        #endregion

        #region --Данные графика--
        /// <summary>
        /// Точки графика
        /// </summary>
        /// <param name="points"></param>
        public void SetPoints(List<DataPoint> points) { _series.Points.AddRange(points); }
        /// <summary>
        /// Точки графика
        /// </summary>
        /// <param name="points"></param>
        public List<DataPoint> GetPoints() { return _series.Points; }
        /// <summary>
        /// Привязка графика к осям
        /// </summary>
        /// <param name="X"></param>
        /// <param name="Y"></param>
        public void SetAxis(Axis X, Axis Y)
        {
            _series.XAxisKey = X.Key; _series.YAxisKey = Y.Key;     //Привязка графика к осям

            //Привязка всех аннотаций графика к тем же осям
            if (Annotations.Count > 0)
                foreach (var t in Annotations.Values)
                {
                    var ann = t;

                    switch (t.GetType().Name)
                    {
                        case "PointAnnotation":
                            ((PointAnnotation)ann).XAxisKey = X.Key;
                            ((PointAnnotation)ann).YAxisKey = Y.Key;
                            break;
                        case "LineAnnotation":
                            ((LineAnnotation)ann).XAxisKey = X.Key;
                            ((LineAnnotation)ann).YAxisKey = Y.Key;
                            break;
                        case "TextAnnotation":
                            ((TextAnnotation)ann).XAxisKey = X.Key;
                            ((TextAnnotation)ann).YAxisKey = Y.Key;
                            break;
                        case "RectangleAnnotation":
                            ((RectangleAnnotation)ann).XAxisKey = X.Key;
                            ((RectangleAnnotation)ann).YAxisKey = Y.Key;
                            break;
                    }
                }
        }
        /// <summary>
        /// Получение текущей оси X
        /// </summary>
        /// <returns></returns>
        public Axis GetAxisX() { return _series.XAxis; }
        /// <summary>
        /// Получение текущей оси Y
        /// </summary>
        /// <returns></returns>
        public Axis GetAxisY() { return _series.YAxis; }
        #endregion

        #region --Расчеты данных--
        /// <summary>
        /// Получение минимального и максимального значения по осям
        /// </summary>
        /// <returns>0 - мин Х, 1 - мин Y, 2 - мах Х, 3 - мах Y</returns>
        public double[] GetCurrentMinMax()
        {
            var X = GetAxisX();
            var Y = GetAxisY();

            double xmin = X.ActualMinimum;
            double xmax = X.ActualMaximum;
            double ymin = Y.ActualMinimum;
            double ymax = Y.ActualMaximum;

            List<DataPoint> list = _series.Points.Where(q => q.X >= xmin && q.X <= xmax && q.Y >= ymin && q.Y <= ymax).ToList();
            return new double[] { list.Min().X, list.Min().Y, list.Max().X, list.Max().Y };

        }
        /// <summary>
        /// Получение среднего значения по осям
        /// </summary>
        /// <returns>0 - среднее Х, 1 - среднее Y</returns>
        public double[] GetCurrentMiddle()
        {
            var X = GetAxisX();
            var Y = GetAxisY();

            double xmin = X.ActualMinimum;
            double xmax = X.ActualMaximum;
            double ymin = Y.ActualMinimum;
            double ymax = Y.ActualMaximum;

            List<DataPoint> list = _series.Points.Where(q => q.X >= xmin && q.X <= xmax && q.Y >= ymin && q.Y <= ymax).ToList();

            double xmid = 0, ymid = 0;
            for (int i = 0; i < list.Count; i++)
            {
                xmid += list[i].X;
                ymid += list[i].Y;
            }
            xmid = xmid / list.Count;
            ymid = ymid / list.Count;
            return new double[] { xmid, ymid };

        }
        #endregion

        #region --Дополнительно--
        /// <summary>
        /// Добавление аннотации типа точки
        /// </summary>
        /// <param name="point"></param>
        public void AddAnnotation(PointAnnotation point) { Annotations.Add(point.Tag.ToString(), point); }
        /// <summary>
        /// Добавление аннотации типа точки
        /// </summary>
        /// <param name="line"></param>
        public void AddAnnotation(LineAnnotation line) { Annotations.Add(line.Tag.ToString(), line); }
        /// <summary>
        /// Добавление аннотации типа точки
        /// </summary>
        /// <param name="text"></param>
        public void AddAnnotation(TextAnnotation text) { Annotations.Add(text.Tag.ToString(), text); }
        /// <summary>
        /// Добавление аннотации типа точки
        /// </summary>
        /// <param name="rect"></param>
        public void AddAnnotation(RectangleAnnotation rect) { Annotations.Add(rect.Tag.ToString(), rect); }
        #endregion



    }
}
