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
using OxyPlot.Annotations;
using OxyPlot.Axes;

namespace Gyro2
{
    /// <summary>
    /// Тип оси "Дата" временно убран. Необходимо исправить баги
    /// </summary>


    public partial class AxisPicker : Form
    {
        Form2 _form2 = null;

        public AxisPicker()
        {
            InitializeComponent();
        }

        public AxisPicker(Form2 _f2)
        {
            InitializeComponent();
            _form2 = _f2;
        }
        private void ColorButton_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = Color.Black;

            if (colorDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ColorButton.BackColor = colorDialog1.Color;
            }
        }

        bool isNewAxe = false;
        private void EditAxisButton_Click(object sender, EventArgs e)
        {
            try
            {
                LinearAxis x = null;

                ToolStripMenuItem tsmi = (ToolStripMenuItem)sender;
                if (tsmi.Name == "EditAxisButton")
                {
                    if(cbAxisType.SelectedIndex == 1)
                        x = (DateTimeAxis)(_form2.m.Axes[AxisList.SelectedIndex]);
                    else
                        x = (LinearAxis)(_form2.m.Axes[AxisList.SelectedIndex]);
                    isNewAxe = false;
                }
                if (tsmi.Name == "newAxisButton")
                {
                    if (cbAxisType.SelectedIndex == 1)
                        x = new DateTimeAxis();
                    else
                        x = new LinearAxis();
                    isNewAxe = true;
                }

                bool isExistAxe = _form2.CheckNameAxis(AxisKey.Text, isNewAxe);

                if ((!isExistAxe && !isNewAxe) || (!isExistAxe && isNewAxe) || (isExistAxe && !isNewAxe))
                {
                    x.Title = AxisName.Text;

                    x.FontSize = Convert.ToDouble(AxeSizeBox.Text);
                    x.TitleFontSize = Convert.ToDouble(TitleSizeBox.Text);

                    switch (TypeLineAxe.SelectedIndex)
                    {
                        case 0:
                            x.AxislineStyle = LineStyle.Solid;
                            break;
                        case 1:
                            x.AxislineStyle = LineStyle.Dash;
                            break;
                        case 2:
                            x.AxislineStyle = LineStyle.Dot;
                            break;
                        case 3:
                            x.AxislineStyle = LineStyle.DashDot;
                            break;
                    }

                    switch (PositionAxe.SelectedIndex)
                    {
                        case 0:
                            x.Position = AxisPosition.Bottom;

                           /* if (x.Key != AxisKey.Text)
                            {
                                for (int i = 0; i < _form2.graphic.Count; i++)
                                {
                                    if (_form2.graphic[i].XAxisKey != AxisKey.Text)
                                        _form2.graphic[i].XAxisKey = AxisKey.Text;
                                }
                            }*/

                            break;
                        case 1:
                            x.Position = AxisPosition.Left;

                            /*if (x.Key != AxisKey.Text)
                            {
                                for (int i = 0; i < _form2.graphic.Count; i++)
                                {
                                    if (_form2.graphic[i].YAxisKey != AxisKey.Text)
                                        _form2.graphic[i].YAxisKey = AxisKey.Text;
                                }
                            }*/

                            break;
                        case 2:
                            x.Position = AxisPosition.Right;

                           /* if (x.Key != AxisKey.Text)
                            {
                                for (int i = 0; i < _form2.graphic.Count; i++)
                                {
                                    if (_form2.graphic[i].YAxisKey != AxisKey.Text)
                                        _form2.graphic[i].YAxisKey = AxisKey.Text;
                                }
                            }*/

                            break;
                        case 3:
                            x.Position = AxisPosition.Top;

                           /* if (x.Key != AxisKey.Text)
                            {
                                for (int i = 0; i < _form2.graphic.Count; i++)
                                {
                                    if (_form2.graphic[i].XAxisKey != AxisKey.Text)
                                        _form2.graphic[i].XAxisKey = AxisKey.Text;
                                }
                            }*/

                            break;
                    }

                    x.Key = AxisKey.Text;
                    x.PositionTier = _form2.GetCountPositionAxis(x.Position);
                    x.MajorStep = Convert.ToDouble(Major.Text);
                    x.MinorStep = Convert.ToDouble(Minor.Text);

                    x.AxislineColor = ColorButton.BackColor.ToOxyColor();
                    x.IsAxisVisible = VisibleAxe.Checked;

                    x.Minimum = Convert.ToDouble(MinAxe.Text);
                    x.Maximum = Convert.ToDouble(MaxAxe.Text);
                    x.IsZoomEnabled = ZoomAxe.Checked;
                    x.IsPanEnabled = PanAxe.Checked;
                    if (cbAxisType.SelectedIndex == 1)
                        x.StringFormat = "HH:mm:ss";
                    else
                        x.StringFormat = string.Empty;

                    if (tsmi.Name == "newAxisButton")
                    {
                        if (Properties.Settings.Default.AxeTitle == 1) x.Title = x.Key;

                        /* if (x.Minimum != NaN || x.Maximum != double.NaN)
                         {
                             x.IsZoomEnabled = false;
                             x.IsPanEnabled = false;
                         }
                         else
                         {
                             x.IsZoomEnabled = true;
                             x.IsPanEnabled = true;
                             x.Reset();
                         }*/

                        _form2.m.Axes.Add(x);
                        _form2.ModelAxes.Add(x);
                        _form2.toolStripComboBox6.Items.Add(x.Key);
                        _form2.UpdateListAxe(AxisList);
                    }

                    _form2.plot1.InvalidatePlot(true);
                }
                else
                {
                    AxisName.Focus();
                    AxisName.SelectAll();
                }
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private void DeleteAxisButton_Click(object sender, EventArgs e)
        {
            try
            {
                int _x = -1;
                string[] key = _form2.GetKeyAxis(_form2.m.Axes[AxisList.SelectedIndex].Position);
                if (_form2.m.Axes[AxisList.SelectedIndex].IsVertical())
                    _x = 0;
                else
                    _x = 1;
                if (_form2.GetOrientAxisCount(_x) <= 1)
                {
                    _form2.not.ShowBalloonTip(3000, "Ошибка", "Попытка удалить ось", ToolTipIcon.Error);
                    _form2.Log(Form2.LogType.Warn, String.Format("Попытка удалить основную ось ориентации {0}", _form2.m.Axes[AxisList.SelectedIndex].Key));
                    MessageBox.Show("Данную ось невозможно удалить.");
                }
                else
                {
                    switch (MessageBox.Show("Удалить графики и аннотации, привязанные к данной оси?", "Внимание", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
                    {
                        case System.Windows.Forms.DialogResult.Yes:

                            for (int i = 0; i < key.Length; i++)
                            {
                                if (key[i] == AxisList.SelectedItem.ToString())
                                {
                                    for (int j = _form2.m.Annotations.Count-1; j >=0; j--)
                                    {
                                        if (_form2.m.Axes[AxisList.SelectedIndex].IsVertical() && _form2.m.Annotations[j].YAxisKey == _form2.m.Axes[AxisList.SelectedIndex].Key)
                                        {
                                            _form2.m.Annotations.RemoveAt(j);
                                            _form2.AL.RemoveAt(j);
                                        }

                                        if (_form2.m.Axes[AxisList.SelectedIndex].IsHorizontal() && _form2.m.Annotations[j].XAxisKey == _form2.m.Axes[AxisList.SelectedIndex].Key)
                                        {
                                            _form2.m.Annotations.RemoveAt(j);
                                            _form2.AL.RemoveAt(j);
                                        }
                                    }

                                    for (int k = _form2.m.Series.Count - 1; k >= 0; k--)
                                    {
                                        if (_form2.graphic[k].XAxisKey == _form2.m.Axes[AxisList.SelectedIndex].Key)
                                        {
                                            if (_form2.checkedListBox1.GetItemChecked(k) == true)
                                            {
                                                _form2.checkedListBox1.SetItemChecked(k, false);
                                                _form2.plot1.InvalidatePlot(true);
                                            }
                                            _form2.graphic.RemoveAt(k);
                                            _form2.GL.RemoveAt(k);

                                            _form2.m.Series.RemoveAt(k);

                                            _form2.checkedListBox1.Items.RemoveAt(k);
                                        }

                                        if (_form2.graphic[k].YAxisKey == _form2.m.Axes[AxisList.SelectedIndex].Key)
                                        {
                                            if (_form2.checkedListBox1.GetItemChecked(k) == true)
                                            {
                                                _form2.checkedListBox1.SetItemChecked(k, false);
                                                _form2.plot1.InvalidatePlot(true);
                                            }
                                            _form2.graphic.RemoveAt(k);
                                            _form2.GL.RemoveAt(k);

                                            _form2.m.Series.RemoveAt(k);

                                            _form2.checkedListBox1.Items.RemoveAt(k);
                                        }
                                    }
                                    break;
                                }
                            }

                            int ind = 0;
                            foreach(var t in _form2.m.Axes)
                            {
                                if (t.Key == AxisList.SelectedItem.ToString())
                                    break;
                                ind++;
                            }

                            
                            _form2.m.Axes.RemoveAt(ind);
                            _form2.ModelAxes.RemoveAt(ind);
                            AxisList.SelectedIndex = 0;
                            _form2.m.InvalidatePlot(true);
                            _form2.UpdateListAxe(AxisList);

                            break;

                        case System.Windows.Forms.DialogResult.No:

                            for (int i = 0; i < key.Length; i++)
                            {
                                if (key[i] != AxisList.SelectedItem.ToString())
                                {
                                    for (int j = 0; j < _form2.m.Annotations.Count; j++)
                                    {
                                        if (_form2.m.Annotations[j].YAxisKey == _form2.m.Axes[AxisList.SelectedIndex].Key)
                                        {
                                            _form2.m.Annotations[j].YAxisKey = key[i];
                                        }

                                        if (_form2.m.Annotations[j].XAxisKey == _form2.m.Axes[AxisList.SelectedIndex].Key)
                                        {
                                            _form2.m.Annotations[j].YAxisKey = key[i];
                                        }
                                    }


                                    for (int k = 0; k < _form2.m.Series.Count; k++)
                                    {
                                        if (_form2.graphic[k].XAxisKey == _form2.m.Axes[AxisList.SelectedIndex].Key)
                                        {
                                            _form2.graphic[k].XAxisKey = key[i];
                                        }

                                        if (_form2.graphic[k].YAxisKey == _form2.m.Axes[AxisList.SelectedIndex].Key)
                                        {
                                            _form2.graphic[k].YAxisKey = key[i];
                                        }
                                    }
                                    break;
                                }
                            }


                            int ind1 = 0;
                            foreach(var t in _form2.m.Axes)
                            {
                                if (t.Key == AxisList.SelectedItem.ToString())
                                    break;
                                ind1++;
                            }
                            
                            _form2.m.Axes.RemoveAt(ind1);
                            _form2.ModelAxes.RemoveAt(ind1);
                            AxisList.SelectedIndex = 0;
                            _form2.m.InvalidatePlot(true);
                            _form2.UpdateListAxe(AxisList);

                            break;

                        case System.Windows.Forms.DialogResult.Cancel:
                            break;
                    }
                }                
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private void AxisList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (AxisList.SelectedIndex != -1)
                {
                    DeleteAxisButton.Enabled = true;
                    EditAxisButton.Enabled = true;

                    var x = new LinearAxis();

                    if(_form2.m.Axes[AxisList.SelectedIndex].GetType().Name == "LinearAxis")
                        x = (LinearAxis)(_form2.m.Axes[AxisList.SelectedIndex]);
                    else
                        x = (DateTimeAxis)(_form2.m.Axes[AxisList.SelectedIndex]);

                    AxisName.Text = x.Title;
                    AxisKey.Text = x.Key;
                    AxeSizeBox.SelectedItem = x.FontSize.ToString();
                    TitleSizeBox.SelectedItem = x.TitleFontSize.ToString();

                    switch (x.GetType().Name)
                    {
                        case "LinearAxis":
                            cbAxisType.SelectedIndex = 0;
                            break;
                        case "DateTimeAxis":
                            cbAxisType.SelectedIndex = 1;
                            break;
                    }

                    switch (x.AxislineStyle)
                    {
                        case LineStyle.Solid:
                            TypeLineAxe.SelectedIndex = 0;
                            break;
                        case LineStyle.Dash:
                            TypeLineAxe.SelectedIndex = 1;
                            break;
                        case LineStyle.Dot:
                            TypeLineAxe.SelectedIndex = 2;
                            break;
                        case LineStyle.DashDot:
                            TypeLineAxe.SelectedIndex = 3;
                            break;
                        case LineStyle.None:
                            TypeLineAxe.SelectedIndex = 4;
                            break;
                    }

                    switch (x.Position)
                    {
                        case AxisPosition.Bottom:
                            PositionAxe.SelectedIndex = 0;
                            break;
                        case AxisPosition.Left:
                            PositionAxe.SelectedIndex = 1;
                            break;
                        case AxisPosition.Right:
                            PositionAxe.SelectedIndex = 2;
                            break;
                        case AxisPosition.Top:
                            PositionAxe.SelectedIndex = 3;
                            break;
                    }

                    //x.PositionTier = 0;
                    Major.Text = x.MajorStep.ToString();
                    Minor.Text = x.MinorStep.ToString();
                    MinAxe.Text = x.Minimum.ToString();
                    MaxAxe.Text = x.Maximum.ToString();
                    
                    ColorButton.BackColor = x.AxislineColor.ToColor();
                    VisibleAxe.Checked = x.IsAxisVisible;
                    ZoomAxe.Checked = x.IsZoomEnabled;
                    PanAxe.Checked = x.IsPanEnabled;
                }
                else
                {
                    DeleteAxisButton.Enabled = false;
                    EditAxisButton.Enabled = false;
                }
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        public void text_press(object sender, KeyPressEventArgs e)
        {
            TextBox TBox = (TextBox)sender;
            if (!(Char.IsDigit(e.KeyChar)) && !((e.KeyChar == ',') && TBox.Text.IndexOf(",") == -1) && (TBox.Text.Length != 0) && !(TBox.Text.IndexOf("") == -1) && (TBox.Text.IndexOf(" ") == -1))
                if (e.KeyChar != (char)Keys.Back)
                {
                    e.Handled = true;
                }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var x = (LinearAxis)(_form2.m.Axes[AxisList.SelectedIndex]);

            x.IsZoomEnabled = true;
            x.IsPanEnabled = true;
            ZoomAxe.Checked = x.IsZoomEnabled;
            PanAxe.Checked = x.IsPanEnabled;
            x.Minimum= double.NaN;
            x.Maximum = double.NaN;
            x.MajorStep = double.NaN;
            x.MinorStep = double.NaN;
            x.Reset();
        }

        private void Major_TextChanged(object sender, EventArgs e)
        {
            Minor.Text = (Convert.ToDouble(Major.Text) / Convert.ToDouble(Devide.Text)).ToString();
        }

        private void Devide_Leave(object sender, EventArgs e)
        {

        }

        void CheckText(object sender, EventArgs e)
        {
            double d = 0;
            TextBox tb = (TextBox)sender;
            if (tb.Text.Contains("."))
            {
                tb.Text = tb.Text.Replace('.', ',');
            }
            if (!Double.TryParse(tb.Text, out d))
            {
                MessageBox.Show("Неправильно записано значение");
                tb.Focus();
            }
        }

        private void PositionAxe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (PositionAxe.SelectedIndex == 1 || PositionAxe.SelectedIndex == 2)
                cbAxisType.SelectedIndex = 0;
        }
    }
}
