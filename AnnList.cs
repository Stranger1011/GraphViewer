using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OxyPlot.Annotations;
using System.Drawing;
using OxyPlot;

namespace Gyro2
{
    public class AnnList
    {
        /// <summary>
        /// Координата по оси X
        /// </summary>
        public object AnnX = new object();
        /// <summary>
        /// Координата по оси Y
        /// </summary>
        public object AnnY = new object();
        /// <summary>
        /// Подпись
        /// </summary>
        public string AnnText = "";
        /// <summary>
        /// Метка
        /// </summary>
        public string AnnTag { get; set; }
        /// <summary>
        /// Тип
        /// </summary>
        public string AnnType = "";
        /// <summary>
        /// Индекс в массиве данных графика
        /// </summary>
        public object Index = -1;
        /// <summary>
        /// ID, номер
        /// </summary>
        public int ID = -1;
        /// <summary>
        /// Цвет подписи
        /// </summary>
        public OxyColor TextColor;
        /// <summary>
        /// Цвет линии
        /// </summary>
        public OxyColor StrokeColor;
        /// <summary>
        /// Цвет заполнения
        /// </summary>
        public OxyColor BackgroundColor;
        /// <summary>
        /// Видимость
        /// </summary>
        public bool isRectVisible = true;
        /// <summary>
        /// Наименование графика, к которому привязана 
        /// </summary>
        public string GraphName = "";
        /// <summary>
        /// Наименование ключа оси X (привязка)
        /// </summary>
        public string xAxis = "";
        /// <summary>
        /// Наименование ключа оси Y (привязка)
        /// </summary>
        public string yAxis = "";
        /// <summary>
        /// Расположение текста подписи
        /// </summary>
        public double textLinePosition = 0;
        /// <summary>
        /// Привязка текста вертикальная
        /// </summary>
        public VerticalAlignment textAligmentVert = VerticalAlignment.Bottom;
        /// <summary>
        /// Привязка текста горизонтальная
        /// </summary>
        public HorizontalAlignment textAligmentHor = HorizontalAlignment.Right;
        /// <summary>
        /// Смещение текста
        /// </summary>
        public double TextPadding = 0;
        /// <summary>
        /// Размер окантовки
        /// </summary>
        public double StrokeThikness = 0;
    }
}
