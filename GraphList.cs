using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Gyro2
{
    public class GraphList
    {
        public List<double> DList = new List<double>(); // Основной массив данных



        public List<double> D0List = new List<double>();    // Массив данных приведенных к нулю
        public List<double> DTORList = new List<double>();  // Массив времени с определенной точки
        public List<double> DPORList = new List<double>();  // Массив данных с определенной точки
        public List<double> DTList = new List<double>();    // Основной массив времени
        public string Name;
        //public List<string> SList = new List<string>();
        public double Last = new double();  //  Последнее значение данных для приведения в нулю
        public bool CheckZero = false;  // Статус приведения к нулю
        public bool CheckDraw = false;  // Статус отрисовки (true - отрисовка включена с определенной точки, false - отключена, график нарисован с нуля)
        public double startTime = 0;
        public string TimeFormat = "";
        public string filePath = ""; //Путь к файлу из которого открыт график
        public string unit = "";    //Единица измерения параметра
        /// <summary>
        /// Минимальное значение по оси Х на видимом диапазоне точек (то что сохраняется в картинку)
        /// </summary>
        public double MinX = 0;
        /// <summary>
        /// Максимальное значение по оси Х на видимом диапазоне точек (то что сохраняется в картинку)
        /// </summary>
        public double MaxX = 0;
        /// <summary>
        /// Минимальное значение по оси Y на видимом диапазоне точек (то что сохраняется в картинку)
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
        /// Наименование оси X параметра (относительно которого построен график)
        /// </summary>
        public string xTitle = "";
        /// <summary>
        /// Наименование оси Y параметра
        /// </summary>
        public string yTitle = "";

    }
}
