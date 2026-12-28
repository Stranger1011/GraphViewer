using Gyro2.Graph;
using Krypton.Toolkit;
using ScottAnnotation;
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
    public partial class TraceAnaliz : KryptonForm
    {
        Dictionary<string, List<string>> cc = new Dictionary<string, List<string>>();
        MainGraph f;
        List<string> cc_ins = new List<string>();
        TraceParams param = new TraceParams();

        public TraceAnaliz(MainGraph _f)
        {
            f = _f;
            InitializeComponent();

            #region --Заполнение словаря--

            cc.Add("Слово состояния ИНС старшее", param.cc_INSst);
            cc.Add("Слово состояния ИНС младшее", param.cc_INSml);

            cc.Add("Слово состояния НК старшее", param.cc_NKst);
            cc.Add("Слово состояния НК среднее", param.cc_NKsr);
            cc.Add("Слово состояния НК младшее", param.cc_NKml);
            cc.Add("Слово команда 2Я", param.ck_2Y);
            cc.Add("Слово неисправностей СН ИНС", param.cn_INS);
            cc.Add("Слово состояния БЦВС ССС1", param.cncc_bcvs_ccc1);
            cc.Add("Слово состояния БЦВС ССС2", param.cncc_bcvs_ccc2);
            cc.Add("Слово состояния БЦВС ССС3", param.cncc_bcvs_ccc3);
            cc.Add("Слово состояния СП прибора БЦВМ", param.cp_bcvm);
            cc.Add("Слово состояния канала М1", param.cc_M1);
            cc.Add("Слово состояния канала М3", param.cc_M3);
            cc.Add("Слово состояния 1 канала ИНС", param.cc1k_INS);
            cc.Add("Слово состояния 2 канала ИНС", param.cc2k_INS);
            cc.Add("Слово состояния 3 канала ИНС", param.cc3k_INS);
            cc.Add("Слово состояния канала ДУС", param.cc_dys);
            cc.Add("Слово состояния канала МОЛ", param.cc_mol);
            cc.Add("Слово состояния исключительных ситуаций БЦВМ", param.cc_is);
            cc.Add("Слово режимов НК", param.cc_srNK);
            #endregion


            cbCC.DataSource = cc.ToList();
            cbCC.ValueMember = "Key";
            cbCC.DisplayMember = "Key";
            

            cbFields.DataSource = f.TreeData.Nodes;
            cbFields.DisplayMember = "Text";
            cbFields.SelectedIndex = 0;


            foreach (List<ScottSeries> t in f.graph)
            {
                ListParam.Items.AddRange(t.Where(q => q.Unit == "cc")/*.Select(l => l.LegendText)*/.ToArray());
                ListParam.DisplayMember = "LegendText";
            }
        }

        private void TraceAnaliz_Load(object sender, EventArgs e)
        {
           
        }

        private void cbCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbCC.ValueMember = "Key";
            dgv.Rows.Clear();
            dgv.Columns.Clear();
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.ColumnHeadersHeight = 60;
            dgv.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            
            dgv.AutoResizeColumns();
            int count = 1;
            foreach (var t in cc[cbCC.SelectedValue.ToString()])
            {
                dgv.Columns.Add("C_" + t, t.ToString());
                dgv.Columns[dgv.Columns.Count-1].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                
            }

            /*for(int i = 0; i < cc.Count; i++)
            {
                dgv.Columns.Add("C_" + cc.Values[i].ToString(), cc.Values.ToArray()[i].ToString());
                //dgv.Columns.Add("C_"+ , t.Value[count-1].ToString());
                count++;
            }*/

            if (ListParam.SelectedItem != null)
            {
                count = 0;
                double x = f.graph[cbFields.SelectedIndex][f.graph[cbFields.SelectedIndex].IndexOf((ScottSeries)ListParam.SelectedItem)]._xs[0], y = f.graph[cbFields.SelectedIndex][f.graph[cbFields.SelectedIndex].IndexOf((ScottSeries)ListParam.SelectedItem)]._ys[0];
                object[] q = new object[cc[cbCC.Text.ToString()].Count];
                q[0] = x;
                q[1] = y;
                string s = q.Length == 18 ? Convert.ToString((int)y, 2).PadLeft(16, '0') : q.Length == 38 ? Convert.ToString((int)y, 2).PadLeft(36, '0') : "";

                for (int k = 0; k < q.Length - q.Length / 9; k++)
                {
                    q[k + 2] = s[k];
                }

                dgv.Rows.Add(q);


                foreach (var t in f.graph[cbFields.SelectedIndex][f.graph[cbFields.SelectedIndex].IndexOf((ScottSeries)ListParam.SelectedItem)]._ys)
                {
                    if (t != y)
                    {
                        
                        q[0] = f.graph[cbFields.SelectedIndex][f.graph[cbFields.SelectedIndex].IndexOf((ScottSeries)ListParam.SelectedItem)]._xs[count];
                        q[1] = t;
                        y = t;
                        s = s = q.Length == 18 ? Convert.ToString((int)y, 2).PadLeft(16, '0') : q.Length == 38 ? Convert.ToString((int)y, 2).PadLeft(36, '0') : "";

                        for (int k = 0; k < q.Length - q.Length / 9; k++)
                        {
                            q[k + 2] = s[k];
                        }
                        DataGridViewRow row = new DataGridViewRow();

                        dgv.Rows.Add(q);
                        
                    }

                    count++;
                }
            }
        }
    }
}
