using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OxyPlot.Annotations;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.WindowsForms;

namespace Gyro2
{
    public partial class MiddleValue : Form
    {
        Form2 _form2 = null;
        public double MidResult = -1;
        LineSeries selectedSeries = null; int actualIndex = -1;

        public MiddleValue()
        {
            InitializeComponent();
        }

        public MiddleValue(Form2 _f)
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

        private void button1_Click(object sender, EventArgs e)
        {
            if (actualIndex != -1 && startIndexCoord != -1 && startIndexCoord < endIndexCoord)
            {
                if (radioButton1.Checked)
                {
                    startIndexCoord = -1;
                    endIndexCoord = -1;
                    GetActualData();
                }

                GetMidValue(startIndexCoord, endIndexCoord);
                DrawMid.Enabled = true;
            }            
        }

        public int startIndexCoord = -1, endIndexCoord = -1;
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
                    DrawMid.Enabled = false;
                    MessageBox.Show("Выбранный график находится вне поля текущего вида. Передвиньте область графиков или выберите другой график, находящийся в поле видимости текущей области.",
                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        void GetMidValue(int startIndex, int endIndex)
        {
            midValue = 0;
            for (int i = startIndex; i < endIndex; i++)
            {
                midValue += selectedSeries.Points[i].Y;
            }
            midValue = midValue / (endIndex - startIndex);
            textBox3.Text = midValue.ToString();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (textBox3.Text == "")
                DrawMid.Enabled = false;
            else
                DrawMid.Enabled = true;
        }

        private void DrawMid_Click(object sender, EventArgs e)
        {
            _form2.GL.Add(new GraphList());
            LineSeries f = new LineSeries()
            {
                Title = "mid_" + selectedSeries.Title,
                StrokeThickness = 1,
                Color = Color.Purple.ToOxyColor(),
                LineStyle = LineStyle.Solid,
                Tag = _form2.graphic.Count,
                XAxisKey = selectedSeries.XAxisKey,
                YAxisKey = selectedSeries.YAxisKey
            };

            _form2.graphic.Add(f);
            

            _form2.m.Series.Add(_form2.graphic[_form2.graphic.Count - 1]);
            _form2.checkedListBox1.Items.Add(f.Title);
            

            for (int i = startIndexCoord; i < endIndexCoord; i++)
            {
                _form2.graphic[_form2.graphic.Count - 1].Points.Add(new DataPoint(selectedSeries.Points[i].X, midValue));
                //     _form2.GL[_form2.graphic.Count - 1].DTList.Add(_form2.graphic[index].Points[i].X);
                //     _form2.GL[_form2.graphic.Count - 1].DList.Add(midValue);
            }
            _form2.checkedListBox1.SetItemChecked(_form2.graphic.Count - 1, true);
            _form2.plot1.InvalidatePlot(true);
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
