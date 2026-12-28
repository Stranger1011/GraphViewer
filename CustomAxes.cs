using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.WindowsForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyro2.Graph
{
    class CustomAxes
    {
        private readonly PlotModel model;
        public Axis _axis;
        public bool isDelete = true;
        public string Title;


        public CustomAxes(PlotModel _model, string key, AxisPosition pos)
        {
            model = _model;
            _axis = new LinearAxis()
            {
                Key = key,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColors.LightGray,
                MajorGridlineThickness = 1,
                FontSize = 15,
                TitleFontSize = 13,
                MinorGridlineStyle = LineStyle.Dot,
                MinorGridlineColor = OxyColors.LightGray,
                MinorGridlineThickness = 0.5,
                Position = pos,         //Положение оси

                Title = key

            };

            _axis.PositionTier = model.Axes.Where(q => q.Position == _axis.Position).Count();
            Title = _axis.Title;

            model.Axes.Add(_axis);
        }

        /// <summary>
        /// Получение объекта легенды
        /// </summary>
        /// <returns></returns>
        public Axis Get() { return _axis; }

        #region --Положение--
        /// <summary>
        /// Положение оси (внизе, слева, справа, вверху)
        /// </summary>
        /// <param name="x"></param>
        public void SetPosition(AxisPosition pos) { _axis.Position = pos; }
        /// <summary>
        /// Положение оси (внизе, слева, справа, вверху)
        /// </summary>
        /// <param name="x"></param>
        public AxisPosition GetPosition() { return _axis.Position; }

        /// <summary>
        /// Положение оси (порядковый номер при наличи нескольких осей с одной стороны)
        /// </summary>
        /// <param name="x"></param>
        public void SetTierPosition(int x) { _axis.PositionTier = x; }
        /// <summary>
        /// Получение индекса позиции оси с одной стороны 
        /// </summary>
        /// <returns></returns>
        public int GetTierPosition() { return _axis.PositionTier; }
        /// <summary>
        /// Установка значения оси от и до (минимальное и максимальное значение)
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        public void SetMinMax(double min, double max) { _axis.Minimum = min; _axis.Maximum = max; }
        #endregion

        #region --Заголовок--
        /// <summary>
        /// Текст заголовка оси (подпись)
        /// </summary>
        /// <param name="title"></param>
        public void SetTitle(string title) { _axis.Title = title; Title = title; }
        /// <summary>
        /// Ключ оси (рабочее наименование д.б. уникальным)
        /// </summary>
        /// <param name="key"></param>
        public void SetKey(string key) { _axis.Key = key; }
        /// <summary>
        /// Размер шрифта заголовка оси
        /// </summary>
        /// <param name="x"></param>
        public void SetTitleFontSize(double x) { _axis.TitleFontSize = x; }
        /// <summary>
        /// Цвет текста заголовка оси
        /// </summary>
        /// <param name="color"></param>
        public void SetTitleColor(Color color) { _axis.TitleColor = color.ToOxyColor(); }
        /// <summary>
        /// Тип шрифта заголовка оси
        /// </summary>
        /// <param name="font"></param>
        public void SetTitleFont(string font) { _axis.TitleFont = font; }
        #endregion

        #region --Сетка--
        /// <summary>
        /// Стиль линии сетки промежуточных делений
        /// </summary>
        /// <param name="style"></param>
        public void SetMinorStyle(LineStyle style) { _axis.MinorGridlineStyle = style; }
        /// <summary>
        /// Цвет линии сетки промежуточных делений
        /// </summary>
        /// <param name="color"></param>
        public void SetMinorColor(Color color) { _axis.MinorGridlineColor = color.ToOxyColor(); }
        /// <summary>
        /// Толщина линии сетки промежуточных делений
        /// </summary>
        /// <param name="thick"></param>
        public void SetMinorThickness(double thick) { _axis.MinorGridlineThickness = thick; }
        /// <summary>
        /// Шаг деления сетки промежуточных делений
        /// </summary>
        /// <param name="step"></param>
        public void SetMinorStep(double step) { _axis.MinorStep = step; }

        /// <summary>
        /// Стиль линии сетки основных делений
        /// </summary>
        /// <param name="style"></param>
        public void SetMajorStyle(LineStyle style) { _axis.MajorGridlineStyle = style; }
        /// <summary>
        /// Цвет линии сетки основных делений
        /// </summary>
        /// <param name="color"></param>
        public void SetMajorColor(Color color) { _axis.MajorGridlineColor = color.ToOxyColor(); }
        /// <summary>
        /// Толщина линии сетки основных делений
        /// </summary>
        /// <param name="thick"></param>
        public void SetMajorThickness(double thick) { _axis.MajorGridlineThickness = thick; }
        /// <summary>
        /// Шаг деления сетки основных делений
        /// </summary>
        /// <param name="step"></param>
        public void SetMajorStep(double step) { _axis.MajorStep = step; }
        #endregion




    }
}
