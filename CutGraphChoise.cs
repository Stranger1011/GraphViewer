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
    public partial class CutGraphChoise : Form
    {
        CuttingGraph cg; Form2 _form2;
        public CutGraphChoise()
        {
            InitializeComponent();
        }

        public CutGraphChoise(Form2 _f, CuttingGraph _cg)
        {
            InitializeComponent();
            cg = _cg;
            _form2 = _f;
        }
        
        private void btLoadFile_Click(object sender, EventArgs e)
        {
            try
            {
                ListBox.SelectedIndexCollection sc = GraphBox.SelectedIndices;

                cg.dataGridView1.Rows.Clear();
                int k = cg.dataGridView1.RowCount;
                cg.dataGridView1.RowCount = sc.Count;

                for (int i = 0; i < sc.Count; i++)
                {
                    cg.dataGridView1[0, i].Value = _form2.m.Series[sc[i]].Title;
                    cg.dataGridView1[1, i].Value = _form2.graphic[sc[i]].Points.Count;
                    cg.dataGridView1[4, i].Value = "cut_" + _form2.m.Series[sc[i]].Title;
                    cg.dataGridView1[5, i].Value = true;
                }
                this.Close();
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                ListBox.SelectedIndexCollection sc = GraphBox.SelectedIndices;
                                
                int k = cg.dataGridView1.RowCount;
                cg.dataGridView1.RowCount += sc.Count;

                for (int i = k; i < cg.dataGridView1.RowCount; i++)
                {
                    cg.dataGridView1[0, i].Value = _form2.m.Series[sc[i-k]].Title;
                    cg.dataGridView1[1, i].Value = _form2.graphic[sc[i-k]].Points.Count;
                    cg.dataGridView1[3, i].Value = _form2.graphic[sc[i - k]].Points.Count;
                    cg.dataGridView1[4, i].Value = "cut_" + _form2.m.Series[sc[i-k]].Title;
                    cg.dataGridView1[5, i].Value = true;
                }
                this.Close();
            }
            catch (Exception ex) { _form2.Log(Form2.LogType.Err, ex.StackTrace); }
        }
    }
}
