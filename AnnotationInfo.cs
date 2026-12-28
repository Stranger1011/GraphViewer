using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OxyPlot.Annotations;

namespace Gyro2
{
    public partial class AnnotationInfo : Form
    {
        Form2 _form2;

        public AnnotationInfo()
        {
            InitializeComponent();
        }

        public AnnotationInfo(Form2 _f)
        {
            InitializeComponent();
            _form2 = _f;
        }

        private void AnnotationInfo_FormClosing(object sender, FormClosingEventArgs e)
        {
            /*comboBox1.Items.Clear();
            comboBox2.Items.Clear();*/
            Dispose();
        }

        private void cbFirstAnn_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSecondAnn.SelectedIndex != -1)
            {
                GetXY(cbFirstAnn, cbSecondAnn);
            }
        }

        private void cbSecondAnn_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFirstAnn.SelectedIndex != -1)
            {
                GetXY(cbSecondAnn, cbFirstAnn);
            }
        }

        private void GetXY(ComboBox cb1, ComboBox cb2)
        {
            int index1 = GetIndex(cb1), index2 = GetIndex(cb2);

            switch (_form2.m.Annotations[index1].GetType().Name)
            {
                case "PointAnnotation":
                    switch (_form2.m.Annotations[index2].GetType().Name)
                    {
                        case "PointAnnotation":
                            tbFresult.Text = (Math.Abs(((PointAnnotation)(_form2.m.Annotations[index1])).X - ((PointAnnotation)(_form2.m.Annotations[index2])).X)).ToString();
                            tbSresult.Text = (Math.Abs(((PointAnnotation)(_form2.m.Annotations[index1])).Y - ((PointAnnotation)(_form2.m.Annotations[index2])).Y)).ToString();
                            break;
                        case "LineAnnotation":
                            tbFresult.Text = (Math.Abs(((PointAnnotation)(_form2.m.Annotations[index1])).X - ((LineAnnotation)(_form2.m.Annotations[index2])).X)).ToString();
                            tbSresult.Text = (Math.Abs(((PointAnnotation)(_form2.m.Annotations[index1])).Y - ((LineAnnotation)(_form2.m.Annotations[index2])).Y)).ToString();
                            break;
                    }
                    break;
                case "LineAnnotation":
                    switch (_form2.m.Annotations[index2].GetType().Name)
                    {
                        case "PointAnnotation":
                            tbFresult.Text = (Math.Abs(((LineAnnotation)(_form2.m.Annotations[index1])).X - ((PointAnnotation)(_form2.m.Annotations[index2])).X)).ToString();
                            tbSresult.Text = (Math.Abs(((LineAnnotation)(_form2.m.Annotations[index1])).Y - ((PointAnnotation)(_form2.m.Annotations[index2])).Y)).ToString();
                            break;
                        case "LineAnnotation":
                            tbFresult.Text = (Math.Abs(((LineAnnotation)(_form2.m.Annotations[index1])).X - ((LineAnnotation)(_form2.m.Annotations[index2])).X)).ToString();
                            tbSresult.Text = (Math.Abs(((LineAnnotation)(_form2.m.Annotations[index1])).Y - ((LineAnnotation)(_form2.m.Annotations[index2])).Y)).ToString();
                            break;
                    }
                    break;
            }
        }

        public int GetIndex(ComboBox lb)
        {            
            for (int i = 0; i < _form2.AL.Count; i++)
            {
                if (lb.Items.Count > 0)
                {
                    if ((lb.SelectedItem.ToString() == _form2.AL[i].AnnText) && _form2.AL[i].AnnType == "PointAnnotation")
                        return i;
                    if ((lb.SelectedItem.ToString() == _form2.AL[i].AnnText) && _form2.AL[i].AnnType == "LineAnnotation")
                        return i;
                }
            }
            return -1;
            }
        }


    
}

