using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Mail;
using System.Net;
using System.Threading.Tasks;
using System.Threading;
using OxyPlot.Axes;
using System.IO;

namespace Gyro2
{
    public partial class SendBat : Form
    {
        Form2 parent;
        string tempProjectFile = "";
        string[] files = new string[0];

        public SendBat(Form2 _f)
        {
            InitializeComponent();
            parent = _f;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (tbFrom.Text == "")
                    MessageBox.Show("Не введен отправитель");
                else
                    if (tbTo.Text == "")
                        MessageBox.Show("Не введен получатель");
                    else
                    {
                        MailAddress from = new MailAddress(tbFrom.Text + "@elprib.ru", Environment.MachineName);

                        MailAddress to = new MailAddress(tbTo.Text + "@elprib.ru", tbTo.Text);

                        MailMessage m = new MailMessage(from, to);

                        m.Subject = "Файл проекта GraphViewer";

                        m.Body = rtbMailBody.Text;//"Данное письмо отправлено из программы GraphViewer. Во вложении находится файл проекта программы GraphViewer.";

                        m.IsBodyHtml = true;

                        if (files.Length > 0)
                        {
                            for(int i = 0; i < files.Length; i++)
                                m.Attachments.Add(new Attachment(files[i]));
                        }
                        SmtpClient smtp = new SmtpClient("srv-exchange.elprib.ru", 25);
                        smtp.UseDefaultCredentials = false;

                        smtp.Credentials = new NetworkCredential(tbFrom.Text + "@elprib.ru", System.Security.Principal.WindowsIdentity.GetCurrent().User.Value);//"amMW9?oZ");
                        // smtp.EnableSsl = true;
                        smtp.Send(m);

                        // File.Delete(tempProjectFile);
                        parent.Log(Form2.LogType.Info, "Письмо успешно отправлено!");
                        MessageBox.Show("Письмо успешно отправлено!");

                    }

            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, "При отправке письма произошла ошибка:\n" + ex.ToString()); }
        }


        private bool SaveTempProject()
        {
            try
            {
                //Сохранение проекта
                SaveFileDialog sf = new SaveFileDialog();
                sf.Filter = "GraphViewer|*.grv";
                sf.InitialDirectory = parent.catalog;

                XML_Project xml = new XML_Project(parent);

                string[] annotationXML = new string[parent.m.Annotations.Count],
                    axisXML = new string[parent.m.Axes.Count],
                    axisGridXML = new string[parent.m.Axes.Count],
                    graphSettingsXML = new string[0],
                    graphParam_XML = new string[0];

                if (sf.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    if (parent.lf.IsDisposed)
                        parent.lf = new LoadForm(parent);

                    parent.lf.Show(this);
                    /* Task _t = Task.Factory.StartNew((Action)(() =>
                     {*/
                    this.Invoke(new ThreadStart(delegate
                    {
                        parent.lf.progressBar1.Maximum = parent.m.Annotations.Count + parent.m.Axes.Count + parent.graphic.Count + 1;
                        parent.lf.progressBar1.Value = 0;
                    }));
                    //Компановка аннотаций
                    for (int i = 0; i < parent.m.Annotations.Count; i++)
                    {
                        //if (m.Annotations[i].GetType().Name == "PointAnnotation")
                        {
                            annotationXML[i] = xml.CompareAnnotations(parent.m.Annotations[i], parent.AL[i]);
                        }
                        this.Invoke(new ThreadStart(delegate { parent.lf.progressBar1.Value++; parent.lf.label1.Text = "Сохранение аннотаций " + i.ToString(); }));


                    }
                    //Компановка легенды
                    string legendXML = xml.CompareLegend(parent.m);
                    this.Invoke(new ThreadStart(delegate { parent.lf.progressBar1.Value++; parent.lf.label1.Text = "Сохранение легенды"; }));
                    //Компановка осей
                    for (int i = 0; i < parent.m.Axes.Count; i++)
                    {
                        LinearAxis la = (parent.m.Axes[i]) as LinearAxis;
                        string[] _s = xml.CompareAxis(la);
                        axisXML[i] = _s[0];
                        axisGridXML[i] = _s[1];
                        this.Invoke(new ThreadStart(delegate { parent.lf.progressBar1.Value++; parent.lf.label1.Text = "Сохранение осей " + i.ToString(); }));
                    }

                    //Компановка графиков
                    for (int i = 0; i < parent.graphic.Count; i++)
                    {
                        Array.Resize(ref graphSettingsXML, graphSettingsXML.Length + 1);
                        Array.Resize(ref graphParam_XML, graphParam_XML.Length + 1);
                        string[] _s = xml.CompareGraph(parent.graphic[i], i);
                        graphSettingsXML[graphSettingsXML.Length - 1] = _s[0];
                        graphParam_XML[graphParam_XML.Length - 1] = _s[1];
                        this.Invoke(new ThreadStart(delegate { parent.lf.progressBar1.Value++; parent.lf.label1.Text = "Сохранение графиков " + i.ToString(); }));
                    }

                    xml.SaveProject(sf.FileName, null, annotationXML, axisXML, axisGridXML, legendXML, graphSettingsXML, graphParam_XML, parent.aboutProjectText);
                    parent.Log(Form2.LogType.Info, "Сохранен проект - " + sf.FileName);
                    tempProjectFile = sf.FileName;
                    this.Invoke(new ThreadStart(delegate { parent.lf.Close(); }));
                    MessageBox.Show("Сохранен проект - " + sf.FileName);

                    return true;

                    //  }));
                }
                else
                    return false;
        
                    
               // }));
            }
            catch (Exception ex) { parent.Log(Form2.LogType.Err, "При сохранении временного проекта произошла ошибка:\n" + ex.ToString()); return false; }
        }

        private void bChoiseFiles_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = true;
            ofd.Filter = "Все файлы|*.*";
            ofd.InitialDirectory = parent.catalog;

            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                files = ofd.FileNames;
            }

            //lIncludes.Text = "Вложения:";
            for (int i = 0; i < files.Length; i++)
            {
                lIncludes.Text += Path.GetFileName(files[i]) + "\n";
            }
        }

        private void bClear_Click(object sender, EventArgs e)
        {
            lIncludes.Text = "Вложения:";
            files = new string[0];
        }
    }
}
