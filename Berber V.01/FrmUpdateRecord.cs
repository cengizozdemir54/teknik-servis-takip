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
    public partial class FrmUpdateRecord : DevExpress.XtraEditors.XtraForm
    {
        public FrmUpdateRecord()
        {
            InitializeComponent();
        }
        string Randevu_Id;
        private void FrmUpdateRecord_Load(object sender, EventArgs e)
        {
            Musteri_Listesi();
            Personel_Listesi();
            Fiyat_Listesi();
            Randevu_Id = FrmMainMenu.Update_Rec_Id;
            try
            {
                listele();
            }
            catch (Exception)
            { }
        }
        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
        private SqlCommand kmt = new SqlCommand();

        private void listele()
        {
           if (bag.State == ConnectionState.Closed)
            {
                bag.Open();
            }

            kmt.Connection = bag;
            kmt.CommandText = "SELECT *  FROM Randevu LEFT OUTER JOIN Musteri on Musteri .ID = Randevu.Musteri   Where Randevu.ID=" + Randevu_Id.ToString() + "";
            kmt.ExecuteNonQuery();

            SqlDataReader dr = kmt.ExecuteReader();
            if (dr.Read())
            {
                dateEdit1.Text = dr["Tarih"].ToString(); //tar
                textEdit1.Text = dr["Saat"].ToString(); //bas saat
                textEdit2.Text = dr["Saat2"].ToString(); //bit saat
                buttonEdit1.Properties.NullText = dr["AdSoyad"].ToString();
                buttonEdit1.Text  = dr["AdSoyad"].ToString();
                //checkedListBoxControl1.Text = dr[""].ToString(); // islem
                comboBoxEdit1.Text = dr["Personel"].ToString(); //personel
            }
            bag.Close();

        }
        private void Fiyat_Listesi()
        {
            SqlCommand komut = new SqlCommand();
            komut.CommandText = "SELECT Islem FROM Fiyat_Listesi";
            komut.Connection = bag;
            komut.CommandType = CommandType.Text;

            SqlDataReader dr;
            bag.Open();
            dr = komut.ExecuteReader();
            while (dr.Read())
            {
                checkedListBoxControl1.Items.Add(dr["Islem"]);
            }
            bag.Close();
        }
        private void Musteri_Listesi()
        {
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select AdSoyad,CepTel,ID From Musteri WHERE Bakiye =0", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Musteri");
            buttonEdit1.Properties.DataSource = dt.Tables[0];
            buttonEdit1.Properties.DisplayMember = "AdSoyad";
            buttonEdit1.Properties.ValueMember = "ID";
            adtr.Dispose();
            bag.Close();
        }
        private void Personel_Listesi()
        {
            SqlCommand komut = new SqlCommand();
            komut.CommandText = "SELECT AdSoyad FROM Personel";
            komut.Connection = bag;
            komut.CommandType = CommandType.Text;

            SqlDataReader dr;
            bag.Open();
            dr = komut.ExecuteReader();
            while (dr.Read())
            {
                comboBoxEdit1.Properties.Items.Add(dr["AdSoyad"]);
            }
            bag.Close();
            try
            {
                comboBoxEdit1.SelectedIndex = 0;
            }
            catch (Exception)
            { }

        }

        decimal Toplam_Fiyat;
        string Islem;
        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand komut2 = new SqlCommand();

            try
            {
                for (int i = 0; i < checkedListBoxControl1.Items.Count; i++)
                {
                    if (checkedListBoxControl1.GetItemChecked(i) == true)
                    {
                        komut2.CommandText = "SELECT Fiyat FROM Fiyat_Listesi WHERE Islem='" + checkedListBoxControl1.Items[i].ToString() + "'";
                        komut2.Connection = bag;
                        komut2.CommandType = CommandType.Text;
                        SqlDataReader dr;
                        bag.Open();
                        dr = komut2.ExecuteReader();
                        while (dr.Read())
                        {
                            Toplam_Fiyat += Convert.ToDecimal(dr["Fiyat"].ToString());
                        }
                        bag.Close();
                    }

                }


                for (int i = 0; i < checkedListBoxControl1.Items.Count; i++)
                {
                    if (checkedListBoxControl1.GetItemChecked(i) == true)
                    {
                        Islem = Islem + checkedListBoxControl1.Items[i].ToString() + " + ";
                    }

                }
            }
            catch (Exception)
            {
            }
            

            if (Islem == null || Islem == "")
            {
                bag.Open();
                string ekle = "UPDATE Randevu SET Tarih=@Tarih,Saat=@Saat,Saat2=@Saat2,Personel=@Personel,Ucret=@Ucret where ID=" + Randevu_Id + "";
                SqlCommand komut = new SqlCommand(ekle, bag);
                komut.Parameters.AddWithValue("@Tarih", Convert.ToDateTime(dateEdit1.EditValue.ToString()));
                komut.Parameters.AddWithValue("@Saat", textEdit1.Text);
                komut.Parameters.AddWithValue("@Saat2", textEdit2.Text);
             
                komut.Parameters.AddWithValue("@Personel", comboBoxEdit1.Text);
                komut.Parameters.AddWithValue("@Ucret", Convert.ToDouble(Toplam_Fiyat));
                komut.Parameters.AddWithValue("@Kayit_Tarihi", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                komut.ExecuteNonQuery();
                MessageBox.Show("Randevu Başarıyla Güncellendi.");
                this.Close();
            }
            else
            {
                Islem = Islem.Substring(0, Islem.Length - 2);


                bag.Open();
                string ekle = "UPDATE Randevu SET Tarih=@Tarih,Saat=@Saat,Saat2=@Saat2,Islem=@Islem,Personel=@Personel,Ucret=@Ucret where ID=" + Randevu_Id + "";
                SqlCommand komut = new SqlCommand(ekle, bag);
                komut.Parameters.AddWithValue("@Tarih", Convert.ToDateTime(dateEdit1.EditValue.ToString()));
                komut.Parameters.AddWithValue("@Saat", textEdit1.Text);
                komut.Parameters.AddWithValue("@Saat2", textEdit2.Text);
                komut.Parameters.AddWithValue("@Islem", Islem.ToString());
                komut.Parameters.AddWithValue("@Personel", comboBoxEdit1.Text);
                komut.Parameters.AddWithValue("@Ucret", Convert.ToDouble(Toplam_Fiyat));
                komut.Parameters.AddWithValue("@Kayit_Tarihi", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                komut.ExecuteNonQuery();
                MessageBox.Show("Randevu Başarıyla Güncellendi.");
                this.Close();
            }

        }

        private void textEdit1_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                DateTime tarihekle;
                tarihekle = Convert.ToDateTime(textEdit1.Text);
                textEdit2.EditValue = tarihekle.AddMinutes(30).ToShortTimeString();
            }
            catch (Exception)
            {
            }
        }
    }
    }
