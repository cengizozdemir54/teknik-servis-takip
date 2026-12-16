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
using Microsoft.Win32;
using System.IO;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using TeknikServis;
using DevExpress.XtraReports.UI;

namespace Berber_V._01
{
    public partial class FrmRecordCloseSave : DevExpress.XtraEditors.XtraForm
    {
        public FrmRecordCloseSave()
        {
            InitializeComponent();
        }
        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
        SqlCommand komut;
        private void FrmRecordCloseSave_Load(object sender, EventArgs e)
        {
            label6.Text = FrmMainMenu.RecordId;
            servis_bilg();
            resim_listele();
            durum_listele();
            Durum_Listesi();
            musterii();
        }
        private void Durum_Listesi()
        {
            SqlCommand komut = new SqlCommand();
            komut.CommandText = "SELECT Tanim  FROM [db_servis].[dbo].[Durum]";
            komut.Connection = bag;
            komut.CommandType = CommandType.Text;

            SqlDataReader dr;
            bag.Open();
            dr = komut.ExecuteReader();
            while (dr.Read())
            {
                comboBoxEdit1.Properties.Items.Add(dr["Tanim"]);
            }
            bag.Close();
            try
            {
                comboBoxEdit1.SelectedIndex = 0;
            }
            catch (Exception)
            { }

        }
        private void durum_listele()
        {
            if (bag.State == ConnectionState.Closed)
            {
                bag.Open();
            }
            SqlDataAdapter adtr = new SqlDataAdapter("SELECT Durum.Tanim       , Aciklama      , KayitTarihi FROM [db_servis].[dbo].[ServisDurumLog]  left outer join Durum on Durum.ID = ServisDurumLog.DurumNo   where ServisNo =" + label6.Text + "", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "ServisDurumLog");
            gridControl2.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void resim_listele()
        {
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select * From Cihaz_Resimleri Where Musteri_ID=" + label6.Text + "", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Cihaz_Resimleri");
            gridControl1.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void txtTutar_EditValueChanged(object sender, EventArgs e)
        {
            
        }
        private SqlCommand kmt = new SqlCommand();
        public static string musteri_bilg;
        private void servis_bilg() {

            try
            {
               if (bag.State == ConnectionState.Closed)
                {
                    bag.Open();
                }
                kmt.Connection = bag;
                kmt.CommandText = "SELECT *  FROM [db_servis].[dbo].[Servis] where ID =" + label6.Text + "";
                kmt.ExecuteNonQuery();
                SqlDataReader dr = kmt.ExecuteReader();
                if (dr.Read())
                {
                    textEdit3.Text = dr["SeriNo"].ToString();
                    textEdit1.Text = dr["BarkodNo"].ToString();
                    textEdit2.Text = dr["UrunAdi"].ToString();
                    textEdit4.Text = dr["Marka"].ToString();
                    textEdit5.Text = dr["Model"].ToString();
                    memoEdit1.Text = dr["MusteriBeyani"].ToString();
                    memoEdit2.Text = dr["Aksesuar"].ToString();
                    memoEdit3.Text = dr["ServisAciklama"].ToString();
                    dateEdit1.Text = dr["GirisTarihi"].ToString();
                    dateEdit2.Text = dr["TeslimTarihi"].ToString();
                    dateEdit3.Text = dr["GarantiBitisTarihi"].ToString();
                    //textEdit3.Text = dr["Odendi"].ToString();
                    try
                    {
                        textEdit6.Text = Convert.ToDouble(dr["Tutar"].ToString()).ToString ();
                    }
                    catch (Exception)
                    {
                    }
                  
                    musteri_bilg = dr["Musteri"].ToString();
                }
               bag.Close();


            }
            catch (Exception)
            { MessageBox.Show("SQL Yapılandırması yanlıştır. Lütfen bilgilerinizi kontrol ediniz.."); }
        }
        private void musterii()
        {

            try
            {
                if (bag.State == ConnectionState.Closed)
                {
                    bag.Open();
                }
                kmt.Connection = bag;
                kmt.CommandText = "SELECT AdSoyad, CepTel FROM Musteri where ID = " + musteri_bilg + "";
                kmt.ExecuteNonQuery();
                SqlDataReader dr = kmt.ExecuteReader();
                if (dr.Read())
                {
                    txtprnt3.Text = dr["AdSoyad"].ToString();
                    txtprnt4.Text = dr["CepTel"].ToString();
                }
                bag.Close();


            }
            catch (Exception)
            { MessageBox.Show("SQL Yapılandırması yanlıştır. Lütfen bilgilerinizi kontrol ediniz.."); }
        }
        //private void musteri_borc() {
        //    bag.Open();
        //    string ekle2 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
        //    komut = new SqlCommand(ekle2, bag);
        //    komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
        //    komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
        //    decimal borc_bakiye;
        //    borc_bakiye = -1 * Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", ""));
        //    komut.Parameters.AddWithValue("@Tutar", borc_bakiye);
        //    komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan borç");
        //    komut.Parameters.AddWithValue("@BakiyeDurumu", "0");
        //    komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
        //    komut.ExecuteNonQuery();
        //    bag.Close();
        //}
        //private void musteri_borcunu_tam_odedi()
        //{
        //    bag.Open();
        //    string ekle2 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
        //    komut = new SqlCommand(ekle2, bag);
        //    komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
        //    komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
        //    komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
        //    komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan ödeme");
        //    komut.Parameters.AddWithValue("@BakiyeDurumu", "0");
        //    komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
        //    komut.ExecuteNonQuery();
        //    bag.Close();
        //}
        //private void musteri_borcunu_eksik_odedi()
        //{
        //    bag.Open();
        //    string ekle4 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
        //    komut = new SqlCommand(ekle4, bag);
        //    komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
        //    komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));

        //    decimal eksik_odeme;
        //    eksik_odeme = -1 * Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", ""));
        //    komut.Parameters.AddWithValue("@Tutar", eksik_odeme);
        //    komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan borç");
        //    komut.Parameters.AddWithValue("@BakiyeDurumu", "2");
        //    komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
        //    komut.ExecuteNonQuery();
        //    bag.Close();

        //    bag.Open();
        //    string ekle3 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
        //    komut = new SqlCommand(ekle3, bag);
        //    komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
        //    komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
        //    komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
        //    komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan ödeme");
        //    komut.Parameters.AddWithValue("@BakiyeDurumu", "1");
        //    komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
        //    komut.ExecuteNonQuery();
        //    bag.Close();
        //}
        //private void kasa_tam_odeme()
        //{
        //    bag.Open();
        //    string ekle5 = "insert into Kasa_Hareketleri(Randevu_Id,Musteri_Id,Urun_Id,Aciklama,Tutar,Durum,Odenecek_Tutar,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Urun_Id,@Aciklama,@Tutar,@Durum,@Odenecek_Tutar,@Tarih_Saat)";
        //    komut = new SqlCommand(ekle5, bag);
        //    komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
        //    komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
        //    komut.Parameters.AddWithValue("@Urun_Id", 2);
        //    komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text);
        //    komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
        //    komut.Parameters.AddWithValue("@Durum", 1);
        //    komut.Parameters.AddWithValue("@Odenecek_Tutar", Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")));
        //    komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
        //    komut.ExecuteNonQuery();
        //    bag.Close();
        //}


        private void btnKaydet_Click(object sender, EventArgs e)
        {
           
                DialogResult cikis = new DialogResult();
                cikis = MessageBox.Show("Servisi Güncellemek istediğinizden Emin misiniz?", "Uyarı", MessageBoxButtons.YesNo);
            if (cikis == DialogResult.Yes)
            {

                bag.Open();
                string kayit = "update Servis set SeriNo=@SeriNo,BarkodNo=@BarkodNo,UrunAdi=@UrunAdi,Marka=@Marka,Model=@Model,MusteriBeyani=@MusteriBeyani,Aksesuar=@Aksesuar,ServisAciklama=@ServisAciklama,TeslimTarihi=@TeslimTarihi,GarantiBitisTarihi=@GarantiBitisTarihi,Tutar=@Tutar where ID=@ID";
                komut = new SqlCommand(kayit, bag);
                komut.Parameters.AddWithValue("@ID", label6.Text);
                komut.Parameters.AddWithValue("@SeriNo", textEdit3.Text);
                komut.Parameters.AddWithValue("@BarkodNo", textEdit1.Text);
                komut.Parameters.AddWithValue("@UrunAdi", textEdit2.Text);
                komut.Parameters.AddWithValue("@Marka", textEdit4.Text);
                komut.Parameters.AddWithValue("@Model", textEdit5.Text);
                komut.Parameters.AddWithValue("@MusteriBeyani", memoEdit1.Text);
                komut.Parameters.AddWithValue("@Aksesuar", memoEdit2.Text);
                komut.Parameters.AddWithValue("@ServisAciklama", memoEdit3.Text);

                komut.Parameters.AddWithValue("@TeslimTarihi", Convert.ToDateTime(dateEdit2.Text));
                komut.Parameters.AddWithValue("@GarantiBitisTarihi", Convert.ToDateTime(dateEdit3.Text));


                komut.Parameters.AddWithValue("@Tutar", textEdit6.Text);
                komut.ExecuteNonQuery();
                bag.Close();


                MessageBox.Show("Servis Başarıyla Güncellendi.");
                this.Close();

            }
        }
        private void btn_Kayit_Click(object sender, EventArgs e)
        {
            DialogResult cikis = new DialogResult();
            cikis = MessageBox.Show("Servisi Kapatmak istediğinizden emin misiniz?", "Uyarı", MessageBoxButtons.YesNo);
            if (cikis == DialogResult.Yes)
            {
                bag.Open();
                string kayit = "update Servis set Durum=8 where ID=@ID";
                komut = new SqlCommand(kayit, bag);
                komut.Parameters.AddWithValue("@ID", label6.Text);
                komut.ExecuteNonQuery();
                bag.Close();
                MessageBox.Show("Kayıt Güncellendi.");
            }
            this.Close();

            //        musteri_borcunu_eksik_odedi();

            //        //bag.Open();
            //        //string ekle6 = "insert into Kasa_Hareketleri(Randevu_Id,Musteri_Id,Urun_Id,Aciklama,Tutar,Durum,Odenecek_Tutar,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Urun_Id,@Aciklama,@Tutar,@Durum,@Odenecek_Tutar,@Tarih_Saat)";
            //        //komut = new SqlCommand(ekle6, bag);
            //        //komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            //        //komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            //        //komut.Parameters.AddWithValue("@Urun_Id", 2);
            //        //komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text);
            //        //decimal eksik_odeme;
            //        //eksik_odeme = -1 * Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", ""));
            //        //komut.Parameters.AddWithValue("@Tutar", eksik_odeme);
            //        //komut.Parameters.AddWithValue("@Durum", 1);
            //        //komut.Parameters.AddWithValue("@Odenecek_Tutar", Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")));
            //        //komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            //        //komut.ExecuteNonQuery();
            //        //bag.Close();


            //        bag.Open();
            //        string ekle = "insert into Kasa_Hareketleri(Randevu_Id,Musteri_Id,Urun_Id,Aciklama,Tutar,Durum,Odenecek_Tutar,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Urun_Id,@Aciklama,@Tutar,@Durum,@Odenecek_Tutar,@Tarih_Saat)";
            //        komut = new SqlCommand(ekle, bag);
            //        komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            //        komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            //        komut.Parameters.AddWithValue("@Urun_Id", 2);
            //        komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text);
            //        komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
            //        komut.Parameters.AddWithValue("@Durum", 2);
            //        komut.Parameters.AddWithValue("@Odenecek_Tutar", Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")));
            //        komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            //        komut.ExecuteNonQuery();
            //        bag.Close();


            //    }
            //    if (cikis == DialogResult.No)
            //    {
            //        bag.Open();
            //        string ekle2 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
            //        komut = new SqlCommand(ekle2, bag);
            //        komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            //        komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            //        decimal borc_tutar;
            //        borc_tutar = -1 * Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", ""));
            //        komut.Parameters.AddWithValue("@Tutar", borc_tutar);
            //        komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan borç");
            //        komut.Parameters.AddWithValue("@BakiyeDurumu", "1");
            //        komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            //        komut.ExecuteNonQuery();
            //        bag.Close();

            //        bag.Open();
            //        string ekle3 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
            //        komut = new SqlCommand(ekle3, bag);
            //        komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            //        komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            //        komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
            //        komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan ödeme");
            //        komut.Parameters.AddWithValue("@BakiyeDurumu", "1");
            //        komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            //        komut.ExecuteNonQuery();
            //        bag.Close();


            //        bag.Open();
            //        string ekle5 = "insert into Kasa_Hareketleri(Randevu_Id,Musteri_Id,Urun_Id,Aciklama,Tutar,Durum,Odenecek_Tutar,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Urun_Id,@Aciklama,@Tutar,@Durum,@Odenecek_Tutar,@Tarih_Saat)";
            //        komut = new SqlCommand(ekle5, bag);
            //        komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            //        komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            //        komut.Parameters.AddWithValue("@Urun_Id", 2);
            //        komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text);
            //        komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
            //        komut.Parameters.AddWithValue("@Durum", 1);
            //        komut.Parameters.AddWithValue("@Odenecek_Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
            //        komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            //        komut.ExecuteNonQuery();
            //        bag.Close();
            //    }


            //}
            //else if (Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")) == 0 || (txtTutar.Text.Replace("₺", "").Replace("TL", "") == ""))
            //{
            //    bag.Open();
            //    string ekle4 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
            //    komut = new SqlCommand(ekle4, bag);
            //    komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            //    komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            //    decimal eksik_odeme;
            //    eksik_odeme = -1 * Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", ""));
            //    komut.Parameters.AddWithValue("@Tutar", eksik_odeme);
            //    komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan borç");
            //    komut.Parameters.AddWithValue("@BakiyeDurumu", "2");
            //    komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            //    komut.ExecuteNonQuery();
            //    bag.Close();

            //    bag.Open();
            //    string ekle5 = "insert into Kasa_Hareketleri(Randevu_Id,Musteri_Id,Urun_Id,Aciklama,Tutar,Durum,Odenecek_Tutar,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Urun_Id,@Aciklama,@Tutar,@Durum,@Odenecek_Tutar,@Tarih_Saat)";
            //    komut = new SqlCommand(ekle5, bag);
            //    komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            //    komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            //    komut.Parameters.AddWithValue("@Urun_Id", 2);
            //    komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text);
            //    //eksik_odeme = -1 *  Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", ""));
            //    //komut.Parameters.AddWithValue("@Tutar", eksik_odeme);
            //    komut.Parameters.AddWithValue("@Tutar", 0);
            //    komut.Parameters.AddWithValue("@Durum", 1);
            //    komut.Parameters.AddWithValue("@Odenecek_Tutar", Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")));
            //    komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            //    komut.ExecuteNonQuery();
            //    bag.Close();
            //}
            //else if (Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")) > Convert.ToDecimal(txtTutarEx.Text.Replace("₺", "").Replace("TL", "")) && (Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")) > 0))
            //{
            //    bag.Open();
            //    string ekle2 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
            //    komut = new SqlCommand(ekle2, bag);
            //    komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            //    komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            //    decimal borc_tutar;
            //    borc_tutar = -1 * Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", ""));
            //    komut.Parameters.AddWithValue("@Tutar", borc_tutar);
            //    komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan borç");
            //    komut.Parameters.AddWithValue("@BakiyeDurumu", "1");
            //    komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            //    komut.ExecuteNonQuery();
            //    bag.Close();

            //    bag.Open();
            //    string ekle3 = "insert into Cari_Hareketleri(Randevu_Id,Musteri_Id,Tutar,Aciklama,BakiyeDurumu,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Tutar,@Aciklama,@BakiyeDurumu,@Tarih_Saat)";
            //    komut = new SqlCommand(ekle3, bag);
            //    komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            //    komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            //    komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
            //    komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text + " işlemi için yapılan ödeme");
            //    komut.Parameters.AddWithValue("@BakiyeDurumu", "1");
            //    komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            //    komut.ExecuteNonQuery();
            //    bag.Close();


            //    bag.Open();
            //    string ekle5 = "insert into Kasa_Hareketleri(Randevu_Id,Musteri_Id,Urun_Id,Aciklama,Tutar,Durum,Odenecek_Tutar,Tarih_Saat) values (@Randevu_Id,@Musteri_Id,@Urun_Id,@Aciklama,@Tutar,@Durum,@Odenecek_Tutar,@Tarih_Saat)";
            //    komut = new SqlCommand(ekle5, bag);
            //    komut.Parameters.AddWithValue("@Randevu_Id", Convert.ToInt16(label6.Text));
            //    komut.Parameters.AddWithValue("@Musteri_Id", Convert.ToInt16(label5.Text));
            //    komut.Parameters.AddWithValue("@Urun_Id", 2);
            //    komut.Parameters.AddWithValue("@Aciklama", txtIslem.Text);
            //    komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
            //    komut.Parameters.AddWithValue("@Durum", 1);
            //    komut.Parameters.AddWithValue("@Odenecek_Tutar", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
            //    komut.Parameters.AddWithValue("@Tarih_Saat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            //    komut.ExecuteNonQuery();
            //    bag.Close();
            //}




            //bag.Open();
            //string kayit = "update Randevu set Durum=0 where ID=@ID";
            //komut = new SqlCommand(kayit, bag);
            //komut.Parameters.AddWithValue("@ID", label6.Text);
            //komut.ExecuteNonQuery();
            //bag.Close();


            //MessageBox.Show("Randevu Başarıyla Güncellendi.");
            //this.Close();
        }
        MemoryStream ms;
        private void simpleButton4_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "jpeg|*.jpg|bmp|*.bmp|all files|*.*";
            DialogResult res = openFileDialog1.ShowDialog();
            if (res == DialogResult.OK)
            {
                pictureEdit1.Image = Image.FromFile(openFileDialog1.FileName);
            }

            bag.Open();
            string ekle = "insert into Cihaz_Resimleri(Musteri_ID,Resim) values (@Musteri_ID,@photo)";
            komut = new SqlCommand(ekle, bag);
            komut.Parameters.AddWithValue("@Musteri_ID", label6.Text);
            conv_photo();
            komut.ExecuteNonQuery();
            bag.Close();
            resim_listele();
        }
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
                pictureEdit1.Image = Image.FromFile("C:\\ServisDb\\resim_yok.jpg");
                ms = new MemoryStream();
                pictureEdit1.Image.Save(ms, ImageFormat.Jpeg);
                byte[] photo_aray = new byte[ms.Length];
                ms.Position = 0;
                ms.Read(photo_aray, 0, photo_aray.Length);
                komut.Parameters.AddWithValue("@photo", photo_aray);
            }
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
           resim_listele();
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            resim_listele();
        }
        public static object resimbyte;
        private void gridControl1_Click(object sender, EventArgs e)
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

        public static string durum_ID;
        private void durum_id_bul() {
            if (bag.State == ConnectionState.Closed)
            {
                bag.Open();
            }
            kmt.Connection = bag;
            kmt.CommandText = "SELECT  [ID] FROM [db_servis].[dbo].[Durum] WHERE [Tanim]='" + comboBoxEdit1.Text + "'";
            kmt.ExecuteNonQuery();
            SqlDataReader dr = kmt.ExecuteReader();
            if (dr.Read())
            {
                durum_ID = dr["ID"].ToString();
             
            }
            bag.Close();

        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            durum_id_bul();
            bag.Open();
            string ekle = "insert into ServisDurumLog(ServisNo,DurumNo,Aciklama,KayitTarihi) values (@ServisNo,@DurumNo,@Aciklama,@KayitTarihi)";
            SqlCommand komut = new SqlCommand(ekle, bag);

            komut.Parameters.AddWithValue("@ServisNo", Convert.ToInt16(label6.Text));
            //komut.Parameters.AddWithValue("@DurumNo", textEdit3.Text);
            komut.Parameters.AddWithValue("@DurumNo", durum_ID);
            komut.Parameters.AddWithValue("@Aciklama", memoEdit4.Text);

            komut.Parameters.AddWithValue("@KayitTarihi", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            komut.ExecuteNonQuery();
            MessageBox.Show("Durum Başarıyla Eklendi.");
           
            durum_listele();

            bag.Open();
            string kayit = "update Servis set Durum=@Durum where ID=@ID";
            komut = new SqlCommand(kayit, bag);
            komut.Parameters.AddWithValue("@Durum", durum_ID.ToString ());
            komut.Parameters.AddWithValue("@ID", label6.Text);
            komut.ExecuteNonQuery();
            bag.Close();
        }
        String MUSTERİ_AD, MUSTERI_TEL;
        private void simpleButton5_Click(object sender, EventArgs e)
        {
            
            DialogResult cevap = MessageBox.Show("Yazdırma işlemine geçmeden önce Servis Kaydedilecektir. Onaylıyor musunuz ?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                bag.Open();
                string kayit = "update Servis set SeriNo=@SeriNo,BarkodNo=@BarkodNo,UrunAdi=@UrunAdi,Marka=@Marka,Model=@Model,MusteriBeyani=@MusteriBeyani,Aksesuar=@Aksesuar,ServisAciklama=@ServisAciklama,TeslimTarihi=@TeslimTarihi,GarantiBitisTarihi=@GarantiBitisTarihi,Tutar=@Tutar where ID=@ID";
                komut = new SqlCommand(kayit, bag);
                komut.Parameters.AddWithValue("@ID", label6.Text);
                komut.Parameters.AddWithValue("@SeriNo", textEdit3.Text);
                komut.Parameters.AddWithValue("@BarkodNo", textEdit1.Text);
                komut.Parameters.AddWithValue("@UrunAdi", textEdit2.Text);
                komut.Parameters.AddWithValue("@Marka", textEdit4.Text);
                komut.Parameters.AddWithValue("@Model", textEdit5.Text);
                komut.Parameters.AddWithValue("@MusteriBeyani", memoEdit1.Text);
                komut.Parameters.AddWithValue("@Aksesuar", memoEdit2.Text);
                komut.Parameters.AddWithValue("@ServisAciklama", memoEdit3.Text);

                komut.Parameters.AddWithValue("@TeslimTarihi", Convert.ToDateTime(dateEdit2.Text));
                komut.Parameters.AddWithValue("@GarantiBitisTarihi", Convert.ToDateTime(dateEdit3.Text));


                komut.Parameters.AddWithValue("@Tutar", textEdit6.Text);
                komut.ExecuteNonQuery();
                bag.Close();

                

                
                komut.CommandText = "SELECT AdSoyad,CepTel  FROM [db_servis].[dbo].[Musteri] where ID=" + musteri_bilg;
                komut.Connection = bag;
                komut.CommandType = CommandType.Text;
                SqlDataReader dr;
                bag.Open();
                dr = komut.ExecuteReader();
                while (dr.Read())
                {
                    MUSTERİ_AD = dr["AdSoyad"].ToString();
                    MUSTERI_TEL = dr["CepTel"].ToString();
                }
                bag.Close();
                



                XtraReport1 report = new XtraReport1();

                //DataRow dRowBaslik = report.Dataset1.da.NewBaslikRow();
                DataRow dRowBaslik = report.dataSet11.DataTable1.NewRow();
                dRowBaslik["ID"] = label6.Text;

                dRowBaslik["Musteri"] = MUSTERİ_AD;
                dRowBaslik["SeriNo"] = textEdit3.Text;
                dRowBaslik["BarkodNo"] = textEdit1.Text;
                dRowBaslik["UrunAdi"] = textEdit2.Text;
                dRowBaslik["Marka_Model"] = textEdit4.Text + "/" + textEdit5.Text;
                dRowBaslik["MusteriBeyani"] = memoEdit1.Text;
                dRowBaslik["ServisAciklama"] = memoEdit3.Text;
                dRowBaslik["GirisTarihi"] = dateEdit1.Text;
                dRowBaslik["TeslimTarihi"] = dateEdit2.Text;

                // dRowBaslik["Musteri"] = dateEdit2.Text; //musteri
                dRowBaslik["Tel"] = MUSTERI_TEL;
                report.dataSet11.DataTable1.Rows.Add(dRowBaslik);

                report.Name = "Servis - " + label6.Text;
                PdfExportOptions pdfOptions = report.ExportOptions.Pdf;
                report.ShowPreview();

                this.Dispose();

                //txtprnt1.Text = label6.Text;
                //txtprnt2.Text = textEdit1.Text;
                ////txtprnt3.Text = "";
                ////txtprnt4.Text = "";
                //txtprnt5.Text = textEdit3.Text;
                //txtprnt6.Text = textEdit4.Text + "/"+ textEdit5.Text;
                //txtprnt7.Text = memoEdit3.Text ;
                //txtprnt8.Text = dateEdit1.Text;

                //PrintDocument doc = new PrintDocument();
                //doc.PrintPage += this.Doc_PrintPage;
                //PrintDialog dlgSettings = new PrintDialog();
                //dlgSettings.Document = doc;
                //if (dlgSettings.ShowDialog() == DialogResult.OK)
                //{
                //    doc.Print();
                //}
            }

        }
        private void Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            Bitmap bmp = new Bitmap(this.groupBox1.Width, this.groupBox1.Height);
            this.groupBox1.DrawToBitmap(bmp, new Rectangle(0, 0, this.groupBox1.Width, this.groupBox1.Height));
            e.Graphics.DrawImage((Image)bmp, x, y);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.CheckState  == CheckState.Checked    )
            {
               // xtraTabControl1.Visible = false;
                groupBox1.Visible = true;
                txtprnt1.Text = label6.Text;
                txtprnt2.Text = textEdit1.Text;
              
                //txtprnt3.Text = "";
                //txtprnt4.Text = "";
                txtprnt5.Text = textEdit3.Text;
                txtprnt6.Text = textEdit4.Text + "/" + textEdit5.Text;
                txtprnt7.Text = memoEdit3.Text;
                txtprnt8.Text = dateEdit1.Text;
            }
            else if (checkBox1.CheckState == CheckState.Unchecked )
            {
                groupBox1.Visible = false ;
                //xtraTabControl1.Visible = true ;
            }

        }

        private void simpleButton6_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Yazdırma işlemine geçmeden önce Servis Kaydedilecektir. Onaylıyor musunuz ?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                bag.Open();
                string kayit = "update Servis set SeriNo=@SeriNo,BarkodNo=@BarkodNo,UrunAdi=@UrunAdi,Marka=@Marka,Model=@Model,MusteriBeyani=@MusteriBeyani,Aksesuar=@Aksesuar,ServisAciklama=@ServisAciklama,TeslimTarihi=@TeslimTarihi,GarantiBitisTarihi=@GarantiBitisTarihi,Tutar=@Tutar where ID=@ID";
                komut = new SqlCommand(kayit, bag);
                komut.Parameters.AddWithValue("@ID", label6.Text);
                komut.Parameters.AddWithValue("@SeriNo", textEdit3.Text);
                komut.Parameters.AddWithValue("@BarkodNo", textEdit1.Text);
                komut.Parameters.AddWithValue("@UrunAdi", textEdit2.Text);
                komut.Parameters.AddWithValue("@Marka", textEdit4.Text);
                komut.Parameters.AddWithValue("@Model", textEdit5.Text);
                komut.Parameters.AddWithValue("@MusteriBeyani", memoEdit1.Text);
                komut.Parameters.AddWithValue("@Aksesuar", memoEdit2.Text);
                komut.Parameters.AddWithValue("@ServisAciklama", memoEdit3.Text);

                komut.Parameters.AddWithValue("@TeslimTarihi", Convert.ToDateTime(dateEdit2.Text));
                komut.Parameters.AddWithValue("@GarantiBitisTarihi", Convert.ToDateTime(dateEdit3.Text));


                komut.Parameters.AddWithValue("@Tutar", textEdit6.Text);
                komut.ExecuteNonQuery();
                bag.Close();

                komut.CommandText = "SELECT AdSoyad,CepTel  FROM [db_servis].[dbo].[Musteri] where ID=" + musteri_bilg;
                komut.Connection = bag;
                komut.CommandType = CommandType.Text;
                SqlDataReader dr;
                bag.Open();
                dr = komut.ExecuteReader();
                while (dr.Read())
                {
                    MUSTERİ_AD = dr["AdSoyad"].ToString();
                    MUSTERI_TEL = dr["CepTel"].ToString();
                }
                bag.Close();


                XtraReport2 report = new XtraReport2();

                //DataRow dRowBaslik = report.Dataset1.da.NewBaslikRow();
                DataRow dRowBaslik = report.dataSet11.DataTable1.NewRow();
                dRowBaslik["ID"] = label6.Text;

                dRowBaslik["Musteri"] = MUSTERİ_AD;
                dRowBaslik["SeriNo"] = textEdit3.Text;
                dRowBaslik["BarkodNo"] = textEdit1.Text;
                dRowBaslik["UrunAdi"] = textEdit2.Text;
                dRowBaslik["Marka_Model"] = textEdit4.Text + "/" + textEdit5.Text;
                dRowBaslik["MusteriBeyani"] = memoEdit1.Text;
                dRowBaslik["ServisAciklama"] = memoEdit3.Text;
                dRowBaslik["GirisTarihi"] = dateEdit1.Text;
                dRowBaslik["TeslimTarihi"] = dateEdit2.Text;
                report.dataSet11.DataTable1.Rows.Add(dRowBaslik);
               // dRowBaslik["Musteri"] = dateEdit2.Text; //musteri
                dRowBaslik["Tel"] = MUSTERI_TEL;

                report.Name = "Servis - " + label6.Text;
                PdfExportOptions pdfOptions = report.ExportOptions.Pdf;
                report.ShowPreview();

                this.Dispose();

                //txtprnt1.Text = label6.Text;
                //txtprnt2.Text = textEdit1.Text;
                ////txtprnt3.Text = "";
                ////txtprnt4.Text = "";
                //txtprnt5.Text = textEdit3.Text;
                //txtprnt6.Text = textEdit4.Text + "/"+ textEdit5.Text;
                //txtprnt7.Text = memoEdit3.Text ;
                //txtprnt8.Text = dateEdit1.Text;

                //PrintDocument doc = new PrintDocument();
                //doc.PrintPage += this.Doc_PrintPage;
                //PrintDialog dlgSettings = new PrintDialog();
                //dlgSettings.Document = doc;
                //if (dlgSettings.ShowDialog() == DialogResult.OK)
                //{
                //    doc.Print();
                //}
            }
        }
    }
}