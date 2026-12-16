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
    public partial class FrmAddRecord : DevExpress.XtraEditors.XtraForm
    {
        public FrmAddRecord()
        {
            InitializeComponent();
        }
        FrmUsers f_Users = null;
        FrmAddUsers f_addUsers = null;
        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
        private SqlCommand kmt = new SqlCommand();
        private SqlDataAdapter adtr = new SqlDataAdapter();
        private DataSet dtst = new DataSet();
        private void FrmAddRecord_Load(object sender, EventArgs e)
        {
            dateEdit2.Text = DateTime.Today.ToShortDateString();
            dateEdit3.Text = DateTime.Today.ToShortDateString();
            comboBoxEdit1.SelectedIndex = 0;
            //Fiyat_Listesi();
            Musteri_Listesi();
            Durum_Listesi();
            
        }

        private void buttonEdit1_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
           
        }


        string Islem;
        decimal Toplam_Fiyat;
        private void button1_Click(object sender, EventArgs e)
        {
            if (buttonEdit1.Text == "")
            {
                MessageBox.Show ("Lütfen müşteri seçimi yapınız..");
            }
            else
            {

            

            SqlCommand komut2 = new SqlCommand();




          
               
              


                    bag.Open();
                    string ekle = "insert into Servis(Musteri,SeriNo,BarkodNo,UrunAdi,Marka,Model,MusteriBeyani,Aksesuar,ServisAciklama,GirisTarihi,TeslimTarihi,GarantiBitisTarihi,Odendi,Tutar,Durum,Tarih) values (@Musteri, @SeriNo, @BarkodNo, @UrunAdi, @Marka, @Model, @MusteriBeyani, @Aksesuar, @ServisAciklama, @GirisTarihi, @TeslimTarihi, @GarantiBitisTarihi, @Odendi, @Tutar, @Durum, @Tarih)";
                    SqlCommand komut = new SqlCommand(ekle, bag);

                    komut.Parameters.AddWithValue("@Musteri", Convert.ToInt16(labelControl1.Text));
                    komut.Parameters.AddWithValue("@SeriNo", textEdit3.Text);
                    komut.Parameters.AddWithValue("@BarkodNo", textEdit1.Text);
                    komut.Parameters.AddWithValue("@UrunAdi", textEdit2.Text);
                    komut.Parameters.AddWithValue("@Marka", textEdit4.Text);
                    komut.Parameters.AddWithValue("@Model", textEdit5.Text);
                    komut.Parameters.AddWithValue("@MusteriBeyani", memoEdit1.Text);
                    komut.Parameters.AddWithValue("@Aksesuar", memoEdit2.Text);
                    komut.Parameters.AddWithValue("@ServisAciklama", memoEdit3.Text);

                    komut.Parameters.AddWithValue("@GirisTarihi", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                    komut.Parameters.AddWithValue("@TeslimTarihi", Convert.ToDateTime (dateEdit2.Text));
                    komut.Parameters.AddWithValue("@GarantiBitisTarihi", Convert.ToDateTime(dateEdit3.Text));

                    komut.Parameters.AddWithValue("@Odendi", false);
                    komut.Parameters.AddWithValue("@Tutar", textEdit6.Text);
                    komut.Parameters.AddWithValue("@Durum", "1");
                    komut.Parameters.AddWithValue("@Tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Randevu Başarıyla Eklendi.");
                    this.Close();
                
            
            }

        }
   
        private void Musteri_Listesi()
        {
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select AdSoyad,CepTel,ID From Musteri WHERE Bakiye =0", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Musteri");
            buttonEdit1.Properties.DataSource = dt.Tables[0];
            buttonEdit1.Properties.DisplayMember = "AdSoyad";
            buttonEdit1.Properties.ValueMember  = "ID";
            adtr.Dispose();
            bag.Close();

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
                comboBoxEdit1.Properties .Items.Add(dr["Tanim"]);
            }
            bag.Close();
            try
            {
                comboBoxEdit1.SelectedIndex = 0;
            }
            catch (Exception)
            {            }
            
        }

        private void textEdit1_EditValueChanged(object sender, EventArgs e)
        {}

        private void btn_MusteriList_Click(object sender, EventArgs e)
        {
            f_Users = new FrmUsers();
            f_Users.ShowDialog();
            buttonEdit1.Text = FrmUsers.Musteri_AdSoyad;
            labelControl1.Text = FrmUsers.Musteri_Id;
        }

        private void buttonEdit1_SelectedIndexChanged(object sender, EventArgs e)
        {}

        private void buttonEdit1_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                labelControl1.Text = buttonEdit1.EditValue.ToString();
            }
            catch (Exception)
            {}
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            f_addUsers = new FrmAddUsers();
            f_addUsers.ShowDialog();
            Musteri_Listesi();
        }

        private void checkedListBoxControl1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (buttonEdit1.Text == "")
                {
                    MessageBox.Show("Lütfen müşteri seçimi yapınız..");
                }
                else
                {



                    SqlCommand komut2 = new SqlCommand();


                    bag.Open();
                    string ekle = "insert into Servis(Musteri,SeriNo,BarkodNo,UrunAdi,Marka,Model,MusteriBeyani,Aksesuar,ServisAciklama,GirisTarihi,TeslimTarihi,GarantiBitisTarihi,Odendi,Tutar,Durum,Tarih) values (@Musteri, @SeriNo, @BarkodNo, @UrunAdi, @Marka, @Model, @MusteriBeyani, @Aksesuar, @ServisAciklama, @GirisTarihi, @TeslimTarihi, @GarantiBitisTarihi, @Odendi, @Tutar, @Durum, @Tarih)";
                    SqlCommand komut = new SqlCommand(ekle, bag);

                    komut.Parameters.AddWithValue("@Musteri", Convert.ToInt16(labelControl1.Text));
                    komut.Parameters.AddWithValue("@SeriNo", textEdit3.Text);
                    komut.Parameters.AddWithValue("@BarkodNo", textEdit1.Text);
                    komut.Parameters.AddWithValue("@UrunAdi", textEdit2.Text);
                    komut.Parameters.AddWithValue("@Marka", textEdit4.Text);
                    komut.Parameters.AddWithValue("@Model", textEdit5.Text);
                    komut.Parameters.AddWithValue("@MusteriBeyani", memoEdit1.Text);
                    komut.Parameters.AddWithValue("@Aksesuar", memoEdit2.Text);
                    komut.Parameters.AddWithValue("@ServisAciklama", memoEdit3.Text);

                    komut.Parameters.AddWithValue("@GirisTarihi", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                    komut.Parameters.AddWithValue("@TeslimTarihi", Convert.ToDateTime(dateEdit2.Text));
                    komut.Parameters.AddWithValue("@GarantiBitisTarihi", Convert.ToDateTime(dateEdit3.Text));

                    komut.Parameters.AddWithValue("@Odendi", false);
                    komut.Parameters.AddWithValue("@Tutar", textEdit6.Text);
                    komut.Parameters.AddWithValue("@Durum", "1");
                    komut.Parameters.AddWithValue("@Tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Randevu Başarıyla Eklendi.");
                    this.Close();
                }
            }
        }
    }
}