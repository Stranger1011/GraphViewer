using Krypton.Toolkit;
//using Microsoft.Vbe.Interop;
using ScottPlot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gyro2.GraphViewer
{
    public partial class MainSettings : KryptonForm
    {
        MainGraph f = null;
        string[] fileCount = new string[0];

        public MainSettings(MainGraph _f)
        {
            InitializeComponent();
            f = _f;
        }

        /// <summary>
        /// Выбор панели настроек в дереве
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void kryptonTreeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            foreach(var t in kryptonPanel9.Controls)
            {
                if(t.GetType().Name == "KryptonPanel")
                {
                    if(((KryptonPanel)t).Tag != e.Node.Tag)
                    {
                        ((KryptonPanel)t).Visible = false;
                    }
                    else
                    {
                        ((KryptonPanel)t).Visible = true;
                        ((KryptonPanel)t).Dock = DockStyle.Fill;
                    }
                }
                    
            }
        }


        private void MainSettings_Load(object sender, EventArgs e)
        {
            InitForm();


            LoadSettings();
        }

        private void InitForm()
        {
            cbBrackerTextFont.Items.AddRange(FontFamily.Families.Select(f => f.Name).ToArray());
            cbCrossTextFont.Items.AddRange(FontFamily.Families.Select(f => f.Name).ToArray());

            for (int i = 0; i < 10; i++)
            {
                cbBrackerLineWidth.Items.Add(i + 1);
                cbCrossLineWidth.Items.Add(i + 1);
            }

            for (int i = 8; i < 23; i++)
            {
                cbBrackerTextSize.Items.Add(i);
                cbCrossTextSize.Items.Add(i);
            }

            cbBrackerLineWidth.SelectedIndex = 0;
            cbCrossLineWidth.SelectedIndex = 0;

            cbBrackerTextSize.SelectedIndex = 0;
            cbCrossTextSize.SelectedIndex = 0;
            cbBrackerTextFont.SelectedItem = "Arial";
            cbCrossTextFont.SelectedItem = "Arial";


            LinePattern[] pat = LinePattern.GetAllPatterns();
            cbBrackerLineStyle.DataSource = pat;
            cbBrackerLineStyle.DisplayMember = "Name";
            for (int i = 0; i < pat.Length; i++)
            {
                //cbBrackerLineStyle.Items.Add(pat[i].Name);
                cbCrossLineStyle.Items.Add(pat[i].Name);
            }

            foreach (PaletteModeManager style in Enum.GetValues(typeof(PaletteModeManager)))
            {
                cbStyles.Items.Add(style.ToString());
            }

            if (f.kryptonManager != null)
            {
                int ind = cbStyles.FindStringExact(f.kryptonManager.GlobalPaletteMode.ToString());
                if (ind != -1)
                    cbStyles.SelectedIndex = ind;
            }
            
           // cbBrackerLineStyle.DisplayMember = "Name";
        }

        private void LoadSettings()
        {
            #region --Панель 1 (Системные папки)--
            try
            {
                LoadGrid(Properties.Settings.Default.AllPath.Split('|'), GridFolder);
                GridFolder[0, 0].ToolTipText = "PathSystem - Системная папка для хранения необходимых компонетнов программы. (Не изменяется)";
                GridFolder[0, 1].ToolTipText = "PathGraph";
                GridFolder[0, 2].ToolTipText = "PathTemp - Папка временных файлов создаваемых программой. (Очистка после закрытия программы)";
                GridFolder[0, 3].ToolTipText = "PathSave - Папка сохранения файлов (картинки, отчеты). Для более комфортной работы с программой";
                GridFolder[0, 4].ToolTipText = "PathServer - Папка обновления программы и хранения Log. При остутсвии подключения автоматически примет PathSystem";
            }
            catch (Exception ex) { MessageBox.Show("Ошибка при загрузке системных папок:" + ex.ToString()); }
            #endregion

            #region --Панель 2 (Типы файлов)--
            try
            {
                LoadGrid(Properties.Settings.Default.FormatFiles.Split('|'), GridType);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка при загрузке типов файлов:" + ex.ToString()); }
            #endregion

            #region --Панель 3 (Автосохранение и резервная копия)--
            try
            {
                cbAutoSave.Checked = Properties.Settings.Default.AutoSaveProject;
                cbReserveCopy.Checked = Properties.Settings.Default.ReserveCopy;
                numRCcount.Value = Properties.Settings.Default.RCcount;

                if (!cbReserveCopy.Checked)
                {
                    numRCcount.Enabled = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка при загрузке автосохранения:" + ex.ToString()); }
    #endregion

            #region --Панель 4 (Внешний вид)--
            try
            { 
            GetInfoBar();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка при загрузке внешнего вида:" + ex.ToString()); }
            #endregion

            #region --Панель 5 (Конфигуратор)--
            try
            {
                
                fileCount = Directory.GetFiles(f.catalog, "*.col", SearchOption.TopDirectoryOnly);
                cbChoiseColors.Items.Clear();
                for (int i = 0; i < fileCount.Length; i++)
                    cbChoiseColors.Items.Add(Path.GetFileNameWithoutExtension(fileCount[i]));

                cbChoiseColors.SelectedItem = Path.GetFileNameWithoutExtension(Properties.Settings.Default.DefaultColors); fileCount = new string[0];
            }
            catch (Exception ex) { MessageBox.Show("Ошибка при загрузке конфигуратора:" + ex.ToString()); }
            #endregion

            #region --Панель 6 (Линейка)--

            //MessageBox.Show(Properties.Settings.Default.BrackerLineStyle.ToString());
            //if(Properties.Settings.Default.BrackerLineStyle != null)
            LineStyle ls = Properties.Settings.Default.BrackerLineStyle;
            ScottPlot.LabelStyle label = Properties.Settings.Default.BrackerTextStyle;


            if (ls != null)
            {
                cbBrackerLineStyle.SelectedItem = ls.Pattern;
                bBrackerLineColor.SelectedColor = ls.Color.ToSDColor();
                cbBrackerLineWidth.SelectedItem = (int)ls.Width;
            }

            if (label != null)
            {
                cbBrackerTextFont.SelectedItem = label.FontName;
                cbBrackerTextSize.SelectedItem = (int)label.FontSize;
                bBrackerTextColor.SelectedColor = label.ForeColor.ToSDColor();
                chbBrackerTextBold.Checked = label.Bold;
                chbBrackerTextItalic.Checked = label.Italic;
            }
            #endregion


            #region --Панель 7 (Перекрестие)--
            cbCrossLineStyle.SelectedItem = Properties.Settings.Default.CrossLineStyle;
            bCrossLineColor.SelectedColor = Properties.Settings.Default.CrossLineColor;
            cbCrossLineWidth.SelectedItem = Properties.Settings.Default.CrossLineWidth;

            cbCrossTextFont.SelectedItem = Properties.Settings.Default.CrossTextFont;
            cbCrossTextSize.SelectedItem = Properties.Settings.Default.CrossTextSize;
            bCrossTextColor.SelectedColor = Properties.Settings.Default.CrossTextColor;
            bCrossTextBackgroundColor.SelectedColor = Properties.Settings.Default.CrossTextBackground;
            //MessageBox.Show(Properties.Settings.Default.CrossTextColor.ToString());

            #endregion
        }

        /// <summary>
        /// Загрузка DataGrid
        /// </summary>
        /// <param name="s"></param>
        /// <param name="dgv"></param>
        public void LoadGrid(string[] s, DataGridView dgv)
        {
            //string[] s1 = Properties.Settings.Default.AllPath.Split('|');
            dgv.RowCount = s.Length / 2;
            //dgv.Rows.Add((s.Length) / 2);
            int k = 0;
            for (int i = 0; i < s.Length - 1; i = i + 2)
            {
                dgv.Rows[k].Cells[0].Value = s[i];
                dgv.Rows[k].Cells[1].Value = s[i + 1];
                k++;
            }
        }

        /// <summary>
        /// Установка внешнего вида (checkBoxList)
        /// </summary>
        public void GetInfoBar()
        {
            string[] _s = Properties.Settings.Default.VisibleInfoBar.Split(';');

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
                checkedListBox1.SetItemChecked(i, Convert.ToBoolean(Convert.ToInt32(_s[i])));
            
        }

        /// <summary>
        /// Сохранение установок внешнего вида (checkBoxList)
        /// </summary>
        private void SetInfoBar()
        {
            string _s = "";
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                if (checkedListBox1.GetItemChecked(i))
                    _s += "1";
                else
                    _s += "0";

                if (i != checkedListBox1.Items.Count - 1)
                    _s += ";";
            }

            Properties.Settings.Default.VisibleInfoBar = _s;

            Properties.Settings.Default.FStyle = cbStyles.Text;
            PaletteModeManager newStyle = (PaletteModeManager)Enum.Parse(typeof(PaletteModeManager), Properties.Settings.Default.FStyle);
            f.kryptonManager.GlobalPaletteMode = newStyle;
        }

        /// <summary>
        /// Компановка данных DataGrid
        /// </summary>
        /// <param name="dgv"></param>
        /// <returns></returns>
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

        private void bSaveSettings_Click(object sender, EventArgs e)
        {
            #region --Панель 1 (Системные папки)--
            try
            {
                Properties.Settings.Default.AllPath = CompareDataGrid(GridFolder);                
            }
            catch (Exception ex) { MessageBox.Show("Ошибка при сохранении системных папок:" + ex.ToString()); }
            #endregion

            #region --Панель 2 (Типы файлов)--
            try
            {
                Properties.Settings.Default.FormatFiles = CompareDataGrid(GridType);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка при сохранении типов файлов:" + ex.ToString()); }
            #endregion

            #region --Панель 3 (Автосохранение и резервная копия)--
            try
            {
                Properties.Settings.Default.AutoSaveProject = cbAutoSave.Checked;
                Properties.Settings.Default.ReserveCopy = cbReserveCopy.Checked;
                Properties.Settings.Default.RCcount = numRCcount.Value;
            }
            catch (Exception ex) { MessageBox.Show("Ошибка при сохранении автосохранения:" + ex.ToString()); }
            #endregion

            #region --Панель 4 (Внешний вид)--
            try
            {
                SetInfoBar();


            }
            catch (Exception ex) { MessageBox.Show("Ошибка при сохранении внешнего вида:" + ex.ToString()); }
            #endregion

            #region --Панель 5 (Конфигуратор)--
            try
            {
                string[] paramCont = new string[dgColorDefault.RowCount];
                int[] colors = new int[dgColorDefault.RowCount];
                string[] unit = new string[dgColorDefault.RowCount];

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
               /* if (cbChoiseColors.SelectedIndex != -1)
                    Properties.Settings.Default.DefaultColors = fileCount[cbChoiseColors.SelectedIndex - 1];*/
            }
            catch (Exception ex) { MessageBox.Show("Ошибка при сохранении конфигуратора:" + ex.ToString()); }
            #endregion

            #region --Панель 6 (Линейка)--
            try
            {

                LineStyle ls = new LineStyle()
                {
                    Pattern = (LinePattern)cbBrackerLineStyle.SelectedItem,
                    Color = ScottPlot.Color.FromColor(bBrackerLineColor.SelectedColor),
                    Width = Convert.ToSingle(cbBrackerLineWidth.SelectedItem)
                };

                Properties.Settings.Default.BrackerLineStyle = ls;

                ScottPlot.LabelStyle label = new ScottPlot.LabelStyle()
                {
                    FontSize = (int)cbBrackerTextSize.SelectedItem,
                    ForeColor = ScottPlot.Color.FromColor(bBrackerTextColor.SelectedColor),
                    Bold = chbBrackerTextBold.Checked,
                    Italic = chbBrackerTextItalic.Checked,
                    FontName = cbBrackerTextFont.SelectedItem.ToString(),
                    Alignment = Alignment.LowerCenter
                };

                Properties.Settings.Default.BrackerTextStyle = label;
                /*Properties.Settings.Default.BrackerTextFont = cbBrackerTextFont.SelectedItem.ToString();
                Properties.Settings.Default.BrackerTextSize = (int)cbBrackerTextSize.SelectedItem;
                Properties.Settings.Default.BrackerTextColor = bBrackerTextColor.SelectedColor;
                Properties.Settings.Default.BrackerTextBold = chbBrackerTextBold.Checked;
                Properties.Settings.Default.BrackerTextItalic = chbBrackerTextItalic.Checked;*/
            }
            catch (Exception ex) { MessageBox.Show("Ошибка при сохранении линейки:" + ex.ToString()); }
            #endregion

            #region --Панель 7 (Перекрестие)--
            try
            {
                Properties.Settings.Default.CrossLineStyle = cbCrossLineStyle.SelectedItem.ToString();
                Properties.Settings.Default.CrossLineColor = bCrossLineColor.SelectedColor;
                Properties.Settings.Default.CrossLineWidth = Convert.ToSingle(cbCrossLineWidth.SelectedItem);

                Properties.Settings.Default.CrossTextFont = cbCrossTextFont.SelectedItem.ToString();
                Properties.Settings.Default.CrossTextSize = (int)cbCrossTextSize.SelectedItem;
                Properties.Settings.Default.CrossTextColor = bCrossTextColor.SelectedColor;
                Properties.Settings.Default.CrossTextBackground = bCrossTextBackgroundColor.SelectedColor;
            }
            catch (Exception ex) { MessageBox.Show("Ошибка при сохранении пеекрестия:" + ex.ToString()); }
            #endregion

            Properties.Settings.Default.Save();
            MessageBox.Show("Настройки успешно сохранены");
            this.Close();
        }

        /// <summary>
        /// Сохранение конфигурации
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bSaveColors_Click(object sender, EventArgs e)
        {
            try
            {
                FileStream fs = new FileStream(f.catalog + @"\\" + tbColorsName.Text + ".col", FileMode.Create, FileAccess.ReadWrite);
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
               // _form2.Log(Form2.LogType.Info, "Конфигурация " + tbColorsName.Text + " успешно сохранена");
            }
            catch (Exception ex) { /*_form2.Log(Form2.LogType.Err, ex.ToString());*/ }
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
                ((DataGridViewComboBoxColumn)(dgColorDefault.Columns[2])).Items.Clear();
               ((DataGridViewComboBoxColumn)(dgColorDefault.Columns[2])).Items.AddRange(f.Units.Keys.ToArray());
                ((DataGridViewComboBoxColumn)(dgColorDefault.Columns[2])).DisplayMember = "Key";
                ((DataGridViewComboBoxColumn)(dgColorDefault.Columns[2])).ValueMember = "Value";

                for (int i = 0; i < _name.Length; i++)
                {
                    dgColorDefault[0, i].Value = _name[i];
                    dgColorDefault[1, i].Style.BackColor = System.Drawing.Color.FromArgb(_color[i]);
                    ((DataGridViewComboBoxCell)(dgColorDefault[2, i])).Value = _unit[i];
                }
            }
            else
            {
                dgColorDefault.Rows.Clear();
                dgColorDefault.RowCount = 1;
            }
        }

        private void cbChoiseColors_DropDown(object sender, EventArgs e)
        {
            GetColorFiles();
        }

        private void GetColorFiles()
        {
            fileCount = Directory.GetFiles(f.catalog, "*.col", SearchOption.TopDirectoryOnly);
            cbChoiseColors.Items.Clear();
            cbChoiseColors.Items.Add("-Новая-");
            for (int i = 0; i < fileCount.Length; i++)
                cbChoiseColors.Items.Add(Path.GetFileNameWithoutExtension(fileCount[i]));
        }

        string graphName = "";
        private void bLoadGraph_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog1 = new OpenFileDialog())
                {
                    openFileDialog1.Filter = Properties.Settings.Default.FormatFiles;//"CSV File|*.csv|DAT File|*.dat";

                    openFileDialog1.InitialDirectory = f.catalogGraph;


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
                            dgColorDefault[1, x].Style.BackColor = System.Drawing.Color.Black;
                            //((DataGridViewComboBoxCell)(dgColorDefault[2, x])).Items.AddRange(_form2.Units);

                        }
                        ((DataGridViewComboBoxColumn)(dgColorDefault.Columns[2])).DataSource = new BindingSource(f.Units, null);
                        ((DataGridViewComboBoxColumn)(dgColorDefault.Columns[2])).DisplayMember = "Key";
                        ((DataGridViewComboBoxColumn)(dgColorDefault.Columns[2])).ValueMember = "Value";
                        fs.Close();
                    }
                };
            }            
            catch (Exception ex)
            { /*_form2.Log(Form2.LogType.Err, ex.StackTrace);*/ }
        }

        private void dgColorDefault_CellContentClick(object sender, DataGridViewCellEventArgs e)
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

        private void GridFolder_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex != -1 && e.RowIndex != 0)
            {
                textBox1.Text = ((DataGridView)(sender))[0, e.RowIndex].Value.ToString();
                textBox2.Text = ((DataGridView)(sender))[1, e.RowIndex].Value.ToString();
            }

            if (e.RowIndex == 0) MessageBox.Show("Данный параметр изменить нельзя");
        }

        private void GridType_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                textBox3.Text = ((DataGridView)(sender))[0, e.RowIndex].Value.ToString();
                textBox4.Text = ((DataGridView)(sender))[1, e.RowIndex].Value.ToString();
            }
        }

        private void AddTypeButton_Click(object sender, EventArgs e)
        {
            switch(AddTypeButton.Tag.ToString())
            {
                case "add":
                    string[] s1 = Properties.Settings.Default.FormatFiles.Split('|');
                    string result = "";

                    for (int i = 1; i < s1.Length; i = i + 2)
                    {
                        if (textBox4.Text == s1[i])
                        {
                            MessageBox.Show("Данный формат уже существует", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            break;
                        }
                        else
                        {
                            if ((i + 1) == s1.Length)
                            {
                                Array.Resize(ref s1, s1.Length + 2);
                                s1[s1.Length - 2] = textBox3.Text;
                                s1[s1.Length - 1] = textBox4.Text;

                                for (int j = 0; j < s1.Length; j++)
                                {
                                    result += s1[j];

                                    if (j == s1.Length - 1)
                                        break;
                                    result += "|";
                                }
                                LoadGrid(s1, GridType);
                                break;
                            }
                        }
                    }
                    break;
                case "edit":
                    string[] s2 = Properties.Settings.Default.FormatFiles.Split('|');
                    string result1 = "";

                    for (int i = 1; i < s2.Length; i = i + 2)
                    {
                        if (textBox2.Text == s2[i])
                        {
                            MessageBox.Show("Данный формат уже существует", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            break;
                        }
                        else
                        {
                            if ((i + 1) == s2.Length)
                            {
                                //s2[GridType.SelectedRows[0].Index * 2] = textBox3.Text;
                                //s2[GridType.SelectedRows[0].Index * 2 + 1] = textBox4.Text;

                                for (int j = 0; j < s2.Length; j++)
                                {
                                    if (s2[j] != textBox4.Text)
                                    {
                                        result1 += s2[j];

                                        if (j == s2.Length - 1)
                                            break;
                                        result1 += "|";
                                    }
                                }

                                LoadGrid(result1.Split('|'), GridType);
                                break;
                            }
                        }
                    }
                    break;
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if(GridType.RowCount > 0)
            {
                for(int i = 0; i < GridType.RowCount; i++)
                {
                    if(textBox4.Text == GridType[1,i].Value.ToString())
                    {
                        AddTypeButton.Tag = "edit";
                        AddTypeButton.Values.Image = Properties.Resources.delete_16;
                        AddTypeButton.ToolTipValues.Heading = "Удаление";
                        AddTypeButton.ToolTipValues.Description = "Удаление выбранного типа из таблицы";
                        break;
                    }
                    else
                    {
                        AddTypeButton.Tag = "add";
                        AddTypeButton.Values.Image = Properties.Resources.add_16;
                        AddTypeButton.ToolTipValues.Heading = "Добавление";
                        AddTypeButton.ToolTipValues.Description = "Добавление нового типа файла в таблицу";
                    }
                }
            }
        }

        private void FolderBtn_Click(object sender, EventArgs e)
        {
            using(FolderBrowserDialog fb = new FolderBrowserDialog())
            {
                if(fb.ShowDialog() == DialogResult.OK)
                {
                    textBox2.Text = fb.SelectedPath;
                }
            };
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            try
            {
                string[] s = Properties.Settings.Default.AllPath.Split('|');

                switch (textBox1.Text)
                {
                    case "PathGraph":
                        s[3] = textBox2.Text;
                        break;
                    /* case "PathTemp":
                         Properties.Settings.Default.PathTemp = textBox2.Text;
                         s[5] = textBox2.Text;
                         break;*/
                    case "PathSave":
                        s[7] = textBox2.Text;
                        break;
                    case "PathServer":
                        s[9] = textBox2.Text;
                        break;
                }

                string ss = "";
                for (int i = 0; i < s.Length; i++)
                {
                    ss += s[i];

                    if (i == s.Length - 1)
                        break;
                    ss += "|";
                }

                LoadGrid(s, GridFolder);
            }
            catch (Exception ex) { }
        }
    }
    
}
