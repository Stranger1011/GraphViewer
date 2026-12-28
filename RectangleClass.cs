using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OxyPlot;
using OxyPlot.WindowsForms;
using OxyPlot.Series;
using OxyPlot.Annotations;
using System.Drawing;
using System.Windows.Forms;

namespace Gyro2
{
    public class RectangleClass
    {
        private double xMin, xMax, yMin, yMax;
        private string graphName;
        private bool isDraw = true;
        PlotModel m;
        RectangleAnnotation ra;
        /*MinimumX = m.Axes[1].ActualMinimum,
                MinimumY = m.Axes[0].ActualMinimum,
                MaximumX = m.Axes[1].ActualMaximum,
                MaximumY = m.Axes[0].ActualMaximum,
                Text = "Наименование вида",
                TextColor = Color.Black.ToOxyColor(),
                Stroke = Color.Red.ToOxyColor(),
                StrokeThickness = 2,
                FontSize = 12,
                Fill = Color.Transparent.ToOxyColor()*/
        public RectangleClass()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_m">Модель</param>
        /// <param name="_ra"></param>
        /// <param name="_graphName">Имя привязанного графика</param>
        public RectangleClass(PlotModel _m, RectangleAnnotation _ra, string _graphName)
        {
            ra = _ra;

            m = _m;
            xMin = ra.MinimumX;
            yMin = ra.MinimumY;
            xMax = ra.MaximumX;
            yMax = ra.MaximumY;
            graphName = _graphName;
        }

        public RectangleClass(PlotModel _m, string rectName, string rectText, string _graphName, double minX, double maxX, double minY, double maxY,
            OxyColor textColor, OxyColor strokeColor, double strokeThickness, double fontSize, string AxisXkey, string AxisYkey)
        {
            m = _m;
            xMin = minX;
            yMin = minY;
            xMax = maxX;
            yMax = maxY;
            graphName = _graphName;

            ra = new RectangleAnnotation()
            {
                MinimumX = minX,
                MinimumY = minY,
                MaximumX = maxX,
                MaximumY = maxY,
                Text = rectText,
                TextColor = textColor,
                Stroke = strokeColor,
                StrokeThickness = strokeThickness,
                FontSize = fontSize,
                Fill = Color.Transparent.ToOxyColor(),
                Tag = rectName,
                XAxisKey = AxisXkey,
                YAxisKey = AxisYkey
            };
        }

        public void AddToModel()
        {
            if (ra != null)
            {
                m.Annotations.Add(ra);
                m.InvalidatePlot(true);
            }
        }

        public void NoVisibleRect(int index)
        {
            m.Annotations.RemoveAt(index);
            m.InvalidatePlot(true);
        }

        public void View(int actualXindex, int actualYindex)
        {
            m.Axes[actualXindex].Minimum = xMin;
            m.Axes[actualXindex].Maximum = xMax;
            m.Axes[actualYindex].Minimum = yMin;
            m.Axes[actualYindex].Maximum= yMax;
            m.InvalidatePlot(true);
        }

        
    }
}
