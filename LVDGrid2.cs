using Krypton.Toolkit;
using ScottAnnotation;
using ScottPlot;
using ScottPlot.Plottables;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gyro2.GraphViewer
{
    public partial class LVDGrid2 : KryptonForm
    {
        MainGraph f;
        double PPr_offset = 0;
        public LVDGrid2(MainGraph _f)
        {
            InitializeComponent();
            f = _f;
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFile = new OpenFileDialog();
                openFile.InitialDirectory = Path.GetDirectoryName(f.fullPathToFile);
                openFile.Multiselect = true;
                openFile.Filter = Properties.Settings.Default.FormatFiles; //"ЛВД|*.txt";
                openFile.FilterIndex = 3;

                if (openFile.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    FillTable(ReadLVD(openFile));
                    lvdView.Visible = true;
                }
            }
            catch (Exception ex) { f.iw.ErrorInformation("Ошибка открытия ЛВД", ex.ToString(), true); }
        }

        int[] addOffset = new int[0];
        private void FillTable(IList<lvd_command> lvd)
        {
            try
            {
                lvdView.Rows.Clear();
                lvdView.RowCount = lvd.Count;

                DateTime dtStart = new DateTime(), dtEnd = new DateTime();
                int cComm = 0, cDon = 0;
                double _off = 0;
                bool isOff = false;//Наличие выключения НК
                bool isPPr = false, isWritePPr = false; //Признак режима ППр
                for (int i = 0; i < lvd.Count; i++)
                {
                    lvdView[0, i].Value = i + 1;
                    lvdView[1, i].Value = lvd[i].date;
                    lvdView[2, i].Value = lvd[i].time;
                    lvdView[3, i].Value = lvd[i].kiaTime;
                    lvdView[4, i].Value = lvd[i].cc;
                    lvdView[5, i].Value = lvd[i].text;
                    if (lvd[i].priz.Contains("Выставлен"))
                        lvdView[6, i].Value = true;
                    else
                    {
                        lvdView[6, i].Value = false;
                        lvdView[5, i].Style.ForeColor = System.Drawing.Color.Red;
                    }



                    //Если отключается 110В при включенных 27В
                    if (lvd[i].priz.Contains("Снят") && lvd[i].cc.Contains("Команда") && lvd[i].text == "110V" && isPPr && isWritePPr)
                    {
                        dtStart = DateTime.ParseExact(lvdView[1, i].Value.ToString() + " " + lvdView[2, i].Value.ToString(), "dd.MM.yy HH:mm:ss.fff", CultureInfo.InvariantCulture);
                        _off = Convert.ToDouble(lvdView[3, i].Value.ToString().Replace('.', ','));
                    }

                    //Если включается 110В при включенных 27В
                    if (lvd[i].priz.Contains("Выставлен") && lvd[i].cc.Contains("Команда") && lvd[i].text != "110V" && isPPr && isWritePPr)
                    {
                        dtEnd = DateTime.ParseExact(lvdView[1, i].Value.ToString() + " " + lvdView[2, i].Value.ToString(), "dd.MM.yy HH:mm:ss.fff", CultureInfo.InvariantCulture);

                        PPr_offset = (dtEnd - dtStart).TotalMinutes + _off;
                        isWritePPr = false;
                    }

                    if (lvd[i].priz.Contains("Выставлен") && lvd[i].cc.Contains("Команда"))
                    {
                        lvdView[5, i].Style.ForeColor = System.Drawing.Color.Blue;

                        //Проверка на режим ППр
                        if (lvd[i].text == "27V")
                        {
                            isPPr = true;
                            isWritePPr = true;
                        }
                    }

                    if (lvd[i].priz.Contains("Выставлен") && lvd[i].cc.Contains("НК"))
                    {
                        lvdView[5, i].Style.ForeColor = System.Drawing.Color.Green;
                    }

                    if (lvd[i].cc.Contains("Команда"))
                    {
                        cComm++;
                        Array.Resize(ref addOffset, addOffset.Length + 1);
                        addOffset[addOffset.Length - 1] = isPPr ? 1 : 0;
                    }
                    else
                        cDon++;

                    if (lvd[i].text.Contains("НК выкл"))
                        isOff = true;
                }

                toolStripStatusLabel1.Text = "Количество команд: " + cComm.ToString();
                toolStripStatusLabel2.Text = "Количество донесений: " + cDon.ToString();
                if (isOff)
                    toolStripStatusLabel3.Text = "Общее время работы КИА:" + lvd[lvd.Count - 1].kiaTime;
                else
                    toolStripStatusLabel3.Text = "Общее время работы КИА (мин): более " + lvd[lvd.Count - 1].kiaTime;
            }
            catch (Exception ex) { f.iw.ErrorInformation("Ошибка заполнения таблицы ЛВД", ex.ToString(), true); }

        }


        public struct lvd_command
        {
            /// <summary>
            /// Дата получения команды по ЛВД в формате "dd.MM.yy"
            /// </summary>
            public string date;
            /// <summary>
            /// Время получения команды по ЛВД в формате "HH:mm:ss.fff"
            /// </summary>
            public string time;
            /// <summary>
            /// Время работы КИА
            /// </summary>
            public string kiaTime;
            /// <summary>
            /// Источник слова состояния
            /// </summary>
            public string cc;
            /// <summary>
            /// Наименование команды
            /// </summary>
            public string text;
            /// <summary>
            /// Признак (Выставлен) или (Снят)
            /// </summary>
            public string priz;
            /// <summary>
            /// Дата и время начала режима по ЛВД в формате "dd.MM.yy HH:mm:ss.fff"
            /// </summary>
            public DateTime dateTime;
            /// <summary>
            /// Расчетная длительность режима по дате и времени
            /// </summary>
            public double _dlit;
        }

        public IList<lvd_command> ReadLVD(OpenFileDialog openFile)
        {
            try
            {
                IList<lvd_command> rList = new List<lvd_command>();
                string fullPathToFile = openFile.FileName;
                string fileName = openFile.SafeFileName;
                string[] splitData = new string[200], splitDataString = new string[1000];

                string[] nameStart = new string[30];
                double[] timeStart = new double[30];
                int x = 0;
                timeStart[0] = 0;
                nameStart[0] = "";

                FileStream fs = new FileStream(fullPathToFile, FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);

                string curline; int rezCount = 0;

                while ((curline = sr.ReadLine()) != null)
                {
                    //curline = curline.ToString().Replace('.', ',');
                    if ((curline.Contains("Команда") && curline.Contains("Выставлен") && curline.Contains("Вкл")) || (curline.Contains("Команда") && curline.Contains("Выставлен") && curline.Contains("Выкл")))
                    {
                        splitData = curline.ToString().Split(' ');
                        rList.Add(new lvd_command()
                        {
                            text = splitData[10],
                            date = splitData[2],
                            time = splitData[3],
                            kiaTime = splitData[6],
                            cc = "Команда",
                            dateTime = DateTime.ParseExact(splitData[2] + " " + splitData[3], "dd.MM.yy HH:mm:ss.fff", CultureInfo.InvariantCulture),
                            priz = splitData[11]
                        });
                        rezCount++;

                        if (rList.Count >= 2)
                            for (int i = rList.Count - 2; i >= 0; i--)
                            {
                                if (rList[i].cc == "Команда")
                                {
                                    var _l = rList[i];
                                    _l._dlit = (rList[rList.Count - 1].dateTime - _l.dateTime).TotalMinutes;
                                    rList[i] = _l;
                                    break;
                                }
                            }
                    }
                    else
                        if (curline.Contains("Команда") && curline.Contains("Снят") && curline.Contains("Вкл"))
                    {
                        splitData = curline.ToString().Split(' ');
                        rList.Add(new lvd_command()
                        {
                            text = splitData[10],
                            date = splitData[2],
                            time = splitData[3],
                            kiaTime = splitData[6],
                            cc = "Команда ",
                            dateTime = DateTime.ParseExact(splitData[2] + " " + splitData[3], "dd.MM.yy HH:mm:ss.fff", CultureInfo.InvariantCulture),
                            priz = splitData[11]
                        });
                    }

                    if (curline.Contains("Донесение"))
                    {
                        splitData = curline.ToString().Split(' ');
                        string[] getText = curline.ToString().Split('|')[1].Split(' ');
                        string _text = "", _priz = "";

                        if (getText.Length == 4)
                        {
                            _text = String.Format("{0} {1}", getText[1], getText[2]);
                            _priz = getText[3];
                        }
                        else
                        {
                            _text = String.Format("{0} {1} {2}", getText[1], getText[2], getText[3]);
                            _priz = getText[4];
                        }


                        if (splitData.Length < 70)
                        {
                            rList.Add(new lvd_command()
                            {
                                date = splitData[2],
                                time = splitData[3],
                                kiaTime = splitData[6],
                                cc = splitData[10],
                                text = _text,
                                priz = _priz
                            });
                        }
                        else
                        {
                            string _date = "", _time = "", _kiaTime = "", _cc;
                            if (rList.Count >= 1)
                                for (int i = rList.Count - 1; i >= 0; i--)
                                {
                                    if (rList[i].date != null)
                                    {
                                        _date = rList[i].date;
                                        _time = rList[i].time;
                                        _kiaTime = rList[i].kiaTime;
                                        break;
                                    }
                                }
                            rList.Add(new lvd_command()
                            {
                                date = _date,
                                time = _time,
                                kiaTime = _kiaTime,
                                cc = splitData[65],
                                text = _text,
                                priz = _priz
                            });

                        }
                    }

                    /*  if (curline.Contains("Команда") && curline.Contains("Снят") && (curline.Contains("Выкл")||curline.Contains("готов")))
                      {
                          splitData = curline.ToString().Split(' ');
                          var _l = rList[rezCount-1];
                          _l.endRez = DateTime.ParseExact(splitData[2] + " " + splitData[3], "dd.MM.yy HH:mm:ss.fff", CultureInfo.InvariantCulture);
                          _l._dlit = (_l.endRez - _l.startRez).TotalHours;
                          rList[rezCount-1] = _l;                    
                      }*/
                }
                return rList;
            }
            catch (Exception ex) { f.iw.ErrorInformation("Ошибка чтения ЛВД", ex.ToString(), true); return null; }

        }

        private void LVDGrid2_Load(object sender, EventArgs e)
        {
            lvdView.Visible = false;
        }

        private void kryptonButton2_Click(object sender, EventArgs e)
        {
            try
            {
                double _t = 0;

                switch (Properties.Settings.Default.exitFormatFile)
                {
                    case "Секунды":
                        _t = 60;
                        break;
                    case "Минуты":
                        _t = 1;
                        break;
                    case "Часы":
                        _t = 0.01666666;
                        break;
                }

                int kk = 0;
                f.SetInfo($"Установка линий ЛВД в поле №{f.ActualPlotIndex + 1} [Наименование] [Координата]");

                for (int i = 0; i < lvdView.RowCount; i++)
                {
                    if (lvdView[4, i].Value == "Команда")
                    {
                        //VerticalLine line = new VerticalLine();
                        VertLine line = new VertLine();
                        line.LinePattern = LinePattern.Dashed;
                        line.LineWidth = 0.5f;
                        line.LineColor = Colors.DarkOrange;
                        line.LabelAlignment = Alignment.MiddleLeft;
                        //line.LabelOppositeAxis = true;

                        line.LabelFontColor = Colors.White;
                        line.LabelFontSize = 10;
                        line.LabelBackgroundColor = Colors.DarkOrange;
                        line.X = addOffset[kk] == 0 ? (Convert.ToDouble(lvdView[3, i].Value.ToString().Replace(".", ","))) * _t : (Convert.ToDouble(lvdView[3, i].Value.ToString().Replace(".", ",")) + PPr_offset) * _t;
                        line.IsDraggable = true;
                        line.LabelText = lvdView[5, i].Value.ToString();// + $"\n({Math.Round(line.X, 4).ToString()})";
                        line.LineTag = "LVD";

                        f.ActualPlot.PlottableList.Add(line);
                        f.Plot.Refresh();

                        kk++;

                        f.SetInfo($"\t{line.LabelText, -25}\t{line.X}");
                    }
                }

                f.iw.CommonInformation("ЛВД", $"Линии успешно установлены, количество: {kk}", true);
            }
            catch (Exception ex) { f.iw.ErrorInformation("Ошибка добавления линий ЛВД", ex.ToString(), true); }
        }
    }
}
