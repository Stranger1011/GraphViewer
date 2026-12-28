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
using OxyPlot.WindowsForms;

namespace Gyro2
{
    public partial class CuttingGraph : Form
    {
        Form2 _form2;
        CutGraphChoise cg = null;
        public CuttingGraph()
        {
            InitializeComponent();
        }

        public CuttingGraph(Form2 _f)
        {
            InitializeComponent();
            _form2 = _f;

            cg = new CutGraphChoise(_form2,this);
        }

        private void dataGridView1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                var h = dataGridView1.HitTest(e.X, e.Y);
                if (h.RowIndex != -1)
                {
                    dataGridView1[h.ColumnIndex, h.RowIndex].Selected = true;
                    //dataGridView1.Rows[h.RowIndex].Selected = true;
                    удалитьToolStripMenuItem.Enabled = true;
                }
                else
                    удалитьToolStripMenuItem.Enabled = false;
            }
        }

        private void добавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (cg.IsDisposed)
                    cg = new CutGraphChoise(_form2, this);

                cg.GraphBox.Items.AddRange(_form2.m.Series.Select(q => q.Title).ToArray());

                cg.Show();
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private int GetGraphIndex(string grName)
        {
            for (int i = 0; i < _form2.m.Series.Count; i++)
            {
                if (grName == _form2.m.Series[i].Title)
                    return i;
            }
            return -1;
        }

        private void добавитьГрафикToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                int from = 0, to = 0;
                int oldCountParam = _form2.checkedListBox1.Items.Count;

                if (dataGridView1.RowCount == 0)
                    MessageBox.Show("Нет данных!");
                else
                {
                    for (int i = 0; i < dataGridView1.RowCount; i++)
                    {
                        int indexGraph = GetGraphIndex(dataGridView1[0, i].Value.ToString());
                        dataGridView1.EndEdit();
                        if (dataGridView1[2, i].Value == null || dataGridView1[3, i].Value == null)
                        {
                            MessageBox.Show("Не заполнены данные диапозона параметра");
                        }
                        else
                        {
                            if (int.TryParse(dataGridView1[2, i].Value.ToString(), out from) && int.TryParse(dataGridView1[3, i].Value.ToString(), out to))
                            {
                                _form2.GL.Add(new GraphList());
                                _form2.GL[_form2.GL.Count - 1].TimeFormat = _form2.GL[indexGraph].TimeFormat;
                                _form2.GL[_form2.GL.Count - 1].filePath = _form2.GL[indexGraph].filePath;
                                _form2.GL[_form2.GL.Count - 1].unit = _form2.GL[indexGraph].unit;

                                _form2.f = new LineSeries() { Title = dataGridView1[4, i].Value.ToString(), Tag = _form2.graphic.Count, LineStyle = LineStyle.Solid, Color = Color.Black.ToOxyColor() };

                                /*  if (f.Title.Contains("INS1")) f.Color = Color.Red.ToOxyColor();
                                  if (f.Title.Contains("INS2")) f.Color = Color.Green.ToOxyColor();
                                  if (f.Title.Contains("INS3")) f.Color = Color.Blue.ToOxyColor();*/
                                _form2.graphic.Add(_form2.f);
                                _form2.checkedListBox1.Items.Add(dataGridView1[4, i].Value.ToString());

                                _form2.graphic[oldCountParam + i].XAxisKey = _form2.CurrentAxisX_key;//GetKeyAxis(AxisPosition.Bottom)[0];
                                _form2.graphic[oldCountParam + i].YAxisKey = _form2.CurrentAxisY_key;//GetKeyAxis(AxisPosition.Left)[0];
                                _form2.m.Series.Add(_form2.graphic[oldCountParam + i]);
                                _form2.m.Series[oldCountParam + i].IsVisible = false;

                                for (int k = from; k <= to-1; k++)
                                {
                                    if ((bool)dataGridView1[5, i].Value == true)
                                    {
                                        _form2.GL[oldCountParam + i].DTList.Add(_form2.graphic[indexGraph].Points[k].X - _form2.graphic[indexGraph].Points[from].X);
                                        _form2.graphic[oldCountParam + i].Points.Add(new DataPoint(_form2.graphic[indexGraph].Points[k].X - _form2.graphic[indexGraph].Points[from].X, _form2.graphic[indexGraph].Points[k].Y));
                                    }
                                    else
                                    {
                                        _form2.graphic[oldCountParam + i].Points.Add(new DataPoint(_form2.graphic[indexGraph].Points[k].X, _form2.graphic[indexGraph].Points[k].Y));
                                        _form2.GL[oldCountParam + i].DTList.Add(_form2.graphic[indexGraph].Points[k].X);
                                    }

                                    _form2.GL[oldCountParam + i].DList.Add(_form2.graphic[indexGraph].Points[k].Y);
                                    _form2.GL[oldCountParam + i].Last = _form2.graphic[indexGraph].Points[k].Y;
                                }
                            }
                            else
                                MessageBox.Show("Beda");
                        }
                    }
                    MessageBox.Show("Готово");
                }
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        public void DeleteRow(int id)
        {
            try
            {
                if (dataGridView1.Rows.Count != 0)
                {
                    dataGridView1.Rows.RemoveAt(id);
                }
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteRow(dataGridView1.SelectedCells[0].RowIndex);
        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

            DataGridView dd = sender as DataGridView;
            if (e.RowIndex != -1 && e.ColumnIndex != -1) dd[e.ColumnIndex, e.RowIndex].Style.BackColor = Color.White;
            int curCol = -1, curRow = -1;
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                ContextMenu cont = new ContextMenu();
                MenuItem miDel = new MenuItem("Удалить", удалитьToolStripMenuItem_Click);
                MenuItem miPoints = new MenuItem("Точки") { Enabled = false };

                cont.MenuItems.Add(miPoints);
                cont.MenuItems.Add(new MenuItem("-"));

                curCol = e.ColumnIndex;
                curRow = e.RowIndex;
                if ((curCol == 2 || curCol == 3) && curRow > -1)
                {
                    ((DataGridView)(dd.Parent.Controls[0])).ClearSelection();
                    ((DataGridView)(dd.Parent.Controls[0]))[curCol, curRow].Selected = true;
                    
                    for (int i = 0; i < _form2.m.Annotations.Count; i++)
                    {
                        MenuItem mi = new MenuItem(_form2.m.Annotations[i].Tag.ToString());
                        mi.Click += (s, ex) =>
                        {
                            for (int k = 0; k < _form2.m.Annotations.Count; k++)
                            {
                                if (mi.Text == _form2.AL[k].AnnTag)
                                {
                                    ((DataGridView)(dd.Parent.Controls[0]))[curCol, curRow].Value = _form2.AL[k].Index;
                                    ((DataGridView)(dd.Parent.Controls[0]))[curCol, curRow].ToolTipText = _form2.AL[k].AnnX.ToString();
                                }
                            }
                        };

                        cont.MenuItems[0].MenuItems.Add(mi);
                        cont.MenuItems[0].Enabled = true;
                    }

                    ((DataGridView)(dd.Parent.Controls[0]))[curCol, curRow].Selected = true;
                    ((DataGridView)(dd.Parent.Controls[0])).ContextMenu = cont;

                    
                }

                
                cont.MenuItems.Add(miDel);
                cont.Show(((DataGridView)(dd.Parent.Controls[0])), new Point(Convert.ToInt32(e.Location.ToScreenPoint().X), Convert.ToInt32(e.Location.ToScreenPoint().Y)));
            }
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            dataGridView1.RowCount = 0;
        }
    }
}
