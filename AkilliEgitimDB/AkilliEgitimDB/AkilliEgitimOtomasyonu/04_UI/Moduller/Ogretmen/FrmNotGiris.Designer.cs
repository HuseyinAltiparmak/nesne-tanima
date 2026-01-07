namespace AkilliEgitimOtomasyonu._04_UI.Moduller.Ogretmen
{
    partial class FrmNotGiris
    {
        private System.ComponentModel.IContainer components = null;

        // --- BİLEŞENLER ---
        private DevExpress.XtraEditors.PanelControl pnlAna;
        private DevExpress.XtraEditors.LabelControl lblBaslik;

        private DevExpress.XtraEditors.LookUpEdit lkpOgrenci;
        private DevExpress.XtraEditors.LookUpEdit lkpDers;

        private DevExpress.XtraEditors.TextEdit txtSinav1;
        private DevExpress.XtraEditors.TextEdit txtSinav2;

        private DevExpress.XtraEditors.LabelControl lblOrtalamaBaslik;
        private DevExpress.XtraEditors.LabelControl lblOrtalamaDeger;

        private DevExpress.XtraEditors.SimpleButton btnKaydet;

        private DevExpress.XtraEditors.LabelControl lblOgrenci;
        private DevExpress.XtraEditors.LabelControl lblDers;
        private DevExpress.XtraEditors.LabelControl lblSinav1;
        private DevExpress.XtraEditors.LabelControl lblSinav2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlAna = new DevExpress.XtraEditors.PanelControl();
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();

            this.lblOgrenci = new DevExpress.XtraEditors.LabelControl();
            this.lkpOgrenci = new DevExpress.XtraEditors.LookUpEdit();

            this.lblDers = new DevExpress.XtraEditors.LabelControl();
            this.lkpDers = new DevExpress.XtraEditors.LookUpEdit();

            this.lblSinav1 = new DevExpress.XtraEditors.LabelControl();
            this.txtSinav1 = new DevExpress.XtraEditors.TextEdit();

            this.lblSinav2 = new DevExpress.XtraEditors.LabelControl();
            this.txtSinav2 = new DevExpress.XtraEditors.TextEdit();

            this.lblOrtalamaBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblOrtalamaDeger = new DevExpress.XtraEditors.LabelControl();

            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();

            ((System.ComponentModel.ISupportInitialize)(this.pnlAna)).BeginInit();
            this.pnlAna.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpOgrenci.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpDers.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSinav1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSinav2.Properties)).BeginInit();
            this.SuspendLayout();

            // 
            // PNL ANA (KART)
            // 
            this.pnlAna.Appearance.BackColor = System.Drawing.Color.White;
            this.pnlAna.Appearance.Options.UseBackColor = true;
            this.pnlAna.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlAna.Controls.Add(this.lblOrtalamaDeger);
            this.pnlAna.Controls.Add(this.lblOrtalamaBaslik);
            this.pnlAna.Controls.Add(this.btnKaydet);
            this.pnlAna.Controls.Add(this.txtSinav2);
            this.pnlAna.Controls.Add(this.lblSinav2);
            this.pnlAna.Controls.Add(this.txtSinav1);
            this.pnlAna.Controls.Add(this.lblSinav1);
            this.pnlAna.Controls.Add(this.lkpDers);
            this.pnlAna.Controls.Add(this.lblDers);
            this.pnlAna.Controls.Add(this.lkpOgrenci);
            this.pnlAna.Controls.Add(this.lblOgrenci);
            this.pnlAna.Controls.Add(this.lblBaslik);
            this.pnlAna.Location = new System.Drawing.Point(50, 50);
            this.pnlAna.Name = "pnlAna";
            this.pnlAna.Size = new System.Drawing.Size(400, 550);
            this.pnlAna.TabIndex = 0;

            // Başlık
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.Appearance.Options.UseForeColor = true;
            this.lblBaslik.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Padding = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.lblBaslik.Size = new System.Drawing.Size(400, 70);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "NOT GİRİŞİ";

            // Öğrenci
            this.lblOgrenci.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOgrenci.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblOgrenci.Location = new System.Drawing.Point(30, 90);
            this.lblOgrenci.Text = "Öğrenci Seçiniz";

            this.lkpOgrenci.Location = new System.Drawing.Point(30, 115);
            this.lkpOgrenci.Name = "lkpOgrenci";
            this.lkpOgrenci.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lkpOgrenci.Properties.AutoHeight = false;
            this.lkpOgrenci.Properties.NullText = "Listeden Seçin...";
            this.lkpOgrenci.Properties.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo));
            this.lkpOgrenci.Size = new System.Drawing.Size(340, 35);

            // Ders
            this.lblDers.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDers.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblDers.Location = new System.Drawing.Point(30, 165);
            this.lblDers.Text = "Ders Seçiniz";

            this.lkpDers.Location = new System.Drawing.Point(30, 190);
            this.lkpDers.Name = "lkpDers";
            this.lkpDers.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lkpDers.Properties.AutoHeight = false;
            this.lkpDers.Properties.NullText = "Listeden Seçin...";
            this.lkpDers.Properties.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo));
            this.lkpDers.Size = new System.Drawing.Size(340, 35);

            // Sınav 1
            this.lblSinav1.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSinav1.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblSinav1.Location = new System.Drawing.Point(30, 245);
            this.lblSinav1.Text = "1. Sınav Puanı";

            this.txtSinav1.Location = new System.Drawing.Point(30, 270);
            this.txtSinav1.Name = "txtSinav1";
            this.txtSinav1.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.txtSinav1.Properties.AutoHeight = false;
            this.txtSinav1.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            this.txtSinav1.Properties.MaskSettings.Set("mask", "d");
            this.txtSinav1.Size = new System.Drawing.Size(150, 40);
            this.txtSinav1.EditValueChanged += new System.EventHandler(this.Puan_Changed); // Ortalama hesapla

            // Sınav 2
            this.lblSinav2.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSinav2.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblSinav2.Location = new System.Drawing.Point(220, 245);
            this.lblSinav2.Text = "2. Sınav Puanı";

            this.txtSinav2.Location = new System.Drawing.Point(220, 270);
            this.txtSinav2.Name = "txtSinav2";
            this.txtSinav2.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.txtSinav2.Properties.AutoHeight = false;
            this.txtSinav2.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            this.txtSinav2.Properties.MaskSettings.Set("mask", "d");
            this.txtSinav2.Size = new System.Drawing.Size(150, 40);
            this.txtSinav2.EditValueChanged += new System.EventHandler(this.Puan_Changed);

            // Ortalama Başlık
            this.lblOrtalamaBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblOrtalamaBaslik.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblOrtalamaBaslik.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblOrtalamaBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblOrtalamaBaslik.Location = new System.Drawing.Point(30, 330);
            this.lblOrtalamaBaslik.Name = "lblOrtalamaBaslik";
            this.lblOrtalamaBaslik.Size = new System.Drawing.Size(340, 20);
            this.lblOrtalamaBaslik.Text = "Hesaplanan Ortalama";

            // Ortalama Değer
            this.lblOrtalamaDeger.Appearance.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblOrtalamaDeger.Appearance.ForeColor = System.Drawing.Color.FromArgb(41, 128, 185); // Mavi
            this.lblOrtalamaDeger.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblOrtalamaDeger.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblOrtalamaDeger.Location = new System.Drawing.Point(30, 355);
            this.lblOrtalamaDeger.Name = "lblOrtalamaDeger";
            this.lblOrtalamaDeger.Size = new System.Drawing.Size(340, 70);
            this.lblOrtalamaDeger.Text = "0";

            // Kaydet
            this.btnKaydet.Appearance.BackColor = System.Drawing.Color.FromArgb(46, 204, 113); // Yeşil
            this.btnKaydet.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Appearance.Options.UseBackColor = true;
            this.btnKaydet.Appearance.Options.UseFont = true;
            this.btnKaydet.Appearance.Options.UseForeColor = true;
            this.btnKaydet.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.Location = new System.Drawing.Point(30, 450);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(340, 50);
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            // 
            // FrmNotGiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 650);
            this.Controls.Add(this.pnlAna);
            this.Name = "FrmNotGiris";
            this.Text = "Not Giriş Sistemi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FrmNotGiris_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlAna)).EndInit();
            this.pnlAna.ResumeLayout(false);
            this.pnlAna.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpOgrenci.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpDers.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSinav1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSinav2.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}