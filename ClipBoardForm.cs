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
    public partial class ClipBoardForm : Form
    {
        GetPoints f = null;
        public ClipBoardForm()
        {
            InitializeComponent();
        }
        public ClipBoardForm(GetPoints _f)
        {
            InitializeComponent();
            f = _f;
        }

        public Dictionary<string, string> Units = new Dictionary<string, string>();

        private void AddUnits()
        {
            Units.Add("ПСУX1", "ПСУX1");
            Units.Add("ПСУX2", "ПСУX2");
            Units.Add("ПСУX3", "ПСУX3");
            Units.Add("ПСУY1", "ПСУY1");
            Units.Add("ПСУY2", "ПСУY2");
            Units.Add("ПСУY3", "ПСУY3");
            Units.Add("ПСУZ1", "ПСУZ1");
            Units.Add("ПСУZ2", "ПСУZ2");
            Units.Add("ПСУZ3", "ПСУZ3");
            
            Units.Add("НК Vn", "NKvn");
            Units.Add("НК Ve", "NKve");
            Units.Add("НК Vh", "NKvh");
            Units.Add("НК Wh", "NKwh");
            Units.Add("НК wx", "NKwx");
            Units.Add("НК wy", "NKwy");
            Units.Add("НК wz", "NKwz");
            Units.Add("НК K", "NKk");
            Units.Add("НК Teta", "NKteta");
            Units.Add("НК Psi", "NKpsi");
            Units.Add("НК Fi", "NKfi");
            Units.Add("НК La", "NKla");
            Units.Add("НК H", "NKh");
            Units.Add("НК КС", "NKkc");
            
            Units.Add("КНК Vn", "KnKvn");
            Units.Add("КНК Ve", "KnKve");
            Units.Add("КНК Vh", "KnKvh");
            Units.Add("КНК Vl", "KnKvl");
            Units.Add("КНК dH", "KnKdH");
            Units.Add("КНК px", "KnKpx");
            Units.Add("КНК py", "KnKpy");
            Units.Add("КНК pz", "KnKpz");
            Units.Add("КНК K", "KnKk");
            Units.Add("КНК Teta", "KnKteta");
            Units.Add("КНК Psi", "KnKpsi");
            Units.Add("КНК Fi", "KnKfi");
            Units.Add("КНК La", "KnKla");
            Units.Add("КНК H", "KnKh");
            Units.Add("КНК T", "KnKt");
            Units.Add("КНК CС", "KnKkc");
        }

        private void ClipBoardForm_Load(object sender, EventArgs e)
        {
            try
            {
                AddUnits();
                ((DataGridViewComboBoxColumn)(dgParams.Columns[2])).Items.AddRange(Units.Keys.ToArray());
                ((DataGridViewComboBoxColumn)(dgParams.Columns[2])).DisplayMember = "Key";
                ((DataGridViewComboBoxColumn)(dgParams.Columns[2])).ValueMember = "Value";

                if (f != null)
                {
                    if (f.dataGridView1.SelectedRows.Count > 0)
                    {
                        int i = 0;
                        foreach (DataGridViewRow t in f.dataGridView1.SelectedRows)
                        {
                            dgParams.Rows.Add(new object[] { t.Cells[0].Value, t.Cells[3].Value });
                            i++;
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string result = "";
            string[] s = new string[0];
            foreach (DataGridViewRow t in dgParams.Rows)
            {
                if (t.Cells[1].Value != null)
                {
                    Array.Resize(ref s, s.Length + 1);
                    s[s.Length-1] =  String.Format("{0}_{1}", Units[t.Cells[2].Value.ToString()], t.Cells[1].Value);                    
                }
            }
            result = string.Join(" ", s);
            Clipboard.SetText(result);
            MessageBox.Show("Буфер успешно сформирован. Перейдите в 2С.База для вставки данных.");
        }
    }
}
