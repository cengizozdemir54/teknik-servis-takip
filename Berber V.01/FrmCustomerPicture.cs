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
using System.Data.SqlClient;
using System.Drawing.Imaging;

namespace Berber_V._01
{
    public partial class FrmCustomerPicture : DevExpress.XtraEditors.XtraForm
    {
        public FrmCustomerPicture()
        {
            InitializeComponent();
        }

        MemoryStream ms;
        SqlCommand komut;
        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");

        void conv_photo()
        {
            //converting photo to binary data
            if (pictureEdit1.Image != null)
            {
                ms = new MemoryStream();
                pictureEdit1.Image.Save(ms, ImageFormat.Jpeg);
                byte[] photo_aray = new byte[ms.Length];
                ms.Position = 0;
                ms.Read(photo_aray, 0, photo_aray.Length);
                komut.Parameters.AddWithValue("@photo", photo_aray);
            }
            else
            {
                pictureEdit1.Image = Image.FromFile("C:\\BerberDb\\resim_yok.jpg");
                ms = new MemoryStream();
                pictureEdit1.Image.Save(ms, ImageFormat.Jpeg);
                byte[] photo_aray = new byte[ms.Length];
                ms.Position = 0;
                ms.Read(photo_aray, 0, photo_aray.Length);
                komut.Parameters.AddWithValue("@photo", photo_aray);
            }
        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "jpeg|*.jpg|bmp|*.bmp|all files|*.*";
            DialogResult res = openFileDialog1.ShowDialog();
            if (res == DialogResult.OK)
            {
                pictureEdit1.Image = Image.FromFile(openFileDialog1.FileName);
            }

            bag.Open();
            string ekle = "insert into Musteri_Resimleri(Musteri_ID,Resim) values (@Musteri_ID,@photo)";
            komut = new SqlCommand(ekle, bag);
            komut.Parameters.AddWithValue("@Musteri_ID", label1.Text);
            conv_photo();
            komut.ExecuteNonQuery();
            bag.Close();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            DialogResult cikis = new DialogResult();
            cikis = MessageBox.Show("Müşteri fotoğrafını silmek istediğinizden emin misiniz?", "Uyarı", MessageBoxButtons.YesNo);
            if (cikis == DialogResult.Yes)
            {
                bag.Open();
                string ekle = "delete Cihaz_Resimleri where ID=" + gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn1).ToString() + "";
                komut = new SqlCommand(ekle, bag);
                komut.ExecuteNonQuery();
                bag.Close();
            }
            MessageBox.Show("İşlem Başarıyla Gerçekleşti..");
            listele();
        }
        public static string picture_musteri_id;
        private void FrmCustomerPicture_Load(object sender, EventArgs e)
        {
            label1.Text = picture_musteri_id;
            listele();
        }
        private void listele()
        {
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select * From Musteri_Resimleri Where Musteri_ID=" + label1.Text + "", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Musteri_Resimleri");
            gridControl1.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void simpleButton3_Click(object sender, EventArgs e)
        {
            listele();
        }
        public static object resimbyte;
        private void gridControl1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                resimbyte = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn9);

                byte[] MyData = (byte[])(resimbyte);
                Image img = Image.FromStream(new MemoryStream(MyData));
                pictureEdit1.Image = img;
            }
            catch (Exception)
            {
                
            }
           
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {
           
        }
    }
}