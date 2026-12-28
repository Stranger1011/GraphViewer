using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Gyro2
{
    public partial class cData : Form
    {
        Form2 _form2 = null;

        string[] speedParam = new string[4] { "Метр в секунду", "Километр в час", "Узлы", "Миль в час" },
            tempParam = new string[3]{"Градусы Цельсия","Градусы Фаренгейта","Градусы Кельвина"},
            distParam = new string[3] { "Метр", "Километр", "Морская миля" },
            angleParam = new string[2] { "Градус", "Радиан" },
            specParam = new string[2] {"Широта", "Долгота"};


        public cData()
        {
            InitializeComponent();
        }

        public cData(Form2 f)
        {
            InitializeComponent();
            _form2 = f;
        }

        private void GraphBox_DropDown(object sender, EventArgs e)
        {
            
        }

        private void bConvert_Click(object sender, EventArgs e)
        {
            int index = GraphBox.SelectedIndex;

            switch (toBox.SelectedItem.ToString())
            {
                case "м/с":
                    //м/с -> км/ч
                    for (int i = 0; i < _form2.graphic[index].Points.Count; i++)
                    {
                        double y = ConvertingValues.fromKMH_toMS(_form2.graphic[index].Points[i].Y);//ConvertingValues.ConvertSpeed(fromBox, toBox, _form2.graphic[index].Points[i].Y);
                        _form2.graphic[index].Points[i] = new OxyPlot.DataPoint(_form2.graphic[index].Points[i].X, y);
                        //_form2.GL[index].DList[i] = y;
                        if(i == _form2.graphic[index].Points.Count - 1) _form2.GL[index].Last = y;
                        progressBar.Value = (int)(((double)i / (double)_form2.graphic[index].Points.Count) * 100);
                    }
                    _form2.GL[index].unit = "м/с";
                    lStatus.Text = "Готово";
                    break;
                case "км/ч":
                     for (int i = 0; i < _form2.graphic[index].Points.Count; i++)
                    {
                        double y = ConvertingValues.fromMS_toKMH(_form2.graphic[index].Points[i].Y);//ConvertingValues.ConvertSpeed(fromBox, toBox, _form2.graphic[index].Points[i].Y);
                        _form2.graphic[index].Points[i] = new OxyPlot.DataPoint(_form2.graphic[index].Points[i].X, y);
                        //_form2.GL[index].DList[i] = y;
                        if(i == _form2.graphic[index].Points.Count - 1) _form2.GL[index].Last = y;
                        progressBar.Value = (int)(((double)i / (double)_form2.graphic[index].Points.Count) * 100);
                    }
                     _form2.GL[index].unit = "км/ч";
                    lStatus.Text = "Готово";
                    break;
                case "м":
                    for (int i = 0; i < _form2.graphic[index].Points.Count; i++)
                    {
                        double y = ConvertingValues.fromKM_toM(_form2.graphic[index].Points[i].Y);//ConvertingValues.ConvertSpeed(fromBox, toBox, _form2.graphic[index].Points[i].Y);
                        _form2.graphic[index].Points[i] = new OxyPlot.DataPoint(_form2.graphic[index].Points[i].X, y);
                        //_form2.GL[index].DList[i] = y;
                        if(i == _form2.graphic[index].Points.Count - 1) _form2.GL[index].Last = y;
                        progressBar.Value = (int)(((double)i / (double)_form2.graphic[index].Points.Count) * 100);
                    }
                     _form2.GL[index].unit = "м";
                    lStatus.Text = "Готово";
                    break;
                case "км":
                    for (int i = 0; i < _form2.graphic[index].Points.Count; i++)
                    {
                        double y = ConvertingValues.fromM_toKM(_form2.graphic[index].Points[i].Y);//ConvertingValues.ConvertSpeed(fromBox, toBox, _form2.graphic[index].Points[i].Y);
                        _form2.graphic[index].Points[i] = new OxyPlot.DataPoint(_form2.graphic[index].Points[i].X, y);
                        //_form2.GL[index].DList[i] = y;
                        if(i == _form2.graphic[index].Points.Count - 1) _form2.GL[index].Last = y;
                        progressBar.Value = (int)(((double)i / (double)_form2.graphic[index].Points.Count) * 100);
                    }
                     _form2.GL[index].unit = "км";
                    lStatus.Text = "Готово";
                    break;
                case "⁰":
                    switch (_form2.GL[GraphBox.SelectedIndex].unit)
                    {
                        case "рад":
                            for (int i = 0; i < _form2.graphic[index].Points.Count; i++)
                            {
                                double y = ConvertingValues.fromRad_toGr(_form2.graphic[index].Points[i].Y);//ConvertingValues.ConvertSpeed(fromBox, toBox, _form2.graphic[index].Points[i].Y);
                                _form2.graphic[index].Points[i] = new OxyPlot.DataPoint(_form2.graphic[index].Points[i].X, y);
                               // _form2.GL[index].DList[i] = y;
                                if(i == _form2.graphic[index].Points.Count - 1) _form2.GL[index].Last = y;
                                progressBar.Value = (int)(((double)i / (double)_form2.graphic[index].Points.Count) * 100);
                            }
                            _form2.GL[index].unit = "⁰";
                            lStatus.Text = "Готово";
                            break;
                    }

                   /* toBox.Items.Add(_form2.Units["км"]);
                    toBox.Items.Add(_form2.Units["м"]);*/
                    break;
                case "рад":
                    for (int i = 0; i < _form2.graphic[index].Points.Count; i++)
                    {
                        double y = ConvertingValues.fromGr_toRad(_form2.graphic[index].Points[i].Y);//ConvertingValues.ConvertSpeed(fromBox, toBox, _form2.graphic[index].Points[i].Y);
                        _form2.graphic[index].Points[i] = new OxyPlot.DataPoint(_form2.graphic[index].Points[i].X, y);
                        //_form2.GL[index].DList[i] = y;
                        if(i == _form2.graphic[index].Points.Count - 1) _form2.GL[index].Last = y;
                        progressBar.Value = (int)(((double)i / (double)_form2.graphic[index].Points.Count) * 100);
                    }
                     _form2.GL[index].unit = "рад";
                    lStatus.Text = "Готово";
                    break;
                    /////////////////////Добавить

                case "рад/с":
                    for (int i = 0; i < _form2.graphic[index].Points.Count; i++)
                    {
                        double y = ConvertingValues.fromGrS_toRad(_form2.graphic[index].Points[i].Y);//ConvertingValues.ConvertSpeed(fromBox, toBox, _form2.graphic[index].Points[i].Y);
                        _form2.graphic[index].Points[i] = new OxyPlot.DataPoint(_form2.graphic[index].Points[i].X, y);
                        //_form2.GL[index].DList[i] = y;
                        if(i == _form2.graphic[index].Points.Count - 1) _form2.GL[index].Last = y;
                        progressBar.Value = (int)(((double)i / (double)_form2.graphic[index].Points.Count) * 100);
                    }
                    _form2.GL[index].unit = "рад/с";
                    lStatus.Text = "Готово";
                    break;
                case "⁰/с":
                    for (int i = 0; i < _form2.graphic[index].Points.Count; i++)
                    {
                        double y = ConvertingValues.fromRadS_toGrs(_form2.graphic[index].Points[i].Y);//ConvertingValues.ConvertSpeed(fromBox, toBox, _form2.graphic[index].Points[i].Y);
                        _form2.graphic[index].Points[i] = new OxyPlot.DataPoint(_form2.graphic[index].Points[i].X, y);
                       // _form2.GL[index].DList[i] = y;
                        if(i == _form2.graphic[index].Points.Count - 1) _form2.GL[index].Last = y;
                        progressBar.Value = (int)(((double)i / (double)_form2.graphic[index].Points.Count) * 100);
                    }
                    _form2.GL[index].unit = "⁰/с";
                    lStatus.Text = "Готово";
                    break;
            }

            #region
            /*int index = GraphBox.SelectedIndex;

            switch (TypeBox.SelectedItem.ToString())
            {
                case "Скорость":
                    lStatus.Text = "Конвертация";
                    for (int i = 0; i < _form2.graphic[index].Points.Count; i++)
                    {
                        double y = ConvertingValues.ConvertSpeed(fromBox, toBox, _form2.graphic[index].Points[i].Y);
                        _form2.graphic[index].Points[i] = new OxyPlot.DataPoint(_form2.graphic[index].Points[i].X, y);
                        _form2.GL[index].DList[i] = y;
                        if(i == _form2.graphic[index].Points.Count - 1) _form2.GL[index].Last = y;
                        progressBar.Value = (int)(((double)i / (double)_form2.graphic[index].Points.Count) * 100);
                    }
                    lStatus.Text = "Готово";
                    //ConvertingValues.FullComboBox(fromBox, speedParam);
                    break;
                case "Температура":
                    lStatus.Text = "Конвертация";
                    for (int i = 0; i < _form2.graphic[index].Points.Count; i++)
                    {
                        double y = ConvertingValues.ConvertTemp(fromBox, toBox, _form2.graphic[index].Points[i].Y);
                        _form2.graphic[index].Points[i] = new OxyPlot.DataPoint(_form2.graphic[index].Points[i].X, y);
                        _form2.GL[index].DList[i] = y;
                        if (i == _form2.graphic[index].Points.Count - 1) _form2.GL[index].Last = y;
                        progressBar.Value = (int)(((double)i / (double)_form2.graphic[index].Points.Count) * 100);
                    }
                    lStatus.Text = "Готово";
                    break;
                case "Расстояние":
                    lStatus.Text = "Конвертация";
                    for (int i = 0; i < _form2.graphic[index].Points.Count; i++)
                    {
                        double y = ConvertingValues.ConvertDist(fromBox, toBox, _form2.graphic[index].Points[i].Y);
                        _form2.graphic[index].Points[i] = new OxyPlot.DataPoint(_form2.graphic[index].Points[i].X, y);
                        _form2.GL[index].DList[i] = y;
                        if (i == _form2.graphic[index].Points.Count - 1) _form2.GL[index].Last = y;
                        progressBar.Value = (int)(((double)i / (double)_form2.graphic[index].Points.Count) * 100);
                    }
                    lStatus.Text = "Готово";
                    break;
                case "Угол":
                    lStatus.Text = "Конвертация";
                    for (int i = 0; i < _form2.graphic[index].Points.Count; i++)
                    {
                        double y = ConvertingValues.ConvertAngle(fromBox, toBox, _form2.graphic[index].Points[i].Y);
                        _form2.graphic[index].Points[i] = new OxyPlot.DataPoint(_form2.graphic[index].Points[i].X, y);
                        _form2.GL[index].DList[i] = y;
                        if (i == _form2.graphic[index].Points.Count - 1) _form2.GL[index].Last = y;
                        progressBar.Value = (int)(((double)i / (double)_form2.graphic[index].Points.Count) * 100);
                    }
                    lStatus.Text = "Готово";
                    break;
            }
            */
            
            #endregion



            //MessageBox.Show("Готово");
            _form2.m.InvalidatePlot(true);
        }

        void ConvertData()
        {

        }

        private void GraphBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            label2.Text = "Единица измерения: " + _form2.GL[GraphBox.SelectedIndex].unit;

            toBox.Items.Clear();

            switch (_form2.GL[GraphBox.SelectedIndex].unit)
            {
                case "м/с":
                    toBox.Items.Add(_form2.Units["км/ч"]);
                    break;
                case "км/ч":
                    toBox.Items.Add(_form2.Units["м/с"]);
                    break;
                case "м":
                    toBox.Items.Add(_form2.Units["км"]);
                    break;
                case "км":
                    toBox.Items.Add(_form2.Units["м"]);
                    break;
                case "⁰":
                    toBox.Items.Add(_form2.Units["км"]);
                    toBox.Items.Add(_form2.Units["м"]);
                    toBox.Items.Add(_form2.Units["рад"]);
                    break;
                case "рад":
                    toBox.Items.Add(_form2.Units["⁰"]);
                    break;
                case "рад/с":
                    toBox.Items.Add(_form2.Units["⁰/с"]);
                    break;
                case "⁰/с":
                    toBox.Items.Add(_form2.Units["рад/с"]);
                    break;
            }

           /* toBox.DataSource = new BindingSource(_form2.Units, null);
            toBox.DisplayMember = "Key";
            toBox.ValueMember = "Value";*/

        }
    }
}
