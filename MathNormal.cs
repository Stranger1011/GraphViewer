using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OxyPlot.Series;
using OxyPlot;
using OxyPlot.WindowsForms;
using OxyPlot.Axes;

namespace Gyro2
{
    public partial class MathNormal : Form
    {
        Form2 _form2 = null;
        public int startIndexCoord = -1, endIndexCoord = -1;
        DataPoint dp1 = new DataPoint(), dp2 = new DataPoint(), dp3 = new DataPoint();
        string result = "";

        public MathNormal()
        {
            InitializeComponent();
        }

        public MathNormal(Form2 _f)
        {
            InitializeComponent();
            _form2 = _f;
        }

        /// <summary>
        /// Получение координат трех точек по 2 маркерам
        /// </summary>
        public void GetActualData()
        {
            int index = -1;
            for (int i = 0; i < _form2.m.Axes.Count; i++)
            {
                if (_form2.graphic[GraphBox.SelectedIndex].YAxisKey == _form2.m.Axes[i].Key)
                {
                    index = i;
                    break;
                }
            }

            LineSeries ls = _form2.graphic[GraphBox.SelectedIndex];
            for (int i = 0; i < ls.Points.Count; i++)
            {
                if (ls.GetScreenRectangle().Contains(ls.Transform(ls.Points[i])))
                {
                    if (startIndexCoord == -1)
                        startIndexCoord = i;
                }

                if (startIndexCoord != -1 && ls.GetScreenRectangle().Contains(ls.Transform(ls.Points[i])))
                {
                    endIndexCoord = i;
                    continue;
                }
            }
        }

        int GetAnnIndex(ComboBox cb)
        {
            if (cb.SelectedIndex != -1)
            {
                for (int i = 0; i < _form2.AL.Count; i++)
                {
                    if (_form2.AL[i].AnnText == cb.SelectedItem.ToString())
                        return (int)_form2.AL[i].Index;
                }
            }
            return -1;
        }

        double GetSKO()
        {
            LineSeries ls = _form2.graphic[GraphBox.SelectedIndex];

            double disp = GetDisp(), sko = 0, count = endIndexCoord - startIndexCoord - 1;
            if (startIndexCoord != -1 && endIndexCoord != -1)
            {
                sko = Math.Pow(disp, 0.5);
                result += String.Format("СКО: {0}\n", sko);

                return sko;
            }
            return -1;
        }

        double GetDisp()
        {
            LineSeries ls = _form2.graphic[GraphBox.SelectedIndex];

            double sum = 0, disp = 0, count = endIndexCoord - startIndexCoord - 1,
                mathW = MathWait();
            if (startIndexCoord != -1 && endIndexCoord != -1)
            {
                for (int i = startIndexCoord; i < endIndexCoord; i++)
                {
                    disp += Math.Pow(ls.Points[i].Y - mathW,2);
                }
                disp = disp / (count - 1);
                result += String.Format("Дисперсия: {0}\n", disp);
               /* for (int i = startIndexCoord; i < endIndexCoord; i++)
                {
                    sum += Math.Pow(ls.Points[i].Y - disp, 2);
                }
                double res = Math.Sqrt(sum / (count - 1));
                result += String.Format("СКО: {0}\n", res);*/

                return disp;
            }
            return -1;
        }

        double MathWait()
        {
            LineSeries ls = _form2.graphic[GraphBox.SelectedIndex];

            double sum = 0, midValue = 0, count = endIndexCoord - startIndexCoord - 1;
            if (startIndexCoord != -1 && endIndexCoord != -1)
            {
                for (int i = startIndexCoord; i < endIndexCoord; i++)
                {
                    sum += ls.Points[i].Y / count;
                }
                result += String.Format("Мат.ожидание: {0}\n", sum);
                return sum;

            }
            return -1;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            comboBox1.Enabled = false;
            comboBox2.Enabled = false;
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;

            startIndexCoord = -1;
            endIndexCoord = -1;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            comboBox1.Enabled = true;
            comboBox2.Enabled = true;
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;

            startIndexCoord = -1;
            endIndexCoord = -1;
        }

        private void GraphBox_SelectedIndexChanged(object sender, EventArgs e)
        {

            GetActualData();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int _i = GetAnnIndex(comboBox1);
            label7.Text = _i.ToString();
            startIndexCoord = _i;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            int _i = GetAnnIndex(comboBox2);
            label8.Text = _i.ToString();
            endIndexCoord = _i;
        }

        public LinearAxis bAxis = new LinearAxis()
        {
            Key = "МО",
            MajorGridlineStyle = LineStyle.Solid,
            MajorGridlineColor = OxyColors.LightGray,
            MajorGridlineThickness = 1,
            //bAxis.MajorStep = 1000;
            FontSize = 15,
            TitleFontSize = 13,
            //StringFormat = "0.00",


            MinorGridlineStyle = LineStyle.Dot,
            MinorGridlineColor = OxyColors.LightGray,
            MinorGridlineThickness = 0.5,
            //bAxis.MinorStep = 200;

            Position = AxisPosition.Bottom,         //Положение оси
            Title = "МО"



        };

        public LinearAxis lAxis = new LinearAxis()
        {
            Key = "-",
            MajorGridlineStyle = LineStyle.Solid,
            MajorGridlineColor = OxyColors.LightGray,
            MajorGridlineThickness = 1,
            //StringFormat = "0.00",
            //bAxis.MajorStep = 1000;
            FontSize = 15,
            TitleFontSize = 13,
            // StartPosition = 0,
            MinorGridlineStyle = LineStyle.Dot,
            MinorGridlineColor = OxyColors.LightGray,
            MinorGridlineThickness = 0.5,
            //bAxis.MinorStep = 200;

            Position = AxisPosition.Left,         //Положение оси
            Title = "-"
        };

        double GaussDiff(double x, double a, double sigma)
        {
            return Math.Exp(-(x - a) * (x - a) / (2 * sigma * sigma)) / (sigma * Math.Sqrt(2 * Math.PI));
        }

        double GaussInt(double x1, double x2, double a, double sigma, int nstep, double curStep)
        {
            double sum = 0, h = (x2 - x1) / nstep;
            int i;
            
            return (GaussDiff(x1 + h * curStep, a, sigma) + GaussDiff(x1 + h * (curStep + 1), a, sigma)) / 2;
            /*for (i = 0; i < nstep; i++)
                sum += h * (GaussDiff(x1 + h * i, a, sigma) + GaussDiff(x1 + h * (i + 1), a, sigma)) / 2;
            return sum;*/

        }

        double GaussInt(LineSeries ls, double x1, double x2, double mo, double sko, int nstep, int curStep)
        {
            double sum = 0, h = (x2 - x1) / nstep;
            int i;
            //return ((Math.Exp(-(Math.Pow(ls.Points[startIndexCoord].Y + curStep - mo, 2) / (2 * Math.Pow(sko, 2))))) + (Math.Exp(-(Math.Pow(ls.Points[startIndexCoord].Y + 2*curStep - mo, 2) / (2 * Math.Pow(sko, 2)))))) / 2;
            return h * (GaussDiff(ls.Points[curStep].Y + h * curStep, mo, sko) + GaussDiff(ls.Points[curStep].Y + h * (curStep + 1), mo, sko)) / 2;
            /*for (i = 0; i < nstep; i++)
                sum += h * (GaussDiff(x1 + h * i, a, sigma) + GaussDiff(x1 + h * (i + 1), a, sigma)) / 2;
            return sum;*/

        }

        private void CountMid_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
                GetActualData();

            LineSeries ls = _form2.graphic[GraphBox.SelectedIndex];
          /*  dp1 = ls.Points[startIndexCoord];
            dp2 = ls.Points[(endIndexCoord + startIndexCoord) / 2];
            dp3 = ls.Points[endIndexCoord];
            result += String.Format("Точка 1:{0}\nТочка 2:{1}\nТочка 3:{2}\n", dp1.ToString(), dp2.ToString(), dp3.ToString());*/

            double sko = GetSKO(), mo = MathWait(), disp = GetDisp();
            label4.Text = result;

            PlotView plot1 = new PlotView();
            plot1.Dock = DockStyle.Fill;
            plot1.BackColor = Color.White;

            PlotModel m = new PlotModel();
            m.IsLegendVisible = false;

            LineSeries _ls = new LineSeries()
            {
                Color = Color.Red.ToOxyColor(),
                StrokeThickness = 2,
                LineStyle = LineStyle.Solid
            };

           /* ColumnItem ci = new ColumnItem();

            ColumnSeries cs = new ColumnSeries()
            {                
                StrokeThickness = 2,
                
            };*/
            double step = ((mo+3*sko) - (mo-3*sko)) / (double)(endIndexCoord - startIndexCoord);

           /* for (int i = startIndexCoord; i < endIndexCoord; i++)
            {
                //step = ((mo + 3 * sko) - (mo - 3 * sko)) / (double)(i);
                _ls.Points.Add(new DataPoint(step, (1/(sko*Math.Sqrt(2*Math.PI)))*(Math.Exp(-(Math.Pow(ls.Points[i].X-mo,2)/(2*Math.Pow(sko,2)))))));
            }*/
            double r = 0;
            for (double i = mo - 3 * sko; i < mo + 3 * sko; i += step)
            {
                r += GaussInt(mo - 3 * sko, mo + 3 * sko, mo, sko, endIndexCoord - startIndexCoord, i)*step ;
                //ci.Value = (1 / (sko * Math.Sqrt(2 * Math.PI))) * (Math.Exp(-(Math.Pow(ls.Points[startIndexCoord].Y - mo, 2) / (2 * Math.Pow(sko, 2)))));
                //_ls.Points.Add(new DataPoint(i, (1 / (sko * Math.Sqrt(2 * Math.PI))) * (Math.Exp(-(Math.Pow(ls.Points[startIndexCoord].Y - mo, 2) / (2 * Math.Pow(sko, 2)))))));
                _ls.Points.Add(new DataPoint(ls.Points[startIndexCoord].Y + i, r));
                //startIndexCoord++;
               // cs.Items.Add(ci);
            }

           for (int i = startIndexCoord; i < endIndexCoord; i++)
            {
                //GaussDiff(ls.Points[startIndexCoord].Y

                r += GaussInt(ls, mo - 3 * sko, mo + 3 * sko, mo, sko, endIndexCoord - startIndexCoord, i);
                //r += GaussInt(mo - 3 * sko, mo + 3 * sko, mo, sko, endIndexCoord - startIndexCoord,i);
                _ls.Points.Add(new DataPoint(ls.Points[i].Y, r));
            }

            /*for (double i = mo - 3 * sko; i < mo + 3 * sko; i += step)
            {
                //GaussDiff(ls.Points[startIndexCoord].Y

                r = GaussInt(ls, mo - 3 * sko, mo + 3 * sko, mo, sko, endIndexCoord - startIndexCoord, i);
                //r += GaussInt(mo - 3 * sko, mo + 3 * sko, mo, sko, endIndexCoord - startIndexCoord,i);
                _ls.Points.Add(new DataPoint(ls.Points[startIndexCoord].Y + i, r));
            }*/

            m.Series.Add(_ls);
            m.Axes.Add(lAxis);
            m.Axes.Add(bAxis);
            plot1.Model = m;
            panel6.Controls.Add(plot1);
        }
    }
}
