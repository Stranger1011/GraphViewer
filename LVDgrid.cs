using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using OxyPlot.WindowsForms;
using OxyPlot;
using System.Globalization;

namespace Gyro2
{
    public partial class LVDgrid : Form
    {
        Form2 _form2;
        double PPr_offset = 0;

        public LVDgrid(Form2 f)
        {
            InitializeComponent();
            _form2 = f;
        }

        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.InitialDirectory = _form2.fullPathToFile;
            openFile.Multiselect = true;
            openFile.Filter = Properties.Settings.Default.FormatFiles; //"ЛВД|*.txt";
            openFile.FilterIndex = 3;
            
            if (openFile.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                FillTable(_form2.ReadLVD(openFile));
                lvdView.Visible = true;
            }
        }

        int[] addOffset = new int[0];
        private void FillTable(IList<Form2.lvd_command> lvd)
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
                lvdView[0, i].Value = i+1;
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
                    lvdView[5, i].Style.ForeColor = Color.Red;
                }

                

                //Если отключается 110В при включенных 27В
                if (lvd[i].priz.Contains("Снят") && lvd[i].cc.Contains("Команда") && lvd[i].text == "110V" && isPPr && isWritePPr)
                {
                    dtStart = DateTime.ParseExact(lvdView[1, i].Value.ToString() + " " + lvdView[2, i].Value.ToString(), "dd.MM.yy HH:mm:ss.fff", CultureInfo.InvariantCulture);
                    _off = Convert.ToDouble(lvdView[3, i].Value.ToString().Replace('.',','));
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
                    lvdView[5, i].Style.ForeColor = Color.Blue;

                    //Проверка на режим ППр
                    if (lvd[i].text == "27V")
                    {
                        isPPr = true;
                        isWritePPr = true;
                    }
                }

                if (lvd[i].priz.Contains("Выставлен") && lvd[i].cc.Contains("НК"))
                {
                    lvdView[5, i].Style.ForeColor = Color.Green;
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
            if(isOff)
                toolStripStatusLabel3.Text = "Общее время работы КИА:" + lvd[lvd.Count-1].kiaTime;
            else
                toolStripStatusLabel3.Text = "Общее время работы КИА (мин): более " + lvd[lvd.Count - 1].kiaTime;
        }

        private void LVDgrid_Load(object sender, EventArgs e)
        {
            lvdView.Visible = false;            
        }

        private void показатьНаГрафикеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            double _t = 0;

            switch (Properties.Settings.Default.exitFormatFile)
            {
                case "Секунды":  _t = 60;
                    break;
                case "Минуты": _t = 1;
                    break;
                case "Часы": _t = 0.01666666;
                    break;
            }

            int kk = 0;
            for(int i = 0; i < lvdView.RowCount; i++)
            {
                if(lvdView[4,i].Value == "Команда")
                {
                    OxyPlot.Annotations.LineAnnotation ann = new OxyPlot.Annotations.LineAnnotation()
                    {
                        Type = OxyPlot.Annotations.LineAnnotationType.Vertical,
                        //X = (Convert.ToDouble(lvdView[3,i].Value.ToString().Replace(".",",")) + PPr_offset) * _t,
                        Color = Color.Red.ToOxyColor(),
                        LineStyle = LineStyle.Dash,
                        Text = lvdView[5,i].Value.ToString(),
                        Tag = lvdView[5, i].Value.ToString(),
                        XAxisKey = _form2.CurrentAxisX_key,
                        YAxisKey = _form2.CurrentAxisY_key,
                        StrokeThickness = 1
                    };

                    ann.X = addOffset[kk] == 0 ? (Convert.ToDouble(lvdView[3, i].Value.ToString().Replace(".", ","))) * _t : (Convert.ToDouble(lvdView[3, i].Value.ToString().Replace(".", ",")) + PPr_offset) * _t;

                    _form2.m.Annotations.Add(ann);

                    _form2.AL.Add(new AnnList());
                    _form2.AL[_form2.AL.Count - 1].AnnText = ann.Text;
                    _form2.AL[_form2.AL.Count - 1].AnnTag = ann.Tag.ToString();
                    _form2.AL[_form2.AL.Count - 1].AnnX = ann.X;
                    _form2.AL[_form2.AL.Count - 1].AnnY = ann.Y;
                    _form2.AL[_form2.AL.Count - 1].AnnType = ann.GetType().Name;
                        _form2.AL[_form2.m.Annotations.Count-1].ID = _form2.m.Annotations.Count;
                    _form2.AL[_form2.AL.Count - 1].GraphName = "";
                    _form2.AL[_form2.AL.Count - 1].StrokeColor = ann.Color;
                    _form2.AL[_form2.AL.Count - 1].TextColor = ann.TextColor;
                    _form2.AL[_form2.AL.Count - 1].isRectVisible = true;


                    kk++;
                    ann = null;
                    _form2.plot1.InvalidatePlot(true);
                }
            }
        }
    }
}
