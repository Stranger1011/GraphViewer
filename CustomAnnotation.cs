using OxyPlot;
using OxyPlot.WindowsForms;
using OxyPlot.Annotations;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using OxyPlot.Axes;

namespace Gyro2.Graph
{
    class CustomAnnotation
    {
        private readonly PlotModel model;

        #region --Объекты--
        PointAnnotation point;
        LineAnnotation line;
        RectangleAnnotation rect;
        TextAnnotation text;
        #endregion

        #region --Цвета--
        /// <summary>
        /// Цвет заполнения Background/Fill
        /// </summary>
        Color BackColor;
        /// <summary>
        /// Цвет линии/окантовки
        /// </summary>
        Color StrokeColor;
        /// <summary>
        /// Цвет текста
        /// </summary>
        Color TextColor;
        #endregion

        int GraphIndex = -1;
        /// <summary>
        /// Тип аннотации
        /// </summary>
        public Type curType;

        CustomSeries series;

        public enum Type
        {
            Point,
            Line,
            Text,
            Rect
        }

        public enum TextPosition
        {
            TopLeft,
            TopCenter,
            TopRight,
            MiddleLeft,
            MiddleRight,
            BottomLeft,
            BottomCenter,
            BottomRight
        }

        public CustomAnnotation(PlotModel _model, string key, Type _type)
        {
            model = _model;
            curType = _type;

            switch (curType)
            {
                case Type.Point:
                    point = new PointAnnotation()
                    {
                        Tag = key,
                        Text = key,
                        TextColor = Color.Black.ToOxyColor(),
                        Shape = MarkerType.Circle,
                        Fill = Color.Red.ToOxyColor()
                    };
                    break;
                case Type.Line:
                    line = new LineAnnotation()
                    {
                        Tag = key,
                        Text = key,
                        TextColor = Color.Black.ToOxyColor(),
                        Color = Color.Red.ToOxyColor()
                    };
                    break;
                case Type.Text:
                    break;
                case Type.Rect:
                    break;
            }
            model.Annotations.Add(point);

        }

        #region --Общее--
        /// <summary>
        /// Привязка аннотации к осям
        /// </summary>
        /// <param name="X"></param>
        /// <param name="Y"></param>
        public void SetAxis(Axis X, Axis Y)
        {
            switch (curType)
            {
                case Type.Point:
                    point.XAxisKey = X.Key;
                    point.YAxisKey = Y.Key;
                    break;
                case Type.Line:
                    line.XAxisKey = X.Key;
                    line.YAxisKey = Y.Key;
                    break;
                case Type.Text:
                    break;
                case Type.Rect:
                    break;
            }
        }

        /// <summary>
        /// Видимость аннотации
        /// </summary>
        /// <param name="visible"></param>
        public void SetVisible(bool visible)
        {
            switch (curType)
            {
                case Type.Point:
                    if (visible)
                    {
                        point.Fill = BackColor.ToOxyColor();
                        point.TextColor = TextColor.ToOxyColor();
                        point.Stroke = StrokeColor.ToOxyColor();
                    }
                    else
                    {
                        point.Stroke = Color.Transparent.ToOxyColor();
                        point.TextColor = Color.Transparent.ToOxyColor();
                        point.Fill = Color.Transparent.ToOxyColor();
                    }
                    break;
                case Type.Line:
                    if (visible)
                    {
                        line.TextColor = TextColor.ToOxyColor();
                        line.Color = StrokeColor.ToOxyColor();
                    }
                    else
                    {
                        line.Color = Color.Transparent.ToOxyColor();
                        line.TextColor = Color.Transparent.ToOxyColor();
                    }
                    break;
                case Type.Text:
                    break;
                case Type.Rect:
                    break;
            }
        }
        #endregion

        #region --Точка--
        /// <summary>
        /// Наименование точки
        /// </summary>
        /// <param name="title"></param>
        public void pSetTitle(string title) { point.Text = title; }
        /// <summary>
        /// Обозначение точки
        /// </summary>
        /// <param name="key"></param>
        public void pSetTag(string key) { point.Tag = key; }
        /// <summary>
        /// Установка координат точки
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public void pSetXY(double x, double y) { point.X = x; point.Y = y; }
        /// <summary>
        /// Стиль точки
        /// </summary>
        /// <param name="style"></param>
        public void pSetStyle(MarkerType style) { point.Shape = style; }
        /// <summary>
        /// Размер точки
        /// </summary>
        /// <param name="size"></param>
        public void pSetSize(double size) { point.Size = size; }
        /// <summary>
        /// Цвет текста
        /// </summary>
        /// <param name="color"></param>
        public void pSetTextColor(Color color) { point.TextColor = color.ToOxyColor(); TextColor = color; }
        /// <summary>
        /// Цвет обводки/линии
        /// </summary>
        /// <param name="color"></param>
        public void pSetStrokeColor(Color color) { point.Stroke = color.ToOxyColor(); StrokeColor = color; }
        /// <summary>
        /// Толщина окантовки
        /// </summary>
        /// <param name="thick"></param>
        public void pSetStrokeThickness(double thick) { point.StrokeThickness = thick; }
        /// <summary>
        /// Смещение текста
        /// </summary>
        /// <param name="pad"></param>
        public void pSetTextPaddind(double pad) { point.TextMargin = pad; }
        /// <summary>
        /// Цвет заполнения точки
        /// </summary>
        /// <param name="color"></param>
        public void pSetFillColor(Color color) { point.Fill = color.ToOxyColor(); BackColor = color; }
        /// <summary>
        /// Привязка текста по вертикали
        /// </summary>
        /// <param name="alig"></param>
        public void pSetAligmentTextVert(VerticalAlignment alig) { point.TextVerticalAlignment = alig; }
        /// <summary>
        /// Привязка текста по горизонтали
        /// </summary>
        /// <param name="alig"></param>
        public void pSetAligmentTextHor(HorizontalAlignment alig) { point.TextHorizontalAlignment = alig; }
        /// <summary>
        /// Установка текста
        /// </summary>
        /// <param name="pos"></param>
        public void pSetTextAligment(TextPosition pos)
        {
            switch (pos)
            {
                /*  Расположение текста вокруг точки
                 *      0   1   2
                 *      3   т   4
                 *      5   6   7
                 */
                case TextPosition.TopLeft:
                    point.TextVerticalAlignment = VerticalAlignment.Bottom; point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right;
                    break;
                case TextPosition.TopCenter:
                    point.TextVerticalAlignment = VerticalAlignment.Bottom; point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Center;
                    break;
                case TextPosition.TopRight:
                    point.TextVerticalAlignment = VerticalAlignment.Bottom; point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Left;
                    break;
                case TextPosition.MiddleLeft:
                    point.TextVerticalAlignment = VerticalAlignment.Middle; point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right;
                    break;
                case TextPosition.MiddleRight:
                    point.TextVerticalAlignment = VerticalAlignment.Middle; point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Left;
                    break;
                case TextPosition.BottomLeft:
                    point.TextVerticalAlignment = VerticalAlignment.Top; point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right;
                    break;
                case TextPosition.BottomCenter:
                    point.TextVerticalAlignment = VerticalAlignment.Top; point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Center;
                    break;
                case TextPosition.BottomRight:
                    point.TextVerticalAlignment = VerticalAlignment.Top; point.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Left;
                    break;
            }
        }
        /// <summary>
        /// Привязка к графику
        /// </summary>
        /// <param name="_series"></param>
        public void pSetGraphName(CustomSeries _series) { series = _series; point.XAxisKey = _series.GetAxisX().Key; point.YAxisKey = _series.GetAxisY().Key; }
        /// <summary>
        /// Получение координат точки
        /// </summary>
        /// <returns>0 - X, 1 - Y</returns>
        public double[] pGetXY() { return new double[2] { point.X, point.Y }; }
        /// <summary>
        /// Получение индекса точки на графике
        /// </summary>
        /// <returns></returns>
        public int pGetIndex() { return GraphIndex; }
        #endregion

        #region --Линия--
        /// <summary>
        /// Наименование линии
        /// </summary>
        /// <param name="title"></param>
        public void lSetTitle(string title) { line.Text = title; }
        /// <summary>
        /// Обозначение линии
        /// </summary>
        /// <param name="key"></param>
        public void lSetTag(string key) { line.Tag = key; }
        /// <summary>
        /// Установка координат линии
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public void lSetXY(double x, double y)
        {
            if (line.Type != LineAnnotationType.LinearEquation)
            { line.X = x; line.Y = y; }
            else
            {
                line.Slope = x;
                line.Intercept = y;
            }
        }
        /// <summary>
        /// Стиль линии
        /// </summary>
        /// <param name="style"></param>
        public void lSetStyle(LineStyle style) { line.LineStyle = style; }
        /// <summary>
        /// Толщина линии
        /// </summary>
        /// <param name="size"></param>
        public void lSetSize(double size) { line.StrokeThickness = size; }
        /// <summary>
        /// Цвет текста
        /// </summary>
        /// <param name="color"></param>
        public void lSetTextColor(Color color) { line.TextColor = color.ToOxyColor(); TextColor = color; }
        /// <summary>
        /// Цвет линии
        /// </summary>
        /// <param name="color"></param>
        public void lSetStrokeColor(Color color) { line.Color = color.ToOxyColor(); StrokeColor = color; }
        /* /// <summary>
         /// Толщина окантовки
         /// </summary>
         /// <param name="thick"></param>
         public void lSetStrokeThickness(double thick) { line.StrokeThickness = thick; }*/
        /// <summary>
        /// Смещение текста
        /// </summary>
        /// <param name="pad"></param>
        public void lSetTextPaddind(double pad) { line.TextMargin = pad; }
        /*/// <summary>
        /// Цвет заполнения точки
        /// </summary>
        /// <param name="color"></param>
        public void lSetFillColor(Color color) { line = color.ToOxyColor(); BackColor = color; }*/
        /// <summary>
        /// Привязка текста по вертикали
        /// </summary>
        /// <param name="alig"></param>
        public void lSetAligmentTextVert(VerticalAlignment alig) { line.TextVerticalAlignment = alig; }
        /// <summary>
        /// Привязка текста по горизонтали
        /// </summary>
        /// <param name="alig"></param>
        public void lSetAligmentTextHor(HorizontalAlignment alig) { line.TextHorizontalAlignment = alig; }
        /// <summary>
        /// Установка текста
        /// </summary>
        /// <param name="pos"></param>
        public void lSetTextAligment(TextPosition pos)
        {
            switch (pos)
            {
                case TextPosition.TopRight: //СправаНад
                    line.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right;
                    line.TextVerticalAlignment = VerticalAlignment.Bottom;
                    line.TextLinePosition = 1;
                    break;
                case TextPosition.BottomRight: //СправаПод
                    line.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right;
                    line.TextVerticalAlignment = VerticalAlignment.Top;
                    line.TextLinePosition = 1;
                    break;
                case TextPosition.TopLeft: //СлеваНад
                    line.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Left;
                    line.TextVerticalAlignment = VerticalAlignment.Bottom;
                    line.TextLinePosition = 0;
                    break;
                case TextPosition.BottomLeft: //СлеваПод
                    line.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Left;
                    line.TextVerticalAlignment = VerticalAlignment.Top;
                    line.TextLinePosition = 0;
                    break;
            }
        }
        /* /// <summary>
         /// Привязка к графику
         /// </summary>
         /// <param name="_series"></param>
         public void lSetGraphName(CustomSeries _series) { series = _series; line.XAxisKey = _series.GetAxisX().Key; line.YAxisKey = _series.GetAxisY().Key; }*/
        /// <summary>
        /// Получение координат точки
        /// </summary>
        /// <returns>0 - X, 1 - Y</returns>
        public double[] lGetXY() { return new double[2] { line.X, line.Y }; }
        /// <summary>
        /// Получение индекса точки на графике
        /// </summary>
        /// <returns></returns>
        public int lGetIndex() { return GraphIndex; }
        #endregion

    }
}
