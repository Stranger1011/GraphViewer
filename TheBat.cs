using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Gyro2.GraphViewer
{
    public partial class TheBat : KryptonForm
    {
        public MainGraph f = null;
        string[] files = new string[0];
        public TheBat(MainGraph _f)
        {
            InitializeComponent();
            f = _f;
        }

        private void bSend_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(tbEmail.Text) && tbEmail.Text.Contains("@elprib.ru"))
                {
                    MailAddress from = new MailAddress(tbEmail.Text, "(" + Environment.MachineName + ")");

                    MailAddress to = new MailAddress("ivanov_na@elprib.ru", "ivanov_na");

                    MailMessage m = new MailMessage(from, to);

                    m.Subject = "GraphViewer (обратная связь)";

                    m.Body = rtbMailBody.Text;//"Данное письмо отправлено из программы GraphViewer. Во вложении находится файл проекта программы GraphViewer.";

                    m.IsBodyHtml = true;

                    if (lbIncude.Items.Count > 0)
                    {
                        for (int i = 0; i < lbIncude.Items.Count; i++)
                            m.Attachments.Add(new Attachment(((KryptonListItem)lbIncude.Items[i]).LongText));
                    }
                    SmtpClient smtp = new SmtpClient("srv-exchange.elprib.ru", 25);
                    smtp.UseDefaultCredentials = false;

                    smtp.Credentials = new NetworkCredential(tbEmail.Text, System.Security.Principal.WindowsIdentity.GetCurrent().User.Value);//"amMW9?oZ");
                    // smtp.EnableSsl = true;
                    smtp.Send(m);

                    // File.Delete(tempProjectFile);
                    f.iw.CommonInformation("The BAT!", "Письмо успешно отправлено", true);
                }
                else f.iw.ErrorInformation("Ошибка", "Что-то не так", true);
            }
            catch (Exception ex) { f.iw.ErrorInformation("Ошибка при отправке письма", ex.ToString(), true); }
        }

        private void bChoiseFiles_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = true;
            ofd.Filter = "Все файлы|*.*";
            //ofd.InitialDirectory = parent.catalog;

            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                files = ofd.FileNames;
            }

            //lIncludes.Text = "Вложения:";
            for (int i = 0; i < files.Length; i++)
            {
                KryptonListItem item = new KryptonListItem()
                {
                    LongText = files[i],
                    ShortText = Path.GetFileName(files[i])
                };

                lbIncude.Items.Add(item);

            }
        }

        private void bClear_Click(object sender, EventArgs e)
        {
            if (lbIncude.SelectedItem != null)
            {
                lbIncude.Items.Remove(lbIncude.SelectedItem);
            }
        }

    }
}
