using Krypton.Toolkit;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.WindowsForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gyro2.Graph
{
    class PlotManager
    {
        public PlotModel Model = new PlotModel();

        public Dictionary<string, CustomAnnotation> Annotation { get; set; }
        public Dictionary<string, CustomAxes> Axes { get; set; }
        public CustomLegend Legend { get; set; }
        public List<CustomSeries> Series { get; set; }
        //public BindingList<CustomSeries> Series { get; set; }

        public Dictionary<string, string> Units = new Dictionary<string, string>()
            {
                {"", ""},           //NULL
            {"м/с", "м/с"},        //метр в секунду
            {"км/ч", "км/ч"},      //километр в час
            {"⁰/с", "⁰/с"},        //угл. градус в секунду            
            {"⁰/ч", "⁰/ч"},        //угл. градус в час
            {"рад/с", "рад/с"},    //радиан в час
            {"м/с^2", "м/с^2"},    //метр на секунду в квадрате
            {"м", "м"},            //метр
            {"км", "км"},          //километр
            {"⁰", "⁰"},            //угл. градус
            {"рад", "рад"},        //радиан
            {"⁰С", "⁰С"},          //градус Цельсия
            {"мА", "мА"}, 
            };

        public Dictionary<LineStyle, string> lineStyle = new Dictionary<LineStyle, string>()
        {
            {LineStyle.Solid, "Сплошная"},
            {LineStyle.Dash, "Пунктирная"},
            {LineStyle.DashDot, "Пунктир-точка"},
            {LineStyle.Dot, "Точка"}
        };


        public PlotManager(PlotView view)
        {
            Annotation = new Dictionary<string, CustomAnnotation>();
            Axes = new Dictionary<string, CustomAxes>();
            Legend = new CustomLegend(Model);
            //Series = new BindingList<CustomSeries>();
            Series = new List<CustomSeries>();
            view.Model = Model;
        }

        public void RefreshPlot() { Model.InvalidatePlot(true); }

        public void AddAxis()
        {

        }

        public int GetSeriesIndex(CustomSeries ser)
        {
            return Series.IndexOf(ser);
        }

        /// <summary>
        /// Получение всех видимых графиков
        /// </summary>
        /// <returns></returns>
        public object[] GetVisibleSeries()
        {
            object[] x = new object[0];
            foreach (var t in Series)
            {
                if (t.GetVisible())
                {
                    Array.Resize(ref x, x.Length + 1);
                    x[x.Length - 1] = t;
                }
            }

            return x;
        }

        /// <summary>
        /// Удаление выбранной оси
        /// </summary>
        /// <param name="key"></param>
        public void RemoveAxes(string key)
        {
            try
            {
                if (Axes[key].isDelete)
                {
                    int tier = Axes[key].GetTierPosition();
                    Model.Axes.Remove(Axes[key].Get());
                    Axes.Remove(key);

                    foreach (CustomAxes axe in Axes.Values)
                    {
                        if (axe.GetTierPosition() > tier)
                            axe.SetTierPosition(axe.GetTierPosition() - 1);
                    }

                    RefreshPlot();
                }
                else
                {
                    KryptonMessageBox.Show("Удаление данной оси невозможно");
                }
            }
            catch (Exception ex) { KryptonMessageBox.Show("Ошибка при удалении оси: " + ex.ToString()); }

        }
    }
}
