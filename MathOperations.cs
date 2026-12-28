using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyro2.Graph
{
    public class MathOperations
    {
        public MathOperations() { }

        #region --Интегрирование--

        #region --Метод Эйлера--
        public delegate double DiffFunction(double x, double y);

        /// <summary>
        /// Решает ОДУ y' = f(x,y) методом Эйлера
        /// </summary>
        /// <param name="f">Первая часть уравнения: f(x,y)</param>
        /// <param name="x0">Начальное время</param>
        /// <param name="y0">Начальное значение y(x0)</param>
        /// <param name="xend">Конечное время</param>
        /// <param name="nPoints">ЧИсло точек интегрирования</param>
        /// <param name="center">1 - использовать центрирование</param>
        /// <returns>Массивы значений X и Y</returns>
        public static (double[], double[]) Solve(
            DiffFunction f,
            double x0, double y0,
            double xend, int nPoints, bool center)
        {
            if (nPoints <= 0)
                throw new ArgumentException("Значение шага должно быть положительным");
            if(xend <= x0)
                throw new ArgumentException("Начальная точка не может быть меньше конечной");

            double h = (xend - x0) / nPoints;

            var times = new List<double>();
            var values = new List<double>();

            double x = x0, y = y0;

            for(int i = 1; i <= nPoints; i++)
            {
                if (center)
                {
                    double yPred = y + h * f(x, y);

                    double xMid = x + h / 2;
                    double yMid = (y + yPred) / 2;
                    double fMid = f(xMid, yMid);

                    y = y + h * fMid;
                }
                else
                {
                    y = y + h * f(x, y);
                }

                x = x0 + i * h;

                times.Add(x);
                values.Add(y);                
            }

            return (times.ToArray(), values.ToArray());

        }


        #endregion

        #region --Метод трапеций--

        /// <summary>
        /// Интегррирование графика методом трапеции
        /// </summary>
        /// <param name="x">Массив значений X</param>
        /// <param name="y">Массив значений Y</param>
        /// <returns>Массивы X и интегрированного Y</returns>
        public static (List<double>, List<double>) IntegrateGraph(List<double> x, List<double> y)
        {
            if (x.Count < 2 || y.Count < 2)
                throw new ArgumentException("Массивы должны содержать минимум 2 элемента");
            if (x.Count != y.Count)
                throw new ArgumentException("Массивы X и Y должны быть одной длины");

            List<double> integral = new List<double>();

            integral.Add(0.0);

            for (int i = 1; i < x.Count; i++)
            {
                double dx = x[i] - x[i - 1];
                double avgY = (y[i - 1] + y[i]) / 2.0;
                integral.Add(integral[i - 1] + avgY * dx);
            }

            return (x, integral);
        }
        #endregion

        #endregion

    }
}
