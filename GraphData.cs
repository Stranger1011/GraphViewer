using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.IO.MemoryMappedFiles;
using OxyPlot;
using OxyPlot.WindowsForms;
using OxyPlot.Series;
using OxyPlot.Axes;
using System.Threading;
using System.Drawing.Printing;
using OxyPlot.Annotations;
using System.Diagnostics;


namespace Gyro2
{
    public partial class GraphData : Form
    {        
        public IList<GraphList> Names = new List<GraphList>();
        public List<double> Params = new List<double>();
        public int statusParam = 0;
        FunctionSeries f;
        Form2 parentForm;

        public GraphData(Form2 _parent)
        {
            parentForm = _parent;
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BindingSource source = new BindingSource();
            List<double[]> _list = new List<double[]>();


            

            //for (int i = 0; i < parentForm.GL.Count; i++)
    /*        source.DataSource = (parentForm.GL.Select(q => q.DList).ToList().Select(q => new { Val = q })).ToList();
                //source.DataSource = parentForm.GL[i].DList.Select(q => new { Val = q }).ToList();

            //source.DataSource = parentForm.GL.DList[i].Select(q => new { Val = q }).ToList();

          //  source.DataSource = _list.Select(q => new { Val = q }).ToList();
            dataGridView1.DataSource = source;
           /* for (int i = dataGridView1.ColumnCount; i < Names.Count; i++)
            {
                dataGridView1.Columns.Add("Col" + dataGridView1.ColumnCount, Names[i].Name);
                dataGridView1.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                //dataGridView1.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                
                //dataGridView1.Columns[i].HeaderText = Names[i].Name;
               // if (dataGridView1.RowCount != Names[i].DList.Count)
                dataGridView1.RowCount = Names[i].DList.Count;

                for (int k = 0; k < Names[i].DList.Count; k++)
                {
                    //dataGridView1.RowCount = k + 1;
                    
                    dataGridView1.Rows[k].Cells[i].Value = Names[i].DList[k];
                    
                }
            }*/

            comboBox1.Items.AddRange(Names.Select(q => q.Name).ToArray());
            textBox2.Text = "0";
            textBox3.Text = dataGridView1.RowCount.ToString();
            //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //richTextBox1.Text = Scet(richTextBox1.Text).ToString();
            /*string result = "";

            for (int i = 1; i < 10; i++)
            {
                try
                {
                    result = richTextBox1.Text.Replace("Col1", dataGridView1.Rows[i].Cells[0].Value.ToString());
                    result = result.Replace("Col2", dataGridView1.Rows[i].Cells[1].Value.ToString());

                    dataGridView1.Rows[i].Cells[2].Value = Scet(result);

                }
                catch (Exception ex)
                { }
            }*/


            /*switch(richTextBox1.Text)
            {
                case "+":
                    richTextBox1.Text = (int.Parse(richText[0]) + int.Parse(richText[1])).ToString();
                    break;
                //richTextBox1.Text = int.Parse(richTextBox1.Text).ToString();
            }*/
            
        }

        public double Scet(string a)
        {
            string[] func = new string[]{"sqrt", "abs", "cos", "sin"};

            try
            {

                int found5 = a.LastIndexOf(")");
                if (found5 >= 0)
                {
                    int found6 = a.LastIndexOf("(");
                    int sqrt = a.LastIndexOf(func[0]);
                    int abs = a.LastIndexOf(func[1]);
                    /*for (int i = 0; i < func.Length; i++)
                    {
                        if(
                    }*/
                    //abs(sqrt(Col1) - 2,2)
                    if (found6 >= 3)
                    {
                        if (a.Substring(found6 - 3, 3) == "abs")
                            {
                                string a1 = a.Substring(0, found6 - 3);
                                string a2 = a.Substring(found5 + 1);
                                double value = Math.Abs(Scet(a.Substring(found6 + 1, found5 - found6 - 1)));
                                a = a1 + value + a2;
                            }
                        
                        else
                            
                            if (a.Substring(found6 - 4, 4) == "sqrt")
                            {
                                string a1 = a.Substring(0, found6 - 4);
                                string a2 = a.Substring(found5 + 1);
                                double value = Math.Sqrt(Convert.ToDouble(Scet(a.Substring(found6 + 1, found5 - found6 - 1))));
                                a = a1 + value + a2;
                            }
                    }
                    else
                    {
                        string a1 = a.Substring(0, found6);
                        string a2 = a.Substring(found5 + 1);
                        double value = Scet(a.Substring(found6 + 1, found5 - found6 - 1));
                        a = a1 + value + a2;
                    }
                    //return Math.Pow(Scet(a.Substring(0, found4)), Scet(a.Substring(found4 + 1)));
                }
                //Сложение
                int found0 = a.LastIndexOf("+");
                if (found0 >= 0)
                    return Scet(a.Substring(0, found0)) + Scet(a.Substring(found0 + 1));
                //Вычитание
                int found1 = a.LastIndexOf("-");
                if (found1 >= 0)
                    return Scet(a.Substring(0, found1)) - Scet(a.Substring(found1 + 1));
                //Умножение
                int found2 = a.LastIndexOf("*");
                if (found2 >= 0)
                    return Scet(a.Substring(0, found2)) * Scet(a.Substring(found2 + 1));
                //Деление
                int found3 = a.LastIndexOf("/");
                if (found3 >= 0)
                    return Scet(a.Substring(0, found3)) / Scet(a.Substring(found3 + 1));
                //Степень
                int found4 = a.LastIndexOf("^");
                if (found4 >= 0)
                    return Math.Pow(Scet(a.Substring(0, found4)), Scet(a.Substring(found4 + 1)));
                //Корень
                int found7 = a.LastIndexOf("_");
                if (found7 >= 0)
                    return Math.Sqrt(Scet(a.Substring(found7 + 1)));


                int found8 = a.LastIndexOf("}");
                if (found8 >= 0)
                {
                    int found6 = a.LastIndexOf("{");
                    string a1 = a.Substring(0, found6);
                    string a2 = a.Substring(found8 + 1);
                    double value = Math.Sqrt(Scet(a.Substring(found6 + 1, found8 - found6 - 1)));
                    a = a1 + value + a2;
                    //return Math.Pow(Scet(a.Substring(0, found4)), Scet(a.Substring(found4 + 1)));
                }
            }
            catch (Exception ex)
            { }
               
               
            
            return Convert.ToDouble(a);
        }

        private void GraphData_Load(object sender, EventArgs e)
        {
            

            //dataGridView1.DataSource = parentForm.GL[0];

            /*dataGridView1.Columns.Clear();
            dataGridView1.ColumnCount = 0;
            for (int i = 0; i < parentForm.GL.Count; i++)
            {
                dataGridView1.Columns.Add("Col" + dataGridView1.ColumnCount, parentForm.GL[i].Name);
                dataGridView1.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;

                dataGridView1.RowCount = parentForm.GL[i].DList.Count;
            
                for (int k = 0; k < parentForm.GL[i].DList.Count; k++)
                {
                    //dataGridView1.RowCount = k + 1;

                    dataGridView1.Rows[k].Cells[i].Value = parentForm.GL[i].DList[k];

                }
            }

            //comboBox1.Items.AddRange(parentForm.GL.Select(q => q.Name).ToArray());
            textBox2.Text = "0";
            textBox3.Text = dataGridView1.RowCount.ToString();*/
        }

        private void GraphData_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Visible = false;
        }

        private void GraphData_Activated(object sender, EventArgs e)
        {
            /*dataGridView1.RowCount = Names[0].DList.Count;
            dataGridView1.ColumnCount = Names.Count;
            for (int i = 0; i < Names.Count; i++)
            {
                dataGridView1.Columns[i].HeaderText = Names[i].Name;

                for (int k = 0; k < Names[i].DList.Count; k++)
                {
                    // dataGridView1.RowCount = k + 1;
                    dataGridView1.Rows[k].Cells[i].Value = Names[i].DList[k];
                }
            }*/
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("Col" + dataGridView1.ColumnCount, textBox1.Text);
            parentForm.GL.Add(new GraphList() { Name = textBox1.Text });
            //Names.Add(new GraphList() { Name = textBox1.Text });
            comboBox1.Items.Add(textBox1.Text);
            textBox1.Text = "";
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string result = richTextBox1.Text;
            int i = 0, searchIndex = 0;
            
                try
                {
                    if (radioButton1.Checked)
                    {
                        f = new OxyPlot.Series.FunctionSeries() { Title = comboBox1.Text };
                        for (i = Convert.ToInt32(textBox2.Text); i < Convert.ToInt32(textBox3.Text); i++)
                        {
                            for (int x = 0; x < dataGridView1.ColumnCount; x++)
                            {
                                searchIndex = richTextBox1.Text.IndexOf("Col" + (x+1).ToString());
                                if (searchIndex != -1)
                                {
                                    result = richTextBox1.Text.Replace("Col" + (x + 1).ToString(), dataGridView1.Rows[i].Cells[x].Value.ToString());
                                    statusParam = x;
                                }
                            }
                            dataGridView1.Rows[i].Cells[comboBox1.SelectedIndex].Value = Scet(result);

                            if (dataGridView1.Rows[i].Cells[comboBox1.SelectedIndex].Value != null)
                            {
                                parentForm.GL[comboBox1.SelectedIndex].DList.Add(Convert.ToDouble(dataGridView1.Rows[i].Cells[comboBox1.SelectedIndex].Value));
                                parentForm.GL[comboBox1.SelectedIndex].DTList.Add(parentForm.GL[statusParam].DTList[i]);
                                
                                f.Points.Add(new DataPoint(parentForm.GL[comboBox1.SelectedIndex].DTList[i], parentForm.GL[comboBox1.SelectedIndex].DList[i]));
                            }
                        }
                        dataGridView1.Columns[comboBox1.SelectedIndex].Tag = richTextBox1.Text;
                    }

                    if (radioButton2.Checked)
                    {
                        foreach (int x in dataGridView1.Columns)
                        {
                            result = richTextBox1.Text.Replace("Col" + x.ToString(), dataGridView1.Rows[i].Cells[x].Value.ToString());
                        }
                    }

                    
                    
                    parentForm.graphic.Add(f);
                    parentForm.m.Series.Add(f);
                    parentForm.checkedListBox1.Items.Add(comboBox1.Text);


                    //result = richTextBox1.Text.Replace("Col1", dataGridView1.Rows[i].Cells[0].Value.ToString());
                    //result = result.Replace("Col2", dataGridView1.Rows[i].Cells[1].Value.ToString());

                    
                    
                    //parentForm.GL[comboBox1.SelectedIndex].DList.Add(Convert.ToDouble(dataGridView1.Rows[i].Cells[2].Value));
                    //Names[comboBox1.SelectedIndex].DTList = Names[0].DTList;
                }
                catch (Exception ex)
                { }
            
            
        }

        private void добавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                if (dataGridView1.Rows[i].Cells[dataGridView1.CurrentCell.ColumnIndex].Value != null)
                {
                    parentForm.GL[comboBox1.SelectedIndex].DList.Add(Convert.ToDouble(dataGridView1.Rows[i].Cells[dataGridView1.CurrentCell.ColumnIndex].Value));
                    parentForm.GL[comboBox1.SelectedIndex].DTList.Add(parentForm.GL[statusParam].DTList[i]);
                }
            }
        }

        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                DataGridView dtv = (DataGridView)sender;
                dtv.ClearSelection();
                dtv[e.ColumnIndex, e.RowIndex].Selected = true;
            }
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                try
                {
                    if (dataGridView1.Columns[e.ColumnIndex].Tag != null)
                    {
                        richTextBox1.Text = dataGridView1.Columns[e.ColumnIndex].Tag.ToString();
                    }

                    label1.Text = "Номер строки: " + e.RowIndex;
                }
                catch (Exception ex) { }
            }
        }

        private void GraphData_VisibleChanged(object sender, EventArgs e)
        {
            /*if (this.Visible == true)
            {
                dataGridView1.Columns.Clear();
                dataGridView1.ColumnCount = 0;
            

                for (int i = dataGridView1.ColumnCount; i < parentForm.GL.Count; i++)
                {
                    dataGridView1.Columns.Add("Col" + dataGridView1.ColumnCount, parentForm.GL[i].Name);
                    dataGridView1.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;

                    dataGridView1.RowCount = parentForm.GL[i].DList.Count;

                    for (int k = 0; k < parentForm.GL[i].DList.Count; k++)
                    {
                        //dataGridView1.RowCount = k + 1;

                        dataGridView1.Rows[k].Cells[i].Value = parentForm.GL[i].DList[k];

                    }
                }
                comboBox1.Items.Clear();
                comboBox1.Items.AddRange(parentForm.GL.Select(q => q.Name).ToArray());
                textBox2.Text = "0";
                textBox3.Text = dataGridView1.RowCount.ToString();
            }*/
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            //label1.Text = "Номер строки: " + dataGridView1.CurrentCell.RowIndex;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //dataGridView1.DataSource = parentForm.graphic.Select(q => q.Points.ToArray()).ToList();
            List<double> x = new List<double>();
            for (int i = 0; i < parentForm.graphic.Count; i++)
            {
                x.AddRange(parentForm.graphic[i].Points.Select(q => q.Y).ToList());
            }
            dataGridView1.DataSource = x;
            //dataGridView1.DataSource = parentForm.graphic[comboBox1.SelectedIndex].Points.ToList();
        }

        private void comboBox1_DropDown(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            for (int i = 0; i < parentForm.graphic.Count; i++)
                comboBox1.Items.Add(parentForm.graphic[i].Title);
        }
    }
}
