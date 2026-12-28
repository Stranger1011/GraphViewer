using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OxyPlot;
using OxyPlot.Axes;
using System.IO;
using System.Reflection;
using OxyPlot.Legends;

namespace Gyro2
{
    public partial class GraphSettings : Form
    {
        public double[] axesTitleSize = new double[10];

        public double[] q = new double[10], l = new double[2];

        public double[] axesFrom = new double[10], axesTo = new double[10], axesMajorStep = new double[10], axesMinorStep = new double[10], 
            axesGridMajorThickness = new double[10], axesGridMinorThickness = new double[10], axesFontSize = new double[10], seriesThickness = new double[40];
            
        public string[] axesTitle = new string[10];
        public int[] axesTypeAxis = new int[10], axesGridMinorType = new int[10], axesGridMajorType = new int[10];
        public Color[] axesGridMajorColor = new Color[10], axesGridMinorColor = new Color[10], seriesColor = new Color[40];
        public Color graphTitleColor, legendBorderColor;
        public string graphTitle = "", graphFont = "", legendFont = "";
        public double graphTitleSize = 0, legendFontSize = 0, legendBorderThickness = 0, legendItemsSpacing = 0;
        public LegendPosition legendPos;

        public bool legendVisible = true;

        EditSettings1 es1 = null;
        Form2 _form2 = null;
        public GraphSettings()
        {
            InitializeComponent();           
        }

        public GraphSettings(Form2 _f2)
        {
            InitializeComponent();
            _form2 = _f2;

            PropertyInfo[] prop = typeof(Color).GetProperties(BindingFlags.Static | BindingFlags.DeclaredOnly | BindingFlags.Public);
            foreach (PropertyInfo c in prop)
            {
                comboBox1.Items.Add(c.Name);
            }

            //es1 = new EditSettings1(_form2, this, null);
        }

        public void LoadSettings()
        {
            string[] _s = Properties.Settings.Default.FormatFiles.Split('|');
            for (int i = 0; i < _s.Length; i = i + 2)
                FormatListDown.Items.Add(_s[i + 1]);

            _form2.LoadGrid(Properties.Settings.Default.AllPath.Split('|'), GridFolder);

            GridFolder[0, 0].ToolTipText = "PathSystem - Системная папка для хранения необходимых компонетнов программы. (Не изменяется)";
            GridFolder[0, 1].ToolTipText = "PathGraph";
            GridFolder[0, 2].ToolTipText = "PathTemp - Папка временных файлов создаваемых программой. (Очистка после закрытия программы)";
            GridFolder[0, 3].ToolTipText = "PathSave - Папка сохранения файлов (картинки, отчеты). Для более комфортной работы с программой";
            GridFolder[0, 4].ToolTipText = "PathServer - Папка обновления программы и хранения Log. При остутсвии подключения автоматически примет PathSystem";

            _form2.LoadGrid(Properties.Settings.Default.FormatFiles.Split('|'), GridType);

            cb_XAxisParam.SelectedIndex = Properties.Settings.Default.selectedTimeParam;

            if (cb_XAxisParam.SelectedIndex == 0)
            {
                tb_Delitel.Enabled = false;
                TimeFormatBox.Enabled = true;
                exitTimeFormat.Enabled = true;
            }
            else
            {
                TimeFormatBox.Enabled = false;
                exitTimeFormat.Enabled = false;
                tb_Delitel.Enabled = true;
            }

            FormatListDown.SelectedItem = Properties.Settings.Default.FormatListDown;
            TimeFormatBox.SelectedItem = Properties.Settings.Default.FormatFileTime;
            exitTimeFormat.SelectedItem = Properties.Settings.Default.exitFormatFile;
            tb_Delitel.Text = Properties.Settings.Default.FormatFileIndex;


            string[] graphConst = Properties.Settings.Default.GraphContainsText.Split(';'), graphColors = Properties.Settings.Default.GraphContainsColor.Split(';');
           // dgColorDefault.RowCount = graphColors.Length;

            for (int i = 0; i < graphColors.Length; i++)
            {
                if (graphConst[i] != "")
                {
                    dgColorDefault.RowCount++;
                    dgColorDefault[0, i].Value = graphConst[i];
                    dgColorDefault[1, i].Style.BackColor = Color.FromArgb(Convert.ToInt32(graphColors[i]));
                }
            }

            dgColorDefault.AllowUserToAddRows = true;
            GetColorFiles();
            cbChoiseColors.SelectedItem = Path.GetFileNameWithoutExtension(Properties.Settings.Default.DefaultColors);
            
            GraphSplitterBox.Text = Properties.Settings.Default.GraphSplitter;

            cbAutoSave.Checked = Properties.Settings.Default.AutoSaveProject;
            cbReserveCopy.Checked = Properties.Settings.Default.ReserveCopy;
            numRCcount.Value = Properties.Settings.Default.RCcount;

            if (!cbReserveCopy.Checked)
            {
                numRCcount.Enabled = false;
            }
            GetInfoBar();
        }

        string CompareDataGrid(DataGridView dgv)
        {
            string str = "";
            for (int i = 0; i < dgv.RowCount; i++)
            {
                str += dgv.Rows[i].Cells[0].Value + "|" + dgv.Rows[i].Cells[1].Value;
                if (i != dgv.RowCount - 1)
                    str += "|";
            }

            return str;
        }

        public string[] paramCont = new string[0];
        public string[] unit = new string[0];
        public int[] colors = new int[0];

        private void button1_Click(object sender, EventArgs e)
        {
            #region Сохранение настроек первой вкладки
            if (tabControl1.SelectedIndex == 0)
            {
                //Сохранение таблицы расширения
                Properties.Settings.Default.AllPath = CompareDataGrid(GridFolder);
                Properties.Settings.Default.FormatFiles = CompareDataGrid(GridType);
                //Сохранение формата и разделителя
                Properties.Settings.Default.selectedTimeParam = cb_XAxisParam.SelectedIndex;                
                Properties.Settings.Default.FormatListDown = FormatListDown.SelectedItem.ToString();
                Properties.Settings.Default.FormatFileTime = TimeFormatBox.SelectedItem.ToString();


                if (cb_XAxisParam.SelectedIndex == 0)
                {
                    switch (TimeFormatBox.SelectedIndex)
                    {
                        case 0: //Properties.Settings.Default.FormatFileIndex = "3600";
                            switch (exitTimeFormat.SelectedIndex)
                            {
                                case 0: Properties.Settings.Default.FormatFileIndex = "1";
                                    break;
                                case 1: Properties.Settings.Default.FormatFileIndex = "60";
                                    break;
                                case 2: Properties.Settings.Default.FormatFileIndex = "3600";
                                    break;
                            } break;
                        case 1: //Properties.Settings.Default.FormatFileIndex = "60";
                            switch (exitTimeFormat.SelectedIndex)
                            {
                                case 0: Properties.Settings.Default.FormatFileIndex = "0,01666666666666666666666666666667";
                                    break;
                                case 1: Properties.Settings.Default.FormatFileIndex = "1";
                                    break;
                                case 2: Properties.Settings.Default.FormatFileIndex = "60";
                                    break;
                            } break;
                        case 2: //Properties.Settings.Default.FormatFileIndex = "1";
                            switch (exitTimeFormat.SelectedIndex)
                            {
                                case 0: Properties.Settings.Default.FormatFileIndex = "0,0002777777778";
                                    break;
                                case 1: Properties.Settings.Default.FormatFileIndex = "0,01666666666666666666666666666667";
                                    break;
                                case 2: Properties.Settings.Default.FormatFileIndex = "1";
                                    break;
                            } break;
                    }
                    Properties.Settings.Default.exitFormatFile = exitTimeFormat.SelectedItem.ToString();
                }
                else
                {
                    Properties.Settings.Default.exitFormatFile = "Другое";
                    Properties.Settings.Default.FormatFileIndex = tb_Delitel.Text;
                }
                Properties.Settings.Default.GraphSplitter = GraphSplitterBox.Text;


                //Сохранение автосхранения и резервной копии
                Properties.Settings.Default.AutoSaveProject = cbAutoSave.Checked;
                Properties.Settings.Default.ReserveCopy = cbReserveCopy.Checked;
                Properties.Settings.Default.RCcount = numRCcount.Value;
            }
            #endregion

            #region Сохранение настроек второй вкладки
            if (tabControl1.SelectedIndex == 1)
            {
                paramCont = new string[dgColorDefault.RowCount];
                colors = new int[dgColorDefault.RowCount];
                unit = new string[dgColorDefault.RowCount];

                for (int i = 0; i < dgColorDefault.RowCount; i++)
                {
                    if (dgColorDefault[0, i].Value != null)
                    {
                        paramCont[i] = dgColorDefault[0, i].Value.ToString();
                        colors[i] = dgColorDefault[1, i].Style.BackColor.ToArgb();
                        if (dgColorDefault[2, i].Value != null)
                            unit[i] = dgColorDefault[2, i].Value.ToString();
                        else
                            unit[i] = " ";
                    }
                }

                Properties.Settings.Default.GraphContainsText = string.Join(";", paramCont);
                Properties.Settings.Default.GraphContainsColor = string.Join(";", colors);
                Properties.Settings.Default.GraphContainsUnit = string.Join(";", unit);
                if(cbChoiseColors.SelectedIndex != -1)
                    Properties.Settings.Default.DefaultColors = fileCount[cbChoiseColors.SelectedIndex-1];

            }

            #endregion

            #region Сохранение настроек третьей вкладки
            if (tabControl1.SelectedIndex == 2)
            {
                string _s = "";
                for (int i = 0; i < checkedListBox1.Items.Count; i++)
                {
                    if (checkedListBox1.GetItemChecked(i))
                        _s += "1";
                    else
                        _s += "0";

                    if (i != checkedListBox1.Items.Count-1)
                        _s += ";";
                }

                Properties.Settings.Default.VisibleInfoBar = _s;
            }


            #endregion

            #region Сохранение настроек четвертой вкладки
            if (tabControl1.SelectedIndex == 3)
            {
                
            }
            #endregion
            Properties.Settings.Default.Save();

            _form2.UpdateSettings();
            MessageBox.Show("Настройки сохранены");
            //this.Close();
        }

        private void GraphSettings_FormClosing(object sender, FormClosingEventArgs e)
        {
            /*e.Cancel = true;
            this.Visible = false;*/
            Dispose();
        }
             

        int ExceptionGrid(DataGridView dgv)
        {
            if (dgv.CurrentRow.Index != -1)
                for (int i = 0; i < dgv.RowCount; i++)
                {
                    if (dgv.Rows[i].Cells[0].Value.ToString() == "PathSystem" || dgv.Rows[i].Cells[0].Value.ToString() == "PathTemp")
                    {
                        if (dgv.CurrentRow.Index == 0 || dgv.CurrentRow.Index == 2)
                        {
                            MessageBox.Show("Данный параметр изменить невозможно", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            _form2.Log(Form2.LogType.Warn, "Попытка изменить параметр");
                            return -1;
                        }
                        break;
                    }
                }
            else
            {
                MessageBox.Show("Не выбран параметр", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
            return 0;
        }

        void GetGridParam(DataGridView dgv)
        {
            es1.textBox1.Text = dgv.Rows[dgv.CurrentRow.Index].Cells[0].Value.ToString();
            es1.textBox2.Text = dgv.Rows[dgv.CurrentRow.Index].Cells[1].Value.ToString();
        }

        private void EditGrid_Click(object sender, EventArgs e)
        {
            if (es1 == null || es1.IsDisposed)
                es1 = new EditSettings1(_form2, this, sender, GridType.SelectedCells[0].RowIndex);



            Button tsb = (Button)sender;
            switch (tsb.Name)
            {
                case "EditGridFolder":
                    if (ExceptionGrid(GridFolder) >= 0)
                    {
                        es1.Show(this);
                        es1.Text = "Системное расположение";
                        GetGridParam(GridFolder);
                        es1.label1.Text = "Имя";
                        es1.label2.Text = "Значение";
                        es1.label3.Text = "";
                        es1.NewBtn.Visible = false;
                        es1.FolderBtn.Visible = true;
                        es1.textBox1.ReadOnly = true;
                    }
                    break;
                case "EditGridType":
                    {
                        es1.Show(this);
                        es1.Text = "Тип загружаемого файла";
                        GetGridParam(GridType);
                        es1.label1.Text = "Заголовок";
                        es1.label2.Text = "Формат";
                        es1.label3.Text = "";
                        es1.NewBtn.Visible = true;
                        es1.FolderBtn.Visible = false;
                        es1.textBox1.ReadOnly = false;
                    }
                    break;
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 3)
            {
                
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены что хотите сбросить все настройки к заводским?", "ВНИМАНИЕ!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == System.Windows.Forms.DialogResult.Yes)
            {
                Properties.Settings.Default.Reset();
                Properties.Settings.Default.Save();
                LoadSettings();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Visible = false;
        }

       

        public void text_press(object sender, KeyPressEventArgs e)
        {
            TextBox TBox = (TextBox)sender;
            if (!(Char.IsDigit(e.KeyChar)) && !((e.KeyChar == ',') && TBox.Text.IndexOf(",") == -1) && (TBox.Text.Length != 0) && !(TBox.Text.IndexOf("") == -1) && (TBox.Text.IndexOf(" ") == -1))
                if (e.KeyChar != (char)Keys.Back)
                {
                    e.Handled = true;
                }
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
                }
            }

            if (e.ColumnIndex == 2)
            {

            }
        }


        string graphName = "";
        private void bLoadGraph_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.Filter = Properties.Settings.Default.FormatFiles;//"CSV File|*.csv|DAT File|*.dat";

                openFileDialog1.InitialDirectory = _form2.catalogGraph;


                    if (openFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        FileStream fs = new FileStream(openFileDialog1.FileName, FileMode.Open, FileAccess.Read);
                        StreamReader sr = new StreamReader(fs);

                        string curline;
                        string[] name = new string[255];

                        curline = sr.ReadLine();

                        if (Properties.Settings.Default.GraphSplitter != "")
                        {
                            graphName = curline.Replace(Properties.Settings.Default.GraphSplitter.Replace("\"", ""), " ");
                        }

                        dgColorDefault.Rows.Clear();
                        dgColorDefault.RowCount = graphName.Split(' ').Length;

                        for (int x = 0; x < graphName.Split(' ').Length; x++)
                        {
                            dgColorDefault[0, x].Value = graphName.Split(' ')[x];
                            dgColorDefault[1, x].Style.BackColor = Color.Black;
                            //((DataGridViewComboBoxCell)(dgColorDefault[2, x])).Items.AddRange(_form2.Units);
                            
                        }
                        ((DataGridViewComboBoxColumn)(dgColorDefault.Columns[2])).DataSource = new BindingSource(_form2.Units, null);
                        ((DataGridViewComboBoxColumn)(dgColorDefault.Columns[2])).DisplayMember = "Key";
                        ((DataGridViewComboBoxColumn)(dgColorDefault.Columns[2])).ValueMember = "Value";
                        fs.Close();
                    }                                
            }
            catch (Exception ex)
            { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        /// <summary>
        /// Количество файлов палитры
        /// </summary>
        string[] fileCount = new string[0];
        private void cbChoiseColors_DropDown(object sender, EventArgs e)
        {
            GetColorFiles();       
        }

        private void GetColorFiles()
        {
            fileCount = Directory.GetFiles(_form2.catalog, "*.col", SearchOption.TopDirectoryOnly);
            cbChoiseColors.Items.Clear();
            cbChoiseColors.Items.Add("-Новая-");
            for (int i = 0; i < fileCount.Length; i++)
                cbChoiseColors.Items.Add(Path.GetFileNameWithoutExtension(fileCount[i]));
        }

        private void cbChoiseColors_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChoiseColors.SelectedIndex != 0)
            {
                FileStream fs = new FileStream(fileCount[cbChoiseColors.SelectedIndex - 1], FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);

                tbColorsName.Text = cbChoiseColors.SelectedItem.ToString();

                string curline;
                string[] name = new string[255];

                dgColorDefault.Rows.Clear();

                string[] _name = new string[0];
                int[] _color = new int[0];
                string[] _unit = new string[0];

                while ((curline = sr.ReadLine()) != null)
                {
                    Array.Resize(ref _name, _name.Length + 1);
                    Array.Resize(ref _color, _color.Length + 1);
                    Array.Resize(ref _unit, _unit.Length + 1);
                    _name[_name.Length - 1] = curline.Split(';')[0];
                    _color[_color.Length - 1] = Convert.ToInt32(curline.Split(';')[1]);
                    _unit[_unit.Length - 1] = curline.Split(';')[2];
                }

                sr.Close();
                dgColorDefault.RowCount = _name.Length;

                //((DataGridViewComboBoxColumn)(dgColorDefault.Columns[2])).DataSource = new BindingSource(_form2.Units, null);
                ((DataGridViewComboBoxColumn)(dgColorDefault.Columns[2])).Items.AddRange(_form2.Units.Keys.ToArray());
                ((DataGridViewComboBoxColumn)(dgColorDefault.Columns[2])).DisplayMember = "Key";
                ((DataGridViewComboBoxColumn)(dgColorDefault.Columns[2])).ValueMember = "Value";

                for (int i = 0; i < _name.Length; i++)
                {
                    dgColorDefault[0, i].Value = _name[i];
                    dgColorDefault[1, i].Style.BackColor = Color.FromArgb(_color[i]);
                    ((DataGridViewComboBoxCell)(dgColorDefault[2, i])).Value = _unit[i];
                }
            }
            else
            {
                dgColorDefault.Rows.Clear();
                dgColorDefault.RowCount = 1;
            }

        }

        private void bSaveColors_Click(object sender, EventArgs e)
        {
            try
            {
                FileStream fs = new FileStream(_form2.catalog + @"\\" + tbColorsName.Text + ".col", FileMode.Create, FileAccess.ReadWrite);
                StreamWriter sw = new StreamWriter(fs);

                string curline = "";
                string[] name = new string[255];

                for (int i = 0; i < dgColorDefault.RowCount; i++)
                {
                    if (dgColorDefault[0, i].Value != null)
                    {
                        curline += dgColorDefault[0, i].Value.ToString() + ";" + dgColorDefault[1, i].Style.BackColor.ToArgb() + ";";

                        if (((DataGridViewComboBoxCell)dgColorDefault[2, i]).Value == null)
                            curline += " ";
                        else
                            curline += ((DataGridViewComboBoxCell)dgColorDefault[2, i]).Value;

                        if (i != dgColorDefault.RowCount)
                            curline += "\n";
                    }
                }

                sw.Write(curline);
                sw.Close();

                MessageBox.Show("Конфигурация " + tbColorsName.Text + " успешно сохранена");
                _form2.Log(Form2.LogType.Info, "Конфигурация " + tbColorsName.Text + " успешно сохранена");
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.ToString()); }

        }


        public void GetInfoBar()
        {
            string[] _s = Properties.Settings.Default.VisibleInfoBar.Split(';');

            for (int i = 0; i < checkedListBox1.Items.Count; i++)            
                checkedListBox1.SetItemChecked(i, Convert.ToBoolean(Convert.ToInt32(_s[i])));
            
        }

        private void cbReserveCopy_CheckedChanged(object sender, EventArgs e)
        {
            numRCcount.Enabled = cbReserveCopy.Checked;
        }

        private void GridType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Delete)
            {
                int delIndex = -1;
                if (GridType.SelectedCells[0] != null)
                {
                    delIndex = GridType.SelectedCells[0].RowIndex;
                    GridType.Rows.RemoveAt(GridType.SelectedCells[0].RowIndex);
                }

                string[] s1 = Properties.Settings.Default.FormatFiles.Split('|');
                string result = "";



                for (int j = 0; j < s1.Length; j++)
                {
                    if ((j != (delIndex*2)) && (j != ((delIndex *2) + 1)))
                    {
                        result += s1[j];

                        if (j == s1.Length - 1)
                            break;
                        result += "|";
                    }
                }

                Properties.Settings.Default.FormatFiles = result;
                Properties.Settings.Default.Save();
                s1 = result.Split('|');
                _form2.LoadGrid(s1, GridType);
            }
        }

        private void comboBox1_DrawItem(object sender, DrawItemEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle rect = e.Bounds;

            if (e.Index >= 0)
            {
                string n = ((ComboBox)sender).Items[e.Index].ToString();
                Font f = new Font("Arial", 9, FontStyle.Regular);
                Color c = Color.FromName(n);
                Brush b = new SolidBrush(c);
                g.DrawString(n, f, Brushes.Black, rect.X, rect.Top);
                g.FillRectangle(b, rect.X + 110, rect.Y, rect.Width - 10, rect.Height);
            }
        }

        private void GraphSettings_Load(object sender, EventArgs e)
        {
        }


        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (MessageBox.Show("Список 'Последние файлы' будет полностью очищен", "Внимание",MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == System.Windows.Forms.DialogResult.Yes)
            {
                _form2.lastOpenedFiles.Clear();
                Properties.Settings.Default.LastOpened = "";
                Properties.Settings.Default.Save();
            }
        }

    }
}
