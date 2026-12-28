using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using OxyPlot;
using OxyPlot.WindowsForms;
using OxyPlot.Series;
using OxyPlot.Annotations;
using System.Windows.Forms;
using OxyPlot.Axes;

namespace Gyro2
{
    public partial class RectangleArea : Form
    {
        Form2 _form2;
        bool isNewAnn = false;
        RectangleClass rc;

        public RectangleArea()
        {
            InitializeComponent();
        }

        public RectangleArea(Form2 _f)
        {
            InitializeComponent();
            _form2 = _f;
        }

        private void RectangleArea_Load(object sender, EventArgs e)
        {
            cbFonts.Items.AddRange(FontFamily.Families.Select(f => f.Name).ToArray());
            cbFonts.SelectedItem = "Arial";
            bColorText.BackColor = Color.Black;
            bColorStroke.BackColor = Color.Lavender;
            cbStrokeThickness.SelectedIndex = 0;
        }

        private void GetPointButton_Click(object sender, EventArgs e)
        {
            PositionXBox.Text = _form2.plotPosX3.ToString();
            PositionYBox.Text = _form2.plotPosY3.ToString();
        }

        private void bColorClick(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Button b = sender as Button;

                switch (b.Name)
                {
                    case "bColorText": bColorText.BackColor = colorDialog1.Color;
                                       bColorStroke.BackColor = colorDialog1.Color;
                        break;
                    case "bColorStroke": bColorStroke.BackColor = colorDialog1.Color;
                        break;
                }
            }
        }

        private void newAnnotationButton_Click(object sender, EventArgs e)
        {
            int currIndex = -1;
            double _x, _y;
            try
            {                
                RectangleAnnotation x = null;
                ToolStripMenuItem tsmi = (ToolStripMenuItem)sender;

                if (tsmi.Name == "EditAnnotationButton")
                {
                    currIndex = _form2.GetCurrentAnnotation(RectList);
                    if(currIndex != -1)
                        x = (RectangleAnnotation)(_form2.m.Annotations[currIndex]);
                    isNewAnn = false;
                }
                if (tsmi.Name == "newAnnotationButton")
                {
                    currIndex = _form2.AL.Count - 1;
                    x = new RectangleAnnotation();
                    isNewAnn = true;
                }

                bool isExistAnn = _form2.CheckNameAnnotation(TextTag.Text, isNewAnn);
                int selectedIndex = _form2.GetNameAnnotation(TextTag.Text, isNewAnn);
                if ((!isExistAnn && !isNewAnn) || (!isExistAnn && isNewAnn) || (isExistAnn && !isNewAnn && selectedIndex == _form2.AL[currIndex].ID))
                {
                    x.Tag = TextTag.Text;
                    x.Text = rbText.Text;

                    x.Layer = AnnotationLayer.AboveSeries;

                    x.Font = cbFonts.SelectedItem.ToString();
                    x.FontSize = Convert.ToDouble(cbFontSize.SelectedItem.ToString());

                    if (VisibleRect.Checked)
                    {
                        x.Stroke = bColorStroke.BackColor.ToOxyColor();
                        x.TextColor = bColorText.BackColor.ToOxyColor();
                    }
                    else
                    {
                        x.Stroke = Color.Transparent.ToOxyColor();
                        x.TextColor = Color.Transparent.ToOxyColor();
                    }
                    
                    /*x.TextColor = bColorText.BackColor.ToOxyColor();
                    x.Stroke = bColorStroke.BackColor.ToOxyColor();*/
                    x.Fill = Color.Transparent.ToOxyColor();

                    x.StrokeThickness = Convert.ToDouble(cbStrokeThickness.SelectedItem.ToString());
                    _x = Convert.ToDouble(PositionXBox.Text);
                    _y = Convert.ToDouble(PositionYBox.Text);
                    x.TextPosition = new OxyPlot.DataPoint(_x, _y);

                    x.XAxisKey = XAxisKeyBox.Text;
                    x.YAxisKey = YAxisKeyBox.Text;

                    x.TextRotation = Convert.ToDouble(tbRotationText.Text);

                    object[] X = _form2.GetLinearAxis(_form2.CurrentAxisX_key);
                    object[] Y = _form2.GetLinearAxis(_form2.CurrentAxisY_key);



                    //rc = new RectangleClass(_form2.m, x, cbGraphList.SelectedItem.ToString());

                    if (tsmi.Name == "newAnnotationButton")
                    {
                        x.MinimumX = ((LinearAxis)X[0]).ActualMinimum;
                        x.MaximumX = ((LinearAxis)X[0]).ActualMaximum;
                        x.MinimumY = ((LinearAxis)Y[0]).ActualMinimum;
                        x.MaximumY = ((LinearAxis)Y[0]).ActualMaximum;

                        _form2.AL.Add(new AnnList());
                        _form2.AL[_form2.m.Annotations.Count].AnnText = x.Text;
                        _form2.AL[_form2.m.Annotations.Count].AnnTag = x.Tag.ToString();
                        _form2.AL[_form2.m.Annotations.Count].AnnX = _x;
                        _form2.AL[_form2.m.Annotations.Count].AnnY = _y;
                        _form2.AL[_form2.m.Annotations.Count].AnnType = x.GetType().Name;
                        _form2.AL[_form2.m.Annotations.Count].xAxis = x.XAxisKey;
                        _form2.AL[_form2.m.Annotations.Count].yAxis = x.YAxisKey;

                        if (cbGraphList.SelectedItem != null)
                            _form2.AL[_form2.m.Annotations.Count].GraphName = cbGraphList.SelectedItem.ToString();
                        else
                            _form2.AL[_form2.m.Annotations.Count].GraphName = "";

                        _form2.AL[_form2.m.Annotations.Count].StrokeColor = x.Stroke;
                        _form2.AL[_form2.m.Annotations.Count].TextColor = x.TextColor;
                        _form2.AL[_form2.m.Annotations.Count].isRectVisible = true;
                            _form2.AL[_form2.m.Annotations.Count].ID = _form2.m.Annotations.Count;
                        /*_form2.AL[_form2.m.Annotations.Count].TextColor = x.TextColor;
                        _form2.AL[_form2.m.Annotations.Count].StrokeColor = x.Stroke;*/



                        _form2.m.Annotations.Add(x);
                        _form2.AnnToList(RectList, "RectangleAnnotation", RectList.Items.Count);
                        _form2.m.InvalidatePlot(true);
                    }
                    else
                    {
                        if (tsmi.Name == "EditAnnotationButton")
                        {
                            _form2.AL[currIndex].AnnTag = x.Tag.ToString();
                            _form2.AL[currIndex].AnnText = x.Text.ToString();
                            _form2.AL[currIndex].AnnX = _x;
                            _form2.AL[currIndex].AnnY = _y;
                            _form2.AL[currIndex].AnnType = x.GetType().Name;
                            _form2.AL[currIndex].xAxis = x.XAxisKey;
                            _form2.AL[currIndex].yAxis = x.YAxisKey;

                            if (cbGraphList.SelectedItem != null)
                                _form2.AL[currIndex].GraphName = cbGraphList.SelectedItem.ToString();
                            else
                                _form2.AL[currIndex].GraphName = "";
                            if (VisibleRect.Checked == true)
                            {
                                _form2.AL[currIndex].StrokeColor = x.Stroke;
                                _form2.AL[currIndex].TextColor = x.TextColor;
                                _form2.AL[currIndex].isRectVisible = true;
                            }
                            else
                                _form2.AL[currIndex].isRectVisible = false;

                            /*_form2.AL[_form2.m.Annotations.Count].TextColor = x.TextColor;
                            _form2.AL[_form2.m.Annotations.Count].StrokeColor = x.Stroke;
                            _form2.AL[_form2.m.Annotations.Count].GraphName = cbGraphList.SelectedItem.ToString();*/
                            // _form2.AL[_form2.m.Annotations.Count].Index = -1;
                            //_form2.GL[currIndex].DTList.IndexOf(plotPosX1)
                            //_form2.AL[currIndex].Index = -1;
                            
                        }
                    }
                    _form2.m.InvalidatePlot(true);
                    _form2.plot1.InvalidatePlot(true);

                    if (currIndex == -1)
                        currIndex = _form2.m.Annotations.Count - 1;

                    _form2.AnnToList(RectList, "RectangleAnnotation", RectList.SelectedIndex);

                    if (_form2.GetP != null && !_form2.GetP.IsDisposed)
                        _form2.GetP.UpdateGrid();
                }
                else
                {
                    TextTag.Focus();
                    TextTag.SelectAll();
                    if (currIndex == -1) MessageBox.Show("Не выбрана аннотация в списке");
                }
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private void DeletePointButton_Click(object sender, EventArgs e)
        {
            try
            {
                _form2.DeleteAnnotation(RectList);

                if (_form2.GetP != null && !_form2.GetP.IsDisposed)
                    _form2.GetP.UpdateGrid();
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private void RectList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (RectList.SelectedIndex != -1)
                {
                    DeleteAnnotationButton.Enabled = true;
                    EditAnnotationButton.Enabled = true;


                    var x = (RectangleAnnotation)(_form2.m.Annotations[_form2.GetCurrentAnnotation(RectList)]);

                    TextTag.Text = x.Tag.ToString();
                    rbText.Text = x.Text;

                    cbFonts.SelectedItem = x.Font.ToString();
                    cbFontSize.SelectedItem = x.FontSize.ToString();

                    /*bColorText.BackColor = x.TextColor.ToColor();
                    bColorStroke.BackColor = x.Stroke.ToColor();*/

                    bColorStroke.BackColor = _form2.AL[_form2.GetCurrentAnnotation(RectList)].StrokeColor.ToColor();//x.Color.ToColor();
                    bColorText.BackColor = _form2.AL[_form2.GetCurrentAnnotation(RectList)].TextColor.ToColor();//x.Color.ToColor();


                    if (x.TextColor.GetColorName() == "Transparent")
                        VisibleRect.Checked = false;
                    else
                        VisibleRect.Checked = true;

                    cbStrokeThickness.SelectedItem = x.StrokeThickness.ToString();
                    PositionXBox.Text = x.TextPosition.X.ToString();
                    PositionYBox.Text = x.TextPosition.Y.ToString();

                    XAxisKeyBox.SelectedItem = x.XAxisKey;
                    YAxisKeyBox.SelectedItem = x.YAxisKey;

                    cbGraphList.SelectedItem = _form2.AL[_form2.GetCurrentAnnotation(RectList)].GraphName;

                    tbRotationText.Text = x.TextRotation.ToString();
                }
                else
                {
                    DeleteAnnotationButton.Enabled = false;
                    EditAnnotationButton.Enabled = false;
                }
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private void cbGraphList_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void PositionChecked(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            tb.Text = tb.Text.Replace('.', ',');
            tb.SelectionStart = tb.Text.Length;
        }

    }
}
