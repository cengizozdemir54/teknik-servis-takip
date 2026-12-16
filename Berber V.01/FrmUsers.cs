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
    public partial class FrmUsers : DevExpress.XtraEditors.XtraForm
    {
        public FrmUsers()
        {
            InitializeComponent();
        }
        public static string Musteri_Id;
        public static string Musteri_AdSoyad;
        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
        private SqlCommand kmt = new SqlCommand();
        private SqlDataAdapter adtr = new SqlDataAdapter();
        private DataSet dtst = new DataSet();
        private Boolean durum = false;
        private void listele()
        {
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select MU.ID,MU.AdSoyad ,MU.CepTel ,MU.Email ,MU.CepTel2 ,MU.Açıklama ,MU.Resim ,(SELECT SUM(Tutar) FROM Cari_Hareketleri WHERE Cari_Hareketleri.Musteri_Id =MU.ID)as Tutar From Musteri MU where MU.Bakiye =0", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Musteri");
            gridControl1.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void FrmUsers_Load(object sender, EventArgs e)
        {
            listele();
        }

        private void repositoryItemButtonEdit1_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            Musteri_Id = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn1).ToString ();
            Musteri_AdSoyad = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn2).ToString();
            this.Close();
        }
        FrmAddUsers f_AddUsers = null;
       
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            f_AddUsers = new FrmAddUsers();
            f_AddUsers.ShowDialog();
            listele();
        }
        FrmCustomer f_Customer = null;
        private void cariHareketleriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCustomer.Cari_Id_H = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn1).ToString();
            f_Customer = new FrmCustomer();
            f_Customer.ShowDialog();
           
        }


        public static string m_ID, m_AdSoyad, m_CepTel, m_Email, m_CepTel2, m_Açıklama,m_guncelle;

        FrmCustomerPicture  f_CustPict = null;
        private void simpleButton6_Click(object sender, EventArgs e)
        {
            FrmCustomerPicture.picture_musteri_id = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn1).ToString();
            f_CustPict = new FrmCustomerPicture();
            f_CustPict.ShowDialog();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            DialogResult cikis = new DialogResult();
            cikis = MessageBox.Show("Müşteriyi silmek istediğinizden emin misiniz?", "Uyarı", MessageBoxButtons.YesNo);
            if (cikis == DialogResult.Yes)
            {
                bag.Open();
                string ekle = "UPDATE Musteri SET Bakiye=@Bakiye where ID=" + gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn1).ToString() + "";
                kmt = new SqlCommand(ekle, bag);
                kmt.Parameters.AddWithValue("@Bakiye", 1);
                kmt.ExecuteNonQuery();
                bag.Close();
            }
            MessageBox.Show("İşlem Başarıyla Gerçekleşti..");
            listele();
        }

        FrmPayment f_Payment = null;
        private void simpleButton5_Click(object sender, EventArgs e)
        {
            f_Payment = new FrmPayment ();
            f_Payment.ShowDialog();
            listele();
        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {
            m_ID = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn1).ToString();
            m_AdSoyad = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn2).ToString();
            m_CepTel = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn3).ToString();
            m_Email = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn4).ToString();
            m_CepTel2 = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn5).ToString();
            m_Açıklama = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn7).ToString();
            m_guncelle = "1";

            f_AddUsers = new FrmAddUsers();
            f_AddUsers.ShowDialog();
            listele();
            m_guncelle = "0";
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            FrmCustomer.Cari_Id_H = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn1).ToString();
            FrmCustomer.Cari_AdSoyad_H = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn2).ToString() + " İşlem geçmişi";
            f_Customer = new FrmCustomer();
            f_Customer.ShowDialog();
           
        }

        private void bilgileriGüncelleToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }
    }
}