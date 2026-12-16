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
    public partial class FrmSafe : DevExpress.XtraEditors.XtraForm
    {
        public FrmSafe()
        {
            InitializeComponent();
        }
        SqlConnection bag = new SqlConnection(@"Data Source=" + FrmMainMenu.Baglanti.ini_servername + ";Initial Catalog=" + FrmMainMenu.Baglanti.ini_databasename + "; User Id=" + FrmMainMenu.Baglanti.ini_username + "; password=" + FrmMainMenu.Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
        private SqlCommand kmt = new SqlCommand();
        private void listele()
        {
            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("SELECT KA.Tarih_Saat  as Tarih, MU.AdSoyad as Musteri,UR.Urun as Urun,KA.Tutar ,KA.Aciklama ,KA.Durum,KA.Odenecek_Tutar FROM [Kasa_Hareketleri] KA  LEFT OUTER JOIN Randevu RA ON RA.ID =KA.Randevu_Id   LEFT OUTER JOIN Musteri MU ON MU.ID =KA.Musteri_Id LEFT OUTER JOIN Urunler UR ON UR.ID =KA.Urun_Id WHERE KA.Tarih_Saat between '" + dateEdit1.Text + "' AND '" + dateEdit2.Text + "' ORDER BY  KA.Tarih_Saat DESC", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Kasa_Hareketleri");
            gridControl1.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
        }
        private void btnListele_Click(object sender, EventArgs e)
        {
            listele();
        }

        private void FrmSafe_Load(object sender, EventArgs e)
        {
            dateEdit1.Text = DateTime.Now.ToString("yyyy-MM-dd");
            dateEdit2.Text = DateTime.Now.AddDays (1).ToString("yyyy-MM-dd");
        }

        private void btnexcel_Click(object sender, EventArgs e)
        {
            saveFileDialog1.FileName = "Kasa Hareketleri (" + DateTime.Now.Day + "." + DateTime.Now.Month + "." + DateTime.Now.Year + ")";
            saveFileDialog1.Filter = "XLS Dosyaları (*.xls)|*.xls";
            saveFileDialog1.InitialDirectory = "c:";

      
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {

                DevExpress.XtraPrinting.XlsExportOptions _Options = new DevExpress.XtraPrinting.XlsExportOptions();

                _Options.SheetName = "Kasa Hareketleri (" + DateTime.Now.Day + "." + DateTime.Now.Month + "." + DateTime.Now.Year + ").xls";

                gridView1.ExportToXls(saveFileDialog1.FileName, _Options);

                if (MessageBox.Show("Aktarılan dosyayı şimdi görmek ister misiniz?", "Excel dosyası", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    //Kaydedilen Excel Dosyasını açar.

                    System.Diagnostics.Process.Start(saveFileDialog1.FileName);
                }

            }
        }
        private void btnpdf_Click(object sender, EventArgs e)
        {
            saveFileDialog1.FileName = "Kasa Hareketleri (" + DateTime.Now.Day + "." + DateTime.Now.Month + "." + DateTime.Now.Year + ")";
            saveFileDialog1.Filter = "XLS Dosyaları (*.pdf)|*.pdf";
            saveFileDialog1.InitialDirectory = "c:";


            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {

                DevExpress.XtraPrinting.XlsExportOptions _Options = new DevExpress.XtraPrinting.XlsExportOptions();
                gridView1.ExportToPdf (saveFileDialog1.FileName);

                if (MessageBox.Show("Aktarılan dosyayı şimdi görmek ister misiniz?", "Excel dosyası", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(saveFileDialog1.FileName);
                }

            }
        }
    }
}