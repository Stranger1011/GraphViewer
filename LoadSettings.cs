using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Gyro2
{
    public partial class LoadSettings : Form
    {
        Form2 _form2 = null;

        public LoadSettings()
        {
            InitializeComponent();
        }

        public LoadSettings(Form2 _f)
        {
            InitializeComponent();
            _form2 = _f;
        }

        string[] fileCount = new string[0];

        private void LoadSettings_Load(object sender, EventArgs e)
        {
            cb_XAxisParam.SelectedIndex = Properties.Settings.Default.selectedTimeParam;
            numTime.Value = Properties.Settings.Default.timeNumber;
            if(_form2.listBox1.Items.Count > 0) l_ParamName.Text = _form2.listBox1.Items[(int)numTime.Value - 1].ToString();
            numTime.Maximum = _form2.listBox1.Items.Count;
            cb_AxeTitle.SelectedIndex = Properties.Settings.Default.AxeTitle;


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

            GraphSplitterBox.Text = Properties.Settings.Default.GraphSplitter;
            TimeFormatBox.SelectedItem = Properties.Settings.Default.FormatFileTime;
            exitTimeFormat.SelectedItem = Properties.Settings.Default.exitFormatFile;
            tb_Delitel.Text = Properties.Settings.Default.FormatFileIndex;


            fileCount = Directory.GetFiles(_form2.catalog, "*.col", SearchOption.TopDirectoryOnly);
            cbChoiseColors.Items.Clear();
            for (int i = 0; i < fileCount.Length; i++)
                cbChoiseColors.Items.Add(Path.GetFileNameWithoutExtension(fileCount[i]));  

            cbChoiseColors.SelectedItem = Path.GetFileNameWithoutExtension(Properties.Settings.Default.DefaultColors);
        }

        private void bComplite_Click(object sender, EventArgs e)
        {
            try
            {
                Properties.Settings.Default.FormatFileTime = TimeFormatBox.SelectedItem.ToString();
                Properties.Settings.Default.exitFormatFile = exitTimeFormat.SelectedItem.ToString();
                Properties.Settings.Default.selectedTimeParam = cb_XAxisParam.SelectedIndex;
                Properties.Settings.Default.AxeTitle = cb_AxeTitle.SelectedIndex;

                if (cb_XAxisParam.SelectedIndex == 0)
                {

                    Properties.Settings.Default.exitFormatFile = exitTimeFormat.SelectedItem.ToString();
                    GetDelitel();
                    if(_form2.listBox1.Items.Count != 0)
                        _form2.l_timeParam.Text = _form2.listBox1.Items[0].ToString();

                    Properties.Settings.Default.timeNumber = 1;
                }
                else
                {
                    Properties.Settings.Default.exitFormatFile = "Другое";
                    Properties.Settings.Default.FormatFileIndex = tb_Delitel.Text;
                    Properties.Settings.Default.timeNumber = (int)numTime.Value;
                    _form2.l_timeParam.Text = _form2.listBox1.Items[(int)numTime.Value - 1].ToString();
                }
                Properties.Settings.Default.GraphSplitter = GraphSplitterBox.Text;
                                

                _form2.lTimeGraphInfo.Text = "Время: " + Properties.Settings.Default.exitFormatFile;
                _form2.lSeparatorInfo.Text = "Разделитель:" + Properties.Settings.Default.GraphSplitter;
                _form2.lDelGraphInfo.Text = "Делитель:" + Properties.Settings.Default.FormatFileIndex;

                try
                {
                    FileStream fs = new FileStream(fileCount[cbChoiseColors.SelectedIndex], FileMode.Open, FileAccess.Read);
                    StreamReader sr = new StreamReader(fs);

                    string curline;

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

                    Properties.Settings.Default.GraphContainsText = string.Join(";", _name);
                    Properties.Settings.Default.GraphContainsColor = string.Join(";", _color);
                    Properties.Settings.Default.GraphContainsUnit = string.Join(";", _unit);
                    if (cbChoiseColors.SelectedIndex != -1)
                        Properties.Settings.Default.DefaultColors = fileCount[cbChoiseColors.SelectedIndex];

                }
                catch (Exception ex) { _form2.Log(Form2.LogType.Err, "Файл конфигурации не соответствует. " + ex.ToString()); }
                Properties.Settings.Default.Save();

                

                this.Close();
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.ToString()); }
        }

        public void GetDelitel()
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
            tb_Delitel.Text = Properties.Settings.Default.FormatFileIndex;
        }

        private void tb_Delitel_TextChanged(object sender, EventArgs e)
        {
            double x = 0;
            if (!double.TryParse(tb_Delitel.Text, out x) && tb_Delitel.Text != "")
                MessageBox.Show("");
        }

        private void cb_XAxisParam_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_XAxisParam.SelectedIndex == 0)
            {
                tb_Delitel.Enabled = false;
                TimeFormatBox.Enabled = true;
                exitTimeFormat.Enabled = true;
                numTime.Enabled = false;
                numTime.Value = 1;
                exitTimeFormat.SelectedIndex = TimeFormatBox.SelectedIndex;
                GetDelitel();
            }
            else
            {
                TimeFormatBox.Enabled = false;
                exitTimeFormat.Enabled = false;
                tb_Delitel.Enabled = true;
                numTime.Enabled = true;                
                exitTimeFormat.SelectedIndex = 3;
                tb_Delitel.Text = "1";
            }
        }

        private void numTime_ValueChanged(object sender, EventArgs e)
        {
            if (_form2.listBox1.Items.Count > 0)
            {
                l_ParamName.Text = _form2.listBox1.Items[(int)numTime.Value - 1].ToString();
            }
        }

        private void GetFormatFileIndex(object sender, EventArgs e)
        {
            try
            {
                GetDelitel();
                tb_Delitel.Text = Properties.Settings.Default.FormatFileIndex;
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, "Ошибка при выборе делителя: " + ex.ToString()); }
        }

        private void cbChoiseColors_DropDown(object sender, EventArgs e)
        {
            fileCount = Directory.GetFiles(_form2.catalog, "*.col", SearchOption.TopDirectoryOnly);
            cbChoiseColors.Items.Clear();
            for (int i = 0; i < fileCount.Length; i++)
                cbChoiseColors.Items.Add(Path.GetFileNameWithoutExtension(fileCount[i]));        
        }
    }
}
