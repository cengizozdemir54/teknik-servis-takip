using DevExpress.Xpf.Core;
using DevExpress.XtraExport;
using DevExpress.XtraGrid;
using DevExpress.XtraSplashScreen;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;


namespace Berber_V._01
{
    public partial class FrmMainMenu : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public FrmUsers f_Users;
        public FrmMainMenu f_Main;
        FrmAddRecord f_Recordadd = null;
        FrmRecordCloseSave  f_RecordSave = null;
        FrmSafe f_Safe = null;
        FrmReport f_Reports = null;
        FrmSetting f_Setting = null;
        FrmInfo f_Info = null;
        FrmHelp f_Help = null;
        FrmPictureZoom f_Picture = null;
        FrmUpdateRecord f_UpdateRec = null;

        public static class IniReaderGENEL1
        {
            [DllImport("kernel32")]
            private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);
            public static string Read(string section, string key)
            {
                StringBuilder sb = new StringBuilder(255);
                GetPrivateProfileString(section, key, string.Empty, sb, 255, "C:\\ServisDb\\ini_setting.ini");
                return sb.ToString();
            }
        }
        public static class Baglanti
        {
            public static string ini_servername = IniReaderGENEL1.Read("Server", "Server Name");
            public static string ini_username = IniReaderGENEL1.Read("User", "User Name");
            public static string ini_password = IniReaderGENEL1.Read("Password", "Password");
            public static string ini_databasename = IniReaderGENEL1.Read("Database", "Database Name");
        }
        public FrmMainMenu()
        {
            InitializeComponent();
            f_Users = new FrmUsers();
        }

        SqlConnection bag = new SqlConnection(@"Data Source=" + Baglanti.ini_servername + ";Initial Catalog=" + Baglanti.ini_databasename + "; User Id=" + Baglanti.ini_username + "; password=" + Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");

        public SqlCommand  kmt = new SqlCommand();
        public SqlDataAdapter adtr = new SqlDataAdapter();
        public DataSet dtst = new DataSet();
        public Boolean durum = false;



        private void listele()
        {
            DateTime date1, date2;
            date1 = Convert.ToDateTime(dateEdit1.EditValue);
            date2 = Convert.ToDateTime(dateEdit2.EditValue);

            //date2.EditValue = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");

            bag.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("SELECT [Servis].ID,MU.AdSoyad ,Tarih,UrunAdi ,	SeriNo,Tutar,DR.Tanim AS Durum   FROM Servis LEFT OUTER JOIN dbo.Durum DR ON DR.ID =Servis.Durum LEFT OUTER JOIN Musteri MU ON MU.ID = SERVİS.Musteri where Durum<>8 and Tarih between '" + date1.ToString("yyyy-MM-dd") + "' and  '" + date2.ToString("yyyy-MM-dd") + "' ORDER BY Tarih ", bag);
            DataSet dt = new DataSet();
            adtr.Fill(dt, "Servis");
            gridControl1.DataSource = dt.Tables[0];
            adtr.Dispose();
            bag.Close();
           // KayitDurum2();
            //KayitDurum();
            //KayitDurum3();
        }
        
        private void timer1_Tick(object sender, EventArgs e)
        {
            barStaticItem2.Caption = DateTime.Now.ToString();
        }
        int punto_table;
        private void FrmMainMenu_Load(object sender, EventArgs e)
        {
            if (System.IO.File.Exists("C:\\ServisDb\\ServisMain.XML") == true)
            {
                gridView1.RestoreLayoutFromXml ("C:\\ServisDb\\ServisMain.XML");
            }

            bag = new SqlConnection(@"Data Source=" + Baglanti.ini_servername + ";Initial Catalog=" + Baglanti.ini_databasename + "; User Id=" + Baglanti.ini_username + "; password=" + Baglanti.ini_password + ";Connect Timeout=10000; pooling='True'; Max Pool Size=10000");
            if (bag.State == ConnectionState.Closed)
            {
                bag.Open();
            }
            kmt.Connection = bag;
            kmt.CommandText = "SELECT Punto_Table  FROM Ayarlar Where ID='" + FrmLogin.Kullanıcı_ID  + "'";
            kmt.ExecuteNonQuery();
            SqlDataReader dr = kmt.ExecuteReader();
            if (dr.Read())
            {
                punto_table = Convert.ToInt16 ( dr["Punto_Table"].ToString ());
            }
            bag.Close();


            barStaticItem1.Caption = IniReaderGENEL1.Read("Sirket", "Sirket Call");
            //dateEdit11.Text = DateTime.Now.ToString("yyyy-MM-dd");
            //dateEdit22.Text = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            //repositoryItemDateEdit3.ParseEditValue = DateTime.Now.ToString("yyyy-MM-dd");

            dateEdit1.EditValue = DateTime.Now.ToString("yyyy-MM-dd"); 
            dateEdit2.EditValue = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");

            //gridView1.Columns["Tarih"].AppearanceHeader .Font = new Font("Tahoma", 20, FontStyle.Bold);

            //gridColumn1.AppearanceHeader.Font = new Font("Tahoma", punto_table, FontStyle.Bold);
            //gridColumn2.AppearanceHeader.Font = new Font("Tahoma", punto_table, FontStyle.Bold);
            //gridColumn3.AppearanceHeader.Font = new Font("Tahoma", punto_table, FontStyle.Bold);
            //gridColumn4.AppearanceHeader.Font = new Font("Tahoma", punto_table, FontStyle.Bold);
            //gridColumn5.AppearanceHeader.Font = new Font("Tahoma", punto_table, FontStyle.Bold);
            //gridColumn6.AppearanceHeader.Font = new Font("Tahoma", punto_table, FontStyle.Bold);
            //gridColumn7.AppearanceHeader.Font = new Font("Tahoma", punto_table, FontStyle.Bold);
            //gridColumn8.AppearanceHeader.Font = new Font("Tahoma", punto_table, FontStyle.Bold);
            //gridColumn9.AppearanceHeader.Font = new Font("Tahoma", punto_table, FontStyle.Bold);
            //gridColumn10.AppearanceHeader.Font = new Font("Tahoma", punto_table, FontStyle.Bold);
            //gridColumn11.AppearanceHeader.Font = new Font("Tahoma", punto_table, FontStyle.Bold);
            //gridColumn12.AppearanceHeader.Font = new Font("Tahoma", punto_table, FontStyle.Bold);
            //gridColumn13.AppearanceHeader.Font = new Font("Tahoma", punto_table, FontStyle.Bold);
            //gridColumn14.AppearanceHeader.Font = new Font("Tahoma", punto_table, FontStyle.Bold);

            //gridColumn1.AppearanceCell .Font = new Font("Tahoma", punto_table);
            //gridColumn2.AppearanceCell.Font = new Font("Tahoma", punto_table);
            //gridColumn3.AppearanceCell.Font = new Font("Tahoma", punto_table);
            //gridColumn4.AppearanceCell.Font = new Font("Tahoma", punto_table);
            //gridColumn5.AppearanceCell.Font = new Font("Tahoma", punto_table);
            //gridColumn6.AppearanceCell.Font = new Font("Tahoma", punto_table);
            //gridColumn7.AppearanceCell.Font = new Font("Tahoma", punto_table);
            //gridColumn8.AppearanceCell.Font = new Font("Tahoma", punto_table);
            //gridColumn9.AppearanceCell.Font = new Font("Tahoma", punto_table);
            //gridColumn10.AppearanceCell.Font = new Font("Tahoma", punto_table);
            //gridColumn11.AppearanceCell.Font = new Font("Tahoma", punto_table);
            //gridColumn12.AppearanceCell.Font = new Font("Tahoma", punto_table);
            //gridColumn13.AppearanceCell.Font = new Font("Tahoma", punto_table);
            //gridColumn14.AppearanceCell.Font = new Font("Tahoma", punto_table);

        }
        private void btn_Musteri_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            f_Users.ShowDialog();
        }
        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            f_Recordadd = new FrmAddRecord();
            f_Recordadd.ShowDialog();
            try
            {
                listele();
            }
            catch (Exception)
            {            }
        }
        public void KayitDurum()
        {
            StyleFormatCondition condition1 = new DevExpress.XtraGrid.StyleFormatCondition();
            condition1.Appearance.BackColor = Color.LightCoral;
            condition1.Appearance.Options.UseBackColor = true;
            condition1.Condition = FormatConditionEnum.Expression;
            condition1.Expression = "[Tarih] < #" + DateTime.Now.ToString("d", CultureInfo.InvariantCulture) + "#";
            gridView1.FormatConditions.Add(condition1);
        }
        public void KayitDurum3()
        {
            StyleFormatCondition condition1 = new DevExpress.XtraGrid.StyleFormatCondition();
            condition1.Appearance.BackColor = Color.Transparent   ;
            condition1.Appearance.Options.UseBackColor = true;
            condition1.Condition = FormatConditionEnum.Expression;
            condition1.Expression = "[Tarih] > #" + DateTime.Now.ToString("d", CultureInfo.InvariantCulture) + "#";
            gridView1.FormatConditions.Add(condition1);
        }
        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                listele();
            }
            catch (Exception)
            {}

        }
        public static string RecordId, AdSoyad, Islem, Tutar,MusteriId;

        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            f_Reports = new FrmReport();
            f_Reports.ShowDialog();
        }

      

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            f_Setting  = new FrmSetting ();
            f_Setting.ShowDialog();
        }

        private void barButtonItem9_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
           
        }


        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //f_Safe = new FrmSafe  ();
            //f_Safe.ShowDialog();
            MessageBox.Show("Servis Plus Version: 2.0 ile gelen bir modüldür. Lütfen bizimle iletişime geçin");
        }


        public static object  resimbyte;
        private void gridControl1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                RecordId = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn1).ToString();
                //AdSoyad = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn4).ToString();

                f_RecordSave = new FrmRecordCloseSave();
                f_RecordSave.ShowDialog();
                try
                {
                    listele();
                }
                catch (Exception)
                { }
                //resimbyte = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn11);
                //f_Picture  = new FrmPictureZoom ();
                //f_Picture.ShowDialog();



                //byte[] MyData = (byte[])(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn11));
                //Image img = Image.FromStream(new MemoryStream(MyData));
                ////pictureEdit1.Image = img;
                //BackgroundImage = img;
            }
            catch (Exception)
            {
            }
        }

      

        public static string Rapor_Liste_Number;
        private void btn_Rapor1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Rapor_Liste_Number = "0";
            f_Reports = new FrmReport();
            f_Reports.ShowDialog();
        }

        private void barButtonItem14_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
           
        }

        private void btn_filtre3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            dateEdit1.EditValue  = DateTime.Now.ToString("yyyy-MM-dd");
            dateEdit2.EditValue = DateTime.Now.AddDays(3).ToString("yyyy-MM-dd");
            listele();
        }

        private void btn_filtre7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            dateEdit1.EditValue  = DateTime.Now.ToString("yyyy-MM-dd");
            dateEdit2.EditValue  = DateTime.Now.AddDays(7).ToString("yyyy-MM-dd");
            listele();
        }


        private void btn_filtre30_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            dateEdit1.EditValue  = DateTime.Now.ToString("yyyy-MM-dd");
            dateEdit2.EditValue  = DateTime.Now.AddDays(30).ToString("yyyy-MM-dd");
            listele();
        }

        private void btn_TarihFiltre_Click(object sender, EventArgs e)
        {
            //listele();
        }

        private void barButtonItem15_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
          
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            f_Info = new FrmInfo();
            f_Info.ShowDialog();
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            f_Help = new FrmHelp();
            f_Help.ShowDialog();
        }

        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Application.Exit();
        }

       

        private void repositoryItemPictureEdit1_DoubleClick(object sender, EventArgs e)
        {}
        private void repositoryItemPictureEdit1_Enter(object sender, EventArgs e)
        {

        }
        private void repositoryItemPictureEdit1_Click(object sender, EventArgs e)
        {
           
        }
        private void repositoryItemPictureEdit1_MouseEnter(object sender, EventArgs e)
        { }

        private void repositoryItemButtonEdit1_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            RecordId = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn1).ToString();
            AdSoyad = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn4).ToString();
            Islem = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn5).ToString();
            Tutar = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn8).ToString();
            //MusteriId = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn12).ToString();
            f_RecordSave = new FrmRecordCloseSave();
            f_RecordSave.ShowDialog();
            try
            {
                listele();
            }
            catch (Exception)
            { }
        }
        public static string Update_Rec_Id;
        private void repositoryItemButtonEdit2_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            Update_Rec_Id = gridView1.GetRowCellValue(gridView1.FocusedRowHandle,gridColumn1).ToString ();
            f_UpdateRec  = new FrmUpdateRecord ();
            f_UpdateRec.ShowDialog();
            try
            {
                listele();
            }
            catch (Exception)
            { }
        }

        private void barButtonItem16_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            listele();
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {
            //RecordId = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn1).ToString();
            ////AdSoyad = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn4).ToString();

            //f_RecordSave = new FrmRecordCloseSave();
            //f_RecordSave.ShowDialog();
            //try
            //{
            //    listele();
            //}
            //catch (Exception)
            //{ }
        }

        private void gridView1_MouseUp(object sender, MouseEventArgs e)
        {
            //if (e.Button == System.Windows.Forms.MouseButtons.Middle)
            //{

            //    if (radialMenu1 == null) return;
            //    Point pt = this.Location;
            //    pt.Offset(this.Width / 2, this.Height / 2);
            //    radialMenu1.ShowPopup(pt);

            //}
        }

        private void gridControl1_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F2))
            {
                int xx, yy;
                xx = Screen.GetBounds(new Point(0, 0)).Width;
                yy = Screen.GetBounds(new Point(0, 0)).Height ;

                radialMenu1.ShowPopup(new Point (xx/2,yy/2));
            }
            if ((e.KeyCode == Keys.Enter))
            {
                RecordId = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn1).ToString();
                AdSoyad = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn4).ToString();
                Islem = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn5).ToString();
                Tutar = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn8).ToString();
                //MusteriId = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridColumn12).ToString();
                f_RecordSave = new FrmRecordCloseSave();
                f_RecordSave.ShowDialog();
                try
                {
                    listele();
                }
                catch (Exception)
                { }
            }
        }

        private void barButtonItem17_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            gridView1.SaveLayoutToXml("C:\\ServisDb\\ServisMain.XML");
        }

        private void barButtonItem12_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Rapor_Liste_Number = "1";
            f_Reports = new FrmReport();
            f_Reports.ShowDialog();
        }
        private void barButtonItem13_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Rapor_Liste_Number = "2";
            f_Reports = new FrmReport();
            f_Reports.ShowDialog();
        }
        private void barButtonItem8_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Rapor_Liste_Number = "3";
            f_Reports = new FrmReport();
            f_Reports.ShowDialog();
        }
        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Rapor_Liste_Number = "4";
            f_Reports = new FrmReport();
            f_Reports.ShowDialog();
        }

    }
}