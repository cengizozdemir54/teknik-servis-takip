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
    public partial class FrmReport : DevExpress.XtraEditors.XtraForm
    {
        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
        private SqlCommand kmt = new SqlCommand();
        public FrmReport()
        {
            InitializeComponent();
        }
        private void Randevu_Listesi()
        {
            panelControl1.Visible = true ;
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("SELECT Servis.ID, Musteri.AdSoyad,[SeriNo],[BarkodNo],[UrunAdi],[Marka],[Model],[MusteriBeyani],[Aksesuar],[ServisAciklama],[GirisTarihi],[TeslimTarihi],[GarantiBitisTarihi],[Odendi],[Tutar],[Durum],[Tarih]  FROM[db_servis].[dbo].[Servis] LEFT OUTER JOIN Musteri ON Musteri.ID = [Servis].Musteri where Tarih between '" + dateEdit1.Text + "' and  '" + dateEdit2.Text + "' ", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Servis");
            gridControl1.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void Iptal_Randevu_Listesi()
        {
            //panelControl1.Visible = true ;
            //bag.Open();
            //SqlDataAdapter adtr = new SqlDataAdapter("Select Tarih,Saat,Saat2,Musteri.AdSoyad as Musteri,Musteri.Resim as Resim,Islem,Personel,KH.Tutar ,KH.Odenecek_Tutar  FROM Randevu  LEFT OUTER JOIN Musteri ON Musteri.ID = Randevu.Musteri LEFT OUTER JOIN Kasa_Hareketleri KH ON KH.Randevu_Id = Randevu.ID where Randevu.Durum = '2' and Tarih between '" + dateEdit1.Text + "' and  '" + dateEdit2.Text + "' ORDER BY Randevu.Tarih, Randevu.Saat2", bag);
            //DataSet dt = new DataSet();
            //adtr.Fill(dt, "Randevu");
            //gridControl2.DataSource = dt.Tables[0];
            //adtr.Dispose();
            //bag.Close();
        }
        private void Personel_Islem_Listesi()
        {
                        
            //bag.Open();
            //SqlDataAdapter adtr = new SqlDataAdapter("Select Tarih,Saat,Saat2,Musteri.AdSoyad as Musteri,Musteri.Resim as Resim,Islem,PR.AdSoyad as Personel,KH.Tutar ,KH.Odenecek_Tutar  FROM Randevu  LEFT OUTER JOIN Musteri ON Musteri.ID = Randevu.Musteri LEFT OUTER JOIN Kasa_Hareketleri KH ON KH.Randevu_Id = Randevu.ID LEFT OUTER JOIN Personel PR ON PR.AdSoyad = Randevu.Personel where Randevu.Durum = '0' and Tarih between '" + dateEdit1.Text + "' and  '" + dateEdit2.Text + "' and pr.AdSoyad ='"+ comboBoxEdit1.Text  + "' ORDER BY Randevu.Tarih, Randevu.Saat2", bag);
            //DataSet dt = new DataSet();
            //adtr.Fill(dt, "Randevu");
            //gridControl3.DataSource = dt.Tables[0];
            //adtr.Dispose();
            //bag.Close();
        }
        private void Ziyaret_Etmeyen_Musteri_Listesi()
        {
            //panelControl1.Visible = false;
            //bag.Open();
            //SqlDataAdapter adtr = new SqlDataAdapter("Select AdSoyad,CepTel,Resim,(SELECT MAX(Tarih ) FROM Randevu where RANDEVU.Musteri = Musteri.ID) SonZiyaret FROM Musteri WHERE (SELECT MAX(Tarih ) FROM Randevu where RANDEVU.Musteri = Musteri.ID)<=DATEADD(DAY,-30,GETDATE()) OR (SELECT MAX(Tarih ) FROM Randevu where RANDEVU.Musteri = Musteri.ID) IS NULL", bag);
            //DataSet dt = new DataSet();
            //adtr.Fill(dt, "Musteri");
            //gridControl4.DataSource = dt.Tables[0];
            //adtr.Dispose();
            //bag.Close();
        }
        private void En_Cok_Ziyaret_Eden_Musteri_Listesi()
        {
            //panelControl1.Visible = false;
            //bag.Open();
            //SqlDataAdapter adtr = new SqlDataAdapter("Select AdSoyad,CepTel,Resim,(SELECT Count(Tarih) FROM Randevu where RANDEVU.Musteri = Musteri.ID) RandevuSayisi,(SELECT Sum(Tutar) FROM Kasa_Hareketleri  where Kasa_Hareketleri.Musteri_Id = Musteri.ID) KasaToplam FROM Musteri ORDER BY RandevuSayisi DESC", bag);
            //DataSet dt = new DataSet();
            //adtr.Fill(dt, "Musteri");
            //gridControl5.DataSource = dt.Tables[0];
            //adtr.Dispose();
            //bag.Close();
        }
        private void FrmReport_Load(object sender, EventArgs e)
        {
            dateEdit1.Text = DateTime.Now.ToString("yyyy-MM-dd");
            dateEdit2.Text = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");

            if (FrmMainMenu.Rapor_Liste_Number == "0")
            {
                panelControl1.Visible = true;
                xtraTabControl1.SelectedTabPageIndex = 0;
                xtraTabPage2.PageVisible = false;
                xtraTabPage3.PageVisible = false;
                xtraTabPage4.PageVisible = false;
                xtraTabPage5.PageVisible = false;
            }
            else if (FrmMainMenu.Rapor_Liste_Number == "1")
            {
                panelControl1.Visible = true;
                xtraTabControl1.SelectedTabPageIndex = 1;
                xtraTabPage1.PageVisible = false;
                xtraTabPage3.PageVisible = false;
                xtraTabPage4.PageVisible = false;
                xtraTabPage5.PageVisible = false;
            }
            else if (FrmMainMenu.Rapor_Liste_Number == "2")
            {
                panelControl1.Visible = true;
                xtraTabControl1.SelectedTabPageIndex = 2;
                xtraTabPage1.PageVisible = false;
                xtraTabPage2.PageVisible = false;
                xtraTabPage4.PageVisible = false;
                xtraTabPage5.PageVisible = false;

                //SqlCommand komut = new SqlCommand();
                //komut.CommandText = "SELECT AdSoyad FROM Personel";
                //komut.Connection = bag;
                //komut.CommandType = CommandType.Text;

                //SqlDataReader dr;
                //bag.Open();
                //dr = komut.ExecuteReader();
                //while (dr.Read())
                //{
                //    comboBoxEdit1.Properties.Items.Add(dr["AdSoyad"]);
                //}
                //bag.Close();
                //try
                //{ comboBoxEdit1.SelectedIndex = 0; }
                //catch (Exception)
                //{ }
            }
            else if (FrmMainMenu.Rapor_Liste_Number == "3")
            {
                panelControl1.Visible = false;
                xtraTabControl1.SelectedTabPageIndex = 3;
                xtraTabPage1.PageVisible = false;
                xtraTabPage2.PageVisible = false;
                xtraTabPage3.PageVisible = false;
                xtraTabPage5.PageVisible = false;
            }
            else if (FrmMainMenu.Rapor_Liste_Number == "4")
            {
                panelControl1.Visible = false;
                xtraTabControl1.SelectedTabPageIndex = 4;
                xtraTabPage1.PageVisible = false;
                xtraTabPage2.PageVisible = false;
                xtraTabPage3.PageVisible = false;
                xtraTabPage4.PageVisible = false;
            }
        }

        private void btnexcel_Click(object sender, EventArgs e)
        {
            saveFileDialog1.FileName = "Report (" + DateTime.Now.Day + "." + DateTime.Now.Month + "." + DateTime.Now.Year + ")";
            saveFileDialog1.Filter = "XLS Dosyaları (*.xls)|*.xls";
            saveFileDialog1.InitialDirectory = "c:";


            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {

                DevExpress.XtraPrinting.XlsExportOptions _Options = new DevExpress.XtraPrinting.XlsExportOptions();

                _Options.SheetName = "Kasa Hareketleri (" + DateTime.Now.Day + "." + DateTime.Now.Month + "." + DateTime.Now.Year + ").xls";

                if (xtraTabControl1.SelectedTabPageIndex == 0) gridView1.ExportToXls(saveFileDialog1.FileName, _Options);
                else if (xtraTabControl1.SelectedTabPageIndex == 1) gridView2.ExportToXls(saveFileDialog1.FileName, _Options);
                else if (xtraTabControl1.SelectedTabPageIndex == 2) gridView3.ExportToXls(saveFileDialog1.FileName, _Options);
                else if (xtraTabControl1.SelectedTabPageIndex == 3) gridView4.ExportToXls(saveFileDialog1.FileName, _Options);
                else if (xtraTabControl1.SelectedTabPageIndex == 4) gridView5.ExportToXls(saveFileDialog1.FileName, _Options);



                if (MessageBox.Show("Aktarılan dosyayı şimdi görmek ister misiniz?", "Excel dosyası", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    //Kaydedilen Excel Dosyasını açar.

                    System.Diagnostics.Process.Start(saveFileDialog1.FileName);
                }

            }
        }
        private void btnpdf_Click(object sender, EventArgs e)
        {
            saveFileDialog1.FileName = "Report (" + DateTime.Now.Day + "." + DateTime.Now.Month + "." + DateTime.Now.Year + ")";
            saveFileDialog1.Filter = "XLS Dosyaları (*.pdf)|*.pdf";
            saveFileDialog1.InitialDirectory = "c:";


            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {

                DevExpress.XtraPrinting.XlsExportOptions _Options = new DevExpress.XtraPrinting.XlsExportOptions();

                if (xtraTabControl1.SelectedTabPageIndex == 0) gridView1.ExportToPdf(saveFileDialog1.FileName);
                else if (xtraTabControl1.SelectedTabPageIndex == 1) gridView2.ExportToPdf(saveFileDialog1.FileName);
                else if (xtraTabControl1.SelectedTabPageIndex == 2) gridView3.ExportToPdf(saveFileDialog1.FileName);
                else if (xtraTabControl1.SelectedTabPageIndex == 3) gridView4.ExportToPdf(saveFileDialog1.FileName);
                else if (xtraTabControl1.SelectedTabPageIndex == 4) gridView5.ExportToPdf(saveFileDialog1.FileName);



                if (MessageBox.Show("Aktarılan dosyayı şimdi görmek ister misiniz?", "Excel dosyası", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(saveFileDialog1.FileName);
                }

            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            splashScreenManager1.ShowWaitForm();
            if (xtraTabControl1.SelectedTabPageIndex == 0) Randevu_Listesi();
            else if (xtraTabControl1.SelectedTabPageIndex == 1) Iptal_Randevu_Listesi();
            else if (xtraTabControl1.SelectedTabPageIndex == 2) Personel_Islem_Listesi();
            else if (xtraTabControl1.SelectedTabPageIndex == 3) Ziyaret_Etmeyen_Musteri_Listesi();
            else if (xtraTabControl1.SelectedTabPageIndex == 4) En_Cok_Ziyaret_Eden_Musteri_Listesi();
            splashScreenManager1.CloseWaitForm();
        }

        private void gridControl1_DoubleClick(object sender, EventArgs e)
        {

        }

        FrmRecordCloseSave f_RecordSave = null;
        private void gridControl1_Click(object sender, EventArgs e)
        {
            FrmMainMenu.RecordId  = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn1).ToString();
            //AdSoyad = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn4).ToString();

            f_RecordSave = new FrmRecordCloseSave();
            f_RecordSave.ShowDialog();
            try
            {
                //listele();
            }
            catch (Exception)
            { }
        }
    }
}