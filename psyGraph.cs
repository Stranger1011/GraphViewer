using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OxyPlot;
using OxyPlot.WindowsForms;
using OxyPlot.Series;
using OxyPlot.Axes;
using System.Threading;
using System.Drawing.Printing;
using OxyPlot.Annotations;
using System.IO;

namespace Gyro2
{
    public partial class psyGraph : Form
    {
        public FunctionSeries psyFunc;
        public PlotModel psyModel = new PlotModel();
        

        public IList<FunctionSeries> graphic = new List<FunctionSeries>();
        
        public NotifyIcon not;

        public LinearAxis bAxis = new LinearAxis()
        {

            Key = "Xaxis",
            MajorGridlineStyle = LineStyle.Solid,
            MajorGridlineColor = OxyColors.LightGray,
            MajorGridlineThickness = 1,
            //bAxis.MajorStep = 1000;


            MinorGridlineStyle = LineStyle.Dot,
            MinorGridlineColor = OxyColors.LightGray,
            MinorGridlineThickness = 0.5,
            //bAxis.MinorStep = 200;

            Position = AxisPosition.Bottom,         //Положение оси
            Title = "Пуск"
        };

        public LinearAxis lAxis = new LinearAxis()
        {
            Key = "Yaxis",
            MajorGridlineStyle = LineStyle.Solid,
            MajorGridlineColor = OxyColors.LightGray,
            MajorGridlineThickness = 1,
            //bAxis.MajorStep = 1000;


            MinorGridlineStyle = LineStyle.Dot,
            MinorGridlineColor = OxyColors.LightGray,
            MinorGridlineThickness = 0.5,
            //bAxis.MinorStep = 200;

            Position = AxisPosition.Left,         //Положение оси
            Title = "ПСУ"
        };

        public psyGraph()
        {            
            InitializeComponent();            
        }

        private void psyGraph_Load(object sender, EventArgs e)
        {
            psyModel.Axes.Add(bAxis);
            psyModel.Axes.Add(lAxis);
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var png = new PngExporter { Width = 1280, Height = 850 };
            //FileStream str = new FileStream(catalog, FileMode.Create, FileAccess.Write);

            saveFileDialog1.InitialDirectory = "Рабочий стол";
            saveFileDialog1.ValidateNames = true;
            saveFileDialog1.FileName = "График";
            saveFileDialog1.Filter = "PNG | .png";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileStream str = new FileStream(saveFileDialog1.FileName, FileMode.CreateNew, FileAccess.Write);
                png.Export(plot1.Model, str);
            }
        }

        private void psyGraph_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Visible = false;
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (toolStripComboBox1.Text == "")
            {                
                not.ShowBalloonTip(3000, "Ошибка", "Выберите график", ToolTipIcon.Error);                
            }
            else
            {
                colorDialog1.ShowDialog();
                
                graphic[toolStripComboBox1.SelectedIndex].Color = colorDialog1.Color.ToOxyColor();

                plot1.InvalidatePlot(true);
            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            graphic.RemoveAt(toolStripComboBox1.SelectedIndex);
            psyModel.Series.RemoveAt(toolStripComboBox1.SelectedIndex);
            toolStripComboBox1.Items.RemoveAt(toolStripComboBox1.SelectedIndex);
            plot1.InvalidatePlot(true);
        }

        private void plot1_MouseClick(object sender, MouseEventArgs e)
        {
            psyModel.MouseDown += new EventHandler<OxyMouseDownEventArgs>(m_MouseDown);
        }

        void m_MouseDown(object sender, OxyMouseDownEventArgs e)
        {
            if (e.ChangedButton == OxyMouseButton.Left)
            {
                e.ChangedButton = OxyMouseButton.Middle;
            }
        }

        private void печатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            File.Delete("I:/Ivanov2/Gyro/temp_print.png");

            PrintDocument Document = new PrintDocument();
            
            Document.PrintPage += new PrintPageEventHandler(Document_PrintPage);

            if (printDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Document.PrinterSettings = printDialog1.PrinterSettings;
                Document.Print();
            }
            
            //File.Delete("I:/Ivanov/Gyro" + "/temp_print.png");
        }

        void Document_PrintPage(object sender, PrintPageEventArgs e)
        {
            var png = new PngExporter { Width = 1680, Height = 1050};

            FileStream str = new FileStream("I:/Ivanov2/Gyro/temp_print.png", FileMode.CreateNew, FileAccess.Write);
            png.Export(plot1.Model, str); //I:/Ivanov/Gyro" + "/temp_print.png
            str.Close();
            Image img = Image.FromStream(File.OpenRead(@"I:/Ivanov2/Gyro/temp_print.png"));
            img.RotateFlip(RotateFlipType.Rotate90FlipNone);
            
            //e.Graphics.DrawImage(img, 0,0, new Rectangle(new Point(0,0), new Size(2067, 2922)), GraphicsUnit.Document);
            e.Graphics.DrawImage(img, e.MarginBounds);
            //e.Graphics.ScaleTransform(2, 2);
            
            e.HasMorePages = false;
            

//            Bitmap bit = new Bitmap();
//            bit.Save("C:/temp_print1", System.Drawing.Imaging.ImageFormat.Png);
//            e.Graphics.DrawImage(bit, new Point(0, 0));
        }        
    }
}
