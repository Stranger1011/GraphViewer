using Gyro2.GraphViewer;
using Krypton.Toolkit;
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
    public partial class AboutProject : KryptonForm
    {
        MainGraph f = null;


        public AboutProject()
        {
            InitializeComponent();
        }

        public AboutProject(MainGraph _f)
        {
            InitializeComponent();
            f = _f;
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            f.AboutProject = richTextBox1.Text;            
        }

        private void richTextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyData)
            {
                case Keys.F5:
                    richTextBox1.AppendText(DateTime.Now.ToLongDateString().ToString());
                    break;
                case Keys.F6:
                    richTextBox1.AppendText(DateTime.Now.ToLongTimeString().ToString());
                    break;
                case Keys.F7:
                    richTextBox1.AppendText("[" + DateTime.Today.ToString() + "]:");
                    break;
                case Keys.F1:
                    MessageBox.Show("F5 - '01.01.2000'\nF6 - '12:00:00'\nF7 - '[01.01.2000 12:00:00]:'", "Подсказка по быстрой вставке", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }

        }
    }
}
