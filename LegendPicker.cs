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
using OxyPlot.Legends;

namespace Gyro2
{
    public partial class LegendPicker : Form
    {
        Form2 _form2 = null;

        public LegendPicker()
        {
            InitializeComponent();
        }

        public LegendPicker(Form2 _f2)
        {
            InitializeComponent();
            _form2 = _f2;
        }

        private void BorderColor_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = Color.Black;

            if (colorDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                BorderColor.BackColor = colorDialog1.Color;
            }
        }

        private void ColorButton_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = Color.Black;

            if (colorDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ColorButton.BackColor = colorDialog1.Color;
            }
        }

        private void LegendPicker_Load(object sender, EventArgs e)
        {
            LTextBox.Items.AddRange(FontFamily.Families.Select(f => f.Name).ToArray());
        }

        private void EditLButton_Click(object sender, EventArgs e)
        {
            try
            {
                _form2.m.Legends[0].LegendTitle = LName.Text;
                _form2.m.Legends[0].LegendFont = LTextBox.SelectedItem.ToString();
                _form2.m.Legends[0].LegendFontSize = Convert.ToDouble(LTextSizeBox.SelectedItem.ToString());
                
                switch (LPositionAxe.SelectedIndex)
                {
                    case 0:
                        _form2.m.Legends[0].LegendPosition = LegendPosition.TopCenter;
                        break;
                    case 1:
                        _form2.m.Legends[0].LegendPosition = LegendPosition.TopLeft;
                        break;
                    case 2:
                        _form2.m.Legends[0].LegendPosition = LegendPosition.TopRight;
                        break;
                    case 3:
                        _form2.m.Legends[0].LegendPosition = LegendPosition.BottomCenter;
                        break;
                    case 4:
                        _form2.m.Legends[0].LegendPosition = LegendPosition.BottomLeft;
                        break;
                    case 5:
                        _form2.m.Legends[0].LegendPosition = LegendPosition.BottomRight;
                        break;
                    case 6:
                        _form2.m.Legends[0].LegendPosition = LegendPosition.LeftMiddle;
                        break;
                    case 7:
                        _form2.m.Legends[0].LegendPosition = LegendPosition.RightMiddle;
                        break;
                }

                switch (LOrientAxe.SelectedIndex)
                {
                    case 0: _form2.m.Legends[0].LegendOrientation = LegendOrientation.Horizontal;
                        break;
                    case 1: _form2.m.Legends[0].LegendOrientation = LegendOrientation.Vertical;
                        break;
                }

                _form2.m.Legends[0].LegendBorderThickness = Convert.ToDouble(LBorderSize.SelectedItem.ToString());
                _form2.m.Legends[0].LegendBorder = BorderColor.BackColor.ToOxyColor();
                _form2.m.Legends[0].LegendBackground = ColorButton.BackColor.ToOxyColor();
               _form2.m.IsLegendVisible = LVisible.Checked;

               _form2.m.InvalidatePlot(true);
                _form2.plot1.InvalidatePlot(true);
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }
    }
}
