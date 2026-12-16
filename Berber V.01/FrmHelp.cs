using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Net;
using System.Net.Mail;


namespace Berber_V._01
{
    public partial class FrmHelp : DevExpress.XtraEditors.XtraForm
    {
        public FrmHelp()
        {
            InitializeComponent();
        }

        private void btnYardimMailGonder_Click(object sender, EventArgs e)
        {
            if (txtYardimKonu.Text !="" && txtYardimIletisim.Text != "" &&  txtYardimMesaj .Text != "")
            {
                SmtpClient SmtpServer = new SmtpClient("smtp.live.com");
                var mail = new MailMessage();
                mail.From = new MailAddress("SMTP_KULLANICI@example.com");
                mail.To.Add("cengizozdemir@outlook.com");
                mail.Subject = txtYardimKonu.Text;
                mail.IsBodyHtml = true;
                string htmlBody;
                htmlBody = txtYardimIletisim.Text + txtYardimMesaj.Text;
                mail.Body = htmlBody;
                SmtpServer.Port = 587;
                SmtpServer.UseDefaultCredentials = false;
                SmtpServer.Credentials = new System.Net.NetworkCredential("SMTP_KULLANICI@example.com", "SMTP_SIFRE");
                SmtpServer.EnableSsl = true;
                try
                {
                    SmtpServer.Send(mail);
                    MessageBox.Show("Mail Gönderildi..");
                }
                catch (Exception maildurumu) { MessageBox.Show(maildurumu.ToString() + " Mail Gönderilemedi.."); }
            }
            else
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz..");
            }
            


         
        }
    }
}