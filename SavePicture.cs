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
    public partial class SavePicture : Form
    {
        public string formatSaveGraph = "";

        public SavePicture()
        {
            InitializeComponent();
        }

        private void BtnClick(object sender, EventArgs e)
        {
            Button bt = (Button)sender;

            switch (bt.Name)
            {
                case "pngBtn": formatSaveGraph = "png";
                    break;
              /*  case "pdfBtn": formatSaveGraph = "pdf";
                    break;
                case "svgBtn": formatSaveGraph = "svg";
                    break;*/
                case "CnlBtn": formatSaveGraph = ""; this.Dispose();
                    break;
            }
            this.Close();
        }

        private void tbSaveGraphName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                formatSaveGraph = "png";
                this.Close();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AsLegend = cbAsLegend.Checked;
        }

        private void SavePicture_Load(object sender, EventArgs e)
        {

        }
    }
}
