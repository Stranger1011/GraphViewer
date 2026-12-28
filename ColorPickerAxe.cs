using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OxyPlot;
using OxyPlot.WindowsForms;
using OxyPlot.Series;

namespace Gyro2
{
    public partial class ColorPickerAxe : Form
    {
        Form2 _form2 = null;

        public ColorPickerAxe()
        {
            InitializeComponent();
        }

        public ColorPickerAxe(Form2 _f)
        {
            InitializeComponent();
            _form2 = _f;
        }

        private void ColorButton_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = ColorButton.BackColor;
            if (colorDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ColorButton.BackColor = colorDialog1.Color;
            }
        }

        private void ColorPickerAxe_Load(object sender, EventArgs e)
        {
            if (AxeList.Items.Count > 0)
                AxeList.SelectedIndex = 0;
        }

        private void SetButton_Click(object sender, EventArgs e)
        {
            try
            {
                string _lastName = _form2.graphic[AxeList.SelectedIndex].Title;
                int startInd = -1;
                
                _form2.graphic[AxeList.SelectedIndex].Title = GraphName.Text;

                _form2.checkedListBox1.Items[AxeList.SelectedIndex] = GraphName.Text;

                if (Properties.Settings.Default.AxeTitle == 1 && _form2.m.Series[AxeList.SelectedIndex].IsVisible)
                { _form2.m.DefaultYAxis.Title = _form2.m.DefaultYAxis.Title.Replace(_lastName, GraphName.Text); }
                
                /*CheckState ch = _form2.checkedListBox1.GetItemCheckState(AxeList.SelectedIndex);
                _form2.checkedListBox1.Items.RemoveAt(AxeList.SelectedIndex);
                _form2.checkedListBox1.Items.Insert(AxeList.SelectedIndex, GraphName.Text);
                _form2.checkedListBox1.SetItemCheckState(AxeList.SelectedIndex, ch);*/

                _form2.graphic[AxeList.SelectedIndex].Color = ColorButton.BackColor.ToOxyColor();

                switch (LineTypeBox.SelectedIndex)
                {
                    case 0:
                        _form2.graphic[AxeList.SelectedIndex].LineStyle = LineStyle.Solid;
                        break;
                    case 1:
                        _form2.graphic[AxeList.SelectedIndex].LineStyle = LineStyle.Dash;
                        break;
                    case 2:
                        _form2.graphic[AxeList.SelectedIndex].LineStyle = LineStyle.Dot;
                        break;
                    case 3:
                        _form2.graphic[AxeList.SelectedIndex].LineStyle = LineStyle.DashDot;
                        break;
                }

                _form2.graphic[AxeList.SelectedIndex].StrokeThickness = Convert.ToDouble(WidthBox.Text);

                /*for(int i =0; i< _form2.m.Axes.Count; i++)
                    if(_form2.m.Axes[i].Key == XAxisKeyBox.Text)
                        switch (_form2.m.Axes[i].GetType().Name)
                        {
                            case "DateTimeAxis":
                                for (int k = 0; k < _form2.graphic[AxeList.SelectedIndex].Points.Count; k++)
                                    _form2.graphic[AxeList.SelectedIndex].Points[k] = new DataPoint(_form2.GL[AxeList.SelectedIndex].DTList[k] + _form2.GL[AxeList.SelectedIndex].startTime, _form2.GL[AxeList.SelectedIndex].DList[k]);
                                break;
                        }*/

                string _lastAxe = _form2.graphic[AxeList.SelectedIndex].YAxisKey;

                if (XAxisKeyBox.Text != _form2.graphic[AxeList.SelectedIndex].XAxisKey ||
                    YAxisKeyBox.Text != _form2.graphic[AxeList.SelectedIndex].YAxisKey)
                {
                    foreach (var t in _form2.AL.Where(q => q.GraphName == AxeList.SelectedItem.ToString()))
                    {
                        _form2.m.Annotations[t.ID].XAxisKey = XAxisKeyBox.Text;
                        _form2.m.Annotations[t.ID].YAxisKey = YAxisKeyBox.Text;
                    }
                }

                _form2.graphic[AxeList.SelectedIndex].XAxisKey = XAxisKeyBox.Text;
                _form2.graphic[AxeList.SelectedIndex].YAxisKey = YAxisKeyBox.Text;

                if (Properties.Settings.Default.AxeTitle == 1)
                {
                    if (_form2.graphic[AxeList.SelectedIndex].YAxisKey != _lastAxe && _form2.graphic[AxeList.SelectedIndex].IsVisible)
                    {
                        _form2.RemoveGraphTitle(_lastAxe, AxeList.SelectedIndex);
                        _form2.graphic[AxeList.SelectedIndex].YAxisKey = YAxisKeyBox.Text;
                        _form2.AddGraphTitle(AxeList.SelectedIndex, YAxisKeyBox.Text);
                        //_form2.GetAxis(YAxisKeyBox.Text).Title = _form2.GetAxis(YAxisKeyBox.Text).Title.Replace(_lastName, GraphName.Text);
                    }
                }

                _form2.GL[AxeList.SelectedIndex].unit = UnitBox.SelectedItem.ToString();

                int x = AxeList.SelectedIndex;

                //_form2.plot1.Refresh();

                AxeList.Items.Clear();
                AxeList.Items.AddRange(_form2.m.Series.Select(q => q.Title).ToArray());
                
                XAxisKeyBox.Items.Clear();
                YAxisKeyBox.Items.Clear();
                for (int i = 0; i < _form2.m.Axes.Count; i++)
                {
                    if (_form2.m.Axes[i].IsHorizontal())
                        XAxisKeyBox.Items.Add(_form2.m.Axes[i].Key);
                    else
                        YAxisKeyBox.Items.Add(_form2.m.Axes[i].Key);
                }

                AxeList.SelectedIndex = x;

                _form2.plot1.InvalidatePlot(true);
            }
            catch (Exception ex) { MessageBox.Show("Заполните все поля", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning); _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }



        private void AxeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (AxeList.SelectedIndex != -1)
                    SetButton.Enabled = true;
                else
                    SetButton.Enabled = false;

                GraphName.Text = _form2.graphic[AxeList.SelectedIndex].Title;

                ColorButton.BackColor = _form2.graphic[AxeList.SelectedIndex].ActualColor.ToColor();


                switch (_form2.graphic[AxeList.SelectedIndex].LineStyle)
                {
                    case LineStyle.Solid:
                        LineTypeBox.SelectedIndex = 0;
                        break;
                    case LineStyle.Dash:
                        LineTypeBox.SelectedIndex = 1;
                        break;
                    case LineStyle.Dot:
                        LineTypeBox.SelectedIndex = 2;
                        break;
                    case LineStyle.DashDot:
                        LineTypeBox.SelectedIndex = 3;
                        break;
                }

                WidthBox.Text = _form2.graphic[AxeList.SelectedIndex].StrokeThickness.ToString();

                /*XAxisKeyBox.Items.Clear();
                YAxisKeyBox.Items.Clear();
                for (int i = 0; i < _form2.m.Axes.Count; i++)
                {
                    {
                        if (_form2.m.Axes[i].IsHorizontal())
                        {
                            if (_form2.m.Axes[i].GetType().Name == _form2.graphic[AxeList.SelectedIndex].XAxis.GetType().Name)
                                XAxisKeyBox.Items.Add(_form2.m.Axes[i].Title);
                        }
                        else
                            YAxisKeyBox.Items.Add(_form2.m.Axes[i].Title);
                    }
                }*/

                XAxisKeyBox.SelectedItem = _form2.graphic[AxeList.SelectedIndex].XAxisKey;
                YAxisKeyBox.SelectedItem = _form2.graphic[AxeList.SelectedIndex].YAxisKey;
                UnitBox.Text = _form2.GL[AxeList.SelectedIndex].unit;
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }


    }
}
