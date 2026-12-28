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
using OxyPlot.WindowsForms;

namespace Gyro2
{
    public partial class TextPicker : Form
    {
        Form2 _form2;
        bool isNewAnn = false;

        public TextPicker()
        {
            InitializeComponent();
        }

        public TextPicker(Form2 _f2)
        {
            InitializeComponent();
            _form2 = _f2;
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
                        break;
                    case "bColorBack": bColorBack.BackColor = colorDialog1.Color;
                        break;
                    case "bColorStroke": bColorStroke.BackColor = colorDialog1.Color;
                        break;
                }
            }
        }

        private void TextPicker_Load(object sender, EventArgs e)
        {
            cbFonts.Items.AddRange(FontFamily.Families.Select(f => f.Name).ToArray());
            cbFonts.SelectedItem = "Arial";
            bColorText.BackColor = Color.Black;
            bColorBack.BackColor = Color.Transparent;
            bColorStroke.BackColor = Color.Transparent;
            cbStrokeThickness.SelectedIndex = 0;
        }

        private void newAnnotationButton_Click(object sender, EventArgs e)
        {
            int currIndex = -1;
            double _x, _y;
            try
            {
                TextAnnotation x = null;
                ToolStripMenuItem tsmi = (ToolStripMenuItem)sender;

                if (tsmi.Name == "EditPointButton")
                {
                    currIndex = _form2.GetCurrentAnnotation(TextList);
                    if (currIndex != -1)                    
                        x = (TextAnnotation)(_form2.m.Annotations[currIndex]);
                    isNewAnn = false;
                    
                }
                if (tsmi.Name == "newAnnotationButton")
                {
                    currIndex = _form2.AL.Count - 1;
                    x = new TextAnnotation();
                    isNewAnn = true;
                }

                bool isExistAnn = _form2.CheckNameAnnotation(TextTag.Text, isNewAnn);
                int selectedIndex = _form2.GetNameAnnotation(TextTag.Text, isNewAnn);
               // bool isExistAnn = _form2.CheckNameAnnotation(LineName.Text, isNewAnn);
                if ((!isExistAnn && !isNewAnn) || (!isExistAnn && isNewAnn) || (isExistAnn && !isNewAnn && selectedIndex == _form2.AL[currIndex].ID))
                {
                    x.Tag = TextTag.Text;
                    x.Text = rbText.Text;

                    x.Layer = AnnotationLayer.AboveSeries;

                    x.Font = cbFonts.SelectedItem.ToString();
                    x.FontSize = Convert.ToDouble(cbFontSize.SelectedItem.ToString());

                    x.TextColor = bColorText.BackColor.ToOxyColor();
                    x.Background = bColorBack.BackColor.ToOxyColor();
                    x.Stroke = bColorStroke.BackColor.ToOxyColor();

                    if (VisibleRect.Checked)
                    {
                        x.Stroke = bColorStroke.BackColor.ToOxyColor();
                        x.Background = bColorBack.BackColor.ToOxyColor();
                        x.TextColor = bColorText.BackColor.ToOxyColor();
                    }
                    else
                    {
                        x.Stroke = Color.Transparent.ToOxyColor();
                        x.TextColor = Color.Transparent.ToOxyColor();
                        x.Background = Color.Transparent.ToOxyColor();
                    }

                    x.StrokeThickness = Convert.ToDouble(cbStrokeThickness.SelectedItem.ToString());
                    _x = Convert.ToDouble(PositionXBox.Text);
                    _y = Convert.ToDouble(PositionYBox.Text);
                    x.TextPosition = new OxyPlot.DataPoint(_x, _y);

                    x.XAxisKey = XAxisKeyBox.Text;
                    x.YAxisKey = YAxisKeyBox.Text;

                    x.TextRotation = Convert.ToDouble(tbRotationText.Text);

                    if (tsmi.Name == "newAnnotationButton")
                    {
                        _form2.AL.Add(new AnnList());
                        _form2.AL[_form2.m.Annotations.Count].AnnText = x.Text;
                        _form2.AL[_form2.m.Annotations.Count].AnnTag = x.Tag.ToString();
                        _form2.AL[_form2.m.Annotations.Count].AnnX = _x;
                        _form2.AL[_form2.m.Annotations.Count].AnnY = _y;
                        _form2.AL[_form2.m.Annotations.Count].AnnType = x.GetType().Name;
                        _form2.AL[_form2.m.Annotations.Count].Index = -1;
                            _form2.AL[_form2.m.Annotations.Count].ID = _form2.m.Annotations.Count;

                        if (cbGraphList.SelectedItem != null)
                            _form2.AL[_form2.m.Annotations.Count].GraphName = cbGraphList.SelectedItem.ToString();
                        else
                            _form2.AL[_form2.m.Annotations.Count].GraphName = "";

                        _form2.AL[_form2.m.Annotations.Count].StrokeColor = x.Stroke;
                        _form2.AL[_form2.m.Annotations.Count].TextColor = x.TextColor;
                        _form2.AL[_form2.m.Annotations.Count].BackgroundColor = x.Background;
                        _form2.AL[_form2.m.Annotations.Count].isRectVisible = true;
                        _form2.AL[_form2.m.Annotations.Count].xAxis = x.XAxisKey;
                        _form2.AL[_form2.m.Annotations.Count].yAxis = x.YAxisKey;

                        /*x.MouseDown += (s, ex) =>
                        {
                            TextAnnotation w = (TextAnnotation)s;
                            if (ex.IsControlDown && ex.IsAltDown)
                            {
                                w.X = _form2.plotPosX3;
                                w.Y = _form2.plotPosY3;
                                for (int i = 0; i < _form2.AL.Count; i++)
                                {
                                    if (_form2.AL[i].AnnText == w.Text)
                                    {
                                        _form2.AL[i].AnnX = w.TextPosition.X;
                                        _form2.AL[i].AnnY = w.TextPosition.Y;

                                        if (_form2.GetP != null)
                                            _form2.GetP.UpdateGrid();
                                    }
                                }
                                _form2.m.InvalidatePlot(true);
                            }
                        };*/


                        _form2.m.Annotations.Add(x);
                        _form2.AnnToList(TextList, "TextAnnotation", TextList.Items.Count);
                        _form2.m.InvalidatePlot(true);
                    }
                    else
                    {
                        if (tsmi.Name == "EditPointButton")
                        {
                            if (currIndex != -1)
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
                                    _form2.AL[currIndex].BackgroundColor = x.Background;
                                    _form2.AL[currIndex].StrokeColor = x.Stroke;
                                    _form2.AL[currIndex].TextColor = x.TextColor;
                                    _form2.AL[currIndex].isRectVisible = true;
                                }
                                else
                                    _form2.AL[currIndex].isRectVisible = false;
                                // _form2.AL[_form2.m.Annotations.Count].Index = -1;
                                //_form2.GL[currIndex].DTList.IndexOf(plotPosX1)
                                //_form2.AL[currIndex].Index = -1;
                            }
                            else
                                MessageBox.Show("Не выбрана аннотация в списке");
                        }
                    }
                    _form2.m.InvalidatePlot(true);
                    _form2.plot1.InvalidatePlot(true);

                    if (currIndex == -1)
                        currIndex = _form2.m.Annotations.Count - 1;

                    _form2.AnnToList(TextList, "TextAnnotation", TextList.SelectedIndex);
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
                _form2.DeleteAnnotation(TextList);
                if (_form2.GetP != null && !_form2.GetP.IsDisposed)
                    _form2.GetP.UpdateGrid();
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private void TextList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (TextList.SelectedIndex != -1)
                {
                    DeletePointButton.Enabled = true;
                    EditPointButton.Enabled = true;


                    var x = (TextAnnotation)(_form2.m.Annotations[_form2.GetCurrentAnnotation(TextList)]);

                    TextTag.Text = x.Tag.ToString();
                    rbText.Text = x.Text;

                    cbFonts.SelectedItem = x.Font.ToString();
                    cbFontSize.SelectedItem = x.FontSize.ToString();

                    /*bColorText.BackColor = x.TextColor.ToColor();
                    bColorBack.BackColor = x.Background.ToColor();
                    bColorStroke.BackColor = x.Stroke.ToColor();*/

                    bColorStroke.BackColor = _form2.AL[_form2.GetCurrentAnnotation(TextList)].StrokeColor.ToColor();//x.Color.ToColor();
                    bColorText.BackColor = _form2.AL[_form2.GetCurrentAnnotation(TextList)].TextColor.ToColor();//x.Color.ToColor();
                    bColorBack.BackColor = _form2.AL[_form2.GetCurrentAnnotation(TextList)].BackgroundColor.ToColor();//x.Color.ToColor();

                    if (x.TextColor.GetColorName() == "Transparent")
                        VisibleRect.Checked = false;
                    else
                        VisibleRect.Checked = true;

                    cbStrokeThickness.SelectedItem = x.StrokeThickness.ToString();
                    PositionXBox.Text = x.TextPosition.X.ToString();
                    PositionYBox.Text = x.TextPosition.Y.ToString();

                    XAxisKeyBox.SelectedItem = x.XAxisKey;
                    YAxisKeyBox.SelectedItem = x.YAxisKey;
                    if (_form2.AL[_form2.GetCurrentAnnotation(TextList)].GraphName == "")
                        cbGraphList.SelectedItem = null;
                    else
                        cbGraphList.SelectedItem = _form2.AL[_form2.GetCurrentAnnotation(TextList)].GraphName;

                    tbRotationText.Text = x.TextRotation.ToString();
                }
                else
                {
                    DeletePointButton.Enabled = false;
                    EditPointButton.Enabled = false;
                }
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private void PositionChecked(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            tb.Text = tb.Text.Replace('.', ',');
            tb.SelectionStart = tb.Text.Length;
        }

    }
}
