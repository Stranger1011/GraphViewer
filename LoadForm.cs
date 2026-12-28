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
    public partial class LoadForm : KryptonForm
    {
        Form2 _form2;
        MainGraph f;
        public LoadForm()
        {
            InitializeComponent();
        }
        public LoadForm(Form2 _f)
        {
            InitializeComponent();
            _form2 = _f;
        }

        public LoadForm(MainGraph _f)
        {
            InitializeComponent();
            f = _f;
        }
    }
}
