namespace AkilliEgitimOtomasyonu._04_UI
{
    partial class FrmGiris
    {
        private System.ComponentModel.IContainer components = null;

        // BİLEŞENLER
        private DevExpress.XtraEditors.PanelControl panelSol;
        private DevExpress.XtraEditors.PanelControl panelSag;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAltBaslik;
        private DevExpress.XtraEditors.LabelControl lblHosgeldiniz;
        private DevExpress.XtraEditors.TextEdit txtTC;
        private DevExpress.XtraEditors.TextEdit txtSifre;
        private DevExpress.XtraEditors.SimpleButton btnGiris;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
        private DevExpress.XtraEditors.CheckEdit chkBeniHatirla;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelSol = new DevExpress.XtraEditors.PanelControl();
            this.lblAltBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
            this.panelSag = new DevExpress.XtraEditors.PanelControl();
            this.btnKapat = new DevExpress.XtraEditors.SimpleButton();
            this.chkBeniHatirla = new DevExpress.XtraEditors.CheckEdit();
            this.btnGiris = new DevExpress.XtraEditors.SimpleButton();
            this.txtSifre = new DevExpress.XtraEditors.TextEdit();
            this.txtTC = new DevExpress.XtraEditors.TextEdit();
            this.lblHosgeldiniz = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.panelSol)).BeginInit();
            this.panelSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelSag)).BeginInit();
            this.panelSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkBeniHatirla.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTC.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSol
            // 
            this.panelSol.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.panelSol.Appearance.Options.UseBackColor = true;
            this.panelSol.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelSol.Controls.Add(this.lblAltBaslik);
            this.panelSol.Controls.Add(this.lblBaslik);
            this.panelSol.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSol.Location = new System.Drawing.Point(0, 0);
            this.panelSol.Margin = new System.Windows.Forms.Padding(4);
            this.panelSol.Name = "panelSol";
            this.panelSol.Size = new System.Drawing.Size(350, 554);
            this.panelSol.TabIndex = 0;
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAltBaslik.Appearance.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblAltBaslik.Appearance.Options.UseFont = true;
            this.lblAltBaslik.Appearance.Options.UseForeColor = true;
            this.lblAltBaslik.Appearance.Options.UseTextOptions = true;
            this.lblAltBaslik.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblAltBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblAltBaslik.Location = new System.Drawing.Point(4, 198);
            this.lblAltBaslik.Margin = new System.Windows.Forms.Padding(4);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(327, 49);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Yapay Zeka Destekli\nÖğrenci Yönetim Sistemi";
            // 
            // lblBaslik
            // 
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.Appearance.Options.UseForeColor = true;
            this.lblBaslik.Appearance.Options.UseTextOptions = true;
            this.lblBaslik.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblBaslik.Location = new System.Drawing.Point(41, 144);
            this.lblBaslik.Margin = new System.Windows.Forms.Padding(4);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(257, 46);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "AKILLI EĞİTİM";
            // 
            // panelSag
            // 
            this.panelSag.Appearance.BackColor = System.Drawing.Color.White;
            this.panelSag.Appearance.Options.UseBackColor = true;
            this.panelSag.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelSag.Controls.Add(this.btnKapat);
            this.panelSag.Controls.Add(this.chkBeniHatirla);
            this.panelSag.Controls.Add(this.btnGiris);
            this.panelSag.Controls.Add(this.txtSifre);
            this.panelSag.Controls.Add(this.txtTC);
            this.panelSag.Controls.Add(this.lblHosgeldiniz);
            this.panelSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSag.Location = new System.Drawing.Point(350, 0);
            this.panelSag.Margin = new System.Windows.Forms.Padding(4);
            this.panelSag.Name = "panelSag";
            this.panelSag.Size = new System.Drawing.Size(467, 554);
            this.panelSag.TabIndex = 1;
            // 
            // btnKapat
            // 
            this.btnKapat.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnKapat.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.btnKapat.Appearance.Options.UseFont = true;
            this.btnKapat.Appearance.Options.UseForeColor = true;
            this.btnKapat.Location = new System.Drawing.Point(420, 6);
            this.btnKapat.Margin = new System.Windows.Forms.Padding(4);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            this.btnKapat.Size = new System.Drawing.Size(41, 43);
            this.btnKapat.TabIndex = 5;
            this.btnKapat.Text = "X";
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // chkBeniHatirla
            // 
            this.chkBeniHatirla.Location = new System.Drawing.Point(47, 338);
            this.chkBeniHatirla.Margin = new System.Windows.Forms.Padding(4);
            this.chkBeniHatirla.Name = "chkBeniHatirla";
            this.chkBeniHatirla.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkBeniHatirla.Properties.Appearance.Options.UseFont = true;
            this.chkBeniHatirla.Properties.Caption = "Beni Hatırla";
            this.chkBeniHatirla.Size = new System.Drawing.Size(175, 27);
            this.chkBeniHatirla.TabIndex = 3;
            // 
            // btnGiris
            // 
            this.btnGiris.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnGiris.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnGiris.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnGiris.Appearance.Options.UseBackColor = true;
            this.btnGiris.Appearance.Options.UseFont = true;
            this.btnGiris.Appearance.Options.UseForeColor = true;
            this.btnGiris.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGiris.Location = new System.Drawing.Point(47, 394);
            this.btnGiris.Margin = new System.Windows.Forms.Padding(4);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(373, 55);
            this.btnGiris.TabIndex = 4;
            this.btnGiris.Text = "GİRİŞ YAP";
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            // 
            // txtSifre
            // 
            this.txtSifre.Location = new System.Drawing.Point(47, 271);
            this.txtSifre.Margin = new System.Windows.Forms.Padding(4);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSifre.Properties.Appearance.Options.UseFont = true;
            this.txtSifre.Properties.AutoHeight = false;
            this.txtSifre.Properties.NullValuePrompt = "Şifre";
            this.txtSifre.Properties.UseSystemPasswordChar = true;
            this.txtSifre.Size = new System.Drawing.Size(373, 49);
            this.txtSifre.TabIndex = 2;
            // 
            // txtTC
            // 
            this.txtTC.Location = new System.Drawing.Point(47, 197);
            this.txtTC.Margin = new System.Windows.Forms.Padding(4);
            this.txtTC.Name = "txtTC";
            this.txtTC.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtTC.Properties.Appearance.Options.UseFont = true;
            this.txtTC.Properties.AutoHeight = false;
            this.txtTC.Properties.NullValuePrompt = "TC Kimlik Numarası";
            this.txtTC.Size = new System.Drawing.Size(373, 49);
            this.txtTC.TabIndex = 1;
            // 
            // lblHosgeldiniz
            // 
            this.lblHosgeldiniz.Appearance.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldiniz.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblHosgeldiniz.Appearance.Options.UseFont = true;
            this.lblHosgeldiniz.Appearance.Options.UseForeColor = true;
            this.lblHosgeldiniz.Location = new System.Drawing.Point(47, 98);
            this.lblHosgeldiniz.Margin = new System.Windows.Forms.Padding(4);
            this.lblHosgeldiniz.Name = "lblHosgeldiniz";
            this.lblHosgeldiniz.Size = new System.Drawing.Size(187, 50);
            this.lblHosgeldiniz.TabIndex = 0;
            this.lblHosgeldiniz.Text = "Giriş Yapın";
            // 
            // FrmGiris
            // 
            this.Appearance.BackColor = System.Drawing.Color.White;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(817, 554);
            this.Controls.Add(this.panelSag);
            this.Controls.Add(this.panelSol);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giriş Ekranı";
            ((System.ComponentModel.ISupportInitialize)(this.panelSol)).EndInit();
            this.panelSol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelSag)).EndInit();
            this.panelSag.ResumeLayout(false);
            this.panelSag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkBeniHatirla.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTC.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}