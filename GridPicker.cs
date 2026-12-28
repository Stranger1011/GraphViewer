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
    public partial class GridPicker : Form
    {
        Form2 _form2 = null;

        public GridPicker()
        {
            InitializeComponent();
        }

        public GridPicker(Form2 _f2)
        {
            InitializeComponent();
            _form2 = _f2;
        }

        private void MajorColor_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = MajorColor.BackColor;
            if (colorDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                MajorColor.BackColor = colorDialog1.Color;
            }
        }

        private void MinorColor_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = MinorColor.BackColor;
            if (colorDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                MinorColor.BackColor = colorDialog1.Color;
            }
        }

        private void AxisGridList_SelectedIndexChanged(object sender, EventArgs e)
        {
            int x = AxisGridList.SelectedIndex;
            MajorColor.BackColor = _form2.m.Axes[x].MajorGridlineColor.ToColor();
            MajorSize.Text = _form2.m.Axes[x].MajorGridlineThickness.ToString();

            switch (_form2.m.Axes[x].MajorGridlineStyle)
            {
                case LineStyle.Solid:
                    MajorType.SelectedIndex = 0;
                    break;
                case LineStyle.Dash:
                    MajorType.SelectedIndex = 1;
                    break;
                case LineStyle.Dot:
                    MajorType.SelectedIndex = 2;
                    break;
                case LineStyle.DashDot:
                    MajorType.SelectedIndex = 3;
                    break;
                case LineStyle.None:
                    MajorType.SelectedIndex = 4;
                    break;
            }

            MinorColor.BackColor = _form2.m.Axes[x].MinorGridlineColor.ToColor();
            MinorSize.Text = _form2.m.Axes[x].MinorGridlineThickness.ToString();

            switch (_form2.m.Axes[x].MinorGridlineStyle)
            {
                case LineStyle.Solid:
                    MinorType.SelectedIndex = 0;
                    break;
                case LineStyle.Dash:
                    MinorType.SelectedIndex = 1;
                    break;
                case LineStyle.Dot:
                    MinorType.SelectedIndex = 2;
                    break;
                case LineStyle.DashDot:
                    MinorType.SelectedIndex = 3;
                    break;
                case LineStyle.None:
                    MinorType.SelectedIndex = 4;
                    break;
            }

            _form2.plot1.InvalidatePlot(true);
        }

        private void EditGridButton_Click(object sender, EventArgs e)
        {
            int x = AxisGridList.SelectedIndex;
            _form2.m.Axes[x].MajorGridlineColor = MajorColor.BackColor.ToOxyColor();
            _form2.m.Axes[x].MajorGridlineThickness = Convert.ToDouble(MajorSize.Text);

            switch (MajorType.SelectedIndex)
            {
                case 0:
                    _form2.m.Axes[x].MajorGridlineStyle = LineStyle.Solid;
                    break;
                case 1:
                    _form2.m.Axes[x].MajorGridlineStyle = LineStyle.Dash;
                    break;
                case 2:
                    _form2.m.Axes[x].MajorGridlineStyle = LineStyle.Dot;
                    break;
                case 3:
                    _form2.m.Axes[x].MajorGridlineStyle = LineStyle.DashDot;
                    break;
                case 4:
                    _form2.m.Axes[x].MajorGridlineStyle = LineStyle.None;
                    break;
            }

            _form2.m.Axes[x].MinorGridlineColor = MinorColor.BackColor.ToOxyColor();
            _form2.m.Axes[x].MinorGridlineThickness = Convert.ToDouble(MinorSize.Text);

            switch (MinorType.SelectedIndex)
            {
                case 0:
                    _form2.m.Axes[x].MinorGridlineStyle = LineStyle.Solid;
                    break;
                case 1:
                    _form2.m.Axes[x].MinorGridlineStyle = LineStyle.Dash;
                    break;
                case 2:
                    _form2.m.Axes[x].MinorGridlineStyle = LineStyle.Dot;
                    break;
                case 3:
                    _form2.m.Axes[x].MinorGridlineStyle = LineStyle.DashDot;
                    break;
                case 4:
                    _form2.m.Axes[x].MinorGridlineStyle = LineStyle.None;
                    break;
            }

            _form2.plot1.InvalidatePlot(true);
        }
    }
}
