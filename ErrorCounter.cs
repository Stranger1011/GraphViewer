using Gyro2.GraphViewer;
using Krypton.Toolkit;
using OxyPlot;
using ScottAnnotation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Gyro2
{
    public partial class ErrorCounter : KryptonForm
    {
        MainGraph parent;

        int countPanels = 0;

        public ErrorCounter(MainGraph _f)
        {
            InitializeComponent();
            parent = _f;
        }

        KryptonPanel fPanel, butPanel, convPanel; KryptonComboBox cb_ParamList, cb_Fields; KryptonDataGridView dgv; KryptonButton bAddRow, bDelRow;
        //Графическое описание добавление файла
        private void AddFilePanel()
        {
            try
            {
                fPanel = new KryptonPanel();
                butPanel = new KryptonPanel();
                convPanel = new KryptonPanel();
                KryptonLabel lFileName = new KryptonLabel(), lParamName = new KryptonLabel(), lStartPos = new KryptonLabel(), 
                    lFormula = new KryptonLabel(), lFields = new KryptonLabel();

                dgv = new KryptonDataGridView();
                cb_ParamList = new KryptonComboBox();
                cb_Fields = new KryptonComboBox();
                bAddRow = new KryptonButton(); bDelRow = new KryptonButton();

                fPanel.Dock = DockStyle.Left;
                fPanel.Size = new System.Drawing.Size(200, this.Size.Height);
                fPanel.BorderStyle = BorderStyle.FixedSingle;
                fPanel.Name = "Pan_" + countPanels.ToString();
                fPanel.AutoScrollMargin = new System.Drawing.Size(10, dgv.Height);
                fPanel.PaletteMode = PaletteMode.Global;
                fPanel.GotFocus += (s, ex) =>
                {
                    KryptonPanel _fPanel = s as KryptonPanel;
                    ((KryptonDataGridView)_fPanel.Controls[0]).BorderStyle = BorderStyle.Fixed3D;
                    ((KryptonDataGridView)_fPanel.Controls[0]).GridColor = Color.Blue;
                    ((KryptonDataGridView)_fPanel.Controls[0]).BackgroundColor = Color.LightGray;

                    _fPanel.BorderStyle = BorderStyle.Fixed3D;
                    _fPanel.BackColor = Color.Green;
                };

                fPanel.LostFocus += (s, ex) =>
                {
                    KryptonPanel _fPanel = s as KryptonPanel;
                    ((KryptonDataGridView)_fPanel.Controls[0]).BorderStyle = BorderStyle.FixedSingle;
                    ((KryptonDataGridView)_fPanel.Controls[0]).GridColor = Color.Gray;
                    ((KryptonDataGridView)_fPanel.Controls[0]).BackgroundColor = Color.Gray;

                    _fPanel.BorderStyle = BorderStyle.FixedSingle;
                    _fPanel.BackColor = Color.Gray;
                };

                convPanel.Dock = DockStyle.Top;
                convPanel.Name = "Conv_" + countPanels.ToString();
                convPanel.Size = new System.Drawing.Size(200, 30);
                convPanel.PaletteMode = PaletteMode.Global;

                lFields.Text = String.Format("Выбор поля:", countPanels + 1);
                //lFileName.BackColor = Color.Transparent;
                lFields.Size = new System.Drawing.Size(92, 16);
                lFields.Dock = DockStyle.Top;
                lFields.AutoSize = false;
                //lFileName.TextAlign = ContentAlignment.MiddleCenter;

                cb_Fields.Size = new System.Drawing.Size(100, 20);
                cb_Fields.Dock = DockStyle.Top;
                cb_Fields.Name = "cbF_" + countPanels.ToString();
                cb_Fields.Tag = countPanels.ToString();
                cb_Fields.DropDownStyle = ComboBoxStyle.DropDownList;
                cb_Fields.DropDownWidth = 170;
                cb_Fields.PaletteMode = PaletteMode.Global;

                cb_Fields.DropDown += (s, ex) =>
                {
                    KryptonComboBox cb = (KryptonComboBox)s;
                    cb.Items.Clear();
                    var x = parent.Plot.Multiplot.Subplots.GetPlots();//.GetPlottables<ScottSeries>().ToList();

                    for (int i = 0; i < x.Length; i++)
                    {
                        cb.Items.Add($"Поле{i+1}");
                    }
                };

                lFileName.Text = String.Format("Параметр {0}:", countPanels + 1);
                //lFileName.BackColor = Color.Transparent;
                lFileName.Size = new System.Drawing.Size(92, 16);
                lFileName.Dock = DockStyle.Top;
                lFileName.AutoSize = false;
                //lFileName.TextAlign = ContentAlignment.MiddleCenter;

                cb_ParamList.Size = new System.Drawing.Size(100, 20);
                cb_ParamList.Dock = DockStyle.Top;
                cb_ParamList.Name = "cb_" + countPanels.ToString();
                cb_ParamList.Tag = countPanels.ToString();
                cb_ParamList.DropDownStyle = ComboBoxStyle.DropDownList;
                cb_ParamList.DropDownWidth = 170;
                cb_ParamList.PaletteMode = PaletteMode.Global;
                /* cb_ParamList.SelectedIndexChanged += (s, ex) =>
                     {
                         ComboBox cb = s as ComboBox;
                         int index = Convert.ToInt32(cb.Name.Split('_')[1]);
                         DataGridView dd = ((DataGridView)(panel1.Controls["Pan_" + index.ToString()].Controls["dgv_" + index.ToString()]));

                         dd.Columns[0].HeaderText = "Начало, " + parent.GL[cb.SelectedIndex].TimeFormat;
                         dd.Columns[1].HeaderText = "Окночание, " + parent.GL[cb.SelectedIndex].TimeFormat;
                         //dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                     };*/

                cb_ParamList.DropDown += (s, ex) =>
                    {
                        try
                        {
                            KryptonComboBox cb = (KryptonComboBox)s;
                            //cb.Items.Clear();
                            KryptonComboBox cbField = (((KryptonComboBox)(panel1.Controls["Pan_" + cb.Tag.ToString()].Controls["cbF_" + cb.Tag.ToString()])));

                            int fInd = (((KryptonComboBox)(panel1.Controls["Pan_" + cb.Tag.ToString()].Controls["cbF_" + cb.Tag.ToString()])).SelectedIndex);
                            string f = cbField.SelectedItem.ToString();
                            List<string> nodes = new List<string>();


                           /* for(int i = 0; i < parent.TreeData.Nodes[cb_Fields.SelectedItem.ToString()].Nodes.Count; i++)
                                foreach (var t in parent.TreeData.Nodes[cb_Fields.SelectedItem.ToString()].Nodes[i].Nodes)
                                    nodes.Add(t.ToString());*/

                            for (int i = 0; i < parent.TreeData.Nodes[f].Nodes.Count; i++)
                                foreach (var t in parent.TreeData.Nodes[f].Nodes[i].Nodes)
                                    nodes.Add(t.ToString());


                            var x = parent.Plot.Multiplot.Subplots
                            .GetPlot(((KryptonComboBox)(panel1.Controls["Pan_" + cb.Tag.ToString()].Controls["cbF_" + cb.Tag.ToString()])).SelectedIndex).GetPlottables<ScottSeries>().ToList();
                            cb.DataSource = x;
                            //cb.Items.AddRange(parent.Plot.Plot.GetPlottables<ScottSeries>().ToArray());// parent.graphic.Select(q => q.Title).ToArray());
                            cb.DisplayMember = "LegendText";
                        }
                        catch (Exception ex1)
                        {
                            parent.iw.ErrorInformation("Ошибка 'Расчет погрешнгости'","Не выбрано поле графиков", true);
                        }
                        
                    };

                lStartPos.Text = "Нач. значение:";
                //lStartPos.BackColor = Color.Transparent;
                lStartPos.Size = new System.Drawing.Size(92, 16);
                lStartPos.Dock = DockStyle.Top;
                lStartPos.AutoSize = false;
                //lStartPos.TextAlign = ContentAlignment.MiddleCenter;

                KryptonTextBox tbStartPos = new KryptonTextBox();
                tbStartPos.Dock = DockStyle.Top;
                tbStartPos.Name = "tb_" + countPanels.ToString();
                tbStartPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
                tbStartPos.PaletteMode = PaletteMode.Global;
                tbStartPos.TextChanged += (s, ex) =>
                    {
                        KryptonTextBox tb = (KryptonTextBox)s;
                        int index = Convert.ToInt32(tb.Name.Split('_')[1]);
                        tb.Text = tb.Text.Replace('.', ',');
                        if (!isConvert[index])
                        {
                            tb.SelectionStart = tb.Text.Length;
                        }
                        };
                tbStartPos.KeyDown += (s, ex) =>
                    {
                        KryptonTextBox tb = s as KryptonTextBox;
                        int index = Convert.ToInt32(tb.Name.Split('_')[1]);
                        KryptonDataGridView dd = ((KryptonDataGridView)(panel1.Controls["Pan_" + index.ToString()].Controls["dgv_" + index.ToString()]));

                        if (ex.Control && ex.KeyCode == Keys.F)
                            if (!isConvert[index])
                            {
                                ConvertParam(tb, true, index, true);
                                ConvertParam(dd, true, index, true);
                                isConvert[index] = !isConvert[index];
                            }
                            else
                            {
                                ConvertParam(tb, false, index, true);
                                ConvertParam(dd, false, index, true);
                                isConvert[index] = !isConvert[index];
                            }
                    };

                lFormula.Text = "Дополнительный расчет";
                //lFormula.BackColor = Color.Transparent;
                lFormula.Size = new System.Drawing.Size(92, 16);
                lFormula.Dock = DockStyle.Top;
                lFormula.AutoSize = false;
                //lFormula.TextAlign = ContentAlignment.MiddleCenter;

                KryptonTextBox tbFormula = new KryptonTextBox();
                tbFormula.Dock = DockStyle.Top;
                tbFormula.Name = "tbF_" + countPanels.ToString();
                tbFormula.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
                tbFormula.PaletteMode = PaletteMode.Global;
                tbFormula.TextChanged += (s, ex) =>
                {
                    KryptonTextBox tb = (KryptonTextBox)s;
                    tb.Text = tb.Text.Replace('.', ',');


                    //tb.SelectionStart = tb.Text.Length;
                };
                tbFormula.KeyDown += (s, ex) =>
                {
                    KryptonTextBox tb = s as KryptonTextBox;
                };



                butPanel.Dock = DockStyle.Top;
                butPanel.Name = countPanels.ToString();
                butPanel.Size = new System.Drawing.Size(200, 30);
                butPanel.PaletteMode = PaletteMode.Global;

                lParamName.Text = "Диапазон расчета:";
                //lParamName.BackColor = Color.Transparent;
                lParamName.Dock = DockStyle.Fill;
                lParamName.AutoSize = false;
                //lParamName.TextAlign = ContentAlignment.MiddleCenter;
                lParamName.Size = new System.Drawing.Size(120, 16);

                bAddRow.Name = "bAdd_" + countPanels.ToString();
                bAddRow.Text = "+";
                bAddRow.Dock = DockStyle.Left;
                bAddRow.PaletteMode = PaletteMode.Global;
                bAddRow.Size = new System.Drawing.Size(20, 20);
                bAddRow.Click += bAddRow_Click;

                bDelRow.Name = "bDel_" + countPanels.ToString();
                bDelRow.Text = "-";
                bDelRow.PaletteMode = PaletteMode.Global;
                bDelRow.Dock = DockStyle.Right;
                bDelRow.Size = new System.Drawing.Size(20, 20);
                bDelRow.Click += bDelRow_Click;

                butPanel.Controls.Add(lParamName);
                butPanel.Controls.Add(bDelRow);
                butPanel.Controls.Add(bAddRow);


                dgv.Name = "dgv_" + countPanels.ToString();
                dgv.Dock = DockStyle.Fill;
                dgv.RowHeadersVisible = false;
                dgv.Columns.Add("Col1", "Начало"); //dgv.Columns[0].Width = 117;
                dgv.Columns.Add("Col2", "Окончание"); //dgv.Columns[1].Width = 117;
                dgv.Columns.Add("Col3", "Результат"); dgv.Columns["Col3"].ReadOnly = true; //dgv.Columns[2].Width = 64;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv.PaletteMode = PaletteMode.Global;
                dgv.AllowUserToAddRows = false;
                dgv.AllowUserToDeleteRows = false;
                dgv.CellMouseClick += dgv_CellMouseClick;
                dgv.KeyDown += dgv_KeyDown;

                dgv.GotFocus += (s, ex) =>
                    {
                        KryptonDataGridView _dgv = s as KryptonDataGridView;
                        _dgv.BorderStyle = BorderStyle.Fixed3D;
                        _dgv.GridColor = Color.Blue;
                        _dgv.BackgroundColor = Color.LightGray;
                    };

                dgv.LostFocus += (s, ex) =>
                    {
                        KryptonDataGridView _dgv = s as KryptonDataGridView;
                        _dgv.BorderStyle = BorderStyle.FixedSingle;
                        _dgv.GridColor = Color.Gray;
                        _dgv.BackgroundColor = Color.Gray;
                    };
                /*tb.Location = new Point((lFileName.Width + lFileName.Location.X), (fPanel.Height - tb.Height) / 2);
                tb.Size = new System.Drawing.Size(300, 20);
                tb.DoubleClick += new EventHandler(tb_DoubleClick);
                tb.Name = countPanels.ToString();
                tb.ReadOnly = true;

                lLVD.Text = "ЛВД:";
                lLVD.Location = new Point((lFileName.Width + lFileName.Location.X), (fPanel.Height - tb.Height) / 2 + 20);
                lLVD.Name = countPanels.ToString();
                lLVD.Size = new System.Drawing.Size(300, 20);

                lParamName.Text = "Наименование:";
                lParamName.Size = new System.Drawing.Size(92, 16);
                lParamName.Location = new Point((lFileName.Width + lFileName.Location.X + tb.Width + 15), (fPanel.Height - lFileName.Height) / 2);

                tParamName.Location = new Point((lFileName.Width + lFileName.Location.X + tb.Width + lParamName.Width + 10), (fPanel.Height - tb.Height) / 2);
                tParamName.Size = new System.Drawing.Size(100, 20);
                tParamName.Name = countPanels.ToString();
                tParamName.Text = "Параметр" + (countPanels + 1).ToString();





                lParam.Text = "Параметр";
                lParam.Size = new System.Drawing.Size(92, 16);
                lParam.Location = new Point((lFileName.Width + lFileName.Location.X + tb.Width + lParamName.Width + tParamName.Width + 20), (fPanel.Height - tb.Height) / 2 - cb_ParamList.Height * 2 / 3);

                checkBoxFile.Size = new System.Drawing.Size(15, 15);
                checkBoxFile.Location = new Point((lFileName.Width + lFileName.Location.X + tb.Width + lParamName.Width + tParamName.Width + cb_ParamList.Width + 30), (fPanel.Height - lFileName.Height) / 2);
                checkBoxFile.Name = countPanels.ToString();
                checkBoxFile.Checked = true;

                lOR.Text = "";
                lOR.Location = new Point((lFileName.Width + lFileName.Location.X + tb.Width + lParamName.Width + tParamName.Width + checkBoxFile.Width + 40), (fPanel.Height - tb.Height) / 2);
                lOR.Name = countPanels.ToString();

                tool.SetToolTip(tb, "Двойной клик для выбора файла");
                tool.SetToolTip(tParamName, "Введите частоту записи в файл, в мс");
                tool.SetToolTip(cb_ParamList, "Перечень параметров выбранного файла");*/

                fPanel.Controls.Add(dgv);
                fPanel.Controls.Add(butPanel);
                fPanel.Controls.Add(tbFormula);
                fPanel.Controls.Add(lFormula);
                fPanel.Controls.Add(tbStartPos);
                fPanel.Controls.Add(lStartPos);
                fPanel.Controls.Add(cb_ParamList);
                fPanel.Controls.Add(lFileName);
                fPanel.Controls.Add(cb_Fields);
                fPanel.Controls.Add(lFields);

                // fPanel.Controls.Add(checkBoxFile);

                /*   fPanel.Controls.Add(tParamName);*/

                /*fPanel.Controls.Add(tb);*/

                /*  fPanel.Controls.Add(lOR);
                  fPanel.Controls.Add(lLVD);
                  fPanel.Controls.Add(lParam);*/

                panel1.Controls.Add(fPanel);
                countPanels++;
                Array.Resize(ref isConvert, isConvert.Length + 1);
                isConvert[isConvert.Length - 1] = false;
            }
            catch (Exception ex) { parent.iw.ErrorInformation("Ошибка создания панели", ex.ToString(), true); }
        }

        void dgv_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
            KryptonDataGridView dd = sender as KryptonDataGridView;
            int index = Convert.ToInt32(dd.Name.Split('_')[1]);
            KryptonTextBox _tb = ((KryptonTextBox)(panel1.Controls["Pan_" + index.ToString()].Controls["tb_" + index.ToString()]));
            if (e.Control && e.KeyCode == Keys.F)
            {
                if (!isConvert[index])
                {
                    ConvertParam(dd, true, index, true);
                    ConvertParam(_tb, true, index, true);
                    isConvert[index] = !isConvert[index];
                }
                else
                {
                    ConvertParam(dd, false, index, true);
                    ConvertParam(_tb, false, index, true);
                    isConvert[index] = !isConvert[index];
                }
            }
            }
            catch (Exception ex) { parent.iw.ErrorInformation("Ошибка перевода величин", ex.ToString(), true); }
            /* if (e.KeyCode == Keys.Delete)
                 ((Panel)(dd.Parent.Parent)).Controls.RemoveAt(index);*/

        }

        bool[] isConvert = new bool[0];
        /// <summary>
        /// Конвертация из градусов в градусы-минуты-секунды в DataGridView
        /// </summary>
        /// <param name="dd">DataGridView</param>
        /// <param name="k">Конвертировать или нет</param>
        /// <param name="_index">Индекс панели в коротой находится DataGridView</param>
        void ConvertParam(KryptonDataGridView dd, bool k, int _index, bool isShowResult)
        {
            for (int i = 0; i < dd.RowCount; i++)
            {
                if (k)
                {
                    double c = Convert.ToDouble(dd[2, i].Value);
                    double x1 = Math.Truncate(c); //Целая часть числа (градус)
                    double x2 = Math.Truncate((c - x1) * 60);
                    double x3 = Math.Truncate(((c - x1) * 60 - x2) * 60); ;
                    if (isShowResult) dd[2, i].Value = String.Format("{0}°{1}'{2}\"", x1, Math.Abs(x2), Math.Abs(x3));
                    
                }
                else
                {
                    string[] path = new string[3];
                    path[0] = dd[2, i].Value.ToString().Split('°')[0];
                    path[1] = dd[2, i].Value.ToString().Split('°')[1].Split('\'')[0];
                    path[2] = dd[2, i].Value.ToString().Split('°')[1].Split('\'')[1].Split('\"')[0];

                    if (Convert.ToDouble(path[0]) < 0)
                    {
                        path[1] = (-1 * Convert.ToDouble(path[1])).ToString();
                        path[2] = (-1 * Convert.ToDouble(path[2])).ToString();
                    }
                    if(isShowResult) dd[2, i].Value = (Convert.ToDouble(path[0]) + (Convert.ToDouble(path[2]) / 60 + Convert.ToDouble(path[1])) / 60).ToString();
                }
            }
            
        }

        /// <summary>
        /// Конвертация из градусов в градусы-минуты-секунды в TextBox
        /// </summary>
        /// <param name="dd">TextBox</param>
        /// <param name="k">Конвертировать или нет</param>
        /// <param name="_index">Индекс панели в коротой находится TextBox</param>
        void ConvertParam(KryptonTextBox tb, bool k, int _index, bool isShowResult)
        {        
            if(tb.Text!=string.Empty)
            if (k)
            {                
                double c = Convert.ToDouble(tb.Text);
                double x1 = Math.Truncate(c); //Целая часть числа (градус)
                double x2 = Math.Truncate((c - x1) * 60);
                double x3 = Math.Truncate(((c - x1) * 60 - x2) * 60);

                if (isShowResult) if (x1 == 0 && tb.Text.Contains('-')) tb.Text = String.Format("-{0}°{1}'{2}\"", x1, Math.Abs(x2), Math.Abs(x3));
                else tb.Text = String.Format("{0}°{1}'{2}\"", x1, Math.Abs(x2), Math.Abs(x3));
            }
            else
            {
                string[] path = new string[3];
                path[0] = tb.Text.Split('°')[0];
                path[1] = tb.Text.Split('°')[1].Split('\'')[0];
                path[2] = tb.Text.Split('°')[1].Split('\'')[1].Split('\"')[0];

                if (/*Convert.ToDouble(path[0]) >= 0 || Convert.ToDouble(path[1]) < 0 || Convert.ToDouble(path[2]) < 0 || */path[0].Contains('-'))
                {
                    path[1] = (-1 * Convert.ToDouble(path[1])).ToString();
                    path[2] = (-1 * Convert.ToDouble(path[2])).ToString();
                }
                if (isShowResult) tb.Text = (Convert.ToDouble(path[0]) + (Convert.ToDouble(path[2]) / 60 + Convert.ToDouble(path[1])) / 60).ToString();
            }            
        }

        void bDelRow_Click(object sender, EventArgs e)
        {
            try
            {
            KryptonButton b = sender as KryptonButton;
            if(((KryptonDataGridView)(b.Parent.Parent.Controls[0])).RowCount > 0)
                ((KryptonDataGridView)(b.Parent.Parent.Controls[0])).Rows.RemoveAt(((KryptonDataGridView)(b.Parent.Parent.Controls[0])).RowCount - 1);
            }
            catch (Exception ex) { parent.iw.ErrorInformation("Ошибка удаления строки", ex.ToString(), true); }
        }

        void bAddRow_Click(object sender, EventArgs e)
        {
            try
            {
            KryptonButton b = sender as KryptonButton;
            ((KryptonDataGridView)(b.Parent.Parent.Controls[0])).Rows.Add();
            }
            catch (Exception ex) { parent.iw.ErrorInformation("Ошибка добавления строки", ex.ToString(), true); }
        }


        int curRow = -1, curCol = -1;
        void dgv_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                KryptonDataGridView dd = sender as KryptonDataGridView;
                if (e.RowIndex != -1 && e.ColumnIndex != -1) dd[e.ColumnIndex, e.RowIndex].Style.BackColor = Color.White;
                int index = Convert.ToInt32(dd.Name.Split('_')[1]);
                if (e.Button == System.Windows.Forms.MouseButtons.Right /*&& !isConvert[index]*/)
                {
                    curCol = e.ColumnIndex;
                    curRow = e.RowIndex;
                    if (curCol > -1 && curRow > -1)
                    {

                        ((KryptonDataGridView)(dd.Parent.Controls[0])).ClearSelection();
                        ((KryptonDataGridView)(dd.Parent.Controls[0]))[curCol, curRow].Selected = true;
                        ContextMenu cont = new ContextMenu();
                        MenuItem mi = new MenuItem();

                        MarkerText[] marker = parent.Plot.Multiplot.Subplots
                            .GetPlot(((KryptonComboBox)(panel1.Controls["Pan_" + index].Controls["cbF_" + index])).SelectedIndex)
                            .GetPlottables<MarkerText>()
                            .Where(q => q.GraphIndex > 0).ToArray();

                        for (int i = 0; i < marker.Length; i++)
                        {
                            if (Convert.ToInt32(marker[i].GraphIndex) != -1)
                            {
                                mi = new MenuItem(marker[i].MarkerName);
                                mi.Click += (s, ex) =>
                                {
                                    for (int k = 0; k < marker.Length; k++)
                                    {
                                        if (((MenuItem)s).Text == marker[k].MarkerName)
                                        {
                                            ((KryptonDataGridView)(dd.Parent.Controls[0]))[curCol, curRow].Value = marker[k].X;
                                            ((KryptonDataGridView)(dd.Parent.Controls[0]))[curCol, curRow].ToolTipText = marker[k].GraphIndex.ToString();
                                        }
                                    }
                                };

                                cont.MenuItems.Add(mi);
                            }
                        }

                        ((KryptonDataGridView)(dd.Parent.Controls[0]))[curCol, curRow].Selected = true;
                        ((KryptonDataGridView)(dd.Parent.Controls[0])).ContextMenu = cont;

                        cont.Show(((KryptonDataGridView)(dd.Parent.Controls[0])), new Point(e.X, e.Y));
                    }
                }
            }
            catch (Exception ex) { parent.iw.ErrorInformation("Ошибка отображения маркеров", ex.ToString(), true); }
        }
        

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AddFilePanel();
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < panel1.Controls.Count; i++)
                if (panel1.Controls[i].Focused)
                {
                    panel1.Controls.RemoveAt(i);
                    break;
                }
        }

        private void очиститьВсеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach(KryptonPanel t in panel1.Controls)
            {
                ((KryptonDataGridView)t.Controls[0]).Rows.Clear();
                ((KryptonDataGridView)t.Controls[0]).RowCount = 0;
            }
        }

        private void диапазонToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
                    }

        private void расчитатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                bool s = false;
                for (int i = 0; i < panel1.Controls.Count; i++)
                {
                    KryptonComboBox _c = ((KryptonComboBox)(panel1.Controls["Pan_" + i.ToString()].Controls["cb_" + i.ToString()]));
                    KryptonDataGridView _dgv = ((KryptonDataGridView)(panel1.Controls["Pan_" + i.ToString()].Controls["dgv_" + i.ToString()]));
                    KryptonTextBox _tb = ((KryptonTextBox)(panel1.Controls["Pan_" + i.ToString()].Controls["tb_" + i.ToString()]));
                    KryptonTextBox _tbF = ((KryptonTextBox)(panel1.Controls["Pan_" + i.ToString()].Controls["tbF_" + i.ToString()]));
                    double q = 0;
                    if (_c.SelectedItem != null && CheckTextBox(_tb) && CheckDataGR(_dgv))
                    {
                        s = true;
                    }
                    else
                        s = false;
                }

                if (s)
                {
                    for (int i = 0; i < panel1.Controls.Count; i++)
                    {
                        /*Task.Factory.StartNew(() =>
                                   {*/

                        KryptonComboBox _c = ((KryptonComboBox)(panel1.Controls["Pan_" + i.ToString()].Controls["cb_" + i.ToString()]));
                        KryptonDataGridView _dgv = ((KryptonDataGridView)(panel1.Controls["Pan_" + i.ToString()].Controls["dgv_" + i.ToString()]));
                        KryptonTextBox _tb = ((KryptonTextBox)(panel1.Controls["Pan_" + i.ToString()].Controls["tb_" + i.ToString()]));
                        KryptonTextBox _tbF = ((KryptonTextBox)(panel1.Controls["Pan_" + i.ToString()].Controls["tbF_" + i.ToString()]));
                        double start = 0;
                        if (isConvert[i])
                        {
                            string[] path = new string[3];
                            path[0] = _tb.Text.Split('°')[0];
                            path[1] = _tb.Text.Split('°')[1].Split('\'')[0];
                            path[2] = _tb.Text.Split('°')[1].Split('\'')[1].Split('\"')[0];

                            if (path[0].Contains('-'))
                            {
                                path[1] = (-1 * Convert.ToDouble(path[1])).ToString();
                                path[2] = (-1 * Convert.ToDouble(path[2])).ToString();
                            }

                            start = (Convert.ToDouble(path[0]) + (Convert.ToDouble(path[2]) / 60 + Convert.ToDouble(path[1])) / 60);

                            ConvertParam(_dgv, !isConvert[i], i, true);
                            ConvertParam(_tb, !isConvert[i], i, true);
                            isConvert[i] = !isConvert[i];
                        }
                        else start = Convert.ToDouble(_tb.Text);
                        //isConvert[i] = false;
                        for (int row = 0; row < _dgv.RowCount; row++)
                        {
                            int from = Convert.ToInt32(_dgv[0, row].ToolTipText);
                            int to = Convert.ToInt32(_dgv[1, row].ToolTipText);
                            /*DataPoint[] dp = parent.graphic[_c.SelectedIndex].Points.Skip(from).Take(to- from).ToArray();
                            double[] y = dp.Select(q => q.Y).ToArray();
                            double max = y.Max();*/
                            //double[] y = parent.graphic[_c.SelectedIndex].Points.Skip(from).Take(to - from).Select(xz => xz.Y).ToArray();

                            if (((ScottSeries)_c.SelectedItem)._ys.Count >= (from) && ((ScottSeries)_c.SelectedItem)._ys.Count >= (to))
                            {
                                if (from != to)
                                {
                                    double[] y = ((ScottSeries)_c.SelectedItem)._ys.Skip(from).Take(to - from).ToArray();

                                    for (int k = 0; k < y.Length; k++)
                                        y[k] = Math.Abs(y[k] - start);
                                    _dgv[2, row].Value = y.Max() * DopCount(_tbF);
                                }
                                else if (from == to)
                                {
                                    double y = ((ScottSeries)_c.SelectedItem)._ys[from];

                                    y = Math.Abs(y - start);
                                    _dgv[2, row].Value = y * DopCount(_tbF);
                                }
                            


                               /* double[] y = from != to ? ((ScottSeries)_c.SelectedItem)._ys.Skip(from).Take(to - from).ToArray() :
                                    ((ScottSeries)_c.SelectedItem)._ys.Skip(from).Take(from).ToArray();// parent.graphic[_c.SelectedIndex].Points.Skip(from).Take(to - from).Select(xz => xz.Y).ToArray();


                                for (int k = 0; k < y.Length; k++)
                                    y[k] = Math.Abs(y[k] - start);
                                _dgv[2, row].Value = y.Max() * DopCount(_tbF);*/
                            }
                            //isConvert[i] = false;
                            /*if (isConvert[i])
                            ConvertParam(_dgv, !isConvert[i], i, true);
                            ConvertParam(_tb, !isConvert[i], i, true);*/

                            //else ConvertParam(_dgv, true, i, true);
                            /* if (isConvert[i])
                             {
                                 ConvertParam(_dgv, false, i, true);
                                 ConvertParam(_tb, false, i, true);
                             }
                             else
                             {
                                 ConvertParam(_dgv, true, i, true);
                                 ConvertParam(_tb, true, i, true);
                             }*/

                            /*for (int ind = Convert.ToInt32(_dgv[0, row].Value); ind <= Convert.ToInt32(_dgv[1, row].Value); ind++)
                            {

                            }*/
                        }


                        /* for (int row = 0; row < _dgv.RowCount; row++)
                             _dgv[2, row].Value = Convert.ToDouble(_dgv[1, row].Value) - Convert.ToDouble(_dgv[0, row].Value);*/

                        //  });
                    }
                }
            }
            catch (Exception ex) { parent.iw.ErrorInformation("Ошибка расчета", ex.ToString(), true); }
        }

        /// <summary>
        /// Проверка на заполнение и соответствие датагрида
        /// </summary>
        /// <param name="_dgv"></param>
        /// <returns></returns>
        bool CheckDataGR(KryptonDataGridView _dgv)
        {
            int err = 0;
            if (_dgv.RowCount == 0)
                return false;
            if (_dgv.RowCount > 0)
            {
                for (int col = 0; col < _dgv.ColumnCount-1; col++)
                    for (int row = 0; row < _dgv.RowCount; row++)
                        if (_dgv[col, row].Value == null)
                        {
                            _dgv[col, row].Style.BackColor = Color.Red;
                            err++;
                        }
                if (err > 0)
                    return false;                
            }
            return true;
        }

        /// <summary>
        /// Проверка на заполнение и соответствие текстового поля
        /// </summary>
        /// <param name="_dgv"></param>
        /// <returns></returns>
        bool CheckTextBox(KryptonTextBox _tb)
        {
            double err = 0;
            if (_tb.Text == "")
            {
                _tb.BackColor = Color.IndianRed;
                return false;
            }

            if (!isConvert[Convert.ToInt32(_tb.Name.Split('_')[1])] && !double.TryParse(_tb.Text, out err))
            {
                _tb.BackColor = Color.IndianRed;
                return false;
            }
           
            return true;
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "TXT file|*.txt";

                if (sfd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    FileStream f = new FileStream(sfd.FileName, FileMode.OpenOrCreate);
                    StreamWriter sw = new StreamWriter(f);

                    string s = String.Format("Наименование файла параметров:{0}\nНаименование файла проекта:{1}\nДата расчета погрешностей:{2}\n", parent.fullPathToFile, parent.projectName, DateTime.Now.ToLongDateString() + " " + DateTime.Now.ToLongTimeString());
                    sw.WriteLine(s);

                    for (int i = 0; i < panel1.Controls.Count; i++)
                    {
                        KryptonComboBox _c = ((KryptonComboBox)(panel1.Controls["Pan_" + i.ToString()].Controls["cb_" + i.ToString()]));
                        KryptonDataGridView _dgv = ((KryptonDataGridView)(panel1.Controls["Pan_" + i.ToString()].Controls["dgv_" + i.ToString()]));
                        KryptonTextBox _tb = ((KryptonTextBox)(panel1.Controls["Pan_" + i.ToString()].Controls["tb_" + i.ToString()]));
                        KryptonTextBox _tbF = ((KryptonTextBox)(panel1.Controls["Pan_" + i.ToString()].Controls["tbF_" + i.ToString()]));

                        //if (!isConvert[i]) { ConvertParam(_tb, true, i, true); ConvertParam(_dgv, true, i, true); isConvert[i] = true; }
                        s = String.Format("Параметр:{0}\nНачальное значение:{1}\nДополнительный расчет:{2}\n", ((ScottSeries)_c.SelectedItem).LegendText, _tb.Text, _tbF.Text == string.Empty ? "Отсутствует" : _tbF.Text);
                        sw.WriteLine(s);

                        s = String.Format("{0}\t{1}\t{2}\n", _dgv.Columns[0].HeaderText, _dgv.Columns[1].HeaderText, _dgv.Columns[2].HeaderText);
                        sw.WriteLine(s);

                        int maxInd = -1;
                        for (int k = 0; k < _dgv.RowCount; k++)
                        {
                           /* for (int j = 0; j < _dgv.RowCount; j++)
                            {
                                if(isConvert[i])
                                {

                                }
                            }*/
                                s = String.Format("{0}\t{1}\t{2}\n", _dgv[0, k].Value.ToString(), _dgv[1, k].Value.ToString(), _dgv[2, k].Value.ToString());
                            sw.WriteLine(s);
                        }
                    }
                    sw.Close();

                    parent.iw.CommonInformation("Расчет погрешности:", 
                        $"Файл расчета погрешности {Path.GetFileName(sfd.FileName)} успешно сохранен", "Открыть файл", 
                        sfd.FileName, true);
                }
            }
            catch (Exception ex) { parent.iw.ErrorInformation("Ошибка сохранения", ex.ToString(), true); }
        }

        private void добавитьToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AddFilePanel();
        }

        private void kryptonRibbonGroupButton5_Click(object sender, EventArgs e)
        {
            try
            {
                задатьКакToolStripMenuItem.DropDownItems.Clear();
                foreach (KryptonPanel t in panel1.Controls)
                {
                    задатьКакToolStripMenuItem.DropDownItems.Add(((KryptonLabel)t.Controls[t.Controls.Count - 1]).Text.Substring(0, (((KryptonLabel)t.Controls[t.Controls.Count - 1]).Text.Length) - 1));
                    задатьКакToolStripMenuItem.DropDownItems[задатьКакToolStripMenuItem.DropDownItems.Count - 1].Click += (s, ex) =>
                    {
                        ToolStripDropDownItem dd = s as ToolStripDropDownItem;
                        int _ind = dd.GetCurrentParent().Items.IndexOf(dd);

                        for (int i = 0; i < panel1.Controls.Count; i++)
                        {
                            ((KryptonDataGridView)(panel1.Controls[i].Controls[0])).RowCount = ((KryptonDataGridView)(panel1.Controls[_ind].Controls[0])).RowCount;
                            for (int k = 0; k < ((DataGridView)(panel1.Controls[_ind].Controls[0])).RowCount; k++)
                            {
                                ((KryptonDataGridView)(panel1.Controls[i].Controls[0]))[0, k].Value = ((KryptonDataGridView)(panel1.Controls[_ind].Controls[0]))[0, k].Value;
                                ((KryptonDataGridView)(panel1.Controls[i].Controls[0]))[1, k].Value = ((KryptonDataGridView)(panel1.Controls[_ind].Controls[0]))[1, k].Value;

                                ((KryptonDataGridView)(panel1.Controls[i].Controls[0]))[0, k].ToolTipText = ((KryptonDataGridView)(panel1.Controls[_ind].Controls[0]))[0, k].ToolTipText;
                                ((KryptonDataGridView)(panel1.Controls[i].Controls[0]))[1, k].ToolTipText = ((KryptonDataGridView)(panel1.Controls[_ind].Controls[0]))[1, k].ToolTipText;
                            }
                        }
                    };
                }
            }
            catch (Exception ex) { parent.iw.ErrorInformation("Ошибка диапазона", ex.ToString(), true); }
        }

        private void kryptonRibbonGroupButton5_DropDown(object sender, ContextMenuArgs e)
        {
            try
            {
                contextMenuStrip1.Items.Clear();
                foreach (KryptonPanel t in panel1.Controls)
                {
                    //задатьКакToolStripMenuItem.DropDownItems.Add(((KryptonLabel)t.Controls[t.Controls.Count - 1]).Text.Substring(0, (((KryptonLabel)t.Controls[t.Controls.Count - 1]).Text.Length) - 1));
                    contextMenuStrip1.Items.Add(((KryptonLabel)t.Controls[t.Controls.Count - 3]).Text.Substring(0, (((KryptonLabel)t.Controls[t.Controls.Count - 3]).Text.Length) - 1));
                    contextMenuStrip1.Items[contextMenuStrip1.Items.Count - 1].Click += (s, ex) =>
                    {
                        ToolStripDropDownItem dd = s as ToolStripDropDownItem;
                        int _ind = dd.GetCurrentParent().Items.IndexOf(dd);

                        for (int i = 0; i < panel1.Controls.Count; i++)
                        {
                            ((KryptonDataGridView)(panel1.Controls[i].Controls[0])).RowCount = ((KryptonDataGridView)(panel1.Controls[_ind].Controls[0])).RowCount;
                            for (int k = 0; k < ((DataGridView)(panel1.Controls[_ind].Controls[0])).RowCount; k++)
                            {
                                ((KryptonDataGridView)(panel1.Controls[i].Controls[0]))[0, k].Value = ((KryptonDataGridView)(panel1.Controls[_ind].Controls[0]))[0, k].Value;
                                ((KryptonDataGridView)(panel1.Controls[i].Controls[0]))[1, k].Value = ((KryptonDataGridView)(panel1.Controls[_ind].Controls[0]))[1, k].Value;

                                ((KryptonDataGridView)(panel1.Controls[i].Controls[0]))[0, k].ToolTipText = ((KryptonDataGridView)(panel1.Controls[_ind].Controls[0]))[0, k].ToolTipText;
                                ((KryptonDataGridView)(panel1.Controls[i].Controls[0]))[1, k].ToolTipText = ((KryptonDataGridView)(panel1.Controls[_ind].Controls[0]))[1, k].ToolTipText;
                            }
                        }
                    };
                }
            }
            catch (Exception ex) { parent.iw.ErrorInformation("Ошибка диапазона", ex.ToString(), true); }
        }

        /// <summary>
        /// Дополнительный расчет перед выводом
        /// </summary>
        /// <param name="data"></param>
        private double DopCount(KryptonTextBox tb)
        {
            if (tb.Text != string.Empty)            
                return Scet(tb.Text);            
            else
                return 1;
        }

        public double Scet(string a)
        {
            string[] func = new string[] { "sqrt", "abs", "cos", "sin" };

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

        bool isCalc = false;

        private void ErrorCounter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
            {
                isCalc = !isCalc;
            }

            if (isCalc)
            {
                this.Focus();

                toolStripMenuItem1.Text += e.KeyValue.ToString();
            }
        }
    }
}
