using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Gyro2
{
    public partial class ChoiseGraph : Form
    {
        Form2 _form2;

        public ChoiseGraph()
        {
            InitializeComponent();
        }

        public ChoiseGraph(Form2 _f)
        {
            InitializeComponent();
            _form2 = _f;
        }

        private void btLoadFile_Click(object sender, EventArgs e)
        {
            try
            {
                if (GraphBox.SelectedItems.Count > 1)
                    MessageBox.Show("Для загрузки файла необходимо выбрать только один график");
                else
                    if (GraphBox.SelectedItems.Count == 1)
                    {
                        _form2.OpenNewFile(_form2.GL[GraphBox.SelectedIndex].filePath);
                        MessageBox.Show("Файл " + _form2.GL[GraphBox.SelectedIndex].filePath + " успешно загружен");
                    }
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private void GraphBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            lFileName.Text = _form2.GL[GraphBox.SelectedIndex].filePath;
        }

        private void btChangeFile_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.Multiselect = false;
                openFileDialog1.Filter = Properties.Settings.Default.FormatFiles;
                openFileDialog1.FilterIndex = 1;

                if (GraphBox.SelectedItems.Count >= 1)
                {
                    MessageBox.Show("Для всех выбранных графиков будет изменен путь файла из которого был загружен график");
                    ListBox.SelectedIndexCollection sc = GraphBox.SelectedIndices;
                    if (openFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        for (int i = 0; i < sc.Count; i++)
                        {
                            _form2.GL[sc[i]].filePath = openFileDialog1.FileName;
                        }

                        MessageBox.Show("Пути успешно изменены на " + openFileDialog1.FileName);
                    }
                }
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }
    }
}
