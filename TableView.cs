using Krypton.Toolkit;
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
    public partial class TableView : KryptonForm
    {
        MainGraph f;
        public TableView(MainGraph _f)
        {
            f = _f;
            InitializeComponent();
        }

        private void kryptonDataGridView1_NewRowNeeded(object sender, DataGridViewRowEventArgs e)
        {
           
        }

        private void TableView_Load(object sender, EventArgs e)
        {
            kryptonDataGridView1.RowCount = f.graph[0][0]._xs.Count;
            kryptonDataGridView1.ColumnCount = f.graph[0].Count;

            for (int i = 0; i < f.graph[0].Count; i++)
                kryptonDataGridView1.Columns[i].HeaderText = f.graph[0][i].LegendText;

            defColor = kryptonDataGridView1.Columns[0].HeaderCell.Style.BackColor;
        }

        private void kryptonDataGridView1_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            int dataRowIndex = e.RowIndex + 1;
            int colIndex = e.ColumnIndex;

            //if (dataRowIndex < f.graph[0].Count && colIndex < f.graph[0][dataRowIndex]._ys.Count)
            {
                e.Value = f.graph[0][colIndex]._ys[dataRowIndex];
            }
           /* else
                e.Value = null;*/
        }

        int prevRow = -1, prevCol = -1; Color defColor = Color.White;
        private void kryptonDataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (prevCol != -1 || prevRow != -1)
            {
                kryptonDataGridView1.Columns[prevCol].HeaderCell.Style.BackColor = defColor;
                kryptonDataGridView1.Rows[prevRow].HeaderCell.Style.BackColor = defColor;

                kryptonDataGridView1.Columns[e.ColumnIndex].HeaderCell.Style.BackColor = Color.LightGreen;
                kryptonDataGridView1.Rows[e.RowIndex].HeaderCell.Style.BackColor = Color.LightGreen;
            }

            prevRow = e.RowIndex;
            prevCol = e.ColumnIndex;
        }
    }
}
