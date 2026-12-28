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
using System.IO;
using System.Diagnostics;
using OxyPlot.Annotations;

namespace Gyro2
{
    public partial class InfoGraphTable : Form
    {
        Form2 parent;
        string filePath = "";
        public InfoGraphTable(Form2 _parent)
        {
            parent = _parent;
            InitializeComponent();
        }

        private void dataGridView1_MouseDown(object sender, MouseEventArgs e)
        {            
            //if (e.Button == System.Windows.Forms.MouseButtons.Right)
            
                var h = dataGridView1.HitTest(e.X, e.Y);
                /*if (h.ColumnIndex != -1 && h.RowIndex != -1)
                    dataGridView1.Rows[h.RowIndex].Selected = true;*/


                if (h.ColumnIndex != -1 && h.RowIndex != -1)
                {
                    dataGridView1.Rows[h.RowIndex].Selected = true;
                    lTimeFormat.Text = "Формат времени: " + parent.GL[dataGridView1.HitTest(e.X, e.Y).RowIndex].TimeFormat;
                    filePath = parent.GL[dataGridView1.HitTest(e.X, e.Y).RowIndex].filePath;
                    lFilePath.Text = "Путь к файлу: " + Path.GetFileName(filePath);
                    if (filePath != "")
                    {
                        lFilePath.Enabled = true;
                        lFilePath.LinkClicked += new LinkLabelLinkClickedEventHandler(lFilePath_LinkClicked);
                    }
                    else
                        lFilePath.Enabled = false;
                }
        }

        void lFilePath_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(Path.GetDirectoryName(filePath));
        }

        private void InfoGraphTable_Load(object sender, EventArgs e)
        {
            UpdateGrid();
        }

        /// <summary>
        /// Получение кол-ва привязанных к графику аннотаций
        /// </summary>
        /// <param name="graphName">Наименование графика</param>
        /// <returns>Кол-во привязанных аннотаций</returns>
        public int GetAnnInGraph(string graphName)
        {
            int result = 0;
            for (int i = 0; i < parent.AL.Count; i++)
            {
                if (parent.AL[i].GraphName == graphName)
                    result++;
            }
            return result;
        }

        public void UpdateGrid()
        {
            try
            {
                dataGridView1.Rows.Clear();
                dataGridView1.RowCount = parent.m.Series.Count;

                for (int i = 0; i < dataGridView1.RowCount; i++)
                {
                    //0 - Наименование
                    dataGridView1[0,i].Value = parent.graphic[i].Title;
                    //1 - Цвет
                    dataGridView1[1,i].Style.BackColor = parent.graphic[i].Color.ToColor();
                    //2 - Привязка к оси Х
                    dataGridView1[2,i].Value = parent.graphic[i].XAxisKey;
                    //3 - Привязка к оси Y
                    dataGridView1[3,i].Value = parent.graphic[i].YAxisKey;
                    //4 - Кол-во привязанных аннотаций к графику
                    dataGridView1[4, i].Value = GetAnnInGraph(parent.graphic[i].Title);
                    //5 - Кол-во точек в массиве графика
                    dataGridView1[5,i].Value = parent.graphic[i].Points.Count;
                    //6 - Единицы измерения графика
                    dataGridView1[6,i].Value = parent.GL[i].unit;
                    //7 - Текущее отображение графика (видим/невидим)
                    dataGridView1[7,i].Value = parent.graphic[i].IsVisible;
                }
            }
            catch (Exception ex) { }
        }

        private void bEditAnn_Click(object sender, EventArgs e)
        {
            bool isOpen = false;
            int pIndex = 0, lIndex = 0, tIndex = 0;
            string type = dataGridView1.Rows[dataGridView1.SelectedRows[0].Index].Cells[5].Value.ToString();

            parent.графикToolStripMenuItem.PerformClick();
            parent.cpa.AxeList.SelectedItem = dataGridView1.Rows[dataGridView1.SelectedRows[0].Index].Cells[0].Value;
        }

        private void bAnnVisible_Click(object sender, EventArgs e)
        {
            try
            {
                for (int k = 0; k < dataGridView1.SelectedRows.Count; k++)
                {
                    int index = dataGridView1.SelectedRows[k].Index;

                    if (parent.graphic[index].IsVisible == false)
                    {
                        parent.graphic[index].IsVisible = true;
                        parent.checkedListBox1.SetItemCheckState(index, CheckState.Checked);

                        for (int i = 0; i < parent.AL.Count; i++)
                            if (parent.AL[i].GraphName.ToString() == parent.m.Series[index].Title)
                            {
                                switch (parent.AL[i].AnnType)
                                {
                                    case "PointAnnotation":
                                        ((PointAnnotation)parent.m.Annotations[i]).Fill = parent.AL[i].StrokeColor;
                                        ((PointAnnotation)parent.m.Annotations[i]).TextColor = Color.Black.ToOxyColor();
                                        break;
                                    case "LineAnnotation":
                                        ((LineAnnotation)parent.m.Annotations[i]).Color = parent.AL[i].StrokeColor;
                                        ((LineAnnotation)parent.m.Annotations[i]).TextColor = Color.Black.ToOxyColor();
                                        break;
                                    case "TextAnnotation":
                                        ((TextAnnotation)parent.m.Annotations[i]).TextColor = parent.AL[i].TextColor;
                                        ((TextAnnotation)parent.m.Annotations[i]).Stroke = parent.AL[i].StrokeColor;
                                        ((TextAnnotation)parent.m.Annotations[i]).Background = parent.AL[i].BackgroundColor;
                                        break;
                                    case "RectangleAnnotation":
                                        ((RectangleAnnotation)parent.m.Annotations[i]).TextColor = parent.AL[i].TextColor;
                                        ((RectangleAnnotation)parent.m.Annotations[i]).Stroke = parent.AL[i].StrokeColor;
                                        break;
                                }
                                /*((RectangleAnnotation)m.Annotations[i]).TextColor = AL[i].TextColor;
                                ((RectangleAnnotation)m.Annotations[i]).Stroke = AL[i].StrokeColor;*/
                                parent.AL[i].isRectVisible = true;
                                //break;
                            }
                    }
                    else
                    {
                        parent.graphic[index].IsVisible = false;
                        parent.checkedListBox1.SetItemCheckState(index, CheckState.Unchecked);

                        for (int i = 0; i < parent.AL.Count; i++)
                            if (parent.AL[i].GraphName.ToString() == parent.m.Series[index].Title)
                            {
                                switch (parent.AL[i].AnnType)
                                {
                                    case "PointAnnotation":
                                        ((PointAnnotation)parent.m.Annotations[i]).Fill = Color.Transparent.ToOxyColor();
                                        ((PointAnnotation)parent.m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                        break;
                                    case "LineAnnotation":
                                        ((LineAnnotation)parent.m.Annotations[i]).Color = Color.Transparent.ToOxyColor();
                                        ((LineAnnotation)parent.m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                        break;
                                    case "TextAnnotation":
                                        ((TextAnnotation)parent.m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                        ((TextAnnotation)parent.m.Annotations[i]).Stroke = Color.Transparent.ToOxyColor();
                                        ((TextAnnotation)parent.m.Annotations[i]).Background = Color.Transparent.ToOxyColor();
                                        break;
                                    case "RectangleAnnotation":
                                        ((RectangleAnnotation)parent.m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                        ((RectangleAnnotation)parent.m.Annotations[i]).Stroke = Color.Transparent.ToOxyColor();
                                        break;
                                }

                                /*  ((RectangleAnnotation)m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                  ((RectangleAnnotation)m.Annotations[i]).Stroke = Color.Transparent.ToOxyColor();*/
                                parent.AL[i].isRectVisible = false;
                                //break;
                            }
                    }
                }
                UpdateGrid();
                parent.m.InvalidatePlot(true);
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;

                if (dataGridView1.SelectedRows.Count > 1)
                    bEditGraph.Enabled = false;
                else
                    bEditGraph.Enabled = true;

                if (parent.graphic[index].IsVisible)
                    bGraphVisible.Text = "Скрыть";
                else
                    bGraphVisible.Text = "Отобразить";
            }
        }

        private void bDeleteGraph_Click(object sender, EventArgs e)
        {
            int[] x = new int[dataGridView1.SelectedRows.Count];

            for (int i = 0; i < dataGridView1.SelectedRows.Count; i++)
            {
                x[i] = dataGridView1.SelectedRows[i].Index;
            }

            Array.Sort(x);

            for (int i = x.Length - 1; i >= 0; i--)
            {
                for (int k = parent.AL.Count - 1; k >= 0; k--)
                {
                    if (parent.AL[k].GraphName == parent.checkedListBox1.Items[i].ToString())
                    {
                        parent.AL.RemoveAt(k);
                        parent.m.Annotations.RemoveAt(k);
                    }
                }

                parent.GL.RemoveAt(x[i]);
                parent.m.Series.RemoveAt(x[i]);
                parent.graphic.RemoveAt(x[i]);
                parent.checkedListBox1.Items.RemoveAt(x[i]);
                dataGridView1.Rows.RemoveAt(x[i]);
            }


            /*parent.GL.RemoveAt(dataGridView1.SelectedRows[0].Index);
            parent.m.Series.RemoveAt(dataGridView1.SelectedRows[0].Index);
            parent.graphic.RemoveAt(dataGridView1.SelectedRows[0].Index);
            parent.checkedListBox1.Items.RemoveAt(dataGridView1.SelectedRows[0].Index);
            dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);*/
            parent.m.InvalidatePlot(true);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1)
            {
                ColorDialog cd = new ColorDialog();
                cd.AllowFullOpen = true;
                cd.FullOpen = true;

                if (cd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    ((DataGridView)(sender))[e.ColumnIndex, e.RowIndex].Style.BackColor = cd.Color;
                    parent.graphic[((DataGridView)(sender))[e.ColumnIndex, e.RowIndex].RowIndex].Color = cd.Color.ToOxyColor();
                    parent.m.InvalidatePlot(true);
                }
            }
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {            
            switch (e.ColumnIndex)
            {
                case 0:
                    string _lastName = parent.graphic[e.RowIndex].Title;
                    parent.graphic[e.RowIndex].Title = ((DataGridView)(sender))[0, e.RowIndex].Value.ToString();
                    parent.checkedListBox1.Items[e.RowIndex] = ((DataGridView)(sender))[0, e.RowIndex].Value.ToString();
                    parent.GL[e.RowIndex].Name = ((DataGridView)(sender))[0, e.RowIndex].Value.ToString();

                    if (Properties.Settings.Default.AxeTitle == 1 && parent.m.Series[e.RowIndex].IsVisible)
                    { parent.m.DefaultYAxis.Title = parent.m.DefaultYAxis.Title.Replace(_lastName, parent.graphic[e.RowIndex].Title); }
                    break;
                case 2:
                    parent.graphic[e.RowIndex].Color = ((DataGridView)(sender))[1, e.RowIndex].Style.BackColor.ToOxyColor();
                    break;
            }
            parent.m.InvalidatePlot(true);
        }

        private void отобразитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                for (int k = 0; k < dataGridView1.SelectedRows.Count; k++)
                {
                    int index = dataGridView1.SelectedRows[k].Index;

                    parent.graphic[index].IsVisible = true;
                    parent.checkedListBox1.SetItemCheckState(index, CheckState.Checked);

                    for (int i = 0; i < parent.AL.Count; i++)
                        if (parent.AL[i].GraphName.ToString() == parent.m.Series[index].Title)
                        {
                            switch (parent.AL[i].AnnType)
                            {
                                case "PointAnnotation":
                                    ((PointAnnotation)parent.m.Annotations[i]).Fill = parent.AL[i].StrokeColor;
                                    ((PointAnnotation)parent.m.Annotations[i]).TextColor = Color.Black.ToOxyColor();
                                    break;
                                case "LineAnnotation":
                                    ((LineAnnotation)parent.m.Annotations[i]).Color = parent.AL[i].StrokeColor;
                                    ((LineAnnotation)parent.m.Annotations[i]).TextColor = Color.Black.ToOxyColor();
                                    break;
                                case "TextAnnotation":
                                    ((TextAnnotation)parent.m.Annotations[i]).TextColor = parent.AL[i].TextColor;
                                    ((TextAnnotation)parent.m.Annotations[i]).Stroke = parent.AL[i].StrokeColor;
                                    ((TextAnnotation)parent.m.Annotations[i]).Background = parent.AL[i].BackgroundColor;
                                    break;
                                case "RectangleAnnotation":
                                    ((RectangleAnnotation)parent.m.Annotations[i]).TextColor = parent.AL[i].TextColor;
                                    ((RectangleAnnotation)parent.m.Annotations[i]).Stroke = parent.AL[i].StrokeColor;
                                    break;
                            }
                            /*((RectangleAnnotation)m.Annotations[i]).TextColor = AL[i].TextColor;
                            ((RectangleAnnotation)m.Annotations[i]).Stroke = AL[i].StrokeColor;*/
                            parent.AL[i].isRectVisible = true;
                            //break;
                        }
                    
                }
                UpdateGrid();
                parent.m.InvalidatePlot(true);
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); }
        }

        private void отобразитьВсеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                for (int k = 0; k < dataGridView1.Rows.Count; k++)
                {
                    parent.graphic[k].IsVisible = true;
                    parent.checkedListBox1.SetItemCheckState(k, CheckState.Checked);

                    for (int i = 0; i < parent.AL.Count; i++)
                        if (parent.AL[i].GraphName.ToString() == parent.m.Series[k].Title)
                        {
                            switch (parent.AL[i].AnnType)
                            {
                                case "PointAnnotation":
                                    ((PointAnnotation)parent.m.Annotations[i]).Fill = parent.AL[i].StrokeColor;
                                    ((PointAnnotation)parent.m.Annotations[i]).TextColor = Color.Black.ToOxyColor();
                                    break;
                                case "LineAnnotation":
                                    ((LineAnnotation)parent.m.Annotations[i]).Color = parent.AL[i].StrokeColor;
                                    ((LineAnnotation)parent.m.Annotations[i]).TextColor = Color.Black.ToOxyColor();
                                    break;
                                case "TextAnnotation":
                                    ((TextAnnotation)parent.m.Annotations[i]).TextColor = parent.AL[i].TextColor;
                                    ((TextAnnotation)parent.m.Annotations[i]).Stroke = parent.AL[i].StrokeColor;
                                    ((TextAnnotation)parent.m.Annotations[i]).Background = parent.AL[i].BackgroundColor;
                                    break;
                                case "RectangleAnnotation":
                                    ((RectangleAnnotation)parent.m.Annotations[i]).TextColor = parent.AL[i].TextColor;
                                    ((RectangleAnnotation)parent.m.Annotations[i]).Stroke = parent.AL[i].StrokeColor;
                                    break;
                            }
                            /*((RectangleAnnotation)m.Annotations[i]).TextColor = AL[i].TextColor;
                            ((RectangleAnnotation)m.Annotations[i]).Stroke = AL[i].StrokeColor;*/
                            parent.AL[i].isRectVisible = true;
                            //break;
                        }
                    
                }
                UpdateGrid();
                parent.m.InvalidatePlot(true);
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); }
        }

        private void скрытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                for (int k = 0; k < dataGridView1.SelectedRows.Count; k++)
                {
                    int index = dataGridView1.SelectedRows[k].Index;

                    parent.graphic[index].IsVisible = false;
                    parent.checkedListBox1.SetItemCheckState(index, CheckState.Unchecked);

                    for (int i = 0; i < parent.AL.Count; i++)
                        if (parent.AL[i].GraphName.ToString() == parent.m.Series[index].Title)
                        {
                            switch (parent.AL[i].AnnType)
                            {
                                case "PointAnnotation":
                                    ((PointAnnotation)parent.m.Annotations[i]).Fill = Color.Transparent.ToOxyColor();
                                    ((PointAnnotation)parent.m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                    break;
                                case "LineAnnotation":
                                    ((LineAnnotation)parent.m.Annotations[i]).Color = Color.Transparent.ToOxyColor();
                                    ((LineAnnotation)parent.m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                    break;
                                case "TextAnnotation":
                                    ((TextAnnotation)parent.m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                    ((TextAnnotation)parent.m.Annotations[i]).Stroke = Color.Transparent.ToOxyColor();
                                    ((TextAnnotation)parent.m.Annotations[i]).Background = Color.Transparent.ToOxyColor();
                                    break;
                                case "RectangleAnnotation":
                                    ((RectangleAnnotation)parent.m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                    ((RectangleAnnotation)parent.m.Annotations[i]).Stroke = Color.Transparent.ToOxyColor();
                                    break;
                            }

                            /*  ((RectangleAnnotation)m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                ((RectangleAnnotation)m.Annotations[i]).Stroke = Color.Transparent.ToOxyColor();*/
                            parent.AL[i].isRectVisible = false;
                            //break;
                        }
                    
                }
                UpdateGrid();
                parent.m.InvalidatePlot(true);
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); }
        }

        private void скрытьВсеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                for (int k = 0; k < dataGridView1.Rows.Count; k++)
                {
                    parent.graphic[k].IsVisible = false;
                    parent.checkedListBox1.SetItemCheckState(k, CheckState.Unchecked);

                    for (int i = 0; i < parent.AL.Count; i++)
                        if (parent.AL[i].GraphName.ToString() == parent.m.Series[k].Title)
                        {
                            switch (parent.AL[i].AnnType)
                            {
                                case "PointAnnotation":
                                    ((PointAnnotation)parent.m.Annotations[i]).Fill = Color.Transparent.ToOxyColor();
                                    ((PointAnnotation)parent.m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                    break;
                                case "LineAnnotation":
                                    ((LineAnnotation)parent.m.Annotations[i]).Color = Color.Transparent.ToOxyColor();
                                    ((LineAnnotation)parent.m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                    break;
                                case "TextAnnotation":
                                    ((TextAnnotation)parent.m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                    ((TextAnnotation)parent.m.Annotations[i]).Stroke = Color.Transparent.ToOxyColor();
                                    ((TextAnnotation)parent.m.Annotations[i]).Background = Color.Transparent.ToOxyColor();
                                    break;
                                case "RectangleAnnotation":
                                    ((RectangleAnnotation)parent.m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                    ((RectangleAnnotation)parent.m.Annotations[i]).Stroke = Color.Transparent.ToOxyColor();
                                    break;
                            }
                            /*  ((RectangleAnnotation)m.Annotations[i]).TextColor = Color.Transparent.ToOxyColor();
                                ((RectangleAnnotation)m.Annotations[i]).Stroke = Color.Transparent.ToOxyColor();*/
                            parent.AL[i].isRectVisible = false;
                            //break;
                        }                    
                }
                UpdateGrid();
                parent.m.InvalidatePlot(true);
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); }
        }
    }
}
