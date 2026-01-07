namespace AkilliEgitimOtomasyonu._04_UI.Moduller.Ogretmen
{
    partial class FrmMateryalYukle
    {
        private System.ComponentModel.IContainer components = null;

        // --- BİLEŞENLER ---
        private DevExpress.XtraEditors.PanelControl pnlAna;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblDers;
        private DevExpress.XtraEditors.LookUpEdit lkpDersler;
        private DevExpress.XtraEditors.LabelControl lblDosya;
        private DevExpress.XtraEditors.ButtonEdit txtDosyaYolu;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.LabelControl lblBilgi;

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
            this.lblDers = new DevExpress.XtraEditors.LabelControl();
            this.lkpDersler = new DevExpress.XtraEditors.LookUpEdit();
            this.lblDosya = new DevExpress.XtraEditors.LabelControl();
            this.txtDosyaYolu = new DevExpress.XtraEditors.ButtonEdit();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.lblBilgi = new DevExpress.XtraEditors.LabelControl();

            ((System.ComponentModel.ISupportInitialize)(this.pnlAna)).BeginInit();
            this.pnlAna.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpDersler.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDosyaYolu.Properties)).BeginInit();
            this.SuspendLayout();

            // 
            // PNL ANA (KART)
            // 
            this.pnlAna.Appearance.BackColor = System.Drawing.Color.White;
            this.pnlAna.Appearance.Options.UseBackColor = true;
            this.pnlAna.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlAna.Controls.Add(this.lblBilgi);
            this.pnlAna.Controls.Add(this.btnKaydet);
            this.pnlAna.Controls.Add(this.txtDosyaYolu);
            this.pnlAna.Controls.Add(this.lblDosya);
            this.pnlAna.Controls.Add(this.lkpDersler);
            this.pnlAna.Controls.Add(this.lblDers);
            this.pnlAna.Controls.Add(this.lblBaslik);
            this.pnlAna.Location = new System.Drawing.Point(50, 50); // Ortalamak için Load eventinde ayarlayacağız
            this.pnlAna.Name = "pnlAna";
            this.pnlAna.Size = new System.Drawing.Size(450, 400);
            this.pnlAna.TabIndex = 0;

            // Başlık
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Appearance.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.Appearance.Options.UseForeColor = true;
            this.lblBaslik.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Padding = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.lblBaslik.Size = new System.Drawing.Size(450, 60);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "MATERYAL YÜKLEME";

            // Ders Label
            this.lblDers.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDers.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblDers.Location = new System.Drawing.Point(40, 80);
            this.lblDers.Text = "Ders Seçiniz";

            // Ders Seçimi
            this.lkpDersler.Location = new System.Drawing.Point(40, 105);
            this.lkpDersler.Name = "lkpDersler";
            this.lkpDersler.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lkpDersler.Properties.AutoHeight = false;
            this.lkpDersler.Properties.NullText = "Listeden Seçin...";
            this.lkpDersler.Properties.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo));
            this.lkpDersler.Size = new System.Drawing.Size(370, 35);

            // Dosya Label
            this.lblDosya.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDosya.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblDosya.Location = new System.Drawing.Point(40, 160);
            this.lblDosya.Text = "PDF Dosyası Seçiniz";

            // Dosya Seçimi
            this.txtDosyaYolu.Location = new System.Drawing.Point(40, 185);
            this.txtDosyaYolu.Name = "txtDosyaYolu";
            this.txtDosyaYolu.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtDosyaYolu.Properties.AutoHeight = false;
            this.txtDosyaYolu.Properties.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton()); // "..." butonu
            this.txtDosyaYolu.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.txtDosyaYolu.Size = new System.Drawing.Size(370, 35);
            this.txtDosyaYolu.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.txtDosyaYolu_ButtonClick);

            // Kaydet Butonu
            this.btnKaydet.Appearance.BackColor = System.Drawing.Color.FromArgb(41, 128, 185); // Mavi
            this.btnKaydet.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Appearance.Options.UseBackColor = true;
            this.btnKaydet.Appearance.Options.UseFont = true;
            this.btnKaydet.Appearance.Options.UseForeColor = true;
            this.btnKaydet.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.Location = new System.Drawing.Point(40, 250);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(370, 50);
            this.btnKaydet.Text = "YÜKLE VE ANALİZ ET";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            // Bilgi Notu
            this.lblBilgi.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBilgi.Appearance.ForeColor = System.Drawing.Color.DimGray;
            this.lblBilgi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblBilgi.Location = new System.Drawing.Point(40, 320);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(370, 45);
            this.lblBilgi.Text = "Bilgi: Yüklediğiniz PDF dosyası yapay zeka tarafından analiz edilerek metne dönüştürülecek ve öğrencilerinizin sorularını yanıtlamak için kullanılacaktır.";

            // 
            // FrmMateryalYukle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 500);
            this.Controls.Add(this.pnlAna);
            this.Name = "FrmMateryalYukle";
            this.Text = "Materyal Yönetimi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FrmMateryalYukle_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlAna)).EndInit();
            this.pnlAna.ResumeLayout(false);
            this.pnlAna.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpDersler.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDosyaYolu.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}