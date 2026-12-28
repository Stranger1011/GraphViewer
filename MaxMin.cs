using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.WindowsForms;
using OxyPlot.Annotations;

namespace Gyro2
{
    public partial class MaxMin : Form
    {
        Form2 _form2;
        public int startIndexCoord = -1, endIndexCoord = -1;
        LineSeries selectedSeries = null; int actualIndex = -1;

        public MaxMin()
        {
            InitializeComponent();
        }

        public MaxMin(Form2 _f)
        {
            InitializeComponent();
            _form2 = _f;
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

        /// <summary>
        /// Получение координат трех точек по 2 маркерам
        /// </summary>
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

                    /* if (_form2.graphic[GraphBox.SelectedIndex].YAxisKey == _form2.m.Axes[i].Key)
                     {
                         index = i;
                         break;
                     }*/
                }
                for (int i = 0; i < selectedSeries.Points.Count; i++)
                {
                    if (selectedSeries.GetScreenRectangle().Contains(selectedSeries.Transform(selectedSeries.Points[i])))
                    {
                        if (startIndexCoord == -1)
                            startIndexCoord = i;
                    }

                    if (startIndexCoord != -1 && selectedSeries.GetScreenRectangle().Contains(selectedSeries.Transform(selectedSeries.Points[i])))
                    {
                        endIndexCoord = i;
                        continue;
                    }
                }

                if (startIndexCoord == -1)
                {
                    bSetMax.Enabled = false;
                    bSetMin.Enabled = false;

                    MessageBox.Show("Выбранный график находится вне поля текущего вида. Передвиньте область графиков или выберите другой график, находящийся в поле видимости текущей области.",
                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }


                /*
                LineSeries ls = _form2.graphic[actualIndex];
                for (int i = 0; i < ls.Points.Count; i++)
                {
                    if (ls.GetScreenRectangle().Contains(ls.Transform(ls.Points[i])))
                    {
                        if (startIndexCoord == -1)
                            startIndexCoord = i;
                    }

                    if (startIndexCoord != -1 && ls.GetScreenRectangle().Contains(ls.Transform(ls.Points[i])))
                    {
                        endIndexCoord = i;
                        continue;
                    }
                }*/
            }
        }

        double[] coordsMinMax = new double[4];
        int iMax = 0, iMin = 0;

        private void bGetMinMax_Click(object sender, EventArgs e)
        {
            //double[] data = new double[endIndexCoord - startIndexCoord];
           // if (GraphBox.SelectedIndex != -1)
            if(actualIndex != -1 && startIndexCoord != -1 && startIndexCoord<endIndexCoord)
            {
                if (radioButton1.Checked)
                {
                    startIndexCoord = -1;
                    endIndexCoord = -1;
                    GetActualData();
                }

                var allY = selectedSeries.Points.Skip(startIndexCoord).Take(endIndexCoord - startIndexCoord).ToArray();// (q => q.X);
                var yMax = allY.Select(q => q.Y).Max();
                var yMin = allY.Select(q => q.Y).Min();
                var xMax = allY.Where(q1 => q1.Y == yMax).Select(q => q.X);
                var xMin = allY.Where(q1 => q1.Y == yMin).Select(q => q.X);                
               
                coordsMinMax[0] = yMax;//Ymax
                coordsMinMax[1] = yMin;//Ymin
                coordsMinMax[2] = xMax.Min();//Xmax
                coordsMinMax[3] = xMin.Min();//Xmin

                //Для поиска индекса в массиве
                iMax = selectedSeries.Points.IndexOf(new DataPoint(coordsMinMax[2], coordsMinMax[0]));
                iMin = selectedSeries.Points.IndexOf(new DataPoint(coordsMinMax[3], coordsMinMax[1]));

                tbResultMax.Text = yMax.ToString();
                tbResultMin.Text = yMin.ToString();
                bSetMax.Enabled = true;
                bSetMin.Enabled = true;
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
                    bGetMinMax.Enabled = false;    
                }
                else
                    bGetMinMax.Enabled = true;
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
                    bGetMinMax.Enabled = false;
                }
                else
                    bGetMinMax.Enabled = true;
            }

            
        }

        private void bSetMax_Click(object sender, EventArgs e)
        {
            PointAnnotation x = new PointAnnotation()
            {
                Text = "Максимум" + _form2.m.Annotations.Count,
                Tag = "Максимум" + _form2.m.Annotations.Count,
                Fill = Color.Red.ToOxyColor(),
                TextColor = Color.Black.ToOxyColor(),
                Shape = MarkerType.Square,
                Size = 4,
                X = coordsMinMax[2],
                Y = coordsMinMax[0],
                XAxisKey = _form2.CurrentAxisX_key,
                YAxisKey = _form2.CurrentAxisY_key
            };

            _form2.AL.Add(new AnnList());
            _form2.AL[_form2.m.Annotations.Count].AnnText = x.Text;
            _form2.AL[_form2.m.Annotations.Count].AnnTag = x.Tag.ToString();
            _form2.AL[_form2.m.Annotations.Count].AnnX = x.X;
            _form2.AL[_form2.m.Annotations.Count].AnnY = x.Y;
            _form2.AL[_form2.m.Annotations.Count].AnnType = x.GetType().Name;
            _form2.AL[_form2.m.Annotations.Count].Index = iMax;
                _form2.AL[_form2.m.Annotations.Count].ID = _form2.m.Annotations.Count;
            _form2.AL[_form2.m.Annotations.Count].GraphName = selectedSeries.Title;
            _form2.AL[_form2.m.Annotations.Count].StrokeColor = x.Fill;
            _form2.AL[_form2.m.Annotations.Count].TextColor = x.TextColor;

            x.MouseDown += (s, ex) =>
            {
                PointAnnotation w = (PointAnnotation)s;
                if (ex.IsControlDown && ex.IsAltDown)
                {
                    w.X = _form2.plotPosX3;
                    w.Y = _form2.plotPosY3;
                    for (int i = 0; i < _form2.AL.Count; i++)
                    {
                        if (_form2.AL[i].AnnText == w.Text)
                        {
                            _form2.AL[i].AnnX = w.X;
                            _form2.AL[i].AnnY = w.Y;

                            if (_form2.GetP != null)
                                _form2.GetP.UpdateGrid();
                        }
                    }
                    _form2.m.InvalidatePlot(true);
                }
            };


            _form2.m.Annotations.Add(x);
            _form2.m.InvalidatePlot(true);

            if (_form2.GetP != null && !_form2.GetP.IsDisposed)
                _form2.GetP.UpdateGrid();
        }

        private void bSetMin_Click(object sender, EventArgs e)
        {
            PointAnnotation x = new PointAnnotation()
            {
                Text = "Минимум" + _form2.m.Annotations.Count,
                Tag = "Минимум" + _form2.m.Annotations.Count,
                Fill = Color.Blue.ToOxyColor(),
                TextColor = Color.Black.ToOxyColor(),
                Shape = MarkerType.Triangle,
                Size = 4,
                X = coordsMinMax[3],
                Y = coordsMinMax[1],
                XAxisKey = _form2.CurrentAxisX_key,
                YAxisKey = _form2.CurrentAxisY_key
            };

            _form2.AL.Add(new AnnList());
            _form2.AL[_form2.m.Annotations.Count].AnnText = x.Text;
            _form2.AL[_form2.m.Annotations.Count].AnnTag = x.Tag.ToString();
            _form2.AL[_form2.m.Annotations.Count].AnnX = x.X;
            _form2.AL[_form2.m.Annotations.Count].AnnY = x.Y;
            _form2.AL[_form2.m.Annotations.Count].AnnType = x.GetType().Name;
            _form2.AL[_form2.m.Annotations.Count].Index = iMin;
                _form2.AL[_form2.m.Annotations.Count].ID = _form2.m.Annotations.Count;

            _form2.AL[_form2.m.Annotations.Count].GraphName = selectedSeries.Title;
            _form2.AL[_form2.m.Annotations.Count].StrokeColor = x.Fill;
            _form2.AL[_form2.m.Annotations.Count].TextColor = x.TextColor;

            x.MouseDown += (s, ex) =>
            {
                PointAnnotation w = (PointAnnotation)s;
                if (ex.IsControlDown && ex.IsAltDown)
                {
                    w.X = _form2.plotPosX3;
                    w.Y = _form2.plotPosY3;
                    for (int i = 0; i < _form2.AL.Count; i++)
                    {
                        if (_form2.AL[i].AnnText == w.Text)
                        {
                            _form2.AL[i].AnnX = w.X;
                            _form2.AL[i].AnnY = w.Y;

                            if (_form2.GetP != null)
                                _form2.GetP.UpdateGrid();
                        }
                    }
                    _form2.m.InvalidatePlot(true);
                }
            };


            _form2.m.Annotations.Add(x);
            _form2.m.InvalidatePlot(true);

            if (_form2.GetP != null && !_form2.GetP.IsDisposed)
                _form2.GetP.UpdateGrid();
        }

        private void lb_ActualGraph_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedSeries = (LineSeries)lb_ActualGraph.SelectedItem;
            actualIndex = _form2.GetSeriesIndex(selectedSeries);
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
    }
}
