using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OxyPlot.WindowsForms;
using OxyPlot.Annotations;
using Gyro2.GraphViewer;
using Krypton.Toolkit;

namespace Gyro2
{
    public partial class GetPoints : KryptonForm
    {
        Form2 parent;
        ClipBoardForm cl = null;

        public GetPoints(Form2 _parent)
        {
            parent = _parent;
            InitializeComponent();                       
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            dataGridView1.RowCount = parent.m.Annotations.Count;
            
            for (int i = 0; i < parent.AL.Count; i++)
            {
                dataGridView1.Rows[i].Cells[0].Value = parent.AL[i].AnnTag;
                dataGridView1.Rows[i].Cells[2].Value = parent.AL[i].AnnX;
                dataGridView1.Rows[i].Cells[3].Value = parent.AL[i].AnnY;
            }

        }

        private void GetPoints_Load(object sender, EventArgs e)
        {
            UpdateGrid();
        }

        public void UpdateGrid()
        {
            try
            {
                dataGridView1.Rows.Clear();
                dataGridView1.RowCount = parent.m.Annotations.Count;
                
                for (int i = 0; i < parent.AL.Count; i++)
                {

                    dataGridView1.Rows[i].Cells[0].Value = parent.AL[i].AnnTag;
                    dataGridView1.Rows[i].Cells[1].Style.BackColor = parent.AL[i].BackgroundColor.ToColor();
                    dataGridView1.Rows[i].Cells[2].Value = parent.AL[i].AnnX;
                    dataGridView1.Rows[i].Cells[3].Value = parent.AL[i].AnnY;
                    dataGridView1.Rows[i].Cells[4].Value = parent.AL[i].GraphName;
                    dataGridView1.Rows[i].Cells[5].Value = parent.AL[i].Index;                    
                    dataGridView1.Rows[i].Cells[6].Value = parent.AL[i].AnnType;
                    dataGridView1.Rows[i].Cells[7].Value = parent.AL[i].isRectVisible;

                    if (parent.AL[i].AnnType == "LineAnnotation")
                    {
                        LineAnnotation x = (LineAnnotation)parent.m.Annotations[i];

                        if (x.Type == LineAnnotationType.Horizontal)
                            dataGridView1.Rows[i].Cells[2].ReadOnly = true;
                        else
                            dataGridView1.Rows[i].Cells[2].ReadOnly = false;
                        if (x.Type == LineAnnotationType.Vertical)
                            dataGridView1.Rows[i].Cells[3].ReadOnly = true;
                        else
                            dataGridView1.Rows[i].Cells[3].ReadOnly = false;                        
                    }
                }
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); }
        }

        public void DeleteRow(int id)
        {
            if (dataGridView1.Rows.Count != 0)
            {
                dataGridView1.Rows.RemoveAt(id);
                UpdateGrid();
            }
        }

        private void bDeleteAnn_Click(object sender, EventArgs e)
        {
            try
            {
                int[] x = new int[dataGridView1.SelectedRows.Count];

                for (int i = 0; i < dataGridView1.SelectedRows.Count; i++)
                {
                        x[i] = dataGridView1.SelectedRows[i].Index;
                }

                Array.Sort(x);

                for (int i = x.Length-1; i >=0; i--)
                {
                    parent.AL.RemoveAt(x[i]);
                    parent.m.Annotations.RemoveAt(x[i]);
                    dataGridView1.Rows.RemoveAt(x[i]);

                    parent.CorrectionAnnID(0);
                }
                UpdateGrid();
                parent.plot1.InvalidatePlot(true);
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); }
        }

        private void bEditAnn_Click(object sender, EventArgs e)
        {
            bool isOpen = false;
            int pIndex = 0, lIndex = 0, tIndex = 0;
            string type = dataGridView1.Rows[dataGridView1.SelectedRows[0].Index].Cells[6].Value.ToString();
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                switch (dataGridView1.Rows[i].Cells[6].Value.ToString())
                {
                    case "PointAnnotation":                        
                        if (dataGridView1.SelectedRows[0].Index == i)
                        {
                            parent.точкаToolStripMenuItem.PerformClick();
                            parent.pp.PointList.SelectedItem = dataGridView1.Rows[i].Cells[0].Value;
                           // parent.pp.PointList.SelectedIndex = pIndex;
                            isOpen = true;
                        }
                        pIndex++;
                        break;
                    case "LineAnnotation":
                        if (dataGridView1.SelectedRows[0].Index == i)
                        {
                            parent.линияToolStripMenuItem.PerformClick();
                            parent.lp.LineList.SelectedItem = dataGridView1.Rows[i].Cells[0].Value;
                           // parent.lp.LineList.SelectedIndex = lIndex;
                            isOpen = true;
                        }
                        lIndex++;
                        break;
                    case "TextAnnotation":
                        if (dataGridView1.SelectedRows[0].Index == i)
                        {
                            parent.текстToolStripMenuItem.PerformClick();
                            parent.tp.TextList.SelectedItem = dataGridView1.Rows[i].Cells[0].Value;
                          //  parent.tp.TextList.SelectedIndex = tIndex;
                            isOpen = true;
                        }
                        tIndex++;
                        break;
                    case "RectangleAnnotation":
                        if (dataGridView1.SelectedRows[0].Index == i)
                        {
                            parent.областьToolStripMenuItem.PerformClick();
                            parent.ra.RectList.SelectedItem = dataGridView1.Rows[i].Cells[0].Value;
                           // parent.ra.RectList.SelectedIndex = tIndex;
                            isOpen = true;
                        }
                        tIndex++;
                        break;
                }
                if (isOpen) break;
            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;

                if (dataGridView1.SelectedRows.Count > 1)
                    bEditAnn.Enabled = false;
                else
                    bEditAnn.Enabled = true;

                if (parent.AL[index].isRectVisible)
                {
                    bAnnVisible.Text = "Скрыть";
                }
                else
                {
                    bAnnVisible.Text = "Отобразить";
                }
            }
        }

        private void bAnnVisible_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                var h = dataGridView1.HitTest(e.X, e.Y);
                if(h.ColumnIndex != -1 && h.RowIndex != -1)
                    dataGridView1.Rows[h.RowIndex].Selected = true;
            }
        }

        private void точкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                ToolStripMenuItem but = (ToolStripMenuItem)sender;
                int[] x = new int[0];

                for (int i = 0; i < parent.AL.Count; i++)
                {
                    switch (but.Text)
                    {
                        case "Точка":
                            if (parent.AL[i].AnnType == "PointAnnotation")
                            {
                                Array.Resize(ref x, x.Length + 1);
                                x[x.Length - 1] = i;
                            }
                            break;
                        case "Линия":
                            if (parent.AL[i].AnnType == "LineAnnotation")
                            {
                                Array.Resize(ref x, x.Length + 1);
                                x[x.Length - 1] = i;
                            }
                            break;
                        case "Текст":
                            if (parent.AL[i].AnnType == "TextAnnotation")
                            {
                                Array.Resize(ref x, x.Length + 1);
                                x[x.Length - 1] = i;
                            }
                            break;
                        case "Область":
                            if (parent.AL[i].AnnType == "RectangleAnnotation")
                            {
                                Array.Resize(ref x, x.Length + 1);
                                x[x.Length - 1] = i;
                            }
                            break;
                    }
                }                

                for (int i = x.Length - 1; i >= 0; i--)
                {
                    parent.AL.RemoveAt(x[i]);
                    parent.m.Annotations.RemoveAt(x[i]);
                    dataGridView1.Rows.RemoveAt(x[i]);
                }
                UpdateGrid();
                parent.plot1.InvalidatePlot(true);
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); }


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
                    ChangeAnnColor(sender, e.RowIndex);
                    parent.m.InvalidatePlot(true);
                }
            }
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            switch (e.ColumnIndex)
            {
                case 0:
                    ChangeAnnName(sender, e.RowIndex);
                    break;
                case 2:
                    ChangeAnnCoord(sender, e.RowIndex);
                    break;
                case 3: 
                    ChangeAnnCoord(sender, e.RowIndex);
                    break;
            }
            parent.m.InvalidatePlot(true);
        }

        /// <summary>
        /// Замена имени аннотации
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="rowIndex"></param>
        private void ChangeAnnName(object sender, int rowIndex)
        {
            switch (dataGridView1[6, rowIndex].Value.ToString())
            {
                case "PointAnnotation":
                    PointAnnotation x = (PointAnnotation)(parent.m.Annotations[((DataGridView)(sender))[0, rowIndex].RowIndex]);
                    x.Text = ((DataGridView)(sender))[0, rowIndex].Value.ToString();
                    //x.Tag = ((DataGridView)(sender))[0, rowIndex].Value.ToString();

                    //parent.AL[((DataGridView)(sender))[0, rowIndex].RowIndex].AnnTag = x.Tag.ToString();
                    parent.AL[((DataGridView)(sender))[0, rowIndex].RowIndex].AnnText = x.Text;

                    break;
                case "LineAnnotation":
                    LineAnnotation x1 = (LineAnnotation)(parent.m.Annotations[((DataGridView)(sender))[0, rowIndex].RowIndex]);
                    x1.Text = ((DataGridView)(sender))[0, rowIndex].Value.ToString();
                    //x1.Tag = ((DataGridView)(sender))[0, rowIndex].Value.ToString();
                    //parent.AL[((DataGridView)(sender))[0, rowIndex].RowIndex].AnnTag = x1.Tag.ToString();
                    parent.AL[((DataGridView)(sender))[0, rowIndex].RowIndex].AnnText = x1.Text;
                    break;
                case "TextAnnotation":
                    TextAnnotation x2 = (TextAnnotation)(parent.m.Annotations[((DataGridView)(sender))[0, rowIndex].RowIndex]);
                    x2.Tag = ((DataGridView)(sender))[0, rowIndex].Value.ToString();
                    parent.AL[((DataGridView)(sender))[0, rowIndex].RowIndex].AnnText = x2.Tag.ToString();
                    break;

                case "RectangleAnnotation":
                    RectangleAnnotation x3 = (RectangleAnnotation)(parent.m.Annotations[((DataGridView)(sender))[0, rowIndex].RowIndex]);
                    x3.Tag = ((DataGridView)(sender))[0, rowIndex].Value.ToString();
                    parent.AL[((DataGridView)(sender))[0, rowIndex].RowIndex].AnnText = x3.Tag.ToString();
                    break;
            }
        }

        /// <summary>
        /// Замена имени аннотации
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="rowIndex"></param>
        private void ChangeAnnColor(object sender, int rowIndex)
        {
            switch (dataGridView1[6, rowIndex].Value.ToString())
            {
                case "PointAnnotation":
                    PointAnnotation x = (PointAnnotation)(parent.m.Annotations[((DataGridView)(sender))[0, rowIndex].RowIndex]);
                    x.Fill = ((DataGridView)(sender))[1, rowIndex].Style.BackColor.ToOxyColor();
                    parent.AL[((DataGridView)(sender))[1, rowIndex].RowIndex].BackgroundColor = x.Fill;

                    break;
                case "LineAnnotation":
                    LineAnnotation x1 = (LineAnnotation)(parent.m.Annotations[((DataGridView)(sender))[0, rowIndex].RowIndex]);
                    x1.Color = ((DataGridView)(sender))[1, rowIndex].Style.BackColor.ToOxyColor();
                    parent.AL[((DataGridView)(sender))[1, rowIndex].RowIndex].BackgroundColor = x1.Color;
                    break;
                case "TextAnnotation":
                    TextAnnotation x2 = (TextAnnotation)(parent.m.Annotations[((DataGridView)(sender))[0, rowIndex].RowIndex]);
                    x2.TextColor = ((DataGridView)(sender))[1, rowIndex].Style.BackColor.ToOxyColor();
                    parent.AL[((DataGridView)(sender))[1, rowIndex].RowIndex].TextColor = x2.TextColor;
                    break;

                case "RectangleAnnotation":
                    RectangleAnnotation x3 = (RectangleAnnotation)(parent.m.Annotations[((DataGridView)(sender))[0, rowIndex].RowIndex]);
                    x3.Stroke = ((DataGridView)(sender))[1, rowIndex].Style.BackColor.ToOxyColor();
                    parent.AL[((DataGridView)(sender))[1, rowIndex].RowIndex].BackgroundColor = x3.Stroke;
                    break;
            }
        }

        /// <summary>
        /// Замена координат аннотации
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="rowIndex"></param>
        private void ChangeAnnCoord(object sender, int rowIndex)
        {
            switch (dataGridView1[6, rowIndex].Value.ToString())
            {
                case "PointAnnotation":
                    PointAnnotation x = (PointAnnotation)(parent.m.Annotations[((DataGridView)(sender))[0, rowIndex].RowIndex]);
                    x.X = Convert.ToDouble(((DataGridView)(sender))[2, rowIndex].Value);
                    x.Y = Convert.ToDouble(((DataGridView)(sender))[3, rowIndex].Value);
                    parent.AL[((DataGridView)(sender))[0, rowIndex].RowIndex].AnnX = x.X;
                    parent.AL[((DataGridView)(sender))[0, rowIndex].RowIndex].AnnY = x.Y;

                    break;
                case "LineAnnotation":
                    LineAnnotation x1 = (LineAnnotation)(parent.m.Annotations[((DataGridView)(sender))[0, rowIndex].RowIndex]);

                    if (x1.Type == LineAnnotationType.Horizontal)
                        ((DataGridView)(sender))[2, rowIndex].ReadOnly = true;
                    else
                        ((DataGridView)(sender))[2, rowIndex].ReadOnly = false;
                    if (x1.Type == LineAnnotationType.Vertical)
                        ((DataGridView)(sender))[3, rowIndex].ReadOnly = true;
                    else
                        ((DataGridView)(sender))[2, rowIndex].ReadOnly = false;

                    x1.X = Convert.ToDouble(((DataGridView)(sender))[2, rowIndex].Value);
                    x1.Y = Convert.ToDouble(((DataGridView)(sender))[3, rowIndex].Value);
                    parent.AL[((DataGridView)(sender))[0, rowIndex].RowIndex].AnnX = x1.X;
                    parent.AL[((DataGridView)(sender))[0, rowIndex].RowIndex].AnnY = x1.Y;
                    break;
                case "TextAnnotation":
                    TextAnnotation x2 = (TextAnnotation)(parent.m.Annotations[((DataGridView)(sender))[0, rowIndex].RowIndex]);
                    double _x =Convert.ToDouble(((DataGridView)(sender))[2, rowIndex].Value),
                        _y = Convert.ToDouble(((DataGridView)(sender))[3, rowIndex].Value);
                    x2.TextPosition = new OxyPlot.DataPoint(_x, _y);
                    parent.AL[((DataGridView)(sender))[0, rowIndex].RowIndex].AnnX = _x;
                    parent.AL[((DataGridView)(sender))[0, rowIndex].RowIndex].AnnY = _y;
                    break;

                case "RectangleAnnotation":
                    RectangleAnnotation x3 = (RectangleAnnotation)(parent.m.Annotations[((DataGridView)(sender))[0, rowIndex].RowIndex]);
                    double _x1 =Convert.ToDouble(((DataGridView)(sender))[2, rowIndex].Value),
                        _y1 = Convert.ToDouble(((DataGridView)(sender))[3, rowIndex].Value);
                    x3.TextPosition = new OxyPlot.DataPoint(_x1, _y1);
                    parent.AL[((DataGridView)(sender))[0, rowIndex].RowIndex].AnnX = _x1;
                    parent.AL[((DataGridView)(sender))[0, rowIndex].RowIndex].AnnY = _y1;
                    break;
            }
        }

        private void отобразитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < dataGridView1.SelectedRows.Count; i++)
                {
                    int index = dataGridView1.SelectedRows[i].Index;

                    switch (parent.AL[index].AnnType)
                    {
                        case "PointAnnotation":
                            ((PointAnnotation)parent.m.Annotations[index]).Fill = parent.AL[index].StrokeColor;
                            ((PointAnnotation)parent.m.Annotations[index]).TextColor = Color.Black.ToOxyColor();
                            break;
                        case "LineAnnotation":
                            ((LineAnnotation)parent.m.Annotations[index]).Color = parent.AL[index].StrokeColor;
                            ((LineAnnotation)parent.m.Annotations[index]).TextColor = Color.Black.ToOxyColor();
                            break;
                        case "TextAnnotation":
                            ((TextAnnotation)parent.m.Annotations[index]).TextColor = parent.AL[index].TextColor;
                            ((TextAnnotation)parent.m.Annotations[index]).Stroke = parent.AL[index].StrokeColor;
                            ((TextAnnotation)parent.m.Annotations[index]).Background = parent.AL[index].BackgroundColor;
                            break;
                        case "RectangleAnnotation":
                            ((RectangleAnnotation)parent.m.Annotations[index]).TextColor = parent.AL[index].TextColor;
                            ((RectangleAnnotation)parent.m.Annotations[index]).Stroke = parent.AL[index].StrokeColor;
                            break;
                    }
                    parent.AL[index].isRectVisible = true;                    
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
                for (int i = 0; i < dataGridView1.SelectedRows.Count; i++)
                {
                    int index = dataGridView1.SelectedRows[i].Index;

                    switch (parent.AL[index].AnnType)
                    {
                        case "PointAnnotation":
                            ((PointAnnotation)parent.m.Annotations[index]).Fill = Color.Transparent.ToOxyColor();
                            ((PointAnnotation)parent.m.Annotations[index]).TextColor = Color.Transparent.ToOxyColor();
                            break;
                        case "LineAnnotation":
                            ((LineAnnotation)parent.m.Annotations[index]).Color = Color.Transparent.ToOxyColor();
                            ((LineAnnotation)parent.m.Annotations[index]).TextColor = Color.Transparent.ToOxyColor();
                            break;
                        case "TextAnnotation":
                            ((TextAnnotation)parent.m.Annotations[index]).TextColor = Color.Transparent.ToOxyColor();
                            ((TextAnnotation)parent.m.Annotations[index]).Stroke = Color.Transparent.ToOxyColor();
                            ((TextAnnotation)parent.m.Annotations[index]).Background = Color.Transparent.ToOxyColor();
                            break;
                        case "RectangleAnnotation":
                            ((RectangleAnnotation)parent.m.Annotations[index]).TextColor = Color.Transparent.ToOxyColor();
                            ((RectangleAnnotation)parent.m.Annotations[index]).Stroke = Color.Transparent.ToOxyColor();
                            break;
                    }
                    parent.AL[index].isRectVisible = false;                    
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
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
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
                    parent.AL[i].isRectVisible = true;                   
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
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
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
                    parent.AL[i].isRectVisible = false;                    
                }
                UpdateGrid();
                parent.m.InvalidatePlot(true);
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, ex.ToString()); }
        }

        private void вБуферToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (cl == null || cl.IsDisposed)
                cl = new ClipBoardForm(this);

            cl.Show();
        }

    }
}
