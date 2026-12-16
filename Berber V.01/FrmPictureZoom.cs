using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.IO;

namespace Berber_V._01
{
    public partial class FrmPictureZoom : DevExpress.XtraEditors.XtraForm
    {
        public FrmPictureZoom()
        {
            InitializeComponent();
        }

        private void FrmPictureZoom_Load(object sender, EventArgs e)
        {
            byte[] MyData = (byte[])(FrmMainMenu.resimbyte);
            Image img = Image.FromStream(new MemoryStream(MyData));
            pictureEdit1.Image = img;
            BackgroundImage = img;
        }
    }
}