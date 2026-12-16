namespace Berber_V._01
{
    partial class FrmHelp
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.txtYardimMesaj = new DevExpress.XtraEditors.MemoEdit();
            this.btnYardimMailGonder = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.txtYardimKonu = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.txtYardimIletisim = new DevExpress.XtraEditors.MemoEdit();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtYardimMesaj.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtYardimKonu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtYardimIletisim.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // groupControl1
            // 
            this.groupControl1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupControl1.Appearance.Options.UseFont = true;
            this.groupControl1.AppearanceCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupControl1.AppearanceCaption.Options.UseFont = true;
            this.groupControl1.AppearanceCaption.Options.UseTextOptions = true;
            this.groupControl1.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.groupControl1.Controls.Add(this.labelControl5);
            this.groupControl1.Controls.Add(this.txtYardimIletisim);
            this.groupControl1.Controls.Add(this.labelControl4);
            this.groupControl1.Controls.Add(this.txtYardimMesaj);
            this.groupControl1.Controls.Add(this.btnYardimMailGonder);
            this.groupControl1.Controls.Add(this.labelControl1);
            this.groupControl1.Controls.Add(this.labelControl3);
            this.groupControl1.Controls.Add(this.txtYardimKonu);
            this.groupControl1.Controls.Add(this.labelControl2);
            this.groupControl1.Location = new System.Drawing.Point(4, 22);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(588, 367);
            this.groupControl1.TabIndex = 8;
            this.groupControl1.Text = "Tüm Soru ve Görüşleriniz için Mail gönderiniz..";
            // 
            // txtYardimMesaj
            // 
            this.txtYardimMesaj.Location = new System.Drawing.Point(81, 74);
            this.txtYardimMesaj.Name = "txtYardimMesaj";
            this.txtYardimMesaj.Size = new System.Drawing.Size(478, 196);
            this.txtYardimMesaj.TabIndex = 1;
            // 
            // btnYardimMailGonder
            // 
            this.btnYardimMailGonder.Location = new System.Drawing.Point(453, 320);
            this.btnYardimMailGonder.Name = "btnYardimMailGonder";
            this.btnYardimMailGonder.Size = new System.Drawing.Size(106, 34);
            this.btnYardimMailGonder.TabIndex = 2;
            this.btnYardimMailGonder.Text = "Mail Gönder";
            this.btnYardimMailGonder.Click += new System.EventHandler(this.btnYardimMailGonder_Click);
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(229, 337);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(135, 13);
            this.labelControl1.TabIndex = 3;
            this.labelControl1.Text = "cengizozdemir@outlook.com";
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(40, 76);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(35, 13);
            this.labelControl3.TabIndex = 6;
            this.labelControl3.Text = "Mesaj :";
            // 
            // txtYardimKonu
            // 
            this.txtYardimKonu.Location = new System.Drawing.Point(81, 48);
            this.txtYardimKonu.Name = "txtYardimKonu";
            this.txtYardimKonu.Size = new System.Drawing.Size(478, 20);
            this.txtYardimKonu.TabIndex = 4;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(44, 51);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(31, 13);
            this.labelControl2.TabIndex = 5;
            this.labelControl2.Text = "Konu :";
            // 
            // labelControl4
            // 
            this.labelControl4.Location = new System.Drawing.Point(21, 283);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(45, 26);
            this.labelControl4.TabIndex = 7;
            this.labelControl4.Text = "İletişim \r\nBilgileriniz";
            // 
            // txtYardimIletisim
            // 
            this.txtYardimIletisim.Location = new System.Drawing.Point(81, 276);
            this.txtYardimIletisim.Name = "txtYardimIletisim";
            this.txtYardimIletisim.Size = new System.Drawing.Size(478, 38);
            this.txtYardimIletisim.TabIndex = 8;
            // 
            // labelControl5
            // 
            this.labelControl5.Location = new System.Drawing.Point(71, 289);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(4, 13);
            this.labelControl5.TabIndex = 9;
            this.labelControl5.Text = ":";
            // 
            // FrmHelp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(594, 406);
            this.Controls.Add(this.groupControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "FrmHelp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yardım";
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            this.groupControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtYardimMesaj.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtYardimKonu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtYardimIletisim.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraEditors.MemoEdit txtYardimMesaj;
        private DevExpress.XtraEditors.SimpleButton btnYardimMailGonder;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit txtYardimKonu;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.MemoEdit txtYardimIletisim;
        private DevExpress.XtraEditors.LabelControl labelControl4;
    }
}