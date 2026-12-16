using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Data.SqlClient;


namespace Berber_V._01
{
    public partial class FrmPayment : DevExpress.XtraEditors.XtraForm
    {
        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
        SqlCommand komut;
        public FrmPayment()
        {
            InitializeComponent();
        }
        private void Musteri_Listesi()
        {

            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select MU.ID,MU.AdSoyad ,MU.CepTel ,MU.Email ,MU.CepTel2 ,MU.Açıklama ,MU.Resim ,(SELECT SUM(Tutar) FROM Cari_Hareketleri WHERE Cari_Hareketleri.Musteri_Id =MU.ID)as Tutar From Musteri MU WHERE MU.Bakiye=0", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Musteri");
            buttonEdit1.Properties.DataSource = dt.Tables[0];
            buttonEdit1.Properties.DisplayMember = "AdSoyad";
            buttonEdit1.Properties.ValueMember = "ID";

            adtr.Dispose();
            bag.Close();

        }
        private void FrmPayment_Load(object sender, EventArgs e)
        {
            Musteri_Listesi();
        }

        private void btn_Kayit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtTutar.Text == "" || txtTutar.Text == "0" || txtTutar.Text == "0 ₺")
            { MessageBox.Show("Lütfen tutar giriniz.."); }
            else
            {
                if (buttonEdit1.Text != "")
                {
                    bag.Open();
                    string ekle3 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
                    komut = new SqlCommand(ekle3, bag);
                    komut.Parameters.AddWithValue("@Randevu_Id", 0);
                    komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
                    komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
                    komut.Parameters.AddWithValue("@Aciklama", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")).ToString() + " TL borç ödeme işlemi." + " " + memoEdit1.Text);
                    komut.Parameters.AddWithValue("@BakiyeDurumu", "1");
                    komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                    komut.ExecuteNonQuery();
                    bag.Close();


                    bag.Open();
                    string ekle5 = "insert into Kasa_Hareketleri(Randevu_Id,Musteri_Id,Urun_Id,Aciklama,Tutar,Durum,Odenecek_Tutar,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Urun_Id,@Aciklama,@Tutar,@Durum,@Odenecek_Tutar,@Tarih_Saat)";
                    komut = new SqlCommand(ekle5, bag);
                    komut.Parameters.AddWithValue("@Randevu_Id", 0);
                    komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
                    komut.Parameters.AddWithValue("@Urun_Id", 2);
                    komut.Parameters.AddWithValue("@Aciklama", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")).ToString() + " TL borç ödeme işlemi." + " " + memoEdit1.Text);
                    komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
                    komut.Parameters.AddWithValue("@Durum", 1);
                    komut.Parameters.AddWithValue("@Odenecek_Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
                    komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                    komut.ExecuteNonQuery();
                    bag.Close();

                    MessageBox.Show("Ödeme Başarıyla Eklendi.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Lütfen Müşteri Seçiniz..");
                }
                
                        
            }






            }

        private void buttonEdit1_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                label5.Text = buttonEdit1.EditValue.ToString();

            }
            catch (Exception)
            {

            }
        }
    }
    }
