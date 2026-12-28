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
    public partial class PointPicker : Form
    {
        Form2 _form2 = null;

        public PointPicker()
        {
            InitializeComponent();
        }

        public PointPicker(Form2 _f2)
        {
            InitializeComponent();
            _form2 = _f2;
        }

        private void ColorButton_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ColorButton.BackColor = colorDialog1.Color;
                bTextPointColor.BackColor = colorDialog1.Color;
                ColorStrokeButton.BackColor = colorDialog1.Color;
            }
        }
        bool isNewAnn = false;

        private void EditPointButton_Click(object sender, EventArgs e)
        {
            int currIndex = -1;
            try
            {
                PointAnnotation x = null;
                ToolStripMenuItem tsmi = (ToolStripMenuItem)sender;

                if (tsmi.Name == "EditPointButton")
                {
                    currIndex = _form2.GetCurrentAnnotation(PointList);
                    if(currIndex != -1)
                        x = (PointAnnotation)(_form2.m.Annotations[currIndex]);
                    isNewAnn = false;
                }
                if (tsmi.Name == "newAnnotationButton")
                {
                    currIndex = _form2.AL.Count - 1;
                    x = new PointAnnotation();
                    isNewAnn = true;
                }

                bool isExistAnn = _form2.CheckNameAnnotation(tbPointTag.Text, isNewAnn);
                int selectedIndex = _form2.GetNameAnnotation(tbPointTag.Text, isNewAnn);
                if ((!isExistAnn && !isNewAnn) || (!isExistAnn && isNewAnn) || (isExistAnn && !isNewAnn && selectedIndex == _form2.AL[currIndex].ID))
                {
                    x.Text = tbPointText.Text;
                    x.Tag = tbPointTag.Text;

                    if (VisiblePoint.Checked)
                    {
                        x.Fill = ColorButton.BackColor.ToOxyColor();
                        x.TextColor = bTextPointColor.BackColor.ToOxyColor();
                        x.Stroke = ColorStrokeButton.BackColor.ToOxyColor();
                    }
                    else
                    {
                        x.Fill = Color.Transparent.ToOxyColor();
                        x.TextColor = Color.Transparent.ToOxyColor();
                        x.Stroke = Color.Transparent.ToOxyColor();
                    }
                    
                    x.StrokeThickness = Convert.ToDouble(cbStrokeSize.SelectedItem.ToString());
                    x.Stroke = ColorStrokeButton.BackColor.ToOxyColor();

                    switch (PointTypeBox.SelectedIndex)
                    {
                        case 0:
                            x.Shape = MarkerType.Circle;
                            break;
                        case 1:
                            x.Shape = MarkerType.Cross;
                            break;
                        case 2:
                            x.Shape = MarkerType.Diamond;
                            break;
                        case 3:
                            x.Shape = MarkerType.Plus;
                            break;
                        case 4:
                            x.Shape = MarkerType.Square;
                            break;
                        case 5:
                            x.Shape = MarkerType.Star;
                            break;
                        case 6:
                            x.Shape = MarkerType.Triangle;
                            break;
                    }

                    switch (cbTextPosition.SelectedIndex)
                    {
                            /*  Расположение текста вокруг точки
                             *      0   1   2
                             *      3   т   4
                             *      5   6   7
                             */ 
                        case 0:
                            x.TextVerticalAlignment = VerticalAlignment.Bottom; x.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right;
                            break;
                        case 1:
                            x.TextVerticalAlignment = VerticalAlignment.Bottom; x.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Center;
                            break;
                        case 2:
                            x.TextVerticalAlignment = VerticalAlignment.Bottom; x.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Left;
                            break;
                        case 3:
                            x.TextVerticalAlignment = VerticalAlignment.Middle; x.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right;
                            break;
                        case 4:
                            x.TextVerticalAlignment = VerticalAlignment.Middle; x.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Left;
                            break;
                        case 5:
                            x.TextVerticalAlignment = VerticalAlignment.Top; x.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right;
                            break;
                        case 6:
                            x.TextVerticalAlignment = VerticalAlignment.Top; x.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Center;
                            break;
                        case 7:
                            x.TextVerticalAlignment = VerticalAlignment.Top; x.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Left;
                            break;
                    }

                    x.TextMargin = Convert.ToDouble(tbTextMargin.Text); ;

                    x.Size = Convert.ToDouble(SizeBox.Text);

                    x.Layer = AnnotationLayer.AboveSeries;
                    x.X = Convert.ToDouble(PositionXBox.Text);
                    x.Y = Convert.ToDouble(PositionYBox.Text);
                    x.XAxisKey = XAxisKeyBox.Text;
                    x.YAxisKey = YAxisKeyBox.Text;

                    if (tsmi.Name == "newAnnotationButton")
                    {
                        _form2.AL.Add(new AnnList());
                        _form2.AL[_form2.m.Annotations.Count].AnnText = x.Text;
                        _form2.AL[_form2.m.Annotations.Count].AnnTag = x.Tag.ToString();
                        _form2.AL[_form2.m.Annotations.Count].AnnX = x.X;
                        _form2.AL[_form2.m.Annotations.Count].AnnY = x.Y;
                        _form2.AL[_form2.m.Annotations.Count].AnnType = x.GetType().Name;
                        _form2.AL[_form2.m.Annotations.Count].Index = -1;
                            _form2.AL[_form2.m.Annotations.Count].ID = _form2.m.Annotations.Count;

                        _form2.AL[_form2.m.Annotations.Count].xAxis = x.XAxisKey;
                        _form2.AL[_form2.m.Annotations.Count].yAxis = x.YAxisKey;

                        if (cbGraphList.SelectedItem != null)
                            _form2.AL[_form2.m.Annotations.Count].GraphName = cbGraphList.SelectedItem.ToString();
                        else
                            _form2.AL[_form2.m.Annotations.Count].GraphName = "";

                        _form2.AL[_form2.m.Annotations.Count].BackgroundColor = x.Fill;
                        _form2.AL[_form2.m.Annotations.Count].StrokeColor = x.Stroke;
                        _form2.AL[_form2.m.Annotations.Count].StrokeThikness = x.StrokeThickness;
                        _form2.AL[_form2.m.Annotations.Count].TextColor = x.TextColor;
                        _form2.AL[_form2.m.Annotations.Count].textAligmentVert = x.TextVerticalAlignment;
                        _form2.AL[_form2.m.Annotations.Count].textAligmentHor = x.TextHorizontalAlignment;
                        _form2.AL[_form2.m.Annotations.Count].TextPadding = x.TextMargin;
                        _form2.AL[_form2.m.Annotations.Count].isRectVisible = true;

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
                        _form2.AnnToList(PointList, "PointAnnotation", PointList.Items.Count);
                        _form2.m.InvalidatePlot(true);
                    }
                    else
                    {
                        if (tsmi.Name == "EditPointButton")
                        {
                            _form2.AL[currIndex].AnnText = x.Text;
                            _form2.AL[currIndex].AnnTag = x.Tag.ToString();
                            _form2.AL[currIndex].AnnX = x.X;
                            _form2.AL[currIndex].AnnY = x.Y;
                            _form2.AL[currIndex].AnnType = x.GetType().Name;
                            _form2.AL[currIndex].xAxis = x.XAxisKey;
                            _form2.AL[currIndex].yAxis = x.YAxisKey;
                            _form2.AL[currIndex].textAligmentVert = x.TextVerticalAlignment;
                            _form2.AL[currIndex].textAligmentHor = x.TextHorizontalAlignment;
                            _form2.AL[currIndex].TextPadding = x.TextMargin;
                            _form2.AL[currIndex].StrokeThikness = x.StrokeThickness;

                            if (cbGraphList.SelectedItem != null)
                                _form2.AL[currIndex].GraphName = cbGraphList.SelectedItem.ToString();
                            else
                                _form2.AL[currIndex].GraphName = "";
                            if (VisiblePoint.Checked == true)
                            {
                                _form2.AL[currIndex].BackgroundColor = x.Fill;
                                _form2.AL[currIndex].StrokeColor = x.Stroke;
                                _form2.AL[currIndex].TextColor = x.TextColor;
                                _form2.AL[currIndex].isRectVisible = true;
                            }
                            else
                                _form2.AL[currIndex].isRectVisible = false;
                        }
                    }
                    _form2.m.InvalidatePlot(true);
                    _form2.plot1.InvalidatePlot(true);

                    if (currIndex == -1)
                        currIndex = _form2.m.Annotations.Count - 1;

                    _form2.AnnToList(PointList, "PointAnnotation", PointList.SelectedIndex);

                    if (_form2.GetP != null && !_form2.GetP.IsDisposed)
                        _form2.GetP.UpdateGrid();
                }
                else
                {
                    tbPointTag.Focus();
                    tbPointTag.SelectAll();
                    if(currIndex == -1) MessageBox.Show("Не выбрана аннотация в списке");
                }
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private void GetPointButton_Click(object sender, EventArgs e)
        {
            PositionXBox.Text = _form2.plotPosX3.ToString();
            PositionYBox.Text = _form2.plotPosY3.ToString();
        }

        private void PointList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (PointList.SelectedIndex != -1)
                {
                    DeletePointButton.Enabled = true;
                    EditPointButton.Enabled = true;


                    var x = (PointAnnotation)(_form2.m.Annotations[_form2.GetCurrentAnnotation(PointList)]);

                    tbPointText.Text = x.Text;
                    tbPointTag.Text = x.Tag.ToString();

                    ColorButton.BackColor = _form2.AL[_form2.GetCurrentAnnotation(PointList)].BackgroundColor.ToColor();//x.Color.ToColor();
                    ColorStrokeButton.BackColor = _form2.AL[_form2.GetCurrentAnnotation(PointList)].StrokeColor.ToColor();//x.Color.ToColor();
                    cbStrokeSize.SelectedItem = _form2.AL[_form2.GetCurrentAnnotation(PointList)].StrokeThikness.ToString();
                    bTextPointColor.BackColor = _form2.AL[_form2.GetCurrentAnnotation(PointList)].TextColor.ToColor();

                    /*  Расположение текста вокруг точки
                    *      0   1   2
                    *      3   т   4
                    *      5   6   7
                    *      ВверхуСлева ВверхуЦентр ВверхуСправа ЦентрСлева ЦентрСправа СнизуСлева СнизуЦентр СнизуСправа
                    */ 
                    switch (x.TextHorizontalAlignment)
                    {
                        case OxyPlot.HorizontalAlignment.Left:

                            switch (x.TextVerticalAlignment)
                            {
                                case VerticalAlignment.Bottom: cbTextPosition.SelectedIndex = 2;
                                    break;
                                case VerticalAlignment.Middle: cbTextPosition.SelectedIndex = 4;
                                    break;
                                case VerticalAlignment.Top: cbTextPosition.SelectedIndex = 7;
                                    break;
                            }
                            break;

                        case OxyPlot.HorizontalAlignment.Right:

                            switch (x.TextVerticalAlignment)
                            {
                                case VerticalAlignment.Bottom: cbTextPosition.SelectedIndex = 0;
                                    break;
                                case VerticalAlignment.Middle: cbTextPosition.SelectedIndex = 3;
                                    break;
                                case VerticalAlignment.Top: cbTextPosition.SelectedIndex = 5;
                                    break;
                            }
                            break;

                        case OxyPlot.HorizontalAlignment.Center:

                            switch (x.TextVerticalAlignment)
                            {
                                case VerticalAlignment.Bottom: cbTextPosition.SelectedIndex = 1;
                                    break;
                                case VerticalAlignment.Top: cbTextPosition.SelectedIndex = 6;
                                    break;
                            }
                            break;
                    }

                    tbTextMargin.Text = x.TextMargin.ToString();

                    if (x.Fill.GetColorName() == "Transparent")
                        VisiblePoint.Checked = false;
                    else
                        VisiblePoint.Checked = true;

                    //ColorButton.BackColor = x.Fill.ToColor();

                    switch (x.Shape)
                    {
                        case MarkerType.Circle:
                            PointTypeBox.SelectedIndex = 0;
                            break;
                        case MarkerType.Cross:
                            PointTypeBox.SelectedIndex = 1;
                            break;
                        case MarkerType.Diamond:
                            PointTypeBox.SelectedIndex = 2;
                            break;
                        case MarkerType.Plus:
                            PointTypeBox.SelectedIndex = 3;
                            break;
                        case MarkerType.Square:
                            PointTypeBox.SelectedIndex = 4;
                            break;
                        case MarkerType.Star:
                            PointTypeBox.SelectedIndex = 5;
                            break;
                        case MarkerType.Triangle:
                            PointTypeBox.SelectedIndex = 6;
                            break;
                    }
                    SizeBox.SelectedItem = x.Size.ToString();
                    PositionXBox.Text = x.X.ToString();
                    PositionYBox.Text = x.Y.ToString();
                    PointIndex.Text = _form2.AL[_form2.GetCurrentAnnotation(PointList)].Index.ToString();
                    cbGraphList.SelectedItem = _form2.AL[_form2.GetCurrentAnnotation(PointList)].GraphName;
                    XAxisKeyBox.SelectedItem = x.XAxisKey;
                    YAxisKeyBox.SelectedItem = x.YAxisKey;
                }
                else
                {
                    DeletePointButton.Enabled = false;
                    EditPointButton.Enabled = false;
                }
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private void DeletePointButton_Click(object sender, EventArgs e)
        {
            try
            {
                _form2.DeleteAnnotation(PointList);
                if (_form2.GetP != null && !_form2.GetP.IsDisposed)
                    _form2.GetP.UpdateGrid();
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private void PositionChecked(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            tb.Text = tb.Text.Replace('.', ',');
            tb.SelectionStart = tb.Text.Length;
        }

        private void cbTextPosition_DropDown(object sender, EventArgs e)
        {
            cbTextPosition.Items.Add(new Label { Text = "SDS"});
        }

        private void bTextPointColor_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = bTextPointColor.BackColor;

            if (colorDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                bTextPointColor.BackColor = colorDialog1.Color;
            }
        }

        private void PointTypeBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (PointTypeBox.SelectedIndex)
            {
                case 0:
                    cbStrokeSize.SelectedItem = "0";
                    break;
                case 1:
                    cbStrokeSize.SelectedItem = "1";
                    break;
                case 2:
                    cbStrokeSize.SelectedItem = "0";
                    break;
                case 3:
                    cbStrokeSize.SelectedItem = "1";
                    break;
                case 4:
                    cbStrokeSize.SelectedItem = "0";
                    break;
                case 5:
                    cbStrokeSize.SelectedItem = "1";
                    break;
                case 6:
                    cbStrokeSize.SelectedItem = "0";
                    break;
            }
        }

        private void ColorStrokeButton_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = ColorStrokeButton.BackColor;
            if (colorDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ColorStrokeButton.BackColor = colorDialog1.Color;
            }
        }
    }
}
