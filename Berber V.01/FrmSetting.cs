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
    public partial class FrmSetting : DevExpress.XtraEditors.XtraForm
    {


        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
        private SqlCommand kmt = new SqlCommand();
        public FrmSetting()
        {
            InitializeComponent();
        }
        private void Personel_Listesi()
        {
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("SELECT *  FROM Personel", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Personel");
            gridControl3.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void Urun_Listesi()
        {
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("SELECT *  FROM Urunler", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Urunler");
            gridControl2.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }

        private void Gider_Listesi()
        {
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("SELECT *  FROM Giderler", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Giderler");
            gridControl4.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void Fiyat_Listesi()
        {
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("SELECT *  FROM Fiyat_Listesi", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Fiyat_Listesi");
            gridControl1.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void FrmSetting_Load(object sender, EventArgs e)
        {
            //Fiyat_Listesi();
            //Urun_Listesi();
            //Personel_Listesi();
            //Gider_Listesi();
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {
            try
            {
                label1.Text = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn1).ToString();
                memoEdit1.Text = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn2).ToString();
                txtTutar.Text = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn3).ToString();
            }
            catch (Exception)
            { }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            DialogResult cikis = new DialogResult();
            cikis = MessageBox.Show("Fiyat güncellemesi yapmak istediğinizden emin misiniz?", "Uyarı", MessageBoxButtons.YesNo);
            if (cikis == DialogResult.Yes)
            {
                if (txtTutar.Text != "")
                {
                    if (Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")) != 0 && memoEdit1.Text !="")
                    {
                        bag.Open();
                        string ekle = "UPDATE Fiyat_Listesi SET Islem=@Islem,Fiyat=@Fiyat where ID=" + label1.Text + "";
                        kmt = new SqlCommand(ekle, bag);
                        kmt.Parameters.AddWithValue("@Islem", memoEdit1.Text);
                        kmt.Parameters.AddWithValue("@Fiyat", Convert.ToDecimal(txtTutar.Text.Replace("₺", "").Replace("TL", "")));
                        kmt.ExecuteNonQuery();
                        bag.Close();
                        MessageBox.Show("İşlem Başarıyla Gerçekleşti..");
                    }
                    else
                    {
                        MessageBox.Show("Lütfen işlem ve tutar bilgisi giriniz..");
                    }


                }
                else
                {
                    MessageBox.Show("Lütfen Tutar bilgisi giriniz..");
                }

            }

            Fiyat_Listesi();
        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {
            groupControl1.Visible = false;
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            groupControl1.Visible = true;
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            if (txtTutar2.Text != "")
            {
                if (Convert.ToDecimal(txtTutar2.Text.Replace("₺", "").Replace("TL", "")) != 0 && memoEdit2.Text != "")
                {
                    bag.Open();
                    string ekle = "INSERT INTO Fiyat_Listesi (Islem,Fiyat) VALUES (@Islem,@Fiyat)";
                    kmt = new SqlCommand(ekle, bag);
                    kmt.Parameters.AddWithValue("@Islem", memoEdit2.Text);
                    kmt.Parameters.AddWithValue("@Fiyat", Convert.ToDecimal(txtTutar2.Text.Replace("₺", "").Replace("TL", "")));
                    kmt.ExecuteNonQuery();
                    bag.Close();
                    groupControl1.Visible = false;
                    MessageBox.Show("İşlem Başarıyla Gerçekleşti..");
                    Fiyat_Listesi();

                }
                else
                {
                    MessageBox.Show("Lütfen işlem ve tutar bilgisi giriniz..");
                }
            }
            else
            {
                MessageBox.Show("Lütfen Tutar bilgisi giriniz..");
            }
        }

        private void gridControl2_Click(object sender, EventArgs e)
        {
            try
            {
                label4.Text = gridView2.GetRowCellValue(gridView2.FocusedRowHandle, gridColumn4).ToString();
                UrunText.Text = gridView2.GetRowCellValue(gridView2.FocusedRowHandle, gridColumn5).ToString();
                UrunFiyat .Text = gridView2.GetRowCellValue(gridView2.FocusedRowHandle, gridColumn6).ToString();
                UrunAciklama .Text = gridView2.GetRowCellValue(gridView2.FocusedRowHandle, gridColumn7).ToString();
            }
            catch (Exception)
            { }
        }

        private void simpleButton6_Click(object sender, EventArgs e)
        {
            DialogResult cikis = new DialogResult();
            cikis = MessageBox.Show("Ürün güncellemesi yapmak istediğinizden emin misiniz?", "Uyarı", MessageBoxButtons.YesNo);
            if (cikis == DialogResult.Yes)
            {
                if (UrunFiyat .Text != "")
                {
                    if (Convert.ToDecimal(UrunFiyat .Text.Replace("₺", "").Replace("TL", "")) != 0 && UrunText.Text != "")
                    {
                        bag.Open();
                        string ekle = "UPDATE Urunler SET Urun=@Urun,Fiyat=@Fiyat,Aciklama=@Aciklama where ID=" + label4.Text + "";
                        kmt = new SqlCommand(ekle, bag);
                        kmt.Parameters.AddWithValue("@Urun", UrunText.Text);
                        kmt.Parameters.AddWithValue("@Fiyat", Convert.ToDecimal(UrunFiyat.Text.Replace("₺", "").Replace("TL", "")));
                        kmt.Parameters.AddWithValue("@Aciklama", UrunAciklama.Text);
                        kmt.ExecuteNonQuery();
                        bag.Close();
                        MessageBox.Show("İşlem Başarıyla Gerçekleşti..");
                        Urun_Listesi();
                    }
                    else
                    {
                        MessageBox.Show("Lütfen ürün adı ve tutar bilgisi giriniz..");
                    }


                }
                else
                {
                    MessageBox.Show("Lütfen Tutar bilgisi giriniz..");
                }

            }

         
        }

        private void simpleButton7_Click(object sender, EventArgs e)
        {
            groupControl2.Visible = false;
        }

        private void simpleButton5_Click(object sender, EventArgs e)
        {
            groupControl2.Visible = true;
        }

        private void simpleButton8_Click(object sender, EventArgs e)
        {
            if (UrunFiyat2.Text != "")
            {
                if (Convert.ToDecimal(UrunFiyat2 .Text.Replace("₺", "").Replace("TL", "")) != 0 && UrunText2.Text != "")
                {
                    bag.Open();
                    string ekle = "INSERT INTO Urunler (Urun,Fiyat,Aciklama) VALUES (@Urun,@Fiyat,@Aciklama)";
                    kmt = new SqlCommand(ekle, bag);
                    kmt.Parameters.AddWithValue("@Urun", UrunText2.Text);
                    kmt.Parameters.AddWithValue("@Fiyat", Convert.ToDecimal(UrunFiyat2.Text.Replace("₺", "").Replace("TL", "")));
                    kmt.Parameters.AddWithValue("@Aciklama", UrunAciklama2.Text);
                    kmt.ExecuteNonQuery();
                    bag.Close();
                    groupControl2.Visible = false;
                    MessageBox.Show("İşlem Başarıyla Gerçekleşti..");
                    Urun_Listesi();

                }
                else
                {
                    MessageBox.Show("Lütfen ürün adı ve tutar bilgisi giriniz..");
                }
            }
            else
            {
                MessageBox.Show("Lütfen Tutar bilgisi giriniz..");
            }
        }

        private void gridControl3_Click(object sender, EventArgs e)
        {
            try
            {
                label8.Text = gridView3.GetRowCellValue(gridView3.FocusedRowHandle, gridColumn8).ToString();
                Personel_AdSoyad .Text = gridView3.GetRowCellValue(gridView3.FocusedRowHandle, gridColumn9).ToString();
                Personel_CepTel .Text = gridView3.GetRowCellValue(gridView3.FocusedRowHandle, gridColumn10).ToString();
            }
            catch (Exception)
            { }
        }

        private void simpleButton11_Click(object sender, EventArgs e)
        {
            groupControl3.Visible = false;
        }

        private void simpleButton10_Click(object sender, EventArgs e)
        {
            groupControl3.Visible = true ;
        }

        private void simpleButton9_Click(object sender, EventArgs e)
        {

            DialogResult cikis = new DialogResult();
            cikis = MessageBox.Show("Personel güncellemesi yapmak istediğinizden emin misiniz?", "Uyarı", MessageBoxButtons.YesNo);
            if (cikis == DialogResult.Yes)
            {
                 if (Personel_AdSoyad.Text !="" && Personel_CepTel.Text != "")
                    {
                        bag.Open();
                        string ekle = "UPDATE Personel SET AdSoyad=@AdSoyad,CepTel=@CepTel  where ID=" + label8.Text + "";
                        kmt = new SqlCommand(ekle, bag);
                        kmt.Parameters.AddWithValue("@AdSoyad", Personel_AdSoyad.Text);
                        kmt.Parameters.AddWithValue("@CepTel", Personel_CepTel .Text);
                        kmt.ExecuteNonQuery();
                        bag.Close();
                        MessageBox.Show("İşlem Başarıyla Gerçekleşti..");
                        Personel_Listesi();
                    }
                    else
                    {
                        MessageBox.Show("Lütfen personel adı ve cep tel bilgisi giriniz..");
                    }
            }
        }

        private void simpleButton12_Click(object sender, EventArgs e)
        {
            if (Personel_AdSoyad2.Text != "" && Personel_CepTel2.Text != "")
            {
                bag.Open();
                string ekle = "INSERT INTO Personel (AdSoyad,CepTel) VALUES (@AdSoyad,@CepTel)";
                kmt = new SqlCommand(ekle, bag);
                kmt.Parameters.AddWithValue("@AdSoyad", Personel_AdSoyad2 .Text);
                kmt.Parameters.AddWithValue("@CepTel", Personel_CepTel2 .Text);
                kmt.ExecuteNonQuery();
                bag.Close();
                groupControl3.Visible = false;
                MessageBox.Show("İşlem Başarıyla Gerçekleşti..");
                Personel_Listesi ();

            }
            else
            {
                MessageBox.Show("Lütfen personel adı ve cep tel bilgisi giriniz..");
            }
        }

        private void simpleButton15_Click(object sender, EventArgs e)
        {
            DialogResult cikis = new DialogResult();
            cikis = MessageBox.Show("Gider güncellemesi yapmak istediğinizden emin misiniz?", "Uyarı", MessageBoxButtons.YesNo);
            if (cikis == DialogResult.Yes)
            {
                if (GiderFiyat.Text != "")
                {
                        bag.Open();
                        string ekle = "UPDATE Giderler SET Gider=@Gider,Fiyat=@Fiyat,Aciklama=@Aciklama where ID=" + label14.Text + "";
                        kmt = new SqlCommand(ekle, bag);
                        kmt.Parameters.AddWithValue("@Gider", GiderText.Text);
                        kmt.Parameters.AddWithValue("@Fiyat", Convert.ToDecimal(GiderFiyat.Text.Replace("₺", "").Replace("TL", "")));
                        kmt.Parameters.AddWithValue("@Aciklama", GiderAciklama.Text);
                        kmt.ExecuteNonQuery();
                        bag.Close();
                        MessageBox.Show("İşlem Başarıyla Gerçekleşti..");
                    Gider_Listesi();
                }
                else
                {
                    MessageBox.Show("Lütfen Tutar bilgisi giriniz..");
                }

            }
        }

        private void simpleButton16_Click(object sender, EventArgs e)
        {
            groupControl4.Visible = true;
        }

        private void simpleButton13_Click(object sender, EventArgs e)
        {
            groupControl4.Visible = false;
        }

        private void simpleButton14_Click(object sender, EventArgs e)
        {
            if (GiderFiyat2.Text != "")
            {
                
                    bag.Open();
                    string ekle = "INSERT INTO Giderler (Gider,Fiyat,Aciklama) VALUES (@Gider,@Fiyat,@Aciklama)";
                    kmt = new SqlCommand(ekle, bag);
                    kmt.Parameters.AddWithValue("@Gider", GiderText2.Text);
                    kmt.Parameters.AddWithValue("@Fiyat", Convert.ToDecimal(GiderFiyat2.Text.Replace("₺", "").Replace("TL", "")));
                    kmt.Parameters.AddWithValue("@Aciklama", GiderAciklama2.Text);
                    kmt.ExecuteNonQuery();
                    bag.Close();
                    groupControl4.Visible = false;
                    MessageBox.Show("İşlem Başarıyla Gerçekleşti..");
                    Gider_Listesi();
            }
            else
            {
                MessageBox.Show("Lütfen Tutar bilgisi giriniz..");
            }
        }

        private void gridControl4_Click(object sender, EventArgs e)
        {
            try
            {
                label14.Text = gridView4.GetRowCellValue(gridView4.FocusedRowHandle, gridColumn11).ToString();
                GiderText.Text = gridView4.GetRowCellValue(gridView4.FocusedRowHandle, gridColumn12).ToString();
                GiderFiyat.Text = gridView4.GetRowCellValue(gridView4.FocusedRowHandle, gridColumn13).ToString();
                GiderAciklama.Text = gridView4.GetRowCellValue(gridView4.FocusedRowHandle, gridColumn14).ToString();
            }
            catch (Exception)
            { }
        }

        private void groupControl5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void simpleButton17_Click(object sender, EventArgs e)
        {
            bag.Open();
            string ekle = "UPDATE Ayarlar SET Punto_Table=@Punto_Table,Punto_Menu=@Punto_Menu where ID=" + FrmLogin.Kullanıcı_ID.ToString () + "";
            kmt = new SqlCommand(ekle, bag);
            kmt.Parameters.AddWithValue("@Punto_Table", numericUpDown1.Value );
            kmt.Parameters.AddWithValue("@Punto_Menu", numericUpDown2.Value);
            kmt.ExecuteNonQuery();
            bag.Close();
            MessageBox.Show("İşlem Başarıyla Gerçekleşti..");
        }
    }
}