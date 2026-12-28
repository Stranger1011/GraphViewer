using Krypton.Toolkit;
using ScottAnnotation;
using ScottPlot.Plottables;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gyro2.GraphViewer
{
    public partial class PlottablesList : KryptonForm
    {
        MainGraph f;
        public PlottablesList(MainGraph _f)
        {
            f = _f;
            InitializeComponent();
        }

        private void PlottablesList_Load(object sender, EventArgs e)
        {
            cbFields.Items.Clear();

            for (int i = 0; i < f.Plot.Multiplot.Subplots.Count; i++)
            {
                cbFields.Items.Add("Поле" + (i + 1).ToString());
            }

            if(cbFields.Items.Count>0) cbFields.SelectedIndex = 0;


            dgv.CellEndEdit += (s, ex) =>
            {
                try
                {
                    if (Header.ValuesPrimary.Heading == "Графики")
                    {
                        #region --Графики--


                        if (ex.ColumnIndex == 1)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null && !string.IsNullOrEmpty(cell.Value.ToString()))
                            {
                                lastText = ((ScottSeries)dgv["object", ex.RowIndex].Value).LegendText;
                                endText = cell.EditedFormattedValue.ToString();

                                TreeNode parentNode = f.TreeData.SelectedNode;
                                while (parentNode.Parent != null)
                                    parentNode = parentNode.Parent;

                                int t1 = f.TreeData.Nodes.IndexOf(parentNode);

                                TreeNode newNode = CheckTree(f.TreeData.Nodes, cell.EditedFormattedValue.ToString());

                                TreeNode lastNode = CheckTree(f.TreeData.Nodes, ((ScottSeries)dgv["object", ex.RowIndex].Value).LegendText);
                                if (newNode == null)
                                {

                                    // TreeNode node = t.Nodes.Find(((ScottSeries)dgv["object", e.RowIndex].Value).LegendText, true).Where(q => q.Text == ((ScottSeries)dgv["object", e.RowIndex].Value).LegendText).First();
                                    lastNode.Text = cell.Value.ToString();
                                    lastNode.Name = cell.Value.ToString();

                                    ((ScottSeries)dgv["object", ex.RowIndex].Value).LegendText = cell.Value.ToString();
                                    f.Plot.Refresh();
                                    isChanged = false;
                                }
                                else
                                {
                                    dgv[ex.ColumnIndex, ex.RowIndex].Value = lastText;
                                }
                            }
                        }
                        #endregion
                    }

                    if (Header.ValuesPrimary.Heading == "Маркер")
                    {
                        #region --Маркеры--
                        if (ex.ColumnIndex == 1)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null && !string.IsNullOrEmpty(cell.Value.ToString()))
                            {
                                ((MarkerText)dgv["object", ex.RowIndex].Value).MarkerName = cell.Value.ToString();
                                ((MarkerText)dgv["object", ex.RowIndex].Value).text.Text = cell.Value.ToString();

                                if (((MarkerText)dgv["object", ex.RowIndex].Value).isVisibleCoord)
                                {
                                    ((MarkerText)dgv["object", ex.RowIndex].Value).text.LabelText = ((MarkerText)dgv["object", ex.RowIndex].Value).text.Text + ((MarkerText)dgv["object", ex.RowIndex].Value).text.CoordText;
                                    ((MarkerText)dgv["object", ex.RowIndex].Value).text.LabelOffsetY = ((MarkerText)dgv["object", ex.RowIndex].Value).MarkerSize / 2 + 30;
                                }
                                else
                                {
                                    ((MarkerText)dgv["object", ex.RowIndex].Value).text.LabelText = ((MarkerText)dgv["object", ex.RowIndex].Value).text.Text;
                                    ((MarkerText)dgv["object", ex.RowIndex].Value).text.LabelOffsetY = ((MarkerText)dgv["object", ex.RowIndex].Value).MarkerSize / 2 + 14;
                                }

                                f.Plot.Refresh();
                                isChanged = false;
                            }
                        }

                        if (ex.ColumnIndex == 2)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null && !string.IsNullOrEmpty(cell.Value.ToString()))
                            {
                                double c = double.Parse(cell.Value.ToString());
                                MarkerText mark = (MarkerText)dgv["object", ex.RowIndex].Value;

                                mark.SetPosition(c, mark.Y);
                                mark.text.LabelText = mark.MarkerName + String.Format("\nx:{0}\ny:{1}", c, mark.Y);

                                if (mark.isVisibleCoord)
                                {
                                    mark.text.LabelText = mark.text.Text + mark.text.CoordText;
                                    mark.text.LabelOffsetY = mark.MarkerSize / 2 + 30;
                                }
                                else
                                {
                                    mark.text.LabelText = mark.text.Text;
                                    mark.text.LabelOffsetY = mark.MarkerSize / 2 + 14;
                                }

                                f.Plot.Refresh();
                                isChanged = false;
                            }
                        }

                        if (ex.ColumnIndex == 3)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            MarkerText mark = (MarkerText)dgv["object", ex.RowIndex].Value;
                            lastText = mark.Y.ToString();

                            if (cell != null && !string.IsNullOrEmpty(cell.Value.ToString()) && double.Parse(dgv.Rows[ex.RowIndex].Cells[5].Value.ToString()) < 0)
                            {


                                double c = double.Parse(cell.Value.ToString());
                                mark.SetPosition(mark.X, c);
                                mark.text.LabelText = mark.MarkerName + String.Format("\nx:{0}\ny:{1}", mark.X, c);

                                if (mark.isVisibleCoord)
                                {
                                    mark.text.LabelText = mark.text.Text + mark.text.CoordText;
                                    mark.text.LabelOffsetY = mark.MarkerSize / 2 + 30;
                                }
                                else
                                {
                                    mark.text.LabelText = mark.text.Text;
                                    mark.text.LabelOffsetY = mark.MarkerSize / 2 + 14;
                                }

                                f.Plot.Refresh();
                                isChanged = false;
                            }
                            else
                                cell.Value = lastText;

                        }

                        if (ex.ColumnIndex == 5)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            MarkerText mark = (MarkerText)dgv["object", ex.RowIndex].Value;
                            lastText = mark.GraphIndex.ToString();

                            if (cell != null && !string.IsNullOrEmpty(cell.Value.ToString()) && !string.IsNullOrEmpty(dgv.Rows[ex.RowIndex].Cells[4].Value.ToString()))
                            {
                                double c = double.Parse(cell.Value.ToString());
                                ScottSeries series = f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<ScottSeries>().Where(q => q.LegendText == mark.GraphName).First();

                                if (series != null && series.Data.Count >= (int)c)
                                {
                                    mark.SetPosition(series._xs[(int)c], series._ys[(int)c]);
                                    mark.text.LabelText = mark.MarkerName + String.Format("\nx:{0}\ny:{1}", series._xs[(int)c], series._ys[(int)c]);
                                    mark.GraphIndex = (int)c;
                                    if (mark.isVisibleCoord)
                                    {
                                        mark.text.LabelText = mark.text.Text + mark.text.CoordText;
                                        mark.text.LabelOffsetY = mark.MarkerSize / 2 + 30;
                                    }
                                    else
                                    {
                                        mark.text.LabelText = mark.text.Text;
                                        mark.text.LabelOffsetY = mark.MarkerSize / 2 + 14;
                                    }

                                    f.Plot.Refresh();
                                    isChanged = false;
                                }
                            }
                            else
                                cell.Value = lastText;

                        }
                        #endregion
                    }

                    if (Header.ValuesPrimary.Heading == "Текст")
                    {
                        #region --Текст--
                        if (ex.ColumnIndex == 1)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null && !string.IsNullOrEmpty(cell.Value.ToString()))
                            {
                                ((Text)dgv["object", ex.RowIndex].Value).LabelText = cell.Value.ToString();

                                f.Plot.Refresh();
                                isChanged = false;
                            }
                        }

                        if (ex.ColumnIndex == 2)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null && !string.IsNullOrEmpty(cell.Value.ToString()))
                            {
                                double c = double.Parse(cell.Value.ToString());
                                Text text = (Text)dgv["object", ex.RowIndex].Value;

                                text.Location = new ScottPlot.Coordinates(c, text.Location.Y);
                                f.Plot.Refresh();
                                isChanged = false;
                            }
                        }

                        if (ex.ColumnIndex == 3)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null && !string.IsNullOrEmpty(cell.Value.ToString()))
                            {
                                double c = double.Parse(cell.Value.ToString());
                                Text text = (Text)dgv["object", ex.RowIndex].Value;

                                text.Location = new ScottPlot.Coordinates(text.Location.X, c);
                                f.Plot.Refresh();
                                isChanged = false;
                            }
                        }
                        #endregion
                    }

                    if (Header.ValuesPrimary.Heading == "Линия")
                    {
                        #region --Линия--
                        if (ex.ColumnIndex == 2)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null)
                            {
                                switch ((dgv["object", ex.RowIndex].Value).GetType().Name)
                                {
                                    case "HorizLine":
                                        cell.Value = "";
                                        break;

                                    case "VertLine":
                                        double c1 = double.Parse(cell.Value.ToString());
                                        VertLine vl = (VertLine)dgv["object", ex.RowIndex].Value;

                                        vl.X = c1;
                                        f.Plot.Refresh();
                                        break;
                                }
                            }
                        }

                        if (ex.ColumnIndex == 3)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null)
                            {
                                switch ((dgv["object", ex.RowIndex].Value).GetType().Name)
                                {
                                    case "HorizLine":
                                        double c = double.Parse(cell.Value.ToString());
                                        HorizLine hl = (HorizLine)dgv["object", ex.RowIndex].Value;

                                        isChanged = false;
                                        hl.Y = c;
                                        f.Plot.Refresh();
                                        break;

                                    case "VertLine":
                                        cell.Value = "";
                                        break;
                                }
                            }

                        }

                        if (ex.ColumnIndex == 4)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null)
                            {
                                switch ((dgv["object", ex.RowIndex].Value).GetType().Name)
                                {
                                    case "HorizLine":
                                        ((HorizLine)dgv["object", ex.RowIndex].Value).Text = cell.Value.ToString();

                                        f.Plot.Refresh();
                                        break;

                                    case "VertLine":
                                        ((VertLine)dgv["object", ex.RowIndex].Value).Text = cell.Value.ToString();

                                        f.Plot.Refresh();
                                        break;
                                }
                            }
                        }


                        #endregion
                    }

                    if (Header.ValuesPrimary.Heading == "Диапазон")
                    {
                        #region --Диапазон--
                        if (ex.ColumnIndex == 2)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null)
                            {
                                switch ((dgv["object", ex.RowIndex].Value).GetType().Name)
                                {
                                    case "HorizontalSpan":
                                        double c = double.Parse(cell.Value.ToString());
                                        HorizontalSpan hs = (HorizontalSpan)dgv["object", ex.RowIndex].Value;

                                        hs.X1 = c;
                                        f.Plot.Refresh();
                                        break;

                                    case "VerticalSpan":
                                        double c1 = double.Parse(cell.Value.ToString());
                                        VerticalSpan vl = (VerticalSpan)dgv["object", ex.RowIndex].Value;

                                        vl.Y1 = c1;
                                        f.Plot.Refresh();
                                        break;
                                }

                                LoadSpan();
                            }
                        }

                        if (ex.ColumnIndex == 3)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null)
                            {
                                switch ((dgv["object", ex.RowIndex].Value).GetType().Name)
                                {
                                    case "HorizontalSpan":
                                        double c = double.Parse(cell.Value.ToString());
                                        HorizontalSpan hs = (HorizontalSpan)dgv["object", ex.RowIndex].Value;

                                        hs.X2 = c;
                                        f.Plot.Refresh();
                                        break;

                                    case "VerticalSpan":
                                        double c1 = double.Parse(cell.Value.ToString());
                                        VerticalSpan vl = (VerticalSpan)dgv["object", ex.RowIndex].Value;

                                        vl.Y2 = c1;
                                        f.Plot.Refresh();
                                        break;
                                }
                                LoadSpan();
                            }

                        }
                        #endregion
                    }

                    if (Header.ValuesPrimary.Heading == "Комментарий")
                    {
                        #region --Комментарий--
                        if (ex.ColumnIndex == 1)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null && !string.IsNullOrEmpty(cell.Value.ToString()))
                            {
                                ((Tooltip)dgv["object", ex.RowIndex].Value).LabelText = cell.Value.ToString();
                                f.Plot.Refresh();
                                isChanged = false;
                            }
                        }

                        if (ex.ColumnIndex == 2)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null && !string.IsNullOrEmpty(cell.Value.ToString()))
                            {
                                Tooltip tool = (Tooltip)dgv["object", ex.RowIndex].Value;
                                double c = double.Parse(cell.Value.ToString());
                                tool.LabelLocation = new ScottPlot.Coordinates(c, tool.LabelLocation.Y);
                                f.Plot.Refresh();
                                isChanged = false;
                            }
                        }

                        if (ex.ColumnIndex == 3)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null && !string.IsNullOrEmpty(cell.Value.ToString()))
                            {
                                Tooltip tool = (Tooltip)dgv["object", ex.RowIndex].Value;
                                double c = double.Parse(cell.Value.ToString());
                                tool.LabelLocation = new ScottPlot.Coordinates(tool.LabelLocation.X, c);
                                f.Plot.Refresh();
                                isChanged = false;
                            }

                        }
                        if (ex.ColumnIndex == 4)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null && !string.IsNullOrEmpty(cell.Value.ToString()))
                            {
                                Tooltip tool = (Tooltip)dgv["object", ex.RowIndex].Value;
                                double c = double.Parse(cell.Value.ToString());
                                tool.TipLocation = new ScottPlot.Coordinates(c, tool.LabelLocation.Y);
                                f.Plot.Refresh();
                                isChanged = false;
                            }
                        }

                        if (ex.ColumnIndex == 5)
                        {
                            var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                            if (cell != null && !string.IsNullOrEmpty(cell.Value.ToString()))
                            {
                                Tooltip tool = (Tooltip)dgv["object", ex.RowIndex].Value;
                                double c = double.Parse(cell.Value.ToString());
                                tool.TipLocation = new ScottPlot.Coordinates(tool.LabelLocation.X, c);
                                f.Plot.Refresh();
                                isChanged = false;
                            }

                        }
                        #endregion
                    }

                }
                catch (Exception ex1)
                { f.iw.ErrorInformation("Ошибка изменения параметра", "Проверьте правильность ввода данных.\n" + ex1.Message, true); }
            };

            dgv.CellClick += (s, ex) =>
            {
                if (Header.ValuesPrimary.Heading == "Графики")
                {
                    #region --Графики--
                
                    ScottSeries ser = (ScottSeries)dgv["object", ex.RowIndex].Value;
                    if (ex.ColumnIndex == 0)
                    {

                        var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                        if (cell != null)
                        {
                            if (ser.IsVisible)
                            {
                                cell.Style.BackColor = Color.Red;
                                cell.Style.SelectionBackColor = Color.Red;

                                TreeNode newNode = CheckTree(f.TreeData.Nodes, ser.LegendText);
                                newNode.ImageIndex = 14;
                                newNode.SelectedImageIndex = 14;

                                ser.IsVisible = false;

                                foreach (MarkerText marker in f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<MarkerText>().Where(q => q.GraphName == ser.LegendText))
                                {
                                    marker.IsVisible = false;
                                    if (marker.text != null)
                                        marker.text.IsVisible = false;
                                    /*Plot.Multiplot.GetPlot(t).MoveToTop(marker);
                                    Plot.Multiplot.GetPlot(t).MoveToTop(marker.text);*/
                                }

                                f.Plot.Refresh();
                            }
                            else
                            {
                                cell.Style.BackColor = Color.Green;
                                cell.Style.SelectionBackColor = Color.Green;

                                TreeNode newNode = CheckTree(f.TreeData.Nodes, ser.LegendText);
                                newNode.ImageIndex = 13;
                                newNode.SelectedImageIndex = 13;

                                ser.IsVisible = true;


                                foreach (MarkerText marker in f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<MarkerText>().Where(q => q.GraphName == ser.LegendText))
                                {
                                    marker.IsVisible = true;
                                    if (marker.text != null)
                                        marker.text.IsVisible = true;
                                    /*Plot.Multiplot.GetPlot(t).MoveToTop(marker);
                                    Plot.Multiplot.GetPlot(t).MoveToTop(marker.text);*/
                                }
                                f.Plot.Refresh();
                            }
                        }

                        LoadGraphs();
                    }

                    if (ex.ColumnIndex == 2)
                    {
                        var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                        if (cell != null)
                        {
                            ColorDialog cd = new ColorDialog();
                            cd.Color = cell.Style.BackColor;

                            if (cd.ShowDialog() == DialogResult.OK)
                            {
                                cell.Style.BackColor = cd.Color;
                                cell.Style.SelectionBackColor = cd.Color;

                                ((ScottSeries)dgv["object", ex.RowIndex].Value).Color = ScottPlot.Color.FromColor(cd.Color);
                                f.Plot.Refresh();
                            }
                        }
                    }
                    #endregion
                }

                if (Header.ValuesPrimary.Heading == "Маркер")
                {
                    #region --Маркеры--

                    if (ex.ColumnIndex == 0)
                    {
                        var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                        if (cell != null)
                        {
                            if (((MarkerText)dgv["object", ex.RowIndex].Value).IsVisible)
                            {
                                cell.Style.BackColor = Color.Red;
                                cell.Style.SelectionBackColor = Color.Red;

                                ((MarkerText)dgv["object", ex.RowIndex].Value).IsVisible = false;

                                f.Plot.Refresh();
                            }
                            else
                            {
                                cell.Style.BackColor = Color.Green;
                                cell.Style.SelectionBackColor = Color.Green;

                                ((MarkerText)dgv["object", ex.RowIndex].Value).IsVisible = true;
                                f.Plot.Refresh();
                            }
                        }

                        LoadMarkers();
                    }

                    if (ex.ColumnIndex == 6)
                    {
                        var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                        if (cell != null)
                        {
                            ColorDialog cd = new ColorDialog();
                            cd.Color = cell.Style.BackColor;

                            if (cd.ShowDialog() == DialogResult.OK)
                            {
                                cell.Style.BackColor = cd.Color;
                                cell.Style.SelectionBackColor = cd.Color;

                                ((MarkerText)dgv["object", ex.RowIndex].Value).Color = ScottPlot.Color.FromColor(cd.Color);
                                f.Plot.Refresh();
                            }
                        }
                    }
                    #endregion
                }

                if (Header.ValuesPrimary.Heading == "Текст")
                {
                    #region --Текст--

                    if (ex.ColumnIndex == 0)
                    {
                        var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                        if (cell != null)
                        {
                            if (((Text)dgv["object", ex.RowIndex].Value).IsVisible)
                            {
                                cell.Style.BackColor = Color.Red;
                                cell.Style.SelectionBackColor = Color.Red;

                                ((Text)dgv["object", ex.RowIndex].Value).IsVisible = false;

                                f.Plot.Refresh();
                            }
                            else
                            {
                                cell.Style.BackColor = Color.Green;
                                cell.Style.SelectionBackColor = Color.Green;

                                ((Text)dgv["object", ex.RowIndex].Value).IsVisible = true;
                                f.Plot.Refresh();
                            }
                        }

                        LoadText();
                    }

                    if (ex.ColumnIndex == 4)
                    {
                        var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                        if (cell != null)
                        {
                            ColorDialog cd = new ColorDialog();
                            cd.Color = cell.Style.BackColor;

                            if (cd.ShowDialog() == DialogResult.OK)
                            {
                                cell.Style.BackColor = cd.Color;
                                cell.Style.SelectionBackColor = cd.Color;

                                ((Text)dgv["object", ex.RowIndex].Value).LabelFontColor = ScottPlot.Color.FromColor(cd.Color);
                                f.Plot.Refresh();
                            }
                        }
                    }
                    #endregion
                }

                if (Header.ValuesPrimary.Heading == "Линия")
                {
                    #region --Линия--

                    if (ex.ColumnIndex == 0)
                    {
                        var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                        if (cell != null)
                        {
                            switch ((dgv["object", ex.RowIndex].Value).GetType().Name)
                            {
                                case "HorizLine":
                                    if (((HorizLine)dgv["object", ex.RowIndex].Value).IsVisible)
                                    {
                                        cell.Style.BackColor = Color.Red;
                                        cell.Style.SelectionBackColor = Color.Red;

                                        ((HorizLine)dgv["object", ex.RowIndex].Value).IsVisible = false;

                                        f.Plot.Refresh();
                                    }
                                    else
                                    {
                                        cell.Style.BackColor = Color.Green;
                                        cell.Style.SelectionBackColor = Color.Green;

                                        ((HorizLine)dgv["object", ex.RowIndex].Value).IsVisible = true;
                                        f.Plot.Refresh();
                                    }
                                    break;

                                case "VertLine":
                                    if (((VertLine)dgv["object", ex.RowIndex].Value).IsVisible)
                                    {
                                        cell.Style.BackColor = Color.Red;
                                        cell.Style.SelectionBackColor = Color.Red;

                                        ((VertLine)dgv["object", ex.RowIndex].Value).IsVisible = false;

                                        f.Plot.Refresh();
                                    }
                                    else
                                    {
                                        cell.Style.BackColor = Color.Green;
                                        cell.Style.SelectionBackColor = Color.Green;

                                        ((VertLine)dgv["object", ex.RowIndex].Value).IsVisible = true;
                                        f.Plot.Refresh();
                                    }
                                    break;
                            }
                        }

                        LoadLine();
                    }

                    if (ex.ColumnIndex == 5)
                    {
                        var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                        if (cell != null)
                        {
                            switch ((dgv["object", ex.RowIndex].Value).GetType().Name)
                            {
                                case "HorizLine":
                                    ColorDialog cd = new ColorDialog();
                                    cd.Color = cell.Style.BackColor;

                                    if (cd.ShowDialog() == DialogResult.OK)
                                    {
                                        cell.Style.BackColor = cd.Color;
                                        cell.Style.SelectionBackColor = cd.Color;

                                        ((HorizLine)dgv["object", ex.RowIndex].Value).Color = ScottPlot.Color.FromColor(cd.Color);
                                        f.Plot.Refresh();
                                    }
                                    break;

                                case "VertLine":
                                    ColorDialog cd1 = new ColorDialog();
                                    cd1.Color = cell.Style.BackColor;

                                    if (cd1.ShowDialog() == DialogResult.OK)
                                    {
                                        cell.Style.BackColor = cd1.Color;
                                        cell.Style.SelectionBackColor = cd1.Color;

                                        ((VertLine)dgv["object", ex.RowIndex].Value).Color = ScottPlot.Color.FromColor(cd1.Color);
                                        f.Plot.Refresh();
                                    }
                                    break;
                            }
                        }
                    }
                    #endregion
                }

                if (Header.ValuesPrimary.Heading == "Диапазон")
                {
                    #region --Диапазон--

                    if (ex.ColumnIndex == 0)
                    {
                        var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                        if (cell != null)
                        {
                            switch ((dgv["object", ex.RowIndex].Value).GetType().Name)
                            {
                                case "HorizontalSpan":
                                    if (((HorizontalSpan)dgv["object", ex.RowIndex].Value).IsVisible)
                                    {
                                        cell.Style.BackColor = Color.Red;
                                        cell.Style.SelectionBackColor = Color.Red;

                                        ((HorizontalSpan)dgv["object", ex.RowIndex].Value).IsVisible = false;

                                        f.Plot.Refresh();
                                    }
                                    else
                                    {
                                        cell.Style.BackColor = Color.Green;
                                        cell.Style.SelectionBackColor = Color.Green;

                                        ((HorizontalSpan)dgv["object", ex.RowIndex].Value).IsVisible = true;
                                        f.Plot.Refresh();
                                    }
                                    break;

                                case "VerticalSpan":
                                    if (((VerticalSpan)dgv["object", ex.RowIndex].Value).IsVisible)
                                    {
                                        cell.Style.BackColor = Color.Red;
                                        cell.Style.SelectionBackColor = Color.Red;

                                        ((VerticalSpan)dgv["object", ex.RowIndex].Value).IsVisible = false;

                                        f.Plot.Refresh();
                                    }
                                    else
                                    {
                                        cell.Style.BackColor = Color.Green;
                                        cell.Style.SelectionBackColor = Color.Green;

                                        ((VerticalSpan)dgv["object", ex.RowIndex].Value).IsVisible = true;
                                        f.Plot.Refresh();
                                    }
                                    break;
                            }
                        }

                        LoadSpan();
                    }

                    if (ex.ColumnIndex == 5)
                    {
                        var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                        if (cell != null)
                        {
                            switch ((dgv["object", ex.RowIndex].Value).GetType().Name)
                            {
                                case "HorizontalSpan":
                                    ColorDialog cd = new ColorDialog();
                                    cd.Color = cell.Style.BackColor;

                                    if (cd.ShowDialog() == DialogResult.OK)
                                    {
                                        cell.Style.BackColor = cd.Color;
                                        cell.Style.SelectionBackColor = cd.Color;

                                        ((HorizontalSpan)dgv["object", ex.RowIndex].Value).FillColor = ScottPlot.Color.FromColor(cd.Color).WithAlpha(((HorizontalSpan)dgv["object", ex.RowIndex].Value).FillColor.Alpha);
                                        f.Plot.Refresh();
                                    }
                                    break;

                                case "VerticalSpan":
                                    ColorDialog cd1 = new ColorDialog();
                                    cd1.Color = cell.Style.BackColor;

                                    if (cd1.ShowDialog() == DialogResult.OK)
                                    {
                                        cell.Style.BackColor = cd1.Color;
                                        cell.Style.SelectionBackColor = cd1.Color;

                                        ((VerticalSpan)dgv["object", ex.RowIndex].Value).FillColor = ScottPlot.Color.FromColor(cd1.Color).WithAlpha(((HorizontalSpan)dgv["object", ex.RowIndex].Value).FillColor.Alpha);
                                        f.Plot.Refresh();
                                    }
                                    break;
                            }
                        }
                    }
                    #endregion
                }

                if (Header.ValuesPrimary.Heading == "Комментарий")
                {
                    #region --Комментарий--

                    if (ex.ColumnIndex == 0)
                    {
                        var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                        if (cell != null)
                        {
                            if (((Tooltip)dgv["object", ex.RowIndex].Value).IsVisible)
                            {
                                cell.Style.BackColor = Color.Red;
                                cell.Style.SelectionBackColor = Color.Red;

                                ((Tooltip)dgv["object", ex.RowIndex].Value).IsVisible = false;

                                f.Plot.Refresh();
                            }
                            else
                            {
                                cell.Style.BackColor = Color.Green;
                                cell.Style.SelectionBackColor = Color.Green;

                                ((Tooltip)dgv["object", ex.RowIndex].Value).IsVisible = true;
                                f.Plot.Refresh();
                            }
                        }
                        LoadTooltip();
                    }

                    if (ex.ColumnIndex == 6)
                    {
                        var cell = dgv.Rows[ex.RowIndex].Cells[ex.ColumnIndex];

                        if (cell != null)
                        {
                            ColorDialog cd = new ColorDialog();
                            cd.Color = cell.Style.BackColor;

                            if (cd.ShowDialog() == DialogResult.OK)
                            {
                                cell.Style.BackColor = cd.Color;
                                cell.Style.SelectionBackColor = cd.Color;

                                ((Tooltip)dgv["object", ex.RowIndex].Value).LabelFontColor = ScottPlot.Color.FromColor(cd.Color);
                                f.Plot.Refresh();
                            }
                        }
                    }
                    #endregion
                }
            };

        }

        private void ListItems_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            try
            {
                switch (e.Item.Tag.ToString())
                {
                    case "graph":
                        SetGraphParams(e.Item); LoadGraphs();
                        break;
                    case "marker":
                        SetMarkerParams(e.Item); LoadMarkers();
                        break;
                    case "text":
                        SetTextParams(e.Item); LoadText();
                        break;
                    case "line":
                        SetLineParams(e.Item); LoadLine();
                        break;
                    case "span":
                        SetSpanParams(e.Item); LoadSpan();
                        break;
                    case "comm":
                        SetTooltipParams(e.Item); LoadTooltip();
                        break;
                    case "bracket":
                        SetBracketParams(e.Item); LoadBracket();
                        break;
                }
                dgv.ClearSelection();
                Header.ValuesSecondary.Heading = $"Количество элементов:{dgv.RowCount}";
            }
            catch (Exception ex)
            {
                f.iw.ErrorInformation("Ошибка", "Ошибка загрузки параметров:\n" + ex.ToString(), true);
            }
            
        }

        #region --Графики--
        TreeNode rNode = null;
        string lastText = "", endText = "";
        bool isChanged = false;
        private TreeNode CheckTree(TreeNodeCollection nodes, string s)
        {
            
            foreach (TreeNode node in nodes)
            {
                if (node.Text == s)
                {
                    rNode = node;
                    return node;
                }
                else
                    rNode = null;

                if (node.Nodes.Count > 0)
                    if (CheckTree(node.Nodes, s) != null)
                        break;
            }

            return rNode;
        }


        /// <summary>
        /// Заполнение таблицы под маркеры
        /// </summary>
        private void SetGraphParams(ListViewItem item)
        {
            dgv.Rows.Clear();
            dgv.Columns.Clear();
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.AutoGenerateColumns = false;

            dgv.CellClick += null;
            dgv.CellEndEdit += null;
            dgv.CellValidating += null;

            Header.ValuesPrimary.Heading = "Графики";
            Header.ValuesPrimary.Image = imageList1.Images[item.ImageIndex];

            DataGridViewTextBoxColumn _col = new DataGridViewTextBoxColumn();
            _col.HeaderText = "Видимость*";
            _col.Width = 30;
            _col.ReadOnly = true;
            dgv.Columns.Add(_col);

            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.HeaderText = "Наименование*";
            col.Width = 150;
            dgv.Columns.Add(col);

            DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            col1.HeaderText = "Цвет*";
            col1.Width = 120;
            col1.ReadOnly = true;
            dgv.Columns.Add(col1);

            DataGridViewTextBoxColumn col6 = new DataGridViewTextBoxColumn();
            col6.Name = "object";
            col6.HeaderText = "-";
            col6.Width = 100;
            col6.Visible = false;
            dgv.Columns.Add(col6);

            DataGridViewTextBoxColumn colX1 = new DataGridViewTextBoxColumn();
            colX1.HeaderText = "Мин.Х";
            colX1.Width = 120;
            col1.ReadOnly = true;
            dgv.Columns.Add(colX1);

            DataGridViewTextBoxColumn colX2 = new DataGridViewTextBoxColumn();
            colX2.HeaderText = "Макс.X";
            colX2.Width = 120;
            col1.ReadOnly = true;
            dgv.Columns.Add(colX2);

            DataGridViewTextBoxColumn colY1 = new DataGridViewTextBoxColumn();
            colY1.HeaderText = "Мин.Y";
            colY1.Width = 120;
            col1.ReadOnly = true;
            dgv.Columns.Add(colY1);

            DataGridViewTextBoxColumn colY2 = new DataGridViewTextBoxColumn();
            colY2.HeaderText = "Макс.Y";
            colY2.Width = 120;
            col1.ReadOnly = true;
            dgv.Columns.Add(colY2);

            DataGridViewTextBoxColumn colMid = new DataGridViewTextBoxColumn();
            colMid.HeaderText = "Ср.значение";
            colMid.Width = 120;
            col1.ReadOnly = true;
            dgv.Columns.Add(colMid);


            /*if (Header.ValuesPrimary.Heading == "Графики")
            {
                dgv.CellValidating += (s, e) =>
             {
                 /* if (e.ColumnIndex == 1)
                  {
                      var cell = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex];

                      if (cell != null && !string.IsNullOrEmpty(cell.Value.ToString()))
                      {
                          lastText = ((ScottSeries)dgv["object", e.RowIndex].Value).LegendText;
                          endText = cell.EditedFormattedValue.ToString();

                          TreeNode parentNode = f.TreeData.SelectedNode;
                          while (parentNode.Parent != null)
                              parentNode = parentNode.Parent;

                          int t1 = f.TreeData.Nodes.IndexOf(parentNode);

                          TreeNode newNode = CheckTree(f.TreeData.Nodes, cell.EditedFormattedValue.ToString());

                          TreeNode lastNode = CheckTree(f.TreeData.Nodes, ((ScottSeries)dgv["object", e.RowIndex].Value).LegendText);
                          if (newNode == null)
                          {

                              // TreeNode node = t.Nodes.Find(((ScottSeries)dgv["object", e.RowIndex].Value).LegendText, true).Where(q => q.Text == ((ScottSeries)dgv["object", e.RowIndex].Value).LegendText).First();
                              lastNode.Text = cell.Value.ToString();
                              lastNode.Name = cell.Value.ToString();

                              ((ScottSeries)dgv["object", e.RowIndex].Value).LegendText = cell.Value.ToString();
                              f.Plot.Refresh();
                              isChanged = false;
                          }
                          else
                          {
                              isChanged = true;
                          }                       
                      }
                  }
             };

                dgv.CellEndEdit += (s, e) =>
                {
                    if (e.ColumnIndex == 1)
                    {
                        var cell = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex];

                        if (cell != null && !string.IsNullOrEmpty(cell.Value.ToString()))
                        {
                            lastText = ((ScottSeries)dgv["object", e.RowIndex].Value).LegendText;
                            endText = cell.EditedFormattedValue.ToString();

                            TreeNode parentNode = f.TreeData.SelectedNode;
                            while (parentNode.Parent != null)
                                parentNode = parentNode.Parent;

                            int t1 = f.TreeData.Nodes.IndexOf(parentNode);

                            TreeNode newNode = CheckTree(f.TreeData.Nodes, cell.EditedFormattedValue.ToString());

                            TreeNode lastNode = CheckTree(f.TreeData.Nodes, ((ScottSeries)dgv["object", e.RowIndex].Value).LegendText);
                            if (newNode == null)
                            {

                            // TreeNode node = t.Nodes.Find(((ScottSeries)dgv["object", e.RowIndex].Value).LegendText, true).Where(q => q.Text == ((ScottSeries)dgv["object", e.RowIndex].Value).LegendText).First();
                            lastNode.Text = cell.Value.ToString();
                                lastNode.Name = cell.Value.ToString();

                                ((ScottSeries)dgv["object", e.RowIndex].Value).LegendText = cell.Value.ToString();
                                f.Plot.Refresh();
                                isChanged = false;
                            }
                            else
                            {
                                dgv[e.ColumnIndex, e.RowIndex].Value = lastText;
                            }
                        }
                    }
                };

                dgv.CellClick += (s, e) =>
                {
                    if (e.ColumnIndex == 0)
                    {
                        var cell = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex];

                        if (cell != null)
                        {
                            if (((ScottSeries)dgv["object", e.RowIndex].Value).IsVisible)
                            {
                                cell.Style.BackColor = Color.Red;
                                cell.Style.SelectionBackColor = Color.Red;

                                TreeNode newNode = CheckTree(f.TreeData.Nodes, ((ScottSeries)dgv["object", e.RowIndex].Value).LegendText);
                                newNode.ImageIndex = 14;
                                newNode.SelectedImageIndex = 14;

                                ((ScottSeries)dgv["object", e.RowIndex].Value).IsVisible = false;
                                f.Plot.Refresh();
                            }
                            else
                            {
                                cell.Style.BackColor = Color.Green;
                                cell.Style.SelectionBackColor = Color.Green;

                                TreeNode newNode = CheckTree(f.TreeData.Nodes, ((ScottSeries)dgv["object", e.RowIndex].Value).LegendText);
                                newNode.ImageIndex = 13;
                                newNode.SelectedImageIndex = 13;

                                ((ScottSeries)dgv["object", e.RowIndex].Value).IsVisible = true;
                                f.Plot.Refresh();
                            }
                        }

                        LoadGraphs();
                    }

                    if (e.ColumnIndex == 2)
                    {
                        var cell = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex];

                        if (cell != null)
                        {
                            ColorDialog cd = new ColorDialog();
                            cd.Color = cell.Style.BackColor;

                            if (cd.ShowDialog() == DialogResult.OK)
                            {
                                cell.Style.BackColor = cd.Color;
                                cell.Style.SelectionBackColor = cd.Color;

                                ((ScottSeries)dgv["object", e.RowIndex].Value).Color = ScottPlot.Color.FromColor(cd.Color);
                                f.Plot.Refresh();
                            }
                        }
                    }
                };
            }*/
        }

        /// <summary>
        /// Заполнение таблицы маркеров
        /// </summary>
        private void LoadGraphs()
        {
            dgv.Rows.Clear();
            
            if (f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<ScottSeries>().Count() > 0)
                foreach (var t in f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<ScottSeries>().ToList())
                {
                    DataGridViewRow row = new DataGridViewRow();
                    row.CreateCells(dgv);
                    row.Cells[0].Style.BackColor = t.IsVisible ? Color.Green : Color.Red;
                    row.Cells[0].Style.SelectionBackColor = t.IsVisible ? Color.Green : Color.Red;
                    row.Cells[1].Value = t.LegendText;
                    row.Cells[2].Style.BackColor = t.Color.ToSDColor();
                    row.Cells[2].Style.SelectionBackColor = t.Color.ToSDColor();
                    row.Cells[3].Value = t;

                    double[] mm = new double[2];
                    int[] count = new int[2];
                    (mm, count) = t.GetMinMax(f.ActualPlot.Axes.Bottom.Min, f.ActualPlot.Axes.Bottom.Max,
                    f.ActualPlot.Axes.Left.Min, f.ActualPlot.Axes.Left.Max);

                    double mid = -1;
                    int count1 = 0;
                    (mid, count1) = t.GetMiddle(f.ActualPlot.Axes.Bottom.Min, f.ActualPlot.Axes.Bottom.Max,
                   f.ActualPlot.Axes.Left.Min, f.ActualPlot.Axes.Left.Max);

                    row.Cells[4].Value = f.ActualPlot.Axes.Bottom.Min;
                    row.Cells[5].Value = f.ActualPlot.Axes.Bottom.Max;
                    row.Cells[6].Value = mm[0];
                    row.Cells[7].Value = mm[1];
                    row.Cells[8].Value = mid;
                    dgv.Rows.Add(row);
                }
        }
        #endregion

        #region --Маркеры--
        /// <summary>
        /// Заполнение таблицы под маркеры
        /// </summary>
        private void SetMarkerParams(ListViewItem item)
        {
            dgv.Rows.Clear();
            dgv.Columns.Clear();
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.AutoGenerateColumns = false;

            dgv.CellClick += null;
            dgv.CellEndEdit += null;
            dgv.CellValidating += null;

            Header.ValuesPrimary.Heading = "Маркер";
            Header.ValuesPrimary.Image = imageList1.Images[item.ImageIndex];

            DataGridViewTextBoxColumn _col = new DataGridViewTextBoxColumn();
            _col.HeaderText = "Видимость*";
            _col.Width = 30;
            _col.ReadOnly = true;
            dgv.Columns.Add(_col);

            DataGridViewTextBoxColumn  col = new DataGridViewTextBoxColumn();
            col.HeaderText = "Имя*";
            col.Width = 150;
            dgv.Columns.Add(col);

            DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            col1.HeaderText = "Координата X*";
            col1.Width = 120;
            dgv.Columns.Add(col1);

            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
            col2.HeaderText = "Координата Y*";
            col2.Width = 120;
            dgv.Columns.Add(col2);

            DataGridViewTextBoxColumn col3 = new DataGridViewTextBoxColumn();
            col3.HeaderText = "График";
            col3.Width = 150;
            _col.ReadOnly = true;
            dgv.Columns.Add(col3);

            DataGridViewTextBoxColumn col4 = new DataGridViewTextBoxColumn();
            col4.HeaderText = "Индекс*";
            col4.Width = 150;
            dgv.Columns.Add(col4);

            DataGridViewTextBoxColumn col5 = new DataGridViewTextBoxColumn();
            col5.HeaderText = "Цвет*";
            col5.Width = 100;
            _col.ReadOnly = true;
            dgv.Columns.Add(col5);

            DataGridViewTextBoxColumn col6 = new DataGridViewTextBoxColumn();
            col6.Name = "object";
            col6.HeaderText = "-";
            col6.Width = 100;
            col6.Visible = false;
            dgv.Columns.Add(col6);
        }

        /// <summary>
        /// Заполнение таблицы маркеров
        /// </summary>
        private void LoadMarkers()
        {
            dgv.Rows.Clear();
            if (f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<MarkerText>().Count() > 0)
                foreach (var t in f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<MarkerText>().ToList())
                {
                    DataGridViewRow row = new DataGridViewRow();
                    row.CreateCells(dgv);
                    row.Cells[0].Style.BackColor = t.IsVisible ? Color.Green : Color.Red;
                    row.Cells[0].Style.SelectionBackColor = t.IsVisible ? Color.Green : Color.Red;
                    row.Cells[1].Value = t.MarkerName;
                    row.Cells[2].Value = t.X;
                    row.Cells[3].Value = t.Y;
                    row.Cells[4].Value = t.GraphName;
                    row.Cells[5].Value = t.GraphIndex;
                    row.Cells[6].Style.BackColor = t.MarkerFillColor.ToSDColor();
                    row.Cells[7].Value = t;
                    dgv.Rows.Add(row);
                }
        }
        #endregion

        #region --Текст--
        /// <summary>
        /// Заполнение таблицы под маркеры
        /// </summary>
        private void SetTextParams(ListViewItem item)
        {
            dgv.Rows.Clear();
            dgv.Columns.Clear();
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.AutoGenerateColumns = false;

            Header.ValuesPrimary.Heading = "Текст";
            Header.ValuesPrimary.Image = imageList1.Images[item.ImageIndex];

            DataGridViewTextBoxColumn _col = new DataGridViewTextBoxColumn();
            _col.HeaderText = "Видимость*";
            _col.Width = 30;
            _col.ReadOnly = true;
            dgv.Columns.Add(_col);

            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.HeaderText = "Текст*";
            col.Width = 300;
            dgv.Columns.Add(col);

            DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            col1.HeaderText = "Координата X*";
            col1.Width = 120;
            dgv.Columns.Add(col1);

            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
            col2.HeaderText = "Координата Y*";
            col2.Width = 120;
            dgv.Columns.Add(col2);

            DataGridViewTextBoxColumn col3 = new DataGridViewTextBoxColumn();
            col3.HeaderText = "Цвет*";
            col3.Width = 100;
            col3.ReadOnly = true;
            dgv.Columns.Add(col3);

            DataGridViewTextBoxColumn col6 = new DataGridViewTextBoxColumn();
            col6.Name = "object";
            col6.HeaderText = "-";
            col6.Width = 100;
            col6.Visible = false;
            dgv.Columns.Add(col6);
        }

        /// <summary>
        /// Заполнение таблицы маркеров
        /// </summary>
        private void LoadText()
        {
            dgv.Rows.Clear();
            if (f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<Text>().Count() > 0)
                foreach (var t in f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<Text>().ToList())
                {
                    if (t.GetType().Name == "Text")
                    {
                        DataGridViewRow row = new DataGridViewRow();
                        row.CreateCells(dgv);
                        row.Cells[0].Style.BackColor = t.IsVisible ? Color.Green : Color.Red;
                        row.Cells[0].Style.SelectionBackColor = t.IsVisible ? Color.Green : Color.Red;
                        row.Cells[1].Value = t.LabelText;
                        row.Cells[2].Value = t.Location.X;
                        row.Cells[3].Value = t.Location.Y;
                        row.Cells[4].Style.BackColor = t.LabelFontColor.ToSDColor();
                        row.Cells[5].Value = t;
                        dgv.Rows.Add(row);
                    }
                }
        }
        #endregion

        #region --Линия--
        /// <summary>
        /// Заполнение таблицы под Линия
        /// </summary>
        private void SetLineParams(ListViewItem item)
        {
            dgv.Rows.Clear();
            dgv.Columns.Clear();
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.AutoGenerateColumns = false;

            Header.ValuesPrimary.Heading = "Линия";
            Header.ValuesPrimary.Image = imageList1.Images[item.ImageIndex];

            DataGridViewTextBoxColumn _col = new DataGridViewTextBoxColumn();
            _col.HeaderText = "Видимость*";
            _col.Width = 30;
            _col.ReadOnly = true;
            dgv.Columns.Add(_col);

            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.HeaderText = "Тип";
            col.ReadOnly = true;
            col.Width = 150;
            dgv.Columns.Add(col);

            DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            col1.HeaderText = "Координата X*";
            col1.Width = 120;
            dgv.Columns.Add(col1);

            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
            col2.HeaderText = "Координата Y*";
            col2.Width = 120;
            dgv.Columns.Add(col2);

            DataGridViewTextBoxColumn col3 = new DataGridViewTextBoxColumn();
            col3.HeaderText = "Текст*";
            col3.Width = 120;
            dgv.Columns.Add(col3);

            DataGridViewTextBoxColumn col4 = new DataGridViewTextBoxColumn();
            col4.HeaderText = "Цвет*";
            col4.Width = 100;
            col4.ReadOnly = true;
            dgv.Columns.Add(col4);

            DataGridViewTextBoxColumn col6 = new DataGridViewTextBoxColumn();
            col6.Name = "object";
            col6.HeaderText = "-";
            col6.Width = 100;
            col6.Visible = false;
            dgv.Columns.Add(col6);
        }

        /// <summary>
        /// Заполнение таблицы Линия
        /// </summary>
        private void LoadLine()
        {
            dgv.Rows.Clear();
            if (f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<HorizLine>().Count() > 0)
                foreach (var t in f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<HorizLine>().ToList())
                {
                    DataGridViewRow row = new DataGridViewRow();
                    row.CreateCells(dgv);
                    row.Cells[0].Style.BackColor = t.IsVisible ? Color.Green : Color.Red;
                    row.Cells[0].Style.SelectionBackColor = t.IsVisible ? Color.Green : Color.Red;
                    row.Cells[1].Value = "Горизонтальная (Y)";
                    row.Cells[2].Value = "-";
                    row.Cells[3].Value = t.Y;
                    row.Cells[4].Value = t.LabelText;
                    row.Cells[5].Style.BackColor = t.LineColor.ToSDColor();
                    row.Cells[6].Value = t;
                    dgv.Rows.Add(row);
                }

            if (f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<VertLine>().Count() > 0)
                foreach (var t in f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<VertLine>().ToList())
                {
                    DataGridViewRow row = new DataGridViewRow();
                    row.CreateCells(dgv);
                    row.Cells[0].Style.BackColor = t.IsVisible ? Color.Green : Color.Red;
                    row.Cells[0].Style.SelectionBackColor = t.IsVisible ? Color.Green : Color.Red;
                    row.Cells[1].Value = "Вертикальная (X)";
                    row.Cells[2].Value = t.X;
                    row.Cells[3].Value = "-";
                    row.Cells[4].Value = t.LabelText;
                    row.Cells[5].Style.BackColor = t.LineColor.ToSDColor();
                    row.Cells[6].Value = t;
                    dgv.Rows.Add(row);
                }
        }
        #endregion

        #region --Диапазон--
        /// <summary>
        /// Заполнение таблицы под Диапазон
        /// </summary>
        private void SetSpanParams(ListViewItem item)
        {
            dgv.Rows.Clear();
            dgv.Columns.Clear();
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.AutoGenerateColumns = false;


            Header.ValuesPrimary.Heading = "Диапазон";
            Header.ValuesPrimary.Image = imageList1.Images[item.ImageIndex];

            DataGridViewTextBoxColumn _col = new DataGridViewTextBoxColumn();
            _col.HeaderText = "Видимость*";
            _col.Width = 30;
            _col.ReadOnly = true;
            dgv.Columns.Add(_col);

            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.HeaderText = "Тип";
            col.Width = 150;
            _col.ReadOnly = true;
            dgv.Columns.Add(col);

            DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            col1.HeaderText = "Начало*";
            col1.Width = 120;
            dgv.Columns.Add(col1);

            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
            col2.HeaderText = "Конец*";
            col2.Width = 120;
            dgv.Columns.Add(col2);

            DataGridViewTextBoxColumn col3 = new DataGridViewTextBoxColumn();
            col3.HeaderText = "Длина";
            col3.Width = 150;
            _col.ReadOnly = true;
            dgv.Columns.Add(col3);

            DataGridViewTextBoxColumn col4 = new DataGridViewTextBoxColumn();
            col4.HeaderText = "Цвет заполнения*";
            col4.Width = 150;
            _col.ReadOnly = true;
            dgv.Columns.Add(col4);

            DataGridViewTextBoxColumn col6 = new DataGridViewTextBoxColumn();
            col6.Name = "object";
            col6.HeaderText = "-";
            col6.Width = 100;
            col6.Visible = false;
            dgv.Columns.Add(col6);
        }

        /// <summary>
        /// Заполнение таблицы Диапазон
        /// </summary>
        private void LoadSpan()
        {
            dgv.Rows.Clear();
            if (f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<HorizontalSpan>().Count() > 0)
                foreach (var t in f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<HorizontalSpan>().ToList())
                {
                    DataGridViewRow row = new DataGridViewRow();
                    row.CreateCells(dgv);
                    row.Cells[0].Style.BackColor = t.IsVisible ? Color.Green : Color.Red;
                    row.Cells[0].Style.SelectionBackColor = t.IsVisible ? Color.Green : Color.Red;
                    row.Cells[1].Value = "Горизонтальный";
                    row.Cells[2].Value = t.X1;
                    row.Cells[3].Value = t.X2;
                    row.Cells[4].Value = (t.X2 - t.X1);
                    row.Cells[5].Style.BackColor = t.FillColor.ToSDColor();
                    row.Cells[6].Value = t;
                    dgv.Rows.Add(row);
                }
            if (f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<VerticalSpan>().Count() > 0)
                foreach (var t in f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<VerticalSpan>().ToList())
                {
                    DataGridViewRow row = new DataGridViewRow();
                    row.CreateCells(dgv);
                    row.Cells[0].Style.BackColor = t.IsVisible ? Color.Green : Color.Red;
                    row.Cells[0].Style.SelectionBackColor = t.IsVisible ? Color.Green : Color.Red;
                    row.Cells[1].Value = "Вертикальный";
                    row.Cells[2].Value = t.Y1;
                    row.Cells[3].Value = t.Y2;
                    row.Cells[4].Value = (t.Y2 - t.Y1);
                    row.Cells[5].Style.BackColor = t.FillColor.ToSDColor();
                    row.Cells[6].Value = t;
                    dgv.Rows.Add(row);
                }
        }
        #endregion

        #region --Комментарий--
        /// <summary>
        /// Заполнение таблицы под Комментарий
        /// </summary>
        private void SetTooltipParams(ListViewItem item)
        {
            dgv.Rows.Clear();
            dgv.Columns.Clear();
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.AutoGenerateColumns = false;


            Header.ValuesPrimary.Heading = "Комментарий";
            Header.ValuesPrimary.Image = imageList1.Images[item.ImageIndex];

            DataGridViewTextBoxColumn _col = new DataGridViewTextBoxColumn();
            _col.HeaderText = "Видимость*";
            _col.Width = 30;
            _col.ReadOnly = true;
            dgv.Columns.Add(_col);

            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.HeaderText = "Текст*";
            col.Width = 150;
            dgv.Columns.Add(col);

            DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            col1.HeaderText = "Координата X (текст)*";
            col1.Width = 120;
            dgv.Columns.Add(col1);

            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
            col2.HeaderText = "Координата Y (текст)*";
            col2.Width = 120;
            dgv.Columns.Add(col2);

            DataGridViewTextBoxColumn col3 = new DataGridViewTextBoxColumn();
            col3.HeaderText = "Координата X (указатель)*";
            col3.Width = 150;
            dgv.Columns.Add(col3);

            DataGridViewTextBoxColumn col4 = new DataGridViewTextBoxColumn();
            col4.HeaderText = "Координата Y (указатель)*";
            col4.Width = 150;
            dgv.Columns.Add(col4);

            DataGridViewTextBoxColumn col5 = new DataGridViewTextBoxColumn();
            col5.HeaderText = "Цвет (текст)*";
            col5.Width = 100;
            col5.ReadOnly = true;
            dgv.Columns.Add(col5);

            DataGridViewTextBoxColumn col6 = new DataGridViewTextBoxColumn();
            col6.Name = "object";
            col6.HeaderText = "-";
            col6.Width = 100;
            col6.Visible = false;
            dgv.Columns.Add(col6);
        }

        /// <summary>
        /// Заполнение таблицы Комментарий
        /// </summary>
        private void LoadTooltip()
        {
            dgv.Rows.Clear();
            if (f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<Tooltip>().Count() > 0)
                foreach (var t in f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<Tooltip>().ToList())
                {
                    DataGridViewRow row = new DataGridViewRow();
                    row.CreateCells(dgv);
                    row.Cells[0].Style.BackColor = t.IsVisible ? Color.Green : Color.Red;
                    row.Cells[0].Style.SelectionBackColor = t.IsVisible ? Color.Green : Color.Red;
                    row.Cells[1].Value = t.LabelText;
                    row.Cells[2].Value = t.LabelLocation.X;
                    row.Cells[3].Value = t.LabelLocation.Y;
                    row.Cells[4].Value = t.TipLocation.X;
                    row.Cells[5].Value = t.TipLocation.Y;
                    row.Cells[6].Style.BackColor = t.LabelFontColor.ToSDColor();
                    row.Cells[7].Value = t;
                    dgv.Rows.Add(row);
                }
        }
        #endregion

        #region --Линейка--
        /// <summary>
        /// Заполнение таблицы под Линейка
        /// </summary>
        private void SetBracketParams(ListViewItem item)
        {
            dgv.Rows.Clear();
            dgv.Columns.Clear();
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.AutoGenerateColumns = false;


            Header.ValuesPrimary.Heading = "Линейка";
            Header.ValuesPrimary.Image = imageList1.Images[item.ImageIndex];

            DataGridViewTextBoxColumn _col = new DataGridViewTextBoxColumn();
            _col.HeaderText = "Видимость";
            _col.Width = 30;
            dgv.Columns.Add(_col);

            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.HeaderText = "Текст";
            col.Width = 150;
            dgv.Columns.Add(col);

            DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
            col1.HeaderText = "Точка1 X";
            col1.Width = 120;
            dgv.Columns.Add(col1);

            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
            col2.HeaderText = "Точка1 Y";
            col2.Width = 120;
            dgv.Columns.Add(col2);

            DataGridViewTextBoxColumn col3 = new DataGridViewTextBoxColumn();
            col3.HeaderText = "Точка2 X";
            col3.Width = 150;
            dgv.Columns.Add(col3);

            DataGridViewTextBoxColumn col4 = new DataGridViewTextBoxColumn();
            col4.HeaderText = "Точка2 Y";
            col4.Width = 150;
            dgv.Columns.Add(col4);

            DataGridViewTextBoxColumn col5 = new DataGridViewTextBoxColumn();
            col5.HeaderText = "Длина";
            col5.Width = 150;
            dgv.Columns.Add(col5);

            DataGridViewTextBoxColumn col6 = new DataGridViewTextBoxColumn();
            col6.HeaderText = "Цвет линии";
            col6.Width = 100;
            dgv.Columns.Add(col6);

            DataGridViewTextBoxColumn col7 = new DataGridViewTextBoxColumn();
            col7.HeaderText = "-";
            col7.Width = 100;
            col7.Visible = false;
            dgv.Columns.Add(col7);
        }

        /// <summary>
        /// Заполнение таблицы Линейка
        /// </summary>
        private void LoadBracket()
        {
            if(f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<Bracket>().Count() > 0)
            foreach (var t in f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).GetPlottables<Bracket>().ToList())
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dgv);
                row.Cells[0].Style.BackColor = t.IsVisible ? Color.Green : Color.Red;
                row.Cells[1].Value = t.Text;
                row.Cells[2].Value = t.Point1.X;
                row.Cells[3].Value = t.Point1.Y;
                row.Cells[4].Value = t.Point2.X;
                row.Cells[5].Value = t.Point2.Y;
                row.Cells[6].Value = Math.Sqrt(Math.Pow(t.Point2.Y - t.Point1.Y, 2) + Math.Pow(t.Point2.X - t.Point1.X, 2));
                row.Cells[7].Style.BackColor = t.LineStyle.Color.ToSDColor();
                    row.Cells[8].Value = t;
                dgv.Rows.Add(row);
            }
        }
        #endregion

        private void cbFields_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateGrid();
        }

        private void UpdateGrid()
        {
            try
            {
                if (ListItems.SelectedItems.Count != 0)
                {
                    switch (ListItems.SelectedItems[0].Tag.ToString())
                    {
                        case "marker":
                            SetMarkerParams(ListItems.SelectedItems[0]); LoadMarkers();
                            break;
                        case "text":
                            SetTextParams(ListItems.SelectedItems[0]); LoadText();
                            break;
                        case "line":
                            SetLineParams(ListItems.SelectedItems[0]); LoadLine();
                            break;
                        case "span":
                            SetSpanParams(ListItems.SelectedItems[0]); LoadSpan();
                            break;
                        case "comm":
                            SetTooltipParams(ListItems.SelectedItems[0]); LoadTooltip();
                            break;
                        case "bracket":
                            SetBracketParams(ListItems.SelectedItems[0]); LoadBracket();
                            break;
                    }
                    dgv.ClearSelection();
                    Header.ValuesSecondary.Heading = $"Количество элементов:{dgv.RowCount}";
                }
            }
            catch (Exception ex)
            {
                f.iw.ErrorInformation("Ошибка", "Ошибка обновления таблицы:\n" + ex.ToString(), true);
            }
            
        }

        private void выбранныеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                switch (Header.ValuesPrimary.Heading)
                {
                    case "Маркер":
                        for (int i = 0; i < dgv.SelectedCells.Count; i++)
                        {
                            f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                .Remove((MarkerText)dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells[dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells.Count - 1].Value);
                            f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                .Remove(((MarkerText)dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells[dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells.Count - 1].Value).text);
                        }
                        break;

                    case "Текст":
                        for (int i = 0; i < dgv.SelectedCells.Count; i++)
                        {
                            f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                .Remove((Text)dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells[dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells.Count - 1].Value);
                        }
                        break;

                    case "Линия":
                        for (int i = 0; i < dgv.SelectedCells.Count; i++)
                        {
                            if (dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells[dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells.Count - 1].Value.GetType().Name == "HorizLine")
                                f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                    .Remove((HorizLine)dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells[dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells.Count - 1].Value);

                            if (dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells[dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells.Count - 1].Value.GetType().Name == "VertLine")
                                f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                    .Remove((VertLine)dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells[dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells.Count - 1].Value);
                        }
                        break;

                    case "Диапазон":
                        for (int i = 0; i < dgv.SelectedCells.Count; i++)
                        {
                            if (dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells[dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells.Count - 1].Value.GetType().Name == "HorizontalSpan")
                                f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                    .Remove((HorizontalSpan)dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells[dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells.Count - 1].Value);

                            if (dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells[dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells.Count - 1].Value.GetType().Name == "VerticalSpan")
                                f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                    .Remove((VerticalSpan)dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells[dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells.Count - 1].Value);
                        }
                        break;

                    case "Комментарий":
                        for (int i = 0; i < dgv.SelectedCells.Count; i++)
                        {
                            f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                .Remove((Tooltip)dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells[dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells.Count - 1].Value);
                        }
                        break;

                    case "Линейка":
                        for (int i = 0; i < dgv.SelectedCells.Count; i++)
                        {
                            f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                .Remove((Bracket)dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells[dgv.Rows[dgv.SelectedCells[i].RowIndex].Cells.Count - 1].Value);
                        }
                        break;
                }

                f.Plot.Refresh();
                f.iw.CommonInformation("Удаление элементов(выбранные)", $"Элементы '{Header.ValuesPrimary.Heading}' в количестве {dgv.SelectedCells.Count} успешно удалены", true);
                UpdateGrid();
            }
            catch (Exception ex)
            {
                f.iw.ErrorInformation("Ошибка удаления(выбранные)", ex.ToString(), true);
            }
        }

        private void всеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                switch (Header.ValuesPrimary.Heading)
                {
                    case "Маркер":
                        for (int i = 0; i < dgv.RowCount; i++)
                        {
                            f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                .RemoveAll(q => q.GetType().Name == "MarkerText");
                            f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                .RemoveAll(q => q.GetType().Name == "MText");
                        }
                        break;

                    case "Текст":
                        for (int i = 0; i < dgv.RowCount; i++)
                        {
                            f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                .RemoveAll(q => q.GetType().Name == "Text");
                        }
                        break;

                    case "Линия":
                        for (int i = 0; i < dgv.RowCount; i++)
                        {
                            f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                .RemoveAll(q => q.GetType().Name == "HorizLine");

                            f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                .RemoveAll(q => q.GetType().Name == "VertLine");
                        }
                        break;

                    case "Диапазон":
                        for (int i = 0; i < dgv.RowCount; i++)
                        {
                            f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                .RemoveAll(q => q.GetType().Name == "HorizontalSpan");

                            f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                .RemoveAll(q => q.GetType().Name == "VerticalSpan");
                        }
                        break;

                    case "Комментарий":
                        for (int i = 0; i < dgv.RowCount; i++)
                        {
                            f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                .RemoveAll(q => q.GetType().Name == "Tooltip");
                        }
                        break;

                    case "Линейка":
                        for (int i = 0; i < dgv.RowCount; i++)
                        {
                            f.Plot.Multiplot.Subplots.GetPlot(cbFields.SelectedIndex).PlottableList
                                .RemoveAll(q => q.GetType().Name == "Bracket");
                        }
                        break;
                }

                f.Plot.Refresh();
                f.iw.CommonInformation("Удаление элементов(все)", $"Элементы '{Header.ValuesPrimary.Heading}' в количестве {dgv.RowCount} успешно удалены", true);
                UpdateGrid();
            }
            catch (Exception ex)
            {
                f.iw.ErrorInformation("Ошибка удаления(все)", ex.ToString(), true);
            }
            
        }



    }
}
