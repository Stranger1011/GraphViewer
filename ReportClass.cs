using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace Gyro2
{
    public class ReportClass
    {
        /// <summary>
        /// Наименование параметра
        /// </summary>
        public string Title = "";
        /// <summary>
        /// Цвет графика
        /// </summary>
        public Color color;
        /// <summary>
        /// Единицы измерения параметра (Для аннотаций - наименование графика)
        /// </summary>
        public string unit = "";
        /// <summary>
        /// Кол-во аннотаций на графике
        /// </summary>
        public int annCount = 0;
        /// <summary>
        /// Кол-во точек данных по текущему виду
        /// </summary>
        public int pointCount = 0;
        /// <summary>
        /// Минимальное значение по оси Х на видимом диапазоне точек (то что сохраняется в картинку). \n(Значение параметра по оси X для аннотаций)
        /// </summary>
        public double MinX = 0;
        /// <summary>
        /// Максимальное значение по оси Х на видимом диапазоне точек (то что сохраняется в картинку)
        /// </summary>
        public double MaxX = 0;
        /// <summary>
        /// Минимальное значение по оси Y на видимом диапазоне точек (то что сохраняется в картинку). \n(Значение параметра по оси Y для аннотаций)
        /// </summary>
        public double MinY = 0;
        /// <summary>
        /// Максимальное значение по оси Y на видимом диапазоне точек (то что сохраняется в картинку)
        /// </summary>
        public double MaxY = 0;
        /// <summary>
        /// Среднее значение по оси Y на видимом диапазоне точек (то что сохраняется в картинку)
        /// </summary>
        public double MidY = 0;
        /// <summary>
        /// Ссылка на картинку графика
        /// </summary>
        public string filePath = "";
        /// <summary>
        /// Ссылка на наименование картинки к которому относится график
        /// </summary>
        public string fileLink = "";
        
    }
}
