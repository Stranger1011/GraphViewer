using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Globalization;
using System.Threading.Tasks;
using System.Threading;

namespace Gyro2
{
    public partial class ConvertFileData : Form
    {
        public ToolTip tool = new ToolTip();

        public string workCatalog = "";

        OpenFileDialog openFile = new OpenFileDialog();
        SaveFileDialog saveFile = new SaveFileDialog();

        int countPanels = 0;

        string[] fullPathToFile = new string[0], fileName = new string[0], fileFolder = new string[0];
         

        public ConvertFileData()
        {
            InitializeComponent();

            openFile.InitialDirectory = workCatalog;
            openFile.Filter = Properties.Settings.Default.FormatFiles;

            saveFile.InitialDirectory = workCatalog;
            saveFile.Filter = Properties.Settings.Default.FormatFiles;
        }

        private void добавитьФайлToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddFilePanel();
            IncMassive();
        }
        Panel fPanel; CheckBox checkBoxFile; TextBox tParamName; Label lOR, lLVD, lParam; ComboBox cb_ParamList;
        //Графическое описание добавление файла
        private void AddFilePanel()
        {
            fPanel = new Panel();
            checkBoxFile = new CheckBox();
            TextBox tb = new TextBox();
            Label lFileName = new Label();  Label lParamName = new Label();
            tParamName = new TextBox();
            lOR = new Label();
            lLVD = new Label();
            lParam = new Label();
            cb_ParamList = new ComboBox();            

            fPanel.Dock = DockStyle.Top;
            fPanel.Size = new System.Drawing.Size(this.Size.Width, 60);
            fPanel.BorderStyle = BorderStyle.FixedSingle;
            fPanel.Name = countPanels.ToString();

            lFileName.Text = "Выберите файл:";
            lFileName.Size = new System.Drawing.Size(92, 16);
            lFileName.Location = new Point(10, (fPanel.Height - lFileName.Height) / 2);

            tb.Location = new Point((lFileName.Width + lFileName.Location.X) , (fPanel.Height - tb.Height) / 2);
            tb.Size = new System.Drawing.Size(300, 20);
            tb.DoubleClick += new EventHandler(tb_DoubleClick);
            tb.Name = countPanels.ToString();
            tb.ReadOnly = true;

            lLVD.Text = "ЛВД:";
            lLVD.Location = new Point((lFileName.Width + lFileName.Location.X), (fPanel.Height - tb.Height) / 2 + 20);
            lLVD.Name = countPanels.ToString();
            lLVD.Size = new System.Drawing.Size(600, 20);

            lParamName.Text = "Наименование:";
            lParamName.Size = new System.Drawing.Size(92, 16);
            lParamName.Location = new Point((lFileName.Width + lFileName.Location.X + tb.Width + 15), (fPanel.Height - lFileName.Height) / 2);

            tParamName.Location = new Point((lFileName.Width + lFileName.Location.X + tb.Width + lParamName.Width + 10), (fPanel.Height - tb.Height) / 2);
            tParamName.Size = new System.Drawing.Size(100, 20);
            tParamName.Name = countPanels.ToString();
            tParamName.Text = "Параметр" + (countPanels+1).ToString();

            

            cb_ParamList.Size = new System.Drawing.Size(100, 20);
            cb_ParamList.Location = new Point((lFileName.Width + lFileName.Location.X + tb.Width + lParamName.Width + tParamName.Width + 20), (fPanel.Height - tb.Height) / 2);
            cb_ParamList.Name = countPanels.ToString();
            cb_ParamList.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_ParamList.DropDownWidth = 200;

            lParam.Text = "Параметр";
            lParam.Size = new System.Drawing.Size(92, 16);
            lParam.Location = new Point((lFileName.Width + lFileName.Location.X + tb.Width + lParamName.Width + tParamName.Width + 20), (fPanel.Height - tb.Height) / 2 -cb_ParamList.Height*2/3);

            checkBoxFile.Size = new System.Drawing.Size(15,15);
            checkBoxFile.Location = new Point((lFileName.Width + lFileName.Location.X + tb.Width + lParamName.Width + tParamName.Width + cb_ParamList.Width + 30), (fPanel.Height - lFileName.Height) / 2);
            checkBoxFile.Name = countPanels.ToString();
            checkBoxFile.Checked = true;

            lOR.Text = "";
            lOR.Location = new Point((lFileName.Width + lFileName.Location.X + tb.Width + lParamName.Width + tParamName.Width + checkBoxFile.Width + 40), (fPanel.Height - tb.Height) / 2);
            lOR.Name = countPanels.ToString();

            tool.SetToolTip(tb, "Двойной клик для выбора файла");
            tool.SetToolTip(tParamName, "Введите частоту записи в файл, в мс");
            tool.SetToolTip(cb_ParamList, "Перечень параметров выбранного файла");
            
            fPanel.Controls.Add(checkBoxFile);
            fPanel.Controls.Add(cb_ParamList);
            fPanel.Controls.Add(tParamName);
            fPanel.Controls.Add(lParamName);
            fPanel.Controls.Add(tb);
            fPanel.Controls.Add(lFileName);
            //fPanel.Controls.Add(lOR);
            fPanel.Controls.Add(lLVD);
            fPanel.Controls.Add(lParam);

            panel1.Controls.Add(fPanel);
            countPanels++;
        }


        //Увеличение массивов
        private void IncMassive()
        {
            Array.Resize(ref fullPathToFile, fullPathToFile.Length+1);
            Array.Resize(ref fileName, fileName.Length + 1);
            Array.Resize(ref fileFolder, fileFolder.Length + 1);
            Array.Resize(ref OR_startTime, OR_startTime.Length + 1);
            Array.Resize(ref checkList, checkList.Length + 1);
        }

        //Удаление элемента из массива
        private string[] Delete(string[] array, int index)
        {
            
            if (index < array.Length && index >= 0)
            {
                string[] array2 = new string[array.Length - 1];
                for (int i = 0, j = 0; i < array.Length; i++)
                {
                    if (i == index) continue;
                    array2[j++] = array[i];
                }
                array = array2;
            }
            return array;
        }

        //Обработка двойного нажатия
        void tb_DoubleClick(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int index = Convert.ToInt32(tb.Parent.Name);
            openFile.Multiselect = false;

            if (openFile.ShowDialog() == DialogResult.OK)
            {

                fullPathToFile[index] = openFile.FileName;
                fileName[index] = openFile.SafeFileName;
                fileFolder[index] = Path.GetDirectoryName(fullPathToFile[index]) + "/";

                
                //Получение времени старта режима ор
                if(rOR.Checked)
                    tb.Parent.Controls[6].Text = "ЛВД: " + GetLVD(index);
                if (tb.Parent.Controls[6].Text != "ЛВД: ЛВД не найдено!")
                {
                    if(rOR.Checked)
                        tb.Parent.Controls[6].Text += " Начало:" + OR_startTime[index].ToString();

                    tb.Text = fileName[index].Split('.')[0];

                    if (((ComboBox)(tb.Parent.Controls[1])).Items.Count == 0)
                    {
                        ((ComboBox)(tb.Parent.Controls[1])).Items.Clear();
                        FileInfo file = new FileInfo(fullPathToFile[index]);

                        FileStream fs = new FileStream(fullPathToFile[index], FileMode.Open, FileAccess.Read);
                        StreamReader sr = new StreamReader(fs);

                        string curline;
                        string[] name = new string[255];

                        int i = 0;

                        curline = sr.ReadLine();

                        curline = curline.Replace(Properties.Settings.Default.GraphSplitter.Replace("\"", ""), " ");

                        for (int x = 0; x < curline.Split(' ').Length; x++)
                            ((ComboBox)(tb.Parent.Controls[1])).Items.Add(curline.Split(' ')[x]);
                    }
                }
            }
            
        }

        

        private void CompareFileBtn_Click(object sender, EventArgs e)
        {
            saveFile.ValidateNames = true;
            saveFile.FileName = "<новый файл>";
            saveFile.Filter = Properties.Settings.Default.FormatFiles;
            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                En_DisableElements(false);
                Task t = Task.Factory.StartNew(() =>
                {
                   /* this.Invoke(new ThreadStart(delegate
                    {
                        pf.ShowDialog(this);
                    }));*/
                    CompareFile(0);
                    //SaveFile(saveFile.FileName);
                    
                    FileStream fs = new FileStream(saveFile.FileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);//(FileStream)saveFile.OpenFile();//
                    StreamWriter sw = new StreamWriter(fs);

                    FileStream fs1 = new FileStream(saveFile.FileName + ".time", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    StreamWriter sw1 = new StreamWriter(fs1);

                    string curline_param = "", curline_time = "";
                    string text_param = "", text_time = "";

                    for (int i = 0; i < numberChecked.Length; i++)
                    {
                        curline_param += panel1.Controls[i].Controls[2].Text + " ";
                        //curline_param += fileName[numberChecked[i]].Split(' ')[0] + " ";
                        curline_time += panel1.Controls[i].Controls[2].Text + ".time ";
                        //curline_time += fileName[numberChecked[i]].Split(' ')[0] + ".time ";
                    }
                    sw.WriteLine(curline_param);
                    sw1.WriteLine(curline_time);

                    for (int i = 0; i < time; i++)
                    {
                        for (int k = 0; k < compareParams.Length; k++)
                            try
                            {
                                if (compareParams[k].Count < i)
                                {
                                    text_param += "\t\t ";
                                    text_time += "\t\t ";
                                }
                                else
                                {
                                    text_param += compareParams[k][i].ToString() + " ";
                                    text_time += compareTime[k][i].ToString() + " ";
                                }
                            }
                            catch (ArgumentOutOfRangeException ex)
                            {
                                text_param += "\t\t ";
                                text_time += "\t\t ";
                            }
                        //text += "\n";

                        sw.WriteLine(text_param);
                        sw1.WriteLine(text_time);
                        text_param = ""; text_time = "";
                        /*this.Invoke(new ThreadStart(delegate
                        {
                            toolStripProgressBar1.Value = (int)(((double)fs.Position / (double)fs.Length) * 100);
                        }));*/

                    }
                    sw.Close();
                    sw1.Close();
                    toolStripStatusLabel1.Text = "Готово";
                    numberChecked = new int[0];
 //                   pf.Close();
                });
                En_DisableElements(true);
                

            }
        }

        private void AddToExistsFile(object sender, EventArgs e)
        {
            openFile.Multiselect = false;
            openFile.ValidateNames = true;
            openFile.FileName = "<имя файла>";
            openFile.Filter = Properties.Settings.Default.FormatFiles;
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                En_DisableElements(false);
                Task t = Task.Factory.StartNew(() =>
                {
                  /*  this.Invoke(new ThreadStart(delegate
                    {
                        pf.Show(this);
                    }));*/
                    CompareFile(1);
                    //SaveFile(saveFile.FileName);

                    string[] s = new string[File.ReadAllLines(openFile.FileName).Length];
                    string[] s1 = new string[File.ReadAllLines(openFile.FileName + ".time").Length];
                    FileStream fs = new FileStream(openFile.FileName, FileMode.Open, FileAccess.ReadWrite); //(FileStream)openFile.OpenFile();//
                    FileStream fs1 = new FileStream(openFile.FileName + ".time", FileMode.Open, FileAccess.ReadWrite);
                    StreamReader sr = new StreamReader(fs);
                    StreamReader sr1 = new StreamReader(fs1);
                    StreamWriter sw, sw1;
                    string curline_param, curline_time;
                    string text_param = "", text_time = "";

                    int countCol = 0, j = 0, j1 = 0;
                    

//List<string> newLines = File.ReadLines(openFile.OpenFile()).Select((l,newL) =>
                    toolStripStatusLabel1.Text = "Читаем файл";
                    this.Invoke(new ThreadStart(delegate
                    {
                        toolStripProgressBar1.Maximum = 100;
                        //pf.ProgressBar.Maximum = 100;
                    }));
                    //Чтение данных параметров
                    while ((curline_param = sr.ReadLine()) != null)
                    {
                        //Array.Resize(ref s, s.Length + 1);
                        s[j] = curline_param;
                        j++;

                        this.Invoke(new ThreadStart(delegate
                        {
                            toolStripProgressBar1.Value = (int)(((double)fs.Position / (double)fs.Length) * 100);
                            //pf.ProgressBar.Value = (int)(((double)fs.Position / (double)fs.Length) * 100);
                        }));
                    }
                    countCol = s[0].Split(' ').Length - 2; // Перенести перед циклом
                    sr.Close();

                    toolStripStatusLabel1.Text = "Проверяем время";
                    //Чтение данных времени
                    while ((curline_time = sr1.ReadLine()) != null)
                    {
                        //Array.Resize(ref s, s.Length + 1);
                        s1[j1] = curline_time;
                        j1++;

                        this.Invoke(new ThreadStart(delegate
                        {
                            toolStripProgressBar1.Value = (int)(((double)fs1.Position / (double)fs1.Length) * 100);
                            //pf.ProgressBar.Value = (int)(((double)fs.Position / (double)fs.Length) * 100);
                        }));
                    }
                    countCol = s1[0].Split(' ').Length - 2; // Перенести перед циклом
                    sr1.Close();

                    
                    fs = new FileStream(openFile.FileName, FileMode.Open, FileAccess.Write);
                    fs1 = new FileStream(openFile.FileName + ".time", FileMode.Open, FileAccess.Write);
                    sw = new StreamWriter(fs);
                    sw1 = new StreamWriter(fs1);
                   //sw = new StreamWriter(fs, true, Encoding.UTF8);

                    curline_param = s[0];
                    curline_time = s1[0];

                    for (int i = 0; i < numberChecked.Length; i++)
                    {
                        curline_param += panel1.Controls[i].Controls[2].Text + " ";
                        curline_time += panel1.Controls[i].Controls[2].Text + ".time ";
                        /*curline_param += fileName[numberChecked[i]].Split(' ')[0] + " ";
                        curline_time += fileName[numberChecked[i]].Split(' ')[0] + " ";*/
                    }
                    sw.WriteLine(curline_param);
                    sw1.WriteLine(curline_time);

                    toolStripStatusLabel1.Text = "Добавляем данные в файл";
                  /**  this.Invoke(new ThreadStart(delegate
                        {
                            pf.StatusLabel.Text = "Добавляем данные в файл";
                        }));*/
                    

                    if (s.Length > time)
                        time = s.Length;

                    this.Invoke(new ThreadStart(delegate
                    {
                        toolStripProgressBar1.Maximum = time;
                    }));

                    for (int i = 1; i < time-1; i++)
                    {
                        this.Invoke(new ThreadStart(delegate
                        {
                            toolStripProgressBar1.Value = i;
                        }));
                        if (s.Length <= i)
                            for (int q = 0; q < time - s.Length - 1; q++)
                            {
                                Array.Resize(ref s, s.Length + 1);
                                s[s.Length-1] += (s.Length-1).ToString();
                                Array.Resize(ref s1, s1.Length + 1);
                                s1[s1.Length - 1] += (s1.Length - 1).ToString();

                                for (int qq = 0; qq < countCol; qq++)
                                {
                                    s[s.Length - 1] += " \t\t ";
                                    s1[s1.Length - 1] += " \t\t ";
                                }
                                //s[q] += "\n";
                            }

                        for (int k = 0; k < compareParams.Length; k++)
                            try
                            {
                                if (compareParams[k].Count < i)
                                {
                                    s[i] += "\t\t ";
                                    s1[i] += "\t\t ";
                                }
                                else
                                {
                                    s[i] += compareParams[k][i].ToString() + " ";
                                    s1[i] += compareTime[k][i].ToString() + " ";
                                }
                            }
                            catch (ArgumentOutOfRangeException ex)
                            {
                                s[i] += "\t\t ";
                                s1[i] += "\t\t ";
                            }
                        //text += "\n";
                        
                        sw.WriteLine(s[i]);
                        sw1.WriteLine(s1[i]);
                            
                        //text = "";
                        /*this.Invoke(new ThreadStart(delegate
                        {
                            toolStripProgressBar1.Value = (int)(((double)fs.Position / (double)fs.Length) * 100);
                        }));*/

                    }
                    
                   // sr.Close();
                    sw.Close();
                    sw1.Close();
                    toolStripStatusLabel1.Text = "Готово";

                    numberChecked = new int[0];
                    /*this.Invoke(new ThreadStart(delegate
                    {
                        pf.StatusLabel.Text = "Готово";
                    }));
                    pf.Close();*/
                });

                En_DisableElements(true);
                
            }
        }

        public List<double>[] compareParams, compareTime;
        int paramIndex = -1;
        int time = 0;
        public int[] numberChecked = new int[0];

       // ProgressForm pf = new ProgressForm();
        /// <summary>
        /// Компановка файла с параметрами
        /// </summary>
        /// <param name="type">0 - Новый файл (со столбцом времени), 1 - добавление к существующему</param>
        private void CompareFile(int type)
        {
            //Получение времени старта режима ор
            //GetLVD(fileFolder[0]);

            int checkedFilesCount = GetChecks();

            this.Invoke(new ThreadStart(delegate
            {
               // pf.ProgressBar.Maximum = 100;
                toolStripProgressBar1.Maximum = 100;
            }));

            
            int count_miss = 0;


            /*if (type == 0)
            {

                compareParams = new List<double>[1];
                compareParams[0] = new List<double>();

            }
            else*/
            {
                compareParams = new List<double>[0];
                compareTime = new List<double>[0];
            }
                int i = 0, i1 = 0;
               /* if (type == 0)
                {
                    i1 = 1;
                    i = 1;
                }    */ 
                    for (i = i; i < fileName.Length + i1; i++)
                    {
                        this.Invoke(new ThreadStart(delegate
                        {
                            paramIndex = ((ComboBox)(panel1.Controls[i].Controls[1])).SelectedIndex;
                        }));

                       /* if (type == 0)
                            i++;*/

                        if (checkList[i - i1] == "1")
                        {
                            Array.Resize(ref numberChecked, numberChecked.Length + 1);
                            numberChecked[numberChecked.Length - 1] = i - i1;
                          /*  this.Invoke(new ThreadStart(delegate
                            {*/
                    /*            if (type == 0)
                                {
                                    toolStripStatusLabel1.Text = "Шерстим файлы: " + (i - count_miss).ToString() + " из " + checkedFilesCount.ToString();
                                  //  pf.StatusLabel.Text = "Шерстим файлы: " + (i - count_miss).ToString() + " из " + checkedFilesCount.ToString();
                                }
                                else*/
                                {
                                    toolStripStatusLabel1.Text = "Шерстим файлы: " + (i - count_miss + 1).ToString() + " из " + checkedFilesCount.ToString();
                                   // pf.StatusLabel.Text = "Шерстим файлы: " + (i - count_miss + 1).ToString() + " из " + checkedFilesCount.ToString();
                                }
                          //  }));
                            FileStream fs;
                            StreamReader sr;

                            string curline;
                            string[] name = new string[255];
                            fs = new FileStream(fullPathToFile[i - i1], FileMode.Open, FileAccess.Read);
                            sr = new StreamReader(fs);

                            
                            Array.Resize(ref compareParams, compareParams.Length + 1);
                            compareParams[i - count_miss] = new List<double>();

                            Array.Resize(ref compareTime, compareTime.Length + 1);
                            compareTime[i - count_miss] = new List<double>();

                            double t1 = -1;
                            curline = sr.ReadLine();
                            while ((curline = sr.ReadLine()) != null)
                            {
                                
                                curline = curline.Replace('.', ',');
                                curline = curline.Replace(Properties.Settings.Default.GraphSplitter.Replace("\"", ""), " ");
                                double q1 = Convert.ToDouble(curline.ToString().Split(' ')[1]),
                                       q2 = Convert.ToDouble(OR_startTime[i-i1]);
                                /*if(type == 1)
                                    q2 = Convert.ToDouble(OR_startTime[i]);*/
                                double t2 = Convert.ToDouble(curline.ToString().Split(' ')[0]); ;
                                if (q1 - q2 >= 0)
                                {
                                    if (t1 == -1)
                                        t1 = Convert.ToDouble(curline.ToString().Split(' ')[0]);

                                    compareParams[i - count_miss].Add(Convert.ToDouble(curline.ToString().Split(' ')[paramIndex]));
                                    compareTime[i - count_miss].Add(t2);//compareTime[i - count_miss].Add(t2-t1);
                                    //curline = curline.ToString().Replace('.', ',');
                                    //splitData = curline.ToString().Split(' ');
                                }

                                this.Invoke(new ThreadStart(delegate
                                {
                                    toolStripProgressBar1.Value = (int)(((double)fs.Position / (double)fs.Length) * 100);
                                    //pf.ProgressBar.Value = (int)(((double)fs.Position / (double)fs.Length) * 100);
                                }));
                            }

                        }
                        else
                            count_miss++;
                    }

                    
                        //Добавление столбца времени
                        toolStripStatusLabel1.Text = "Формируем время";
                      /*  this.Invoke(new ThreadStart(delegate
                        {
                            pf.StatusLabel.Text = "Формируем время";
                        }));*/
                        for (int k = 0; k < compareParams.Length; k++)
                            if (compareParams[k].Count > time)
                                time = compareParams[k].Count-1;
                  /*  if (type == 0)
                    {
                        for (int k = 0; k < time; k++)
                            compareParams[0].Add(k);
                    }*/

                    toolStripStatusLabel1.Text = "Готовим файл";
                    /*this.Invoke(new ThreadStart(delegate
                    {
                        pf.StatusLabel.Text = "Готовим файл";
                    }));*/
                
            

        }


        private void SaveFile(string FileName)
        {
            FileStream fs = new FileStream(FileName, FileMode.Open, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs);

                string curline;
                string text = "";

                for (int i = 0; i < time; i++)
                {
                    for (int k = 0; k < compareParams.Length; k++)
                        text = compareParams[k][i].ToString() + " ";
                    text += "\n";
                    
                    sw.Write(text);

                    this.Invoke(new ThreadStart(delegate
                    {
                        toolStripProgressBar1.Value = (int)(((double)fs.Position / (double)fs.Length) * 100);
                        //pf.ProgressBar.Value = (int)(((double)fs.Position / (double)fs.Length) * 100);
                    }));

                }

                toolStripStatusLabel1.Text = "Готово";
                //pf.StatusLabel.Text = "Готово";
                //while ((curline = sr.ReadLine()) != null)
              /*  try
                {                   
                    text = curline.Replace("    ", " ");
                    text = text.Replace('.', ',');                    
                    sw.Write(text);
                }*/

                sw.Close();
        }

        private double DayCount_LVD(string fDate, string sDate)
        {
            DateTime dt1 = DateTime.ParseExact(fDate, "dd.MM.yy HH:mm:ss.fff", CultureInfo.InvariantCulture);
            DateTime dt2 = DateTime.ParseExact(sDate, "dd.MM.yy HH:mm:ss.fff", CultureInfo.InvariantCulture);
            
            return (dt2 - dt1).TotalHours;
        }

        string[] OR_startTime = new string[0];
        private string GetLVD(int index)
        {
            string pathFile = "";

            for (int w = 0; w < Directory.GetFiles(fileFolder[index], "*.txt", SearchOption.AllDirectories).Length; w++)
            {
                if ((pathFile = Directory.GetFiles(fileFolder[index], "*.txt")[0]) != null)
                {
                    string[] splitData = new string[200], splitDataString = new string[1000];

                    string[] nameStart = new string[30];
                    double[] timeStart = new double[30];
                    int x = 0;
                    timeStart[0] = 0;
                    nameStart[0] = "";

                    FileStream fs = new FileStream(pathFile, FileMode.Open, FileAccess.Read);
                    StreamReader sr = new StreamReader(fs);

                    string curline;
                    string[] name = new string[255];
                    string PPr_startDate = "";
                    double PPr_startTime = 0, PPr_fullTime = 0;

                    int i = 0;

                    while ((curline = sr.ReadLine()) != null)
                    {
                        //curline = curline.ToString().Replace('.', ',');
                        splitData = curline.ToString().Split(' ');
                        for (int k = 0; k < splitData.Length; k++)
                        {
                            //splitDataString = splitData[k].Split(' ');
                            if (splitData[k] == "Дата," && splitData.Length == 12)
                            {   /*richTextBox1.Text += splitData[k+6];*/
                                if ((splitData[k + 9] == "Вкл" || splitData[k + 9] == "Включение" || splitData[k + 9] == "Участок" || splitData[k + 9] == "Выкл") && splitData[k + 11] == "(Выставлен)")
                                {
                                    splitData[k + 6] = splitData[k + 6].Replace('.', ',');
                                    //richTextBox1.Text += splitData[k + 10] + " " + splitData[k + 6] + "\n";
                                    //maskedTextBox2.Text = (Math.Truncate(Convert.ToDouble(splitData[k + 6]) / 60)).ToString() + ":" + Math.Round(((Convert.ToDouble(splitData[k + 6]) - Math.Truncate(Convert.ToDouble(splitData[k + 6]))) * 60)).ToString();
                                    if (splitData[k + 10] == "пуска")
                                        splitData[k + 10] = "ОР";

                                    nameStart[x + 1] = splitData[k + 10];
                                    timeStart[x + 1] = Convert.ToDouble(splitData[k + 6].Replace('.', ','));


                                    x++;
                                }
                                if (splitData[k + 9] == "Включение" && splitData[k + 10] == "27V")
                                {
                                    if (splitData[k + 11] == "(Выставлен)" && x > 1)
                                    {
                                        splitData[k + 10] = "ППр";
                                        nameStart[x + 1] = splitData[k + 10];

                                        timeStart[x + 1] = Convert.ToDouble(splitData[k + 6].Replace('.', ','));
                                        PPr_startTime = timeStart[x + 1];
                                        PPr_startDate = splitData[k + 2] + " " + splitData[k + 3];
                                    }

                                    if (splitData[k + 11] == "(Снят)")
                                    {
                                        splitData[k + 10] = "110V";
                                        nameStart[x + 1] = splitData[k + 10];
                                        timeStart[x + 1] = Convert.ToDouble(splitData[k + 6].Replace('.', ','));
                                    }
                                    x++;
                                }

                                if (splitData[k + 9] == "Включение" && splitData[k + 10] == "110V" && splitData[k + 11] == "(Выставлен)" && x > 1)
                                {
                                    PPr_fullTime = DayCount_LVD(PPr_startDate, splitData[k + 2] + " " + splitData[k + 3]);
                                }
                            }

                        }


                        i++;
                    }

                    double hour = 0, min = 0;





                    double Regim_time = 0;
                    for (int k = 0; k < x + 1; k++)
                    {
                        timeStart[k] = timeStart[k];/////////////////// / 60;

                        switch (nameStart[k])
                        {
                            case "АПНК":
                                /*hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                                min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);*/
                                Regim_time = timeStart[k] + timeStart[k + 1];/////////////////// / 60;


                                break;
                            case "ППр":
                                /*hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                                min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);*/


                                break;
                            case "ДР":
                                /*hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60);
                                min = Math.Round(((timeStart[k + 1] - timeStart[k]) / 60 - Math.Truncate((timeStart[k + 1] - timeStart[k]) / 60)) * 60);*/
                                if (hour > 5.75)
                                {
                                    //ДР
                                }
                                else
                                    if (hour == 5.75 && min > 0)
                                    {

                                    }
                                    else
                                        if (hour < 5.75)
                                        {
                                            //ВДР
                                        }
                                break;
                            case "ПП":
                                hour = Math.Truncate((timeStart[k + 1] - timeStart[k]));/////////////// / 60);
                                min = Math.Round(((timeStart[k + 1] - timeStart[k])/* / 60*/ - Math.Truncate((timeStart[k + 1] - timeStart[k]) /*/ 60*/)));//////////// * 60);

                                break;
                            case "ОР":
                                // if (nameStart[k + 1] == "110V" || nameStart[k + 1] == "НК")

                                hour = Math.Truncate((timeStart[k + 1] - timeStart[k]));/////////////// / 60);
                                min = Math.Round(((timeStart[k + 1] - timeStart[k]) /*/ 60*/ - Math.Truncate((timeStart[k + 1] - timeStart[k]) /*/ 60*/)));///////////// * 60);

                                OR_startTime[index] = (((timeStart[k] + PPr_fullTime + Regim_time)))/* * 60) / (Convert.ToInt32(tParamName.Text) / 1000))*/.ToString();
                                if (rFullFile.Checked)
                                {
                                    OR_startTime[index] = "0";
                                }

                                break;
                            case "УКРП":
                                hour = Math.Truncate((timeStart[k + 1] - timeStart[k])/* / 60*/);
                                min = Math.Round(((timeStart[k + 1] - timeStart[k]) /*/ 60*/ - Math.Truncate((timeStart[k + 1] - timeStart[k]) /*/ 60*/)) /** 60*/);

                                break;
                            case "КРП":
                                hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) /*/ 60*/);
                                min = Math.Round(((timeStart[k + 1] - timeStart[k]) /*/ 60*/ - Math.Truncate((timeStart[k + 1] - timeStart[k]) /*/ 60*/)) /** 60*/);

                                break;
                            case "КРП-II":
                                hour = Math.Truncate((timeStart[k + 1] - timeStart[k]) /*/ 60*/);
                                min = Math.Round(((timeStart[k + 1] - timeStart[k]) /*/ 60*/ - Math.Truncate((timeStart[k + 1] - timeStart[k]) /*/ 60*/)) /** 60*/);

                                break;

                        }
                    }
                }
                
            }
            if(pathFile == "")
                return "ЛВД не найдено!";
            return Path.GetFileName(pathFile);
        }


        /// <summary>
        /// Удаление панели из списка и все данные из массива по указанному индексу
        /// </summary>
        /// <param name="index">Индекс панели</param>
        private void DisposePanel(int index)
        {
            fileFolder = Delete(fileFolder, index);
            fileName = Delete(fileName, index);
            fullPathToFile = Delete(fullPathToFile, index);
            OR_startTime = Delete(OR_startTime, index);
            checkList = Delete(checkList, index);
            panel1.Controls.RemoveAt(index);
            countPanels--;
            int i = 0;
            foreach(Panel t in panel1.Controls)
            {
                t.Name = i.ToString();
                i++;
            }
        }

        string[] checkList = new string[0];

        /// <summary>
        /// Считывание checkBox по всем панелям и запись в массив
        /// </summary>
        private int GetChecks()
        {
            int i = 0, count = 0;
            panel1.Invoke((new ThreadStart(delegate
            {
                foreach (Panel t in panel1.Controls)
                {
                    CheckBox ch = (CheckBox)t.Controls[0];

                    if (ch.Checked)
                    {
                        checkList[i] = "1";
                        count++;
                    }
                    else
                        checkList[i] = "0";
                    i++;
                }
            })));
            return count;
        }

        /// <summary>
        /// Активация/деактивация элементов
        /// </summary>
        private void En_DisableElements(bool en)
        {
            menuStrip1.Enabled = en;
            panel1.Enabled = en;
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetChecks();

            for (int k = checkList.Length - 1; k >= 0; k--)
            {
                if (checkList[k] == "1")
                    DisposePanel(k);
            }
        }

        private void установитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Panel t in panel1.Controls)
            {
                CheckBox ch = (CheckBox)t.Controls[0];
                ch.Checked = true;
            }
        }

        private void снятьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Panel t in panel1.Controls)
            {
                CheckBox ch = (CheckBox)t.Controls[0];
                ch.Checked = false;
            }
        }

        private void ConvertFileData_Load(object sender, EventArgs e)
        {
            menuStrip1.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
            toolStripStatusLabel2.Text = "Текущий режим: Полный файл";
        }

        private void rFullFile_CheckedChanged(object sender, EventArgs e)
        {
            if (rFullFile.Checked)
            {
                rOR.Checked = false;
                toolStripStatusLabel2.Text = "Текущий режим: Полный файл";
            }
        }

        private void rOR_CheckedChanged(object sender, EventArgs e)
        {
            if (rOR.Checked)
            {
                rFullFile.Checked = false;
                MessageBox.Show("Данный режим требует наличие ЛВД!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                toolStripStatusLabel2.Text = "Текущий режим: Основной режим";
            }
        }

        private void импортToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFile.Multiselect = true;

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                for (int k = 0; k < openFile.FileNames.Count(); k++)
                {
                    AddFilePanel();
                    IncMassive();

                    TextBox tb = (TextBox)panel1.Controls[k].Controls[3];
                    int index = Convert.ToInt32(tb.Parent.Name);


                    fullPathToFile[index] = openFile.FileNames[k];
                    fileName[index] = openFile.SafeFileNames[k];
                    fileFolder[index] = Path.GetDirectoryName(fullPathToFile[index]) + "/";


                    //Получение времени старта режима ор
                    if (rOR.Checked)
                        tb.Parent.Controls[6].Text = "ЛВД: " + GetLVD(index);
                    if (tb.Parent.Controls[6].Text != "ЛВД: ЛВД не найдено!")
                    {
                        if (rOR.Checked)
                            tb.Parent.Controls[5].Text = "Начало:" + OR_startTime[index].ToString();

                        tb.Text = fileName[index].Split('.')[0];

                        if (((ComboBox)(tb.Parent.Controls[1])).Items.Count == 0)
                        {
                            ((ComboBox)(tb.Parent.Controls[1])).Items.Clear();
                            FileInfo file = new FileInfo(fullPathToFile[index]);

                            FileStream fs = new FileStream(fullPathToFile[index], FileMode.Open, FileAccess.Read);
                            StreamReader sr = new StreamReader(fs);

                            string curline;
                            string[] name = new string[255];

                            int i = 0;

                            curline = sr.ReadLine();

                            curline = curline.Replace(Properties.Settings.Default.GraphSplitter.Replace("\"", ""), " ");

                            for (int x = 0; x < curline.Split(' ').Length; x++)
                                ((ComboBox)(tb.Parent.Controls[1])).Items.Add(curline.Split(' ')[x]);
                        }
                    }
                }
            }

            
        }


    }
}
