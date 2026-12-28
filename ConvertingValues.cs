using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Gyro2
{
    public static class ConvertingValues
    {
        public enum Speed
        {
            /// <summary>
            /// Метр в секунду
            /// </summary>
            m_s,
            /// <summary>
            /// Километр в час
            /// </summary>
            km_h,
            /// <summary>
            /// Градус в секунду
            /// </summary>
            grad_s,
            /// <summary>
            /// Радиан в секунду
            /// </summary>
            rad_s,
            /// <summary>
            /// Узлы
            /// </summary>
            knots,
            /// <summary>
            /// Миль в час
            /// </summary>
            mile_h
        }

        

        public enum Temp
        {
            /// <summary>
            /// Градус Цельсия
            /// </summary>
            Celsius,
            /// <summary>
            /// Фаренгейт
            /// </summary>
            Fahrenheit,
            /// <summary>
            /// Градус Кельвина
            /// </summary>
            Kelvin
        }

        public enum Distance
        {
            /// <summary>
            /// Метр
            /// </summary>
            metr,
            /// <summary>
            /// Километр
            /// </summary>
            kilometr,
            /// <summary>
            /// Морская миля
            /// </summary>
            mile
        }

        public enum Angle
        {
            /// <summary>
            /// Градус
            /// </summary>
            grad,
            /// <summary>
            /// Радиан
            /// </summary>
            rad
        }
                
        public enum Special
        {
            /// <summary>
            /// Широта
            /// </summary>
            fi,
            /// <summary>
            /// Долгота
            /// </summary>
            la
        }

        /// <summary>
        /// Заполнение комбо бокса всеми элементами массива
        /// </summary>
        /// <param name="cb">Выбранный комбо бокс</param>
        /// <param name="mas">Массив</param>
        public static void FillComboBox(ComboBox cb, string[] mas)
        {
            cb.Items.Clear();
            cb.Items.AddRange(mas);
        }

        /// <summary>
        /// Заполнение комбо бокса элементами массива кроме выбранного
        /// </summary>
        /// <param name="cb">Выбранный комбо бокс</param>
        /// <param name="mas">Массив</param>
        /// <param name="selected">Выббранный элемент</param>
        public static void FillComboBox(ComboBox cb, string[] mas, string selected)
        {
            cb.Items.Clear();
            for (int i = 0; i < mas.Length; i++)
            {
                if (mas[i] != selected)
                    cb.Items.Add(mas[i]);
            }
        }


        public static double ConvertSpeed(ComboBox from, ComboBox to, double x)
        {
            switch (from.SelectedIndex)
            {
                case 0:
                    //"Метр в секунду", "Километр в час", "Узлы", "Миль в час"
                    switch (to.SelectedIndex)
                    {
                        case 0: break;
                        case 1: return fromMS_toKMH(x);
                        case 2: return fromMS_toKNOTS(x);
                        case 3: return fromMS_toMILE_H(x);
                    } break;
                case 1:
                    //"Метр в секунду", "Километр в час", "Узлы", "Миль в час"
                    switch (to.SelectedIndex)
                    {
                        case 0: return fromKMH_toMS(x);
                        case 1: break;
                        case 2: return fromKMH_toKNOTS(x);
                        case 3: return fromKMH_toMILE_H(x);
                    } break;
                case 2:
                    //"Метр в секунду", "Километр в час", "Узлы", "Миль в час"
                    switch (to.SelectedIndex)
                    {
                        case 0: return fromKNOTS_toMS(x);
                        case 1: return fromKNOTS_toKMH(x);
                        case 2: break;
                        case 3: return fromKNOTS_toMILE_H(x);
                    } break;
                case 3:
                    //"Метр в секунду", "Километр в час", "Узлы", "Миль в час"
                    switch (to.SelectedIndex)
                    {
                        case 0: return fromMILE_H_toMS(x);
                        case 1: return fromMILE_H_toKMH(x);
                        case 2: return fromMILE_H_toKNOTS(x);
                        case 3: break;
                    } break;
            }

            return -1;

        }

        #region Speed

        #region Перевод из метр в секунду
        /// <summary>
        /// Из метр в секунду в километр в час
        /// </summary>
        /// <param name="m_s"></param>
        /// <returns></returns>
        public static double fromMS_toKMH(double m_s)
        {
            return m_s * 3.6;
        }

        public static double fromMS_toKNOTS(double m_s)
        {
            return m_s * 1.943844492440605;
        }

        public static double fromMS_toMILE_H(double m_s)
        {
            return m_s * 1.943844492440605;
        }
        #endregion

        #region Перевод из километр в час
        public static double fromKMH_toMS(double km_h)
        {
            return km_h * 0.2777777777777778;
        }

        public static double fromKMH_toKNOTS(double km_h)
        {
            return km_h * 0.5399568034557235;
        }

        public static double fromKMH_toMILE_H(double km_h)
        {
            return km_h * 0.621371192237334;
        }
        #endregion

        #region Перевод из узлов

        public static double fromKNOTS_toMS(double knots)
        {
            return knots * 0.5144444444444444;
        }

        public static double fromKNOTS_toKMH(double knots)
        {
            return knots * 1.852;
        }

        public static double fromKNOTS_toMILE_H(double knots)
        {
            return knots * 1.150779448023543;
        }

        #endregion

        #region Перевод из миль в час
        public static double fromMILE_H_toMS(double mile)
        {
            return mile * 0.44704;
        }

        public static double fromMILE_H_toKMH(double mile)
        {
            return mile * 1.609344;
        }

        public static double fromMILE_H_toKNOTS(double mile)
        {
            return mile * 0.8689762419006479;
        }
        #endregion

        #region Перевод из град/с
        /// <summary>
        /// Из градус в секунду в радин в секунду
        /// </summary>
        /// <param name="m_s"></param>
        /// <returns></returns>
        public static double fromGrS_toRad(double gradS)
        {
            return gradS * 0.0174532925;
        }

        /// <summary>
        /// Из радин в секунду в градус в секунду
        /// </summary>
        /// <param name="m_s"></param>
        /// <returns></returns>
        public static double fromRadS_toGrs(double radS)
        {
            return radS * 57.2957795;
        }
        #endregion

        #endregion

        public static double ConvertTemp(ComboBox from, ComboBox to, double x)
        {
            switch (from.SelectedIndex)
            {
                case 0:
                    //Градусы Цельсия","Градусы Фаренгейта","Градусы Кельвина
                    switch (to.SelectedIndex)
                    {
                        case 0: break;
                        case 1: return fromC_toF(x);
                        case 2: return fromC_toK(x);
                    } break;
                case 1:
                    //Градусы Цельсия","Градусы Фаренгейта","Градусы Кельвина
                    switch (to.SelectedIndex)
                    {
                        case 0: return fromF_toC(x);
                        case 1: break;
                        case 2: return fromF_toK(x);
                    } break;
                case 2:
                    //Градусы Цельсия","Градусы Фаренгейта","Градусы Кельвина
                    switch (to.SelectedIndex)
                    {
                        case 0: return fromK_toC(x);
                        case 1: return fromK_toF(x);
                        case 2: break;
                    } break;               
            }

            return -1;

        }

        #region Temp

        #region Перевеод из Цельсий

        /// <summary>
        /// Перевод из Цельсии в Кельвины
        /// </summary>
        /// <param name="rad">Значение для перевода</param>
        /// <returns></returns>
        public static double fromC_toK(double grad)
        {
            return grad + 273.15;
        }

        /// <summary>
        /// Перевод из Цельсии в Фаренгейты
        /// </summary>
        /// <param name="rad">Значение для перевода</param>
        /// <returns></returns>
        public static double fromC_toF(double grad)
        {
            return grad * 9 / 5 + 32;
        }

        #endregion

        #region Перевод из Фаренгейт
        /// <summary>
        /// Перевод из Фаренгейт в Цельсии
        /// </summary>
        /// <param name="rad">Значение для перевода</param>
        /// <returns></returns>
        public static double fromF_toC(double grad)
        {
            return (grad - 32) * 5 / 9;
        }
        /// <summary>
        /// Перевод из Фаренгейт в Кельвины
        /// </summary>
        /// <param name="rad">Значение для перевода</param>
        /// <returns></returns>
        public static double fromF_toK(double grad)
        {
            return (grad + 459.67) * 5 / 9;
        }

        #endregion

        #region Перевод из Кельвинов
        /// <summary>
        /// Перевод из Кельвинов в Цельсии
        /// </summary>
        /// <param name="rad">Значение для перевода</param>
        /// <returns></returns>
        public static double fromK_toC(double grad)
        {
            return grad - 273.15;
        }

        public static double fromK_toF(double grad)
        {
            return grad * 5 / 9 - 459.67;
        }
        #endregion

        #endregion

        public static double ConvertDist(ComboBox from, ComboBox to, double x)
        {
            switch (from.SelectedIndex)
            {
                case 0:
                    //"Метр", "Километр", "Морская миля"
                    switch (to.SelectedIndex)
                    {
                        case 0: break;
                        case 1: return fromM_toKM(x);
                        case 2: return fromM_toMILE(x);
                    } break;
                case 1:
                    //"Метр", "Километр", "Морская миля"
                    switch (to.SelectedIndex)
                    {
                        case 0: return fromKM_toM(x);
                        case 1: break;
                        case 2: return fromKM_toMILE(x);
                    } break;
                case 2:
                    //"Метр", "Километр", "Морская миля"
                    switch (to.SelectedIndex)
                    {
                        case 0: return fromMILE_toM(x);
                        case 1: return fromMILE_toKM(x);
                        case 2: break;
                    } break;
            }

            return -1;

        }

        #region Distance

        #region Перевод из метров
        public static double fromM_toKM(double m)
        {
            return m *0.001;
        }

        public static double fromM_toMILE(double m)
        {
            return m * 0.0005399568034557235;
        }

        #endregion

        #region Перевод из километров
        public static double fromKM_toM(double km)
        {
            return km * 1000;
        }

        public static double fromKM_toMILE(double km)
        {
            return km * 0.5399568034557235;
        }

        #endregion

        #region Перевод из морской мили
        public static double fromMILE_toM(double mile)
        {
            return mile * 1852;
        }

        public static double fromMILE_toKM(double mile)
        {
            return mile * 1.852;
        }
        #endregion
        #endregion

        public static double ConvertAngle(ComboBox from, ComboBox to, double x)
        {
            switch (from.SelectedIndex)
            {
                case 0:
                    //"Градус", "Радиан"
                    switch (to.SelectedIndex)
                    {
                        case 0: break;
                        case 1: return fromGr_toRad(x);
                    } break;
                case 1:
                    //"Градус", "Радиан"
                    switch (to.SelectedIndex)
                    {
                        case 0: return fromRad_toGr(x);
                        case 1: break;
                    } break;                
            }

            return -1;

        }

        #region Angle

        public static double fromGr_toRad(double grad)
        {
            return grad * Math.PI / 180;
        }

        public static double fromRad_toGr(double rad)
        {
            return rad * 180 / Math.PI;
        }

        #endregion



        #region Special
               

        /// <summary>
        /// Перевод из градусов(широта) в километры
        /// </summary>
        /// <param name="grad">Значение для перевода</param>
        /// <returns></returns>
        public static double fromGr_toKM_fi(double grad)
        {
            return grad * 60 * 1.852;
        }

        /// <summary>
        /// Перевод из градусов(долгота) в километры
        /// </summary>
        /// <param name="grad">Значение для перевода</param>
        /// <returns></returns>
        public static double fromGr_toKM_la(double grad)
        {
            return grad * 60 * 1.852 * 0.5;
        }

        /// <summary>
        /// Перевод из градусов(широта) в метры
        /// </summary>
        /// <param name="grad">Значение для перевода</param>
        /// <returns></returns>
        public static double fromGr_toM_fi(double grad)
        {
            return grad * 60 * 1852;
        }

        /// <summary>
        /// Перевод из градусов(долгота) в метры
        /// </summary>
        /// <param name="grad">Значение для перевода</param>
        /// <returns></returns>
        public static double fromGr_toM_la(double grad)
        {
            return grad * 60 * 1852 * 0.5;
        }
#endregion

        

        

        

        

        
    }
}
