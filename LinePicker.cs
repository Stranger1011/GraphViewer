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
    public partial class LinePicker : Form
    {
        Form2 _form2 = null;
        public LinePicker()
        {
            InitializeComponent();
        }

        public LinePicker(Form2 _f2)
        {
            InitializeComponent();
            _form2 = _f2;
        }

        private void ColorButton_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = ColorButton.BackColor;

            if (colorDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ColorButton.BackColor = colorDialog1.Color;
                bTextColor.BackColor = colorDialog1.Color;
            }
        }

        private void LinePicker_Load(object sender, EventArgs e)
        {
            if (LineList.Items.Count > 0)
                LineList.SelectedIndex = 0;
        }

        private void DeleteAnnotationButton_Click(object sender, EventArgs e)
        {
            try
            {
                _form2.DeleteAnnotation(LineList);
                if (_form2.GetP != null && !_form2.GetP.IsDisposed)
                    _form2.GetP.UpdateGrid();
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private void LineList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (LineList.SelectedIndex != -1)
                {
                    DeleteAnnotationButton.Enabled = true;
                    EditLineButton.Enabled = true;


                    var x = (LineAnnotation)(_form2.m.Annotations[_form2.GetCurrentAnnotation(LineList)]);

                    tbLineText.Text = x.Text;
                    tbLineTag.Text = x.Tag.ToString();

                    ColorButton.BackColor = _form2.AL[_form2.GetCurrentAnnotation(LineList)].StrokeColor.ToColor();//x.Color.ToColor();
                    bTextColor.BackColor = _form2.AL[_form2.GetCurrentAnnotation(LineList)].TextColor.ToColor();
                    if (x.Color.GetColorName() == "Transparent")                    
                        VisibleLine.Checked = false;                    
                    else
                        VisibleLine.Checked = true;

                    switch (x.Type)
                    {
                        case LineAnnotationType.Horizontal:
                            OrientBox.SelectedIndex = 0;
                            PositionBox.Text = x.Y.ToString();

                            if (x.TextLinePosition == 1)
                            {
                                // "СправаНад","СправаПод","СлеваНад","СлеваПод"
                                if(x.TextVerticalAlignment == OxyPlot.VerticalAlignment.Top)
                                    cbLineTextPosition.SelectedItem = "СправаПод";
                                else
                                    cbLineTextPosition.SelectedItem = "СправаНад";
                            }
                            else
                            {
                                if (x.TextVerticalAlignment == OxyPlot.VerticalAlignment.Top)
                                    cbLineTextPosition.SelectedItem = "СлеваПод";
                                else
                                    cbLineTextPosition.SelectedItem = "СлеваНад";
                            }
                                    


                            break;
                            
                        case LineAnnotationType.Vertical:
                            OrientBox.SelectedIndex = 1;
                            PositionBox.Text = x.X.ToString();

                            if (x.TextLinePosition == 1)
                            {
                                if (x.TextVerticalAlignment == OxyPlot.VerticalAlignment.Top)
                                    cbLineTextPosition.SelectedItem = "СверхуСправа";
                                else
                                    cbLineTextPosition.SelectedItem = "СверхуСлева";
                            }
                            else
                            {
                                if (x.TextVerticalAlignment == OxyPlot.VerticalAlignment.Top)
                                    cbLineTextPosition.SelectedItem = "СнизуСправа";
                                else
                                    cbLineTextPosition.SelectedItem = "СнизуСлева";
                            }
                            break;
                        case LineAnnotationType.LinearEquation:
                            OrientBox.SelectedIndex = 2;
                            PositionBox.Text = x.Slope.ToString();
                            textBox1.Text = x.Intercept.ToString();
                            break;
                    }

                    switch (x.LineStyle)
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
                    WidthBox.Text = x.StrokeThickness.ToString();

                    tbLineTextPadding.Text = x.TextPadding.ToString();

                    cbGraphList.SelectedItem = _form2.AL[_form2.GetCurrentAnnotation(LineList)].GraphName;
                    XAxisKeyBox.SelectedItem = x.XAxisKey;
                    YAxisKeyBox.SelectedItem = x.YAxisKey;
                }
                else
                {
                    DeleteAnnotationButton.Enabled = false;
                    EditLineButton.Enabled = false;
                }
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        bool isNewAnn = false;
        private void EditLineButton_Click(object sender, EventArgs e)
        {
            int currIndex = -1;
            try
            {
                LineAnnotation x = null;
                ToolStripMenuItem tsmi = (ToolStripMenuItem)sender;
                if (tsmi.Name == "EditLineButton")
                {
                    currIndex = _form2.GetCurrentAnnotation(LineList);
                    if(currIndex != -1)
                        x = (LineAnnotation)(_form2.m.Annotations[currIndex]);
                    isNewAnn = false;
                    
                }
                if (tsmi.Name == "newAnnotationButton")
                {
                    x = new LineAnnotation();
                    isNewAnn = true;
                    currIndex = _form2.AL.Count-1;
                }

                bool isExistAnn = _form2.CheckNameAnnotation(tbLineTag.Text, isNewAnn);
                int selectedIndex = _form2.GetNameAnnotation(tbLineTag.Text, isNewAnn);
                if ((!isExistAnn && !isNewAnn) || (!isExistAnn && isNewAnn) || (isExistAnn && !isNewAnn && selectedIndex == _form2.AL[currIndex].ID))
                {

                    x.Text = tbLineText.Text;
                    x.Tag = tbLineTag.Text;

                    if (VisibleLine.Checked)
                    {
                        x.Color = ColorButton.BackColor.ToOxyColor();
                        x.TextColor = bTextColor.BackColor.ToOxyColor();
                    }
                    else
                    {
                        x.Color = Color.Transparent.ToOxyColor();
                        x.TextColor = Color.Transparent.ToOxyColor();
                    }

                    //x.Color = ColorButton.BackColor.ToOxyColor();

                    switch (OrientBox.SelectedIndex)
                    {
                        case 0:
                            x.Type = LineAnnotationType.Horizontal;
                            x.Y = Convert.ToDouble(PositionBox.Text);
                            break;
                        case 1:
                            x.Type = LineAnnotationType.Vertical;
                            x.X = Convert.ToDouble(PositionBox.Text);
                            break;
                        case 2:
                            x.Type = LineAnnotationType.LinearEquation;
                            x.Slope = Convert.ToDouble(PositionBox.Text);
                            x.Intercept = Convert.ToDouble(textBox1.Text);
                            break;
                    }

                    switch (LineTypeBox.SelectedIndex)
                    {
                        case 0:
                            x.LineStyle = LineStyle.Solid;
                            break;
                        case 1:
                            x.LineStyle = LineStyle.Dash;
                            break;
                        case 2:
                            x.LineStyle = LineStyle.Dot;
                            break;
                        case 3:
                            x.LineStyle = LineStyle.DashDot;
                            break;
                    }

                    switch (cbLineTextPosition.SelectedIndex)
                    {
                        case 0: //СправаНад
                            x.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right;
                            x.TextVerticalAlignment = VerticalAlignment.Bottom;
                            x.TextLinePosition = 1;
                            break;
                        case 1: //СправаПод
                            x.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right;
                            x.TextVerticalAlignment = VerticalAlignment.Top;
                            x.TextLinePosition = 1;
                            break;
                        case 2: //СлеваНад
                            x.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Left;
                            x.TextVerticalAlignment = VerticalAlignment.Bottom;
                            x.TextLinePosition = 0;
                            break;
                        case 3: //СлеваПод
                            x.TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Left;
                            x.TextVerticalAlignment = VerticalAlignment.Top;
                            x.TextLinePosition = 0;
                            break;
                    }
                    x.StrokeThickness = Convert.ToDouble(WidthBox.Text);
                    x.TextPadding = Convert.ToDouble(tbLineTextPadding.Text);

                    x.XAxisKey = XAxisKeyBox.Text;
                    x.YAxisKey = YAxisKeyBox.Text;
                    
                    if (tsmi.Name == "newAnnotationButton")
                    {
                        _form2.AL.Add(new AnnList());
                        _form2.AL[_form2.m.Annotations.Count].AnnText = x.Text;
                        _form2.AL[_form2.m.Annotations.Count].AnnTag = x.Tag.ToString();
                        _form2.AL[_form2.m.Annotations.Count].textAligmentVert = x.TextVerticalAlignment;
                        _form2.AL[_form2.m.Annotations.Count].textAligmentHor = x.TextHorizontalAlignment;
                        _form2.AL[_form2.m.Annotations.Count].textLinePosition = x.TextLinePosition;
                        _form2.AL[_form2.m.Annotations.Count].TextPadding = x.TextPadding;
                        if (OrientBox.SelectedIndex != 2)
                        {
                            _form2.AL[_form2.m.Annotations.Count].AnnX = x.X;
                            _form2.AL[_form2.m.Annotations.Count].AnnY = x.Y;
                        }
                        else
                        {
                            _form2.AL[_form2.m.Annotations.Count].AnnX = x.Slope;
                            _form2.AL[_form2.m.Annotations.Count].AnnY = x.Intercept;
                        }
                        _form2.AL[_form2.m.Annotations.Count].AnnType = x.GetType().Name;

                            _form2.AL[_form2.m.Annotations.Count].ID = _form2.m.Annotations.Count;

                        if(cbGraphList.SelectedItem != null)
                            _form2.AL[_form2.m.Annotations.Count].GraphName = cbGraphList.SelectedItem.ToString();
                        else
                            _form2.AL[_form2.m.Annotations.Count].GraphName = "";

                        _form2.AL[_form2.m.Annotations.Count].StrokeColor = x.Color;
                        _form2.AL[_form2.m.Annotations.Count].TextColor = x.TextColor;
                        _form2.AL[_form2.m.Annotations.Count].isRectVisible = true;
                        _form2.AL[_form2.m.Annotations.Count].xAxis = x.XAxisKey;
                        _form2.AL[_form2.m.Annotations.Count].yAxis = x.YAxisKey;



                        /*for(int i =0; i<comboBox5.Items.Count;i++)
                            {
                                
                            }*/
                        x.MouseDown += (s, ex) =>
                        {
                        };

                        _form2.m.Annotations.Add(x);                        
                        _form2.m.InvalidatePlot(true);
                        _form2.AnnToList(LineList, "LineAnnotation", LineList.Items.Count);
                    }
                    else
                    {
                        if (tsmi.Name == "EditLineButton")
                        {
                            _form2.AL[currIndex].AnnText = x.Text;
                            _form2.AL[currIndex].AnnTag = x.Tag.ToString();
                            _form2.AL[currIndex].textAligmentVert = x.TextVerticalAlignment;
                            _form2.AL[currIndex].textAligmentHor = x.TextHorizontalAlignment;
                            _form2.AL[currIndex].textLinePosition = x.TextLinePosition;
                            _form2.AL[currIndex].TextPadding = x.TextPadding;

                            if (OrientBox.SelectedIndex != 2)
                            {
                                _form2.AL[currIndex].AnnX = x.X;
                                _form2.AL[currIndex].AnnY = x.Y;
                            }
                            else
                            {
                                _form2.AL[currIndex].AnnX = x.Slope;
                                _form2.AL[currIndex].AnnY = x.Intercept;
                            }
                            _form2.AL[currIndex].AnnType = x.GetType().Name;
                            if (cbGraphList.SelectedItem != null)
                                _form2.AL[currIndex].GraphName = cbGraphList.SelectedItem.ToString();
                            else
                                _form2.AL[currIndex].GraphName = "";
                            if (VisibleLine.Checked == true)
                            {
                                _form2.AL[currIndex].StrokeColor = x.Color;
                                _form2.AL[currIndex].TextColor = x.TextColor;
                                _form2.AL[currIndex].isRectVisible = true;
                            }
                            else
                                _form2.AL[currIndex].isRectVisible = false;
                            _form2.AL[currIndex].xAxis = x.XAxisKey;
                            _form2.AL[currIndex].yAxis = x.YAxisKey;

                            _form2.AnnToList(LineList, "LineAnnotation", LineList.SelectedIndex);
                        }
                    }


                    _form2.plot1.InvalidatePlot(true);

                    if (currIndex == -1)
                        currIndex = _form2.m.Annotations.Count - 1;
                    _form2.AnnToList(LineList, "LineAnnotation", LineList.SelectedIndex);

                    if (_form2.GetP != null && !_form2.GetP.IsDisposed)
                        _form2.GetP.UpdateGrid();
                }
                else
                {
                    tbLineTag.Focus();
                    tbLineTag.SelectAll();
                    if (currIndex == -1) MessageBox.Show("Не выбрана аннотация в списке");
                }
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private void GetPointButton_Click(object sender, EventArgs e)
        {
            switch (OrientBox.SelectedIndex)
            {
                case 0:
                    PositionBox.Text = _form2.plotPosY3.ToString();
                    break;
                case 1:
                    PositionBox.Text = _form2.plotPosX3.ToString();
                    break;
                case 2:
                    textBox1.Text = _form2.plotPosY3.ToString();
                    break;
            }
        }

        public void OrientBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (OrientBox.SelectedIndex)
            {
                case 0:
                    label6.Text = "Положение Y";
                    label7.Visible = false;
                    textBox1.Visible = false;
                    GetPointButton.Enabled = true;

                    cbLineTextPosition.Items.Clear();
                    cbLineTextPosition.Items.AddRange(new string[4] { "СправаНад","СправаПод","СлеваНад","СлеваПод"});
                    break;
                case 1:
                    label6.Text = "Положение X";
                    label7.Visible = false;
                    textBox1.Visible = false;
                    GetPointButton.Enabled = true;

                    cbLineTextPosition.Items.Clear();
                    cbLineTextPosition.Items.AddRange(new string[4] { "СверхуСлева", "СверхуСправа", "СнизуСлева", "СнизуСправа" });
                    break;
                case 2:
                    label6.Text = "Коэффициент m";
                    label7.Visible = true;
                    textBox1.Visible = true;
                    GetPointButton.Enabled = false;
                    break;
            }
        }

        private void PositionChecked(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            tb.Text = tb.Text.Replace('.', ',');
            tb.SelectionStart = tb.Text.Length;
        }

        private void cbLineTextPosition_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void bTextColor_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = bTextColor.BackColor;

            if (colorDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                bTextColor.BackColor = colorDialog1.Color;
            }
        }

        private void LineTypeBox_DrawItem(object sender, DrawItemEventArgs e)
        {

        }
    }
}
