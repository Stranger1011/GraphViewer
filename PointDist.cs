using OxyPlot;
using OxyPlot.Annotations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OxyPlot.WindowsForms;

namespace Gyro2.GraphViewer
{
    public partial class PointDist : Form
    {
        double start = 0, interval = 0, delay = 0;

        Form2 f = null;

        public PointDist(Form2 _f)
        {
            InitializeComponent();
            f = _f;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out start))
                if (double.TryParse(textBox2.Text, out interval))
                    if (checkedListBox1.CheckedItems.Count != 0)
                    {
                        dataGridView1.Columns.Clear();
                        dataGridView1.Rows.Clear();
                        dataGridView1.ColumnCount = 0;
                        dataGridView1.RowCount = 0;
                        delay = Convert.ToDouble(textBox3.Text);

                        dataGridView1.Columns.Add("Время", "Время");
                        for (int i = 0; i < checkedListBox1.CheckedItems.Count; i++)
                        {
                            dataGridView1.Columns.Add(checkedListBox1.CheckedItems[i].ToString(), checkedListBox1.CheckedItems[i].ToString());
                        }

                        double plus = 0;
                        int[] mas = new int[0];
                        try
                        {
                            int ind = f.graphic[0].Points.FindIndex(q => q.X == start);
                            while (ind + interval * 60 * delay < f.graphic[0].Points.Count)
                            {
                                dataGridView1.Rows.Add();
                                dataGridView1[0, dataGridView1.RowCount - 1].Value = f.graphic[0].Points[ind].X;//f.graphic[0].Points.FindIndex(q => q.X == start)].X;

                                Array.Resize(ref mas, mas.Length + 1);
                                mas[mas.Length - 1] = ind;

                                start += interval;
                                ind = ind + Convert.ToInt32(interval * 60 * delay);
                                
                            }

                        /*    while(Math.Round(f.graphic[0].Points[f.graphic[0].Points.FindIndex(q => q.X == start)].X, 5) -  Math.Round(start,5) < 0.0001)
                            //while (f.graphic[0].Points.FindIndex(q => q.X == start)!=-1)
                            {
                                dataGridView1.Rows.Add();
                                dataGridView1[0, dataGridView1.RowCount - 1].Value = start;
                                start += interval;
                                
                            }*/
                        }
                        catch (Exception)
                        {
                        }

                        start = Convert.ToDouble(textBox1.Text);

                        for (int i = 1; i < dataGridView1.ColumnCount; i++)
                        {
                            for(int j = 0; j < dataGridView1.RowCount; j++)
                            try
                            {
                                int indGR = f.GetSeriesIndex(checkedListBox1.CheckedItems[i-1].ToString());

                                dataGridView1[i, j].Value = f.graphic[indGR].Points[mas[j]].Y;//.GetRange(0, f.graphic[ind].Points.Count - 1).Select(q => q.Y).Where(q => q. == start).ToString();

                                start += interval;
                            }
                            catch (Exception ex)
                            {
                                f.Log(Form2.LogType.Err, ex.ToString());
                            }
                        }
                    }
                    else
                        MessageBox.Show("Не выбраны параметры", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Неправильно задан интервал", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
                MessageBox.Show("Неправильно задано начальное значение", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void PointDist_Load(object sender, EventArgs e)
        {
            checkedListBox1.Items.AddRange(f.checkedListBox1.Items);
            comboBox1.DataSource = f.AL.Where(x => Convert.ToInt32(x.Index) != -1).ToList();
           // comboBox1.Items.AddRange(f.AL.Where(x=>Convert.ToInt32(x.Index) != -1).ToArray());//.Select(x=>x).ToArray());
            comboBox1.DisplayMember = "AnnTag";
            comboBox1.ValueMember = "AnnX";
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox1.Text = ((AnnList)comboBox1.SelectedItem).AnnX.ToString();
            //textBox1.Text = comboBox1.SelectedValue.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                PointAnnotation p = new PointAnnotation()
                {
                    Text = "T" + i.ToString(),
                    Tag = "T" + i.ToString(),                    
                    X = Convert.ToDouble(dataGridView1[0,i].Value),
                    Y = Convert.ToDouble(dataGridView1[1, i].Value),
                    Fill = Color.Blue.ToOxyColor(),
                    Shape = MarkerType.Triangle,
                    Size = 4,
                    XAxisKey = f.m.Axes[1].Title,
                    YAxisKey = f.m.Axes[0].Title
                };

                f.m.Annotations.Add(p);

                f.AL.Add(new AnnList());
                f.AL[f.m.Annotations.Count-1].AnnText = p.Text;
                f.AL[f.m.Annotations.Count - 1].AnnTag = p.Tag.ToString();
                f.AL[f.m.Annotations.Count - 1].AnnX = p.X;
                f.AL[f.m.Annotations.Count - 1].AnnY = p.Y;
                f.AL[f.m.Annotations.Count - 1].AnnType = p.GetType().Name;
                f.AL[f.m.Annotations.Count - 1].Index = -1;
                    f.AL[f.m.Annotations.Count-1].ID = f.m.Annotations.Count;
                f.AL[f.m.Annotations.Count - 1].xAxis = p.XAxisKey;
                f.AL[f.m.Annotations.Count - 1].yAxis = p.YAxisKey;                                
            }

            f.m.InvalidatePlot(true);
        }

    }
}
