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
    public partial class EditSettings1 : Form
    {
        Form2 _form2 = null; GraphSettings gs = null;
        object _send = null; int indexTable = -1;
        public EditSettings1()
        {
            InitializeComponent();
        }

        public EditSettings1(Form2 _f2, GraphSettings _gs, object _sender)
        {
            InitializeComponent();
            _form2 = _f2;
            gs = _gs;
            _send = _sender;
        }

        public EditSettings1(Form2 _f2, GraphSettings _gs, object _sender, int _indexTable)
        {
            InitializeComponent();
            _form2 = _f2;
            gs = _gs;
            _send = _sender;
            indexTable = _indexTable;
        }

        private void FolderBtn_Click(object sender, EventArgs e)
        {
            
            folderBrowserDialog1.SelectedPath = textBox2.Text;

            if (folderBrowserDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                textBox2.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            Button tsmi = (Button)_send;

            switch (tsmi.Name)
            {
                case "EditGridFolder":
                    string[] s = Properties.Settings.Default.AllPath.Split('|');
                    
                    switch (textBox1.Text)
                    {                    
                        case "PathGraph":
                            Properties.Settings.Default.PathGraph = textBox2.Text;
                            s[3] = textBox2.Text;
                            break;
                       /* case "PathTemp":
                            Properties.Settings.Default.PathTemp = textBox2.Text;
                            s[5] = textBox2.Text;
                            break;*/
                        case "PathSave":
                            Properties.Settings.Default.PathSave = textBox2.Text;
                            s[7] = textBox2.Text;
                            break;
                        case "PathServer":
                            Properties.Settings.Default.PathServer = textBox2.Text;
                            s[9] = textBox2.Text;
                            break;
                    }

                    string ss = "";
                    for(int i = 0; i < s.Length; i++)
                    {
                        ss += s[i];

                        if(i ==s.Length-1)
                            break;
                        ss += "|";
                    }
                    Properties.Settings.Default.AllPath = ss;

                    _form2.LoadGrid(s, gs.GridFolder);
                    break;

                case "EditGridType":
                    string[] s1 = Properties.Settings.Default.FormatFiles.Split('|');
                    string result = "";

                    for (int i = 1; i < s1.Length; i = i + 2)
                    {
                        if (textBox2.Text == s1[i])
                        {
                            MessageBox.Show("Данный формат уже существует", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            break;
                        }
                        else
                        {
                            if ((i + 1) == s1.Length)
                            {
                                s1[indexTable * 2] = textBox1.Text;
                                s1[indexTable * 2 + 1] = textBox2.Text;

                                for (int j = 0; j < s1.Length; j++)
                                {
                                    result += s1[j];

                                    if (j == s1.Length - 1)
                                        break;
                                    result += "|";
                                }

                                Properties.Settings.Default.FormatFiles = result;

                                _form2.LoadGrid(s1, gs.GridType);
                                Properties.Settings.Default.Save();
                                this.Close();
                                break;
                            }
                        }
                    }
                    break;
                   /* _form2.LoadGrid(s1, gs.GridType);

                    break;*/
            }

           /* Properties.Settings.Default.Save();
            this.Close();*/
        }

        private void NewBtn_Click(object sender, EventArgs e)
        {
            string[] s1 = Properties.Settings.Default.FormatFiles.Split('|');
            string result = "";

            for (int i = 1; i < s1.Length; i=i+2)
            {
                if (textBox2.Text == s1[i])
                {
                    MessageBox.Show("Данный формат уже существует", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                }
                else
                {
                    if ((i + 1) == s1.Length)
                    {
                        Array.Resize(ref s1, s1.Length + 2);
                        s1[s1.Length - 2] = textBox1.Text;
                        s1[s1.Length - 1] = textBox2.Text;

                        for (int j = 0; j < s1.Length; j++)
                        {
                            result += s1[j];

                            if (j == s1.Length - 1)
                                break;
                            result += "|";
                        }
                        Properties.Settings.Default.FormatFiles = result;
                        _form2.LoadGrid(s1, gs.GridType);
                        Properties.Settings.Default.Save();
                        this.Close();
                        break;
                    }
                }
            }

           /* _form2.LoadGrid(s1, gs.GridType);
            Properties.Settings.Default.Save();
            this.Close();*/
        }
    }
}
