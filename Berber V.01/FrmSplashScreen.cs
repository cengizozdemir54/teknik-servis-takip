using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraSplashScreen;
using System.Runtime.InteropServices;

namespace Berber_V._01
{
    public partial class FrmSplashScreen : SplashScreen
    {
        public FrmSplashScreen()
        {
            InitializeComponent();
        }

        #region Overrides

        public override void ProcessCommand(Enum cmd, object arg)
        {
            base.ProcessCommand(cmd, arg);
        }

        #endregion

        public enum SplashScreenCommand
        {
        }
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
        private void FrmSplashScreen_Load(object sender, EventArgs e)
        {
            labelControl3.Text  = IniReaderGENEL1.Read("Sirket", "Sirket Name");
    }
    }
}