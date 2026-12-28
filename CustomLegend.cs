using OxyPlot;
using OxyPlot.Legends;
using OxyPlot.WindowsForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyro2.Graph
{
    class CustomLegend
    {
        private readonly PlotModel model;
        private Legend _legend;

        public CustomLegend(PlotModel _model)
        {
            model = _model;
            _legend = new Legend();
        }

        public void DefaultLegend()
        {
            _legend.LegendTitle = "";
            _legend.LegendPosition = LegendPosition.TopRight;
            _legend.LegendPlacement = LegendPlacement.Inside;
            _legend.LegendOrientation = LegendOrientation.Vertical;
            _legend.ShowInvisibleSeries = false;
        }

        public void DisableLegend()
        {
            _legend.IsLegendVisible = false;
        }

        /// <summary>
        /// Заголовок легенды
        /// </summary>
        /// <param name="title"></param>
        public void SetTitle(string title) { _legend.LegendTitle = title; }
        /// <summary>
        /// Цвет заголовка легенды
        /// </summary>
        /// <param name="color"></param>
        public void SetColorTitle(Color color) { _legend.LegendTitleColor = color.ToOxyColor(); }
        /// <summary>
        /// Положение легенды
        /// </summary>
        /// <param name="pos"></param>
        public void SetPosition(LegendPosition pos) { _legend.LegendPosition = pos; }
        /// <summary>
        /// Расположение легенды (внутри или снаружи)
        /// </summary>
        /// <param name="place"></param>
        public void SetPlacement(LegendPlacement place) { _legend.LegendPlacement = place; }
        /// <summary>
        /// Ориентация элементов легенды
        /// </summary>
        /// <param name="orient"></param>
        public void SetOrientation(LegendOrientation orient) { _legend.LegendOrientation = orient; }

        public void AddLegend() { model.Legends.Add(_legend); }
    }
}
