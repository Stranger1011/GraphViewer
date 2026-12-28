using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OxyPlot.Series;
using OxyPlot;

namespace Gyro2
{
    public partial class ErrorCount : Form
    {
        Form2 parent;

        public ErrorCount(Form2 _f)
        {
            InitializeComponent();
            parent = _f;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double or5 = 0;
            parent.graphic.Add(new FunctionSeries() { Title = "Err_" + parent.checkedListBox1.SelectedItem });

            parent.GL.Add(new GraphList());
            parent.checkedListBox1.Items.Add("Err_" + parent.checkedListBox1.SelectedItem, true);

            int start = parent.GL[0].DTList.IndexOf(Convert.ToDouble(tbStartOR.Text)),
                end = parent.GL[0].DTList.IndexOf(Convert.ToDouble(tbStartOR.Text) + Convert.ToDouble(tbDlit.Text));

            if (start != -1)
            {
                for (double i = parent.GL[0].DTList[start]; i < parent.GL[0].DTList[end]; i = i + parent.GL[0].DTList[1] - parent.GL[0].DTList[0])
                {
                    if (i < (Convert.ToDouble(tbStartOR.Text) + Convert.ToDouble(tbDlit.Text)))
                    {
                        parent.GL[parent.checkedListBox1.Items.Count - 1].DList.Add(Convert.ToDouble(tbConst.Text));
                        parent.GL[parent.checkedListBox1.Items.Count - 1].DTList.Add(Convert.ToDouble(i));
                        parent.graphic[parent.checkedListBox1.Items.Count - 1].Points.Add(new DataPoint(parent.GL[parent.checkedListBox1.Items.Count - 1].DTList[parent.GL[parent.checkedListBox1.Items.Count-1].DList.Count - 1], Convert.ToDouble(tbConst.Text)));
                        or5 = i;
                    }
                    else
                    {
                        parent.GL[parent.checkedListBox1.Items.Count - 1].DList.Add(Convert.ToDouble(tbConst.Text) + ((i - or5) * Convert.ToDouble(tbPrirost.Text)));
                        parent.GL[parent.checkedListBox1.Items.Count - 1].DTList.Add(Convert.ToDouble(i));
                        parent.graphic[parent.checkedListBox1.Items.Count - 1].Points.Add(new DataPoint(parent.GL[parent.checkedListBox1.Items.Count - 1].DTList[parent.GL[parent.checkedListBox1.Items.Count-1].DList.Count - 1], Convert.ToDouble(tbConst.Text) + ((i - or5) * Convert.ToDouble(tbPrirost.Text))));
                    }
                }
                parent.m.Series.Add(parent.graphic[parent.graphic.Count - 1]);
            }
        }
    }
}
