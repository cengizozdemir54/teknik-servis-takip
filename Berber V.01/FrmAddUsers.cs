using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.IO;
using System.Drawing.Imaging;
using System.Data.SqlClient;

namespace Berber_V._01
{
    public partial class FrmAddUsers : DevExpress.XtraEditors.XtraForm
    {
        public FrmAddUsers()
        {
            InitializeComponent();
        }
        MemoryStream ms;
        SqlCommand komut;
        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            if (label7.Text =="1")
            {
                bag.Open();
                string ekle = "UPDATE Musteri SET AdSoyad=@AdSoyad,CepTel=@CepTel,Email=@Email,CepTel2=@CepTel2,Bakiye=@Bakiye,Açıklama=@Açıklama,Resim=@photo where ID=" + label8.Text +"";
                komut = new SqlCommand(ekle, bag);
                komut.Parameters.AddWithValue("@AdSoyad", textEdit1.Text);
                komut.Parameters.AddWithValue("@CepTel", textEdit2.Text);
                komut.Parameters.AddWithValue("@Email", textEdit3.Text);
                komut.Parameters.AddWithValue("@CepTel2", textEdit4.Text);
                komut.Parameters.AddWithValue("@Bakiye", Convert.ToInt32("0"));
                komut.Parameters.AddWithValue("@Açıklama", memoEdit1.Text);
                conv_photo();
                komut.ExecuteNonQuery();
            }
            else
            {
                bag.Open();
                string ekle = "insert into Musteri(AdSoyad,CepTel,Email,CepTel2,Bakiye,Açıklama,Resim) values (@AdSoyad,@CepTel,@Email,@CepTel2,@Bakiye,@Açıklama,@photo)";
                komut = new SqlCommand(ekle, bag);
                komut.Parameters.AddWithValue("@AdSoyad", textEdit1.Text);
                komut.Parameters.AddWithValue("@CepTel", textEdit2.Text);
                komut.Parameters.AddWithValue("@Email", textEdit3.Text);
                komut.Parameters.AddWithValue("@CepTel2", textEdit4.Text);
                komut.Parameters.AddWithValue("@Bakiye", Convert.ToInt32("0"));
                komut.Parameters.AddWithValue("@Açıklama", memoEdit1.Text);
                conv_photo();
                komut.ExecuteNonQuery();
            }
           

            FrmUsers.m_guncelle = "0";
            this.Close();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            FrmUsers.m_guncelle = "0";
            this.Close();
        }

        private void btn_ResimYukle_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "jpeg|*.jpg|bmp|*.bmp|all files|*.*";
            DialogResult res = openFileDialog1.ShowDialog();
            if (res == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
            }
        }

        void conv_photo()
        {
            //converting photo to binary data
            if (pictureBox1.Image != null)
            {
                //using FileStream:(will not work while updating, if image is not changed)
                //FileStream fs = new FileStream(openFileDialog1.FileName, FileMode.Open, FileAccess.Read);
                //byte[] photo_aray = new byte[fs.Length];
                //fs.Read(photo_aray, 0, photo_aray.Length);  

                //using MemoryStream:
                ms = new MemoryStream();
                pictureBox1.Image.Save(ms, ImageFormat.Jpeg);
                byte[] photo_aray = new byte[ms.Length];
                ms.Position = 0;
                ms.Read(photo_aray, 0, photo_aray.Length);
                komut.Parameters.AddWithValue("@photo", photo_aray);
            }
            else
            {
                pictureBox1.Image = Image.FromFile("C:\\BerberDb\\resim_yok.jpg");
                ms = new MemoryStream();
                pictureBox1.Image.Save(ms, ImageFormat.Jpeg);
                byte[] photo_aray = new byte[ms.Length];
                ms.Position = 0;
                ms.Read(photo_aray, 0, photo_aray.Length);
                komut.Parameters.AddWithValue("@photo", photo_aray);
            }
        }

        private void FrmAddUsers_Load(object sender, EventArgs e)
        {
            try
            {
                label7.Text = FrmUsers.m_guncelle.ToString();
                if (label7.Text == "1")
                {
                    textEdit1.Text = FrmUsers.m_AdSoyad.ToString();
                    textEdit2.Text = FrmUsers.m_CepTel.ToString();
                    textEdit3.Text = FrmUsers.m_Email.ToString();
                    textEdit4.Text = FrmUsers.m_CepTel2.ToString();
                    memoEdit1.Text = FrmUsers.m_Açıklama.ToString();
                    label8.Text = FrmUsers.m_ID.ToString();
                }
                else
                {

                }
            }
            catch (Exception)
            {
                
            }
          
        }
    }
}