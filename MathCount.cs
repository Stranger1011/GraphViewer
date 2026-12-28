using OxyPlot;
using OxyPlot.Series;
using OxyPlot.WindowsForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gyro2
{
    public partial class MathCount : Form
    {
        Form2 _form2 = null;
        LineSeries[] selectedSeries = new LineSeries[2]; int actualIndex = -1;
        LineSeries resultSeries = new LineSeries();
        public MathCount()
        {
            InitializeComponent();
        }

        public MathCount(Form2 _f)
        {
            InitializeComponent();
            _form2 = _f;
            radioButton1.Checked = true;
        }

        int index1 = -1, index2 = -1;
        private void lb_ActualGraph_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Rezim == 1)
            {
                selectedSeries[0] = lb_ActualGraph.SelectedItems.Count > 0 ? (LineSeries)lb_ActualGraph.SelectedItems[0] : null;
                actualIndex = _form2.GetSeriesIndex(selectedSeries[0]);
                index1 = selectedSeries[0] == null ? -1 : GetSeriesIndex(selectedSeries[0].Title);
                label1.Text = String.Format("Размерность:\n{0}-{1}", index1 == -1 ? "-" : _form2.GL[index1].Name, index1 == -1 ? "-" : _form2.GL[index1].unit);


            }
            if (Rezim == 2)
            {
                if (lb_ActualGraph.SelectedItems.Count > 2)
                {
                    int _ind = -1;
                    for (int i = 0; i < lb_ActualGraph.Items.Count; i++)
                    {
                        if (lb_ActualGraph.SelectedItems[0] == lb_ActualGraph.Items[i])
                        {
                            _ind = i;
                            break;
                        }
                    }
                    lb_ActualGraph.SetSelected(_ind, false);
                    //lb_ActualGraph.ClearSelected();
                }

                
                
                selectedSeries[0] = lb_ActualGraph.SelectedItems.Count > 0 ? (LineSeries)lb_ActualGraph.SelectedItems[0] : null;
                selectedSeries[1] = lb_ActualGraph.SelectedItems.Count > 1 ? (LineSeries)lb_ActualGraph.SelectedItems[1] : null;
                actualIndex = lb_ActualGraph.SelectedItems.Count > 0 ? _form2.GetSeriesIndex(selectedSeries[0]) : -1;
                index1 = selectedSeries[0] == null ? -1 : GetSeriesIndex(selectedSeries[0].Title);
                index2 = selectedSeries[1] == null ? -1 : GetSeriesIndex(selectedSeries[1].Title);


                if ((index1!=-1 && index2!=-1) &&_form2.GL[index1].unit != _form2.GL[index2].unit)
                {
                    MessageBox.Show("Размерности выбранных графиков не совпадают.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    CountMid.Enabled = false;
                }
                else CountMid.Enabled = true;

                label1.Text = String.Format("Размерность:\n{0}-{1}; {2}-{3}", index1 == -1 ? "-" : _form2.GL[index1].Name, index1 == -1 ? "-" : _form2.GL[index1].unit, index2 == -1 ? "-" : _form2.GL[index2].Name, index2 == -1 ? "-" : _form2.GL[index2].unit);
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                comboBox1.Enabled = false;
                comboBox2.Enabled = false;
                comboBox1.SelectedIndex = -1;
                comboBox2.SelectedIndex = -1;
                startIndexCoord = -1;
                endIndexCoord = -1;
                GetActualData();
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                comboBox1.Enabled = true;
                comboBox2.Enabled = true;
                comboBox1.SelectedIndex = -1;
                comboBox2.SelectedIndex = -1;

                int x1 = -1, x2 = -1;
                x1 = GetAnnIndex(comboBox1);
                x2 = GetAnnIndex(comboBox2);
                startIndexCoord = x1;
                endIndexCoord = x2;
            }
        }

        int GetSeriesIndex(object _ser)
        {
            for (int i = 0; i < _form2.graphic.Count; i++)
            {
                if (_ser.ToString() == _form2.graphic[i].Title)
                    return i;
            }
            return -1;
        }

        int GetAnnIndex(ComboBox cb)
        {
            if (cb.SelectedIndex != -1)
            {
                for (int i = 0; i < _form2.AL.Count; i++)
                {
                    if (_form2.AL[i].AnnText == cb.SelectedItem.ToString())
                        return (int)_form2.AL[i].Index;
                }
            }
            return -1;
        }

        public int startIndexCoord = -1, endIndexCoord = -1, countIndex = -1;
        double midValue = -1;

        public void GetActualData()
        {
            if (selectedSeries != null && actualIndex != -1)
            {
                int index = -1;
                for (int i = 0; i < _form2.m.Axes.Count; i++)
                {
                    //if (_form2.graphic[actualIndex].YAxisKey == _form2.m.Axes[i].Key)
                    if (_form2.graphic[actualIndex].YAxisKey == _form2.m.DefaultYAxis.Key)
                    {
                        index = i;
                        break;
                    }
                }

                for (int i = 0; i < selectedSeries[0].Points.Count; i++)
                {
                    if (selectedSeries[0].GetScreenRectangle().Contains(selectedSeries[0].Transform(selectedSeries[0].Points[i])))
                    {
                        if (startIndexCoord == -1)
                            startIndexCoord = i;
                    }

                    if (startIndexCoord != -1 && selectedSeries[0].GetScreenRectangle().Contains(selectedSeries[0].Transform(selectedSeries[0].Points[i])))
                    {
                        endIndexCoord = i;
                        continue;
                    }
                }

                if (startIndexCoord == -1)
                {
                    DrawMid.Enabled = false;
                    MessageBox.Show("Выбранный график находится вне поля текущего вида. Передвиньте область графиков или выберите другой график, находящийся в поле видимости текущей области.",
                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int _i = GetAnnIndex(comboBox1);
            label7.Text = _i.ToString();
            startIndexCoord = _i;
            if (comboBox2.SelectedIndex != -1)
            {
                if (startIndexCoord > endIndexCoord)
                {
                    MessageBox.Show("Первая точка должна быть расположена левее второй. Выберите другую точку.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    CountMid.Enabled = false;
                }
                else
                    CountMid.Enabled = true;
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            int _i = GetAnnIndex(comboBox2);
            label8.Text = _i.ToString();
            endIndexCoord = _i;
            if (comboBox1.SelectedIndex != -1)
            {
                if (startIndexCoord > endIndexCoord)
                {
                    MessageBox.Show("Вторая точка должна быть расположена правее первой. Выберите другую точку.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    CountMid.Enabled = false;
                }
                else
                    CountMid.Enabled = true;
            }
        }

        private void comboBox1_DropDown(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            for (int i = 0; i < _form2.m.Annotations.Count; i++)
            {
                if (_form2.m.Annotations[i].GetType().Name == "PointAnnotation" && (int)_form2.AL[i].Index != -1)
                {
                    comboBox1.Items.Add(_form2.AL[i].AnnTag);
                    //comboBox2.Items.Add(_form2.AL[i].AnnText);
                    continue;
                }
            }
        }

        private void comboBox2_DropDown(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();
            for (int i = 0; i < _form2.m.Annotations.Count; i++)
            {
                if (_form2.m.Annotations[i].GetType().Name == "PointAnnotation" && (int)_form2.AL[i].Index != -1)
                {
                    //comboBox1.Items.Add(_form2.AL[i].AnnText);
                    comboBox2.Items.Add(_form2.AL[i].AnnTag);
                    continue;
                }
            }
        }

        private void CountMid_Click(object sender, EventArgs e)
        {
            if (actualIndex != -1 && startIndexCoord != -1 && startIndexCoord < endIndexCoord)
            {
                if (radioButton1.Checked)
                {
                    startIndexCoord = -1;
                    endIndexCoord = -1;
                    GetActualData();
                }

                resultSeries = new LineSeries();

                if(Rezim == 1)
                    SetOperation();

                if (Rezim == 2)
                {
                    if (_form2.GL[index1].unit == _form2.GL[index2].unit)
                        SetOperation();
                    else
                        MessageBox.Show("Размерности выбранных графиков не совпадают.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                DrawMid.Enabled = true;
            }            
        }

        private void SetOperation()
        {
            switch (cb_MathOperation.SelectedIndex)
            {
                case 0:
                    Sum();
                    break;
                case 1:
                    Subtraction();
                    break;
                case 2:
                    Multiplication();
                    break;
                case 3:
                    Dividing();
                    break;
                case 4:
                    Pow();
                    break;
                case 5:
                    Sin();
                    break;
                case 6:
                    Cos();
                    break;
                case 7:
                    Tan();
                    break;
                case 8:
                    Abs();
                    break;
            }
        }

        #region Математические операции

        /// <summary>
        /// Сложение
        /// </summary>
        void Sum()
        {
            try
            {
                switch (Rezim)
                {
                    case 1:
                        for (int i = startIndexCoord; i <= endIndexCoord; i++)
                        {
                            resultSeries.Points.Add(new DataPoint(selectedSeries[0].Points[i].X, selectedSeries[0].Points[i].Y + Convert.ToDouble(textBox3.Text)));//Math.Pow(selectedSeries.Points[i].Y - midValue, 2);
                        }
                        break;

                    case 2:
                        for (int i = startIndexCoord; i <= endIndexCoord; i++)
                        {
                            resultSeries.Points.Add(new DataPoint(selectedSeries[0].Points[i].X, selectedSeries[0].Points[i].Y + selectedSeries[1].Points[i].Y));//Math.Pow(selectedSeries.Points[i].Y - midValue, 2);
                        }
                        break;
                }
                label10.Text = "Успешно";
            }
            catch (Exception ex) { throw ex.GetBaseException(); };
        }
        /// <summary>
        /// Вычитание
        /// </summary>
        void Subtraction()
        {
            try
            {
                switch (Rezim)
                {
                    case 1:
                        for (int i = startIndexCoord; i <= endIndexCoord; i++)
                        {
                            resultSeries.Points.Add(new DataPoint(selectedSeries[0].Points[i].X, selectedSeries[0].Points[i].Y - Convert.ToDouble(textBox3.Text)));//Math.Pow(selectedSeries.Points[i].Y - midValue, 2);
                        }
                        break;

                    case 2:
                        for (int i = startIndexCoord; i <= endIndexCoord; i++)
                        {
                            resultSeries.Points.Add(new DataPoint(selectedSeries[0].Points[i].X, selectedSeries[0].Points[i].Y - selectedSeries[1].Points[i].Y));//Math.Pow(selectedSeries.Points[i].Y - midValue, 2);
                        }
                        break;
                }
                label10.Text = "Успешно";
            }
            catch (Exception ex) { throw ex.GetBaseException(); };
        }

        /// <summary>
        /// Умножение
        /// </summary>
        void Multiplication()
        {
            try
            {
                switch (Rezim)
                {
                    case 1:
                        for (int i = startIndexCoord; i <= endIndexCoord; i++)
                        {
                            resultSeries.Points.Add(new DataPoint(selectedSeries[0].Points[i].X, selectedSeries[0].Points[i].Y * Convert.ToDouble(textBox3.Text)));//Math.Pow(selectedSeries.Points[i].Y - midValue, 2);
                        }
                        break;

                    case 2:
                        for (int i = startIndexCoord; i <= endIndexCoord; i++)
                        {
                            resultSeries.Points.Add(new DataPoint(selectedSeries[0].Points[i].X, selectedSeries[0].Points[i].Y * selectedSeries[1].Points[i].Y));//Math.Pow(selectedSeries.Points[i].Y - midValue, 2);
                        }
                        break;
                }
                label10.Text = "Успешно";
            }
            catch (Exception ex) { throw ex.GetBaseException(); };
        }

        /// <summary>
        /// Деление
        /// </summary>
        void Dividing()
        {
            try
            {
                switch (Rezim)
                {
                    case 1:
                        for (int i = startIndexCoord; i <= endIndexCoord; i++)
                        {
                            resultSeries.Points.Add(new DataPoint(selectedSeries[0].Points[i].X, selectedSeries[0].Points[i].Y / Convert.ToDouble(textBox3.Text)));//Math.Pow(selectedSeries.Points[i].Y - midValue, 2);
                        }
                        break;

                    case 2:
                        for (int i = startIndexCoord; i <= endIndexCoord; i++)
                        {
                            resultSeries.Points.Add(new DataPoint(selectedSeries[0].Points[i].X, selectedSeries[0].Points[i].Y / selectedSeries[1].Points[i].Y));//Math.Pow(selectedSeries.Points[i].Y - midValue, 2);
                        }
                        break;
                }
                label10.Text = "Успешно";
            }
            catch (Exception ex) { throw ex.GetBaseException(); };
        }

        /// <summary>
        /// Синус
        /// </summary>
        void Sin()
        {
            try
            {                
                switch (Rezim)
                {
                    case 1:
                        for (int i = startIndexCoord; i <= endIndexCoord; i++)
                        {
                            resultSeries.Points.Add(new DataPoint(selectedSeries[0].Points[i].X, Math.Sin(selectedSeries[0].Points[i].Y * Math.PI / 180)));//Math.Pow(selectedSeries.Points[i].Y - midValue, 2);
                        }
                        break;
                }
                label10.Text = "Успешно";                
            }
            catch (Exception ex) { throw ex.GetBaseException(); };
        }

        /// <summary>
        /// Косинус
        /// </summary>
        void Cos()
        {
            try
            {
                switch (Rezim)
                {
                    case 1:
                        for (int i = startIndexCoord; i <= endIndexCoord; i++)
                        {
                            resultSeries.Points.Add(new DataPoint(selectedSeries[0].Points[i].X, Math.Cos(selectedSeries[0].Points[i].Y * Math.PI / 180)));//Math.Pow(selectedSeries.Points[i].Y - midValue, 2);
                        }
                        break;
                }
                label10.Text = "Успешно";
            }
            catch (Exception ex) { throw ex.GetBaseException(); };
        }

        /// <summary>
        /// Тангенс
        /// </summary>
        void Tan()
        {
            try
            {
                switch (Rezim)
                {
                    case 1:
                        for (int i = startIndexCoord; i <= endIndexCoord; i++)
                        {
                            resultSeries.Points.Add(new DataPoint(selectedSeries[0].Points[i].X, Math.Tan(selectedSeries[0].Points[i].Y * Math.PI / 180)));//Math.Pow(selectedSeries.Points[i].Y - midValue, 2);
                        }
                        break;
                }
                label10.Text = "Успешно";
            }
            catch (Exception ex) { throw ex.GetBaseException(); };
        }

        /// <summary>
        /// Степень
        /// </summary>
        void Pow()
        {
            try
            {
                switch (Rezim)
                {
                    case 1:
                        for (int i = startIndexCoord; i <= endIndexCoord; i++)
                        {
                            resultSeries.Points.Add(new DataPoint(selectedSeries[0].Points[i].X, Math.Pow(selectedSeries[0].Points[i].Y, Convert.ToDouble(textBox3.Text))));//Math.Pow(selectedSeries.Points[i].Y - midValue, 2);
                        }
                        break;
                }
                label10.Text = "Успешно";
            }
            catch (Exception ex) { throw ex.GetBaseException(); };
        }

        /// <summary>
        /// Модуль
        /// </summary>
        void Abs()
        {
            try
            {
                switch (Rezim)
                {
                    case 1:
                        for (int i = startIndexCoord; i <= endIndexCoord; i++)
                        {
                            resultSeries.Points.Add(new DataPoint(selectedSeries[0].Points[i].X, Math.Abs(selectedSeries[0].Points[i].Y)));//Math.Pow(selectedSeries.Points[i].Y - midValue, 2);
                        }
                        break;
                }
                label10.Text = "Успешно";
            }
            catch (Exception ex) { throw ex.GetBaseException(); };
        }
        #endregion



        private void DrawMid_Click(object sender, EventArgs e)
        {
            _form2.GL.Add(new GraphList());

            resultSeries.Title = textBox1.Text == "" ? "newParam" : textBox1.Text;
            resultSeries.StrokeThickness = 1;
            resultSeries.Color = Color.Purple.ToOxyColor();
            resultSeries.LineStyle = LineStyle.Solid;
            resultSeries.Tag = _form2.graphic.Count;
            resultSeries.XAxisKey = selectedSeries[0].XAxisKey;
            resultSeries.YAxisKey = selectedSeries[0].YAxisKey;
            

            //_form2.graphic.Add(f);
            _form2.graphic.Add(resultSeries);
            _form2.m.Series.Add(_form2.graphic[_form2.graphic.Count - 1]);
            _form2.checkedListBox1.Items.Add(resultSeries.Title);
            _form2.checkedListBox1.SetItemChecked(_form2.graphic.Count - 1, true);
            _form2.plot1.InvalidatePlot(true);

            textBox3.Text = "";
        }


        int Rezim = -1;
        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            Rezim = 1;
            textBox3.Enabled = true;
            lb_ActualGraph.SelectionMode = System.Windows.Forms.SelectionMode.One;

            cb_MathOperation.Items.Clear();
            cb_MathOperation.Items.AddRange(operations1);
        }
        

        string[] operations2 = new string[4] { "Сложение(+)","Вычитание(-)","Умножение(*)","Деление(/)" };
        string[] operations1 = new string[9] { "Сложение(+)", "Вычитание(-)", "Умножение(*)", "Деление(/)", "Степень(^)", "Sin", "Cos", "Tan", "Модуль(abs)" };

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (lb_ActualGraph.Items.Count > 1)
            {
                Rezim = 2;
                textBox3.Enabled = false;
                textBox3.Text = "";
                lb_ActualGraph.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;

                cb_MathOperation.Items.Clear();
                cb_MathOperation.Items.AddRange(operations2);
            }
            else
                radioButton4.Checked = true;
        }

        private void cb_MathOperation_SelectedIndexChanged(object sender, EventArgs e)
        {


            switch (cb_MathOperation.SelectedIndex)
            {
                case 0://Сложение
                    textBox3.Enabled = true;
                    CountMid.Enabled = true;
                    break;
                case 1://Вычитание
                    textBox3.Enabled = true;
                    CountMid.Enabled = true;
                    break;
                case 2://Умножение
                    textBox3.Enabled = true;
                    CountMid.Enabled = true;
                    break;
                case 3://Деление
                    textBox3.Enabled = true;
                    CountMid.Enabled = true;
                    break;
                case 4://Степень
                    textBox3.Enabled = true;
                    CountMid.Enabled = true;
                    break;
                case 5://Sin
                    textBox3.Enabled = false;
                    textBox3.Text = "";
                    if (_form2.GL[index1].unit != "⁰" && _form2.GL[index1].unit != "рад")
                    {
                        MessageBox.Show("Размерность графика не подходит для данного вычисления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        CountMid.Enabled = false;
                    }
                    break;
                case 6://Cos
                    textBox3.Enabled = false;
                    textBox3.Text = "";
                    if (_form2.GL[index1].unit != "⁰" && _form2.GL[index1].unit != "рад")
                    {
                        MessageBox.Show("Размерность графика не подходит для данного вычисления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        CountMid.Enabled = false;
                    }
                    break;
                case 7://Tan
                    textBox3.Enabled = false;
                    textBox3.Text = "";
                    if (_form2.GL[index1].unit != "⁰" && _form2.GL[index1].unit != "рад")
                    {
                        MessageBox.Show("Размерность графика не подходит для данного вычисления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        CountMid.Enabled = false;
                    }
                    break;
                case 8://Модуль
                    textBox3.Enabled = false;
                    CountMid.Enabled = true;
                    textBox3.Text = "";
                    break;
            }
        }
    }
}
