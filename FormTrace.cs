using Gyro2.GraphViewer;
using Krypton.Toolkit;
using ScottAnnotation;
using ScottPlot.Palettes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gyro2.Graph
{
    public partial class FormTrace : KryptonForm
    {
        MainGraph form;
        TraceParams traceParams = new TraceParams();

        /// <summary>
        /// Словарь цены младшего разряда
        /// 0 - пи * 2(-15)|
        /// 1 - пи * 2(-31)|
        /// 2 - 2(-3)|
        /// 3 - 2(-4)|
        /// 4 - 2(-6)|
        /// 5 - 2(-8)|
        /// 6 - 2 * 10(-4)|
        /// 7 - 0,01|
        /// 8 - 0,25|
        /// 9 - 1|
        /// </summary>
        public readonly Dictionary<int, Func<int, double>> multi1 = new Dictionary<int, Func<int, double>>()
        {
            { 0, x => x * (Math.PI / Math.Pow(2, 15)) },
            { 1, x => x * (Math.PI / Math.Pow(2, 31)) },
            { 2, x => x * Math.Pow(2, -3) },
            { 3, x => x * Math.Pow(2, -4) },
            { 4, x => x * Math.Pow(2, -6) },
            { 5, x => x * Math.Pow(2, -8) },
            { 6, x => x * 2 * Math.Pow(10, -4) },
            { 7, x => x * 0.01 },
            { 8, x => x * 0.25 },
            { 9, x => x  }
        };

        public readonly Dictionary<int, double> multi = new Dictionary<int, double>()
        {
            { 0, (Math.PI * Math.Pow(2, -15)) },
            { 1, (Math.PI * Math.Pow(2, -31)) },
            { 2, Math.Pow(2, -3) },
            { 3, Math.Pow(2, -4) },
            { 4, Math.Pow(2, -6) },
            { 5, Math.Pow(2, -8) },
            { 6, (2 * Math.Pow(10, -4)) },
            { 7, 0.01 },
            { 8, 0.25 },
            { 9, 1  },
            { 10, 58.8 * Math.Pow(2, -15) },
            { 11, 100 * Math.Pow(2, -15) }
        };



        public FormTrace(MainGraph f)
        {
            form = f;
            InitializeComponent();
        }

        private void FormTrace_Load(object sender, EventArgs e)
        {

        }

        private async void bOpenFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog o = new OpenFileDialog();
            o.Filter = "Trace|*.trace";
            int k = 0;
            if (o.ShowDialog() == DialogResult.OK)
            {
                await Task.Run(() => LoadDataFile(o.FileName));
            }
        }

        TraceData trace = new TraceData();
        private async void LoadDataFile(string fileName)
        {
            FileStream fs = new FileStream(fileName, FileMode.Open);
            StreamReader sr = new StreamReader(fs);
            BinaryReader br = new BinaryReader(fs);

            Stopwatch sw = new Stopwatch();



            int prec = 0;
            string res = "";
            sw.Start();
            while (br.PeekChar() > -1)
            {

                byte[] mso = br.ReadBytes(2);
                byte temp = mso[0];
                int countBlock = mso[1] >> 2;

                byte[] bb = new byte[countBlock * 2];

                byte[] timeMKS = br.ReadBytes(4);

                for (int i = 0; i < bb.Length; i = i + 2)
                {
                    byte[] b = br.ReadBytes(2);
                    temp = b[0];
                    b[0] = b[1];
                    b[1] = temp;

                    bb[i] = b[0];
                    bb[i + 1] = b[1];
                }
                //while (br.)
                byte[] timeUTC = br.ReadBytes(8);
                byte[] countWord = br.ReadBytes(2);
                /*DateTime date = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                date.AddSeconds(BitConverter.ToUInt32(timeUTC, 0));*/
                trace.AddBlock(mso, timeMKS, bb, timeUTC, countWord);

                int curPrec = (int)(((double)fs.Position / (double)fs.Length) * 100);
                //this.Invoke((Action)(() => bAddGraph.Text = String.Format("Загрузка..{0}%", (int)(((double)fs.Position / (double)fs.Length) * 100))));
                if (curPrec >= prec + 5)
                    this.Invoke((Action)(() =>
                    {
                        progressBar1.Value = curPrec;
                        prec = curPrec;
                    }));
            }
            fs.Close();
            sw.Stop();
            this.Invoke((Action)(() =>
            {
                dgv.Rows.Add("Сообщение 1", trace.Block1.Count);
                dgv.Rows.Add("Сообщение 2", trace.Block2.Count);
                dgv.Rows.Add("Сообщение 3", trace.Block3.Count);
                dgv.Rows.Add("Сообщение 4", trace.Block4.Count);
                dgv.Rows.Add("Сообщение 5", trace.Block5.Count);
                dgv.Rows.Add("Сообщение 6", trace.Block6.Count);
                dgv.Rows.Add("Сообщение 7", trace.Block7.Count);
                //dgv.DataSource = trace.Block5;
            }));
        

            //MessageBox.Show(String.Format("{0}:{1}:{2}", sw.Elapsed.Minutes, sw.Elapsed.Seconds, sw.Elapsed.Milliseconds));
        }

        private void bAddGraph_Click(object sender, EventArgs e)
        {
            //form.Plot.Plot.PlottableList.Clear();
            double[] y = new double[SelectedBlockInfo.Count], x = new double[SelectedBlockInfo.Count];
            List<double> y1 = new List<double>();
            List<double> x1 = new List<double>();
            int treeIndex = -1;
            TreeNode parentNode = null;
            // form.Plot.Plot.Axes.DateTimeTicksBottom();
            for (int k = 0; k < chParams.CheckedIndices.Count; k++)
            {                    
                (int q, int lenght, string Label, string sig, int q2, double toGrad, string units) = SelectedBlockInfo[(int)chParams.CheckedIndices[k]];
                string num = "";
                ScottPlot.Palettes.Category20 col = new Category20();
                //if (y1.Count == x1.Count)
                {
                    y1 = new List<double>();
                    x1 = new List<double>();

                    if (!form.TreeData.Nodes["Поле1"].Nodes.ContainsKey(dgv.SelectedRows[0].Cells[0].Value.ToString()))
                    {
                        parentNode = form.TreeData.Nodes["Поле1"].Nodes.Add(dgv.SelectedRows[0].Cells[0].Value.ToString(), dgv.SelectedRows[0].Cells[0].Value.ToString(), 15, 15);
                        //form.graph.Add(new List<ScottSeries>());
                        //form.Plot.Multiplot.Subplots.Add(new ScottPlot.Plot());
                    }

                    if (form.TreeData.Nodes["Поле1"].Nodes[dgv.SelectedRows[0].Cells[0].Value.ToString()].Index == 0)
                        num = "";
                    else
                        num = form.TreeData.Nodes["Поле1"].Nodes[dgv.SelectedRows[0].Cells[0].Value.ToString()].Index.ToString();

                    treeIndex = 0;//form.TreeData.Nodes["Поле1"].Nodes.IndexOf(parentNode);
                    


                    string graphLabel = Label.Replace("$", (dgv.SelectedRows[0].Index - 3).ToString());

                    graphLabel += num;

                    ScottSeries ser = new ScottSeries()
                    {
                        LegendText = graphLabel,//splitData[i],
                        LineColor = col.GetColor(0),
                        FullPathToFile = dgv.SelectedRows[0].Cells[0].Value.ToString(),
                        IsVisible = false,
                        Unit = units
                    };

                    //if (!form.graph.Contains(ser))
                    {


                        if (!form.TreeData.Nodes["Поле1"].Nodes[dgv.SelectedRows[0].Cells[0].Value.ToString()].Nodes.ContainsKey(ser.LegendText))
                        {
                            form.TreeData.Nodes["Поле1"].Nodes[dgv.SelectedRows[0].Cells[0].Value.ToString()].Nodes.Add(ser.LegendText, ser.LegendText, 14, 14);
                        }
                        else
                        {
                            ser.LegendText += "1";
                            form.TreeData.Nodes["Поле1"].Nodes[dgv.SelectedRows[0].Cells[0].Value.ToString()].Nodes.Add(ser.LegendText, ser.LegendText, 14, 14);
                        }
                            form.graph[treeIndex].Add(ser);
                        }
                    form.Plot.Multiplot.Subplots.GetPlot(treeIndex).PlottableList.Add(form.graph[treeIndex][form.graph[treeIndex].Count - 1]);
                }

                for (int i = 0; i < SelectedBlockData.Count; i++)
                {
                    //double t = (k == 0 || k == 1 || k == 2 || k == 6 || k == 7) ? trace.Block5[i].GetParam(q, lenght, 1, sig, multi[q2]) * 180 / Math.PI : trace.Block5[i].GetParam(q, lenght, 1, sig, multi[q2]);
                    (double t, double t1) = SelectedBlockData[i].GetParam(SelectedBlockData[i].Format, q, lenght, Convert.ToInt32(kryptonComboBox1.Text), sig, multi[q2]);// * toGrad;
                    //y1.Add(trace.Block2[i].GetParam(q, lenght, sig, multi[q2]) * 57.3);
                    if (!double.IsNaN(t))
                    {
                        y1.Add(t * toGrad);
                        x1.Add((double)i / 50);// trace.Block2[i].GetTimeMsk().ToOADate());
                    }
                }

                form.graph[treeIndex][form.graph[treeIndex].Count-1]._xs = x1;
                form.graph[treeIndex][form.graph[treeIndex].Count-1]._ys = y1;

                form.graph[treeIndex][form.graph[treeIndex].Count - 1].UpdateDataSource();

            }
            MessageBox.Show("Данные загружены успешно");
        }

        Dictionary<int, (int, int, string, string, int, double,string)> SelectedBlockInfo = new Dictionary<int, (int, int, string, string, int, double,string)>();
        List<BlockData> SelectedBlockData = new List<BlockData>();
        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            switch (dgv.SelectedRows[0].Index)
            {
                case 1:
                    chParams.Items.Clear();
                    kryptonPanel4.Visible = false;
                    for (int i = 0; i < traceParams.Block2_ParamText.Count; i++)
                    {
                        chParams.Items.Add(traceParams.Block2_ParamText[i].Item3);
                        SelectedBlockInfo = traceParams.Block2_ParamText;
                        SelectedBlockData = trace.Block2;
                    }
                    break;
                case 3:
                    chParams.Items.Clear();
                    kryptonPanel4.Visible = false;
                    for (int i = 0; i < traceParams.Block4_ParamText.Count; i++)
                    {
                        chParams.Items.Add(traceParams.Block4_ParamText[i].Item3);
                        SelectedBlockInfo = traceParams.Block4_ParamText;
                        SelectedBlockData = trace.Block4;
                    }
                    break;
                case 4:
                    chParams.Items.Clear();
                    kryptonPanel4.Visible = true;
                    SelectedBlockData = trace.Block5;
                    kryptonComboBox1.SelectedIndexChanged += (s, ex) =>
                      {
                          chParams.Items.Clear();
                          switch (kryptonComboBox1.SelectedIndex)
                          {
                              case 0:
                                  for (int i = 0; i < traceParams.Block5_1_ParamText.Count; i++)
                                  {
                                      chParams.Items.Add(traceParams.Block5_1_ParamText[i].Item3.Replace("$", "1"));
                                      SelectedBlockInfo = traceParams.Block5_1_ParamText;
                                  }
                                  break;
                              case 1:
                                  for (int i = 0; i < traceParams.Block5_2_ParamText.Count; i++)
                                  {
                                      chParams.Items.Add(traceParams.Block5_2_ParamText[i].Item3.Replace("$", "1"));
                                      SelectedBlockInfo = traceParams.Block5_2_ParamText;
                                  }
                                  break;
                              case 2:
                                  for (int i = 0; i < traceParams.Block5_3_ParamText.Count; i++)
                                  {
                                      chParams.Items.Add(traceParams.Block5_3_ParamText[i].Item3.Replace("$", "1"));
                                      SelectedBlockInfo = traceParams.Block5_3_ParamText;
                                  }
                                  break;
                          }
                      };
                    break;
                case 5:
                    chParams.Items.Clear();
                    kryptonPanel4.Visible = true;
                    SelectedBlockData = trace.Block6;
                    kryptonComboBox1.SelectedIndexChanged += (s, ex) =>
                    {
                        chParams.Items.Clear();
                        switch (kryptonComboBox1.SelectedIndex)
                        {
                            case 0:
                                for (int i = 0; i < traceParams.Block5_1_ParamText.Count; i++)
                                {
                                    chParams.Items.Add(traceParams.Block5_1_ParamText[i].Item3.Replace("$", "2"));
                                    SelectedBlockInfo = traceParams.Block5_1_ParamText;
                                }
                                break;
                            case 1:
                                for (int i = 0; i < traceParams.Block5_2_ParamText.Count; i++)
                                {
                                    chParams.Items.Add(traceParams.Block5_2_ParamText[i].Item3.Replace("$", "2"));
                                    SelectedBlockInfo = traceParams.Block5_2_ParamText;
                                }
                                break;
                            case 2:
                                for (int i = 0; i < traceParams.Block5_3_ParamText.Count; i++)
                                {
                                    chParams.Items.Add(traceParams.Block5_3_ParamText[i].Item3.Replace("$", "2"));
                                    SelectedBlockInfo = traceParams.Block5_3_ParamText;
                                }
                                break;
                        }
                    };
                    break;
                case 6:
                    chParams.Items.Clear();
                    kryptonPanel4.Visible = true;
                    SelectedBlockData = trace.Block7;
                    kryptonComboBox1.SelectedIndexChanged += (s, ex) =>
                    {
                        chParams.Items.Clear();
                        switch (kryptonComboBox1.SelectedIndex)
                        {
                            case 0:
                                for (int i = 0; i < traceParams.Block5_1_ParamText.Count; i++)
                                {
                                    chParams.Items.Add(traceParams.Block5_1_ParamText[i].Item3.Replace("$", "3"));
                                    SelectedBlockInfo = traceParams.Block5_1_ParamText;
                                }
                                break;
                            case 1:
                                for (int i = 0; i < traceParams.Block5_2_ParamText.Count; i++)
                                {
                                    chParams.Items.Add(traceParams.Block5_2_ParamText[i].Item3.Replace("$", "3"));
                                    SelectedBlockInfo = traceParams.Block5_2_ParamText;
                                }
                                break;
                            case 2:
                                for (int i = 0; i < traceParams.Block5_3_ParamText.Count; i++)
                                {
                                    chParams.Items.Add(traceParams.Block5_3_ParamText[i].Item3.Replace("$", "3"));
                                    SelectedBlockInfo = traceParams.Block5_3_ParamText;
                                }
                                break;
                        }
                    };
                    break;

            }
        }
    }
}
