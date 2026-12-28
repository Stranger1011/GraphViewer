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
    public partial class ChoiseVersion : KryptonForm
    {
        public ChoiseVersion()
        {
            InitializeComponent();
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.ChoiseVersion = 1;
            Properties.Settings.Default.Save();

            Application.Restart();
        }

        private void kryptonButton2_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.ChoiseVersion = 2;
            Properties.Settings.Default.Save();

            Application.Restart();
        }
    }
}
