namespace AkilliEgitimOtomasyonu._04_UI.Moduller.Ogretmen
{
    partial class FrmDevamsizlikEkle
    {
        private System.ComponentModel.IContainer components = null;

        // --- BİLEŞENLER ---
        private DevExpress.XtraEditors.PanelControl pnlAna; // Ortadaki Kart
        private DevExpress.XtraEditors.LabelControl lblBaslik;

        private DevExpress.XtraEditors.LookUpEdit lkpOgrenci;
        private DevExpress.XtraEditors.DateEdit dateTarih;
        private DevExpress.XtraEditors.CheckEdit chkDurum; // Devamsız / Geldi
        private DevExpress.XtraEditors.MemoEdit txtAciklama;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;

        private DevExpress.XtraEditors.LabelControl lblOgrenci;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.LabelControl lblAciklama;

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

            this.lblTarih = new DevExpress.XtraEditors.LabelControl();
            this.dateTarih = new DevExpress.XtraEditors.DateEdit();

            this.chkDurum = new DevExpress.XtraEditors.CheckEdit();

            this.lblAciklama = new DevExpress.XtraEditors.LabelControl();
            this.txtAciklama = new DevExpress.XtraEditors.MemoEdit();

            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();

            ((System.ComponentModel.ISupportInitialize)(this.pnlAna)).BeginInit();
            this.pnlAna.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpOgrenci.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTarih.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTarih.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkDurum.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAciklama.Properties)).BeginInit();
            this.SuspendLayout();

            // 
            // PNL ANA (ORTADAKİ KART)
            // 
            this.pnlAna.Appearance.BackColor = System.Drawing.Color.White;
            this.pnlAna.Appearance.Options.UseBackColor = true;
            this.pnlAna.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlAna.Controls.Add(this.btnKaydet);
            this.pnlAna.Controls.Add(this.txtAciklama);
            this.pnlAna.Controls.Add(this.lblAciklama);
            this.pnlAna.Controls.Add(this.chkDurum);
            this.pnlAna.Controls.Add(this.dateTarih);
            this.pnlAna.Controls.Add(this.lblTarih);
            this.pnlAna.Controls.Add(this.lkpOgrenci);
            this.pnlAna.Controls.Add(this.lblOgrenci);
            this.pnlAna.Controls.Add(this.lblBaslik);
            this.pnlAna.Location = new System.Drawing.Point(50, 50); // Ortalamak için Load eventinde ayarlayacağız
            this.pnlAna.Name = "pnlAna";
            this.pnlAna.Size = new System.Drawing.Size(400, 500);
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
            this.lblBaslik.Text = "YOKLAMA GİRİŞİ";

            // Öğrenci Label
            this.lblOgrenci.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOgrenci.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblOgrenci.Location = new System.Drawing.Point(30, 90);
            this.lblOgrenci.Text = "Öğrenci Seçiniz";

            // Öğrenci Seçimi
            this.lkpOgrenci.Location = new System.Drawing.Point(30, 115);
            this.lkpOgrenci.Name = "lkpOgrenci";
            this.lkpOgrenci.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lkpOgrenci.Properties.AutoHeight = false;
            this.lkpOgrenci.Properties.NullText = "Listeden Seçin...";
            this.lkpOgrenci.Properties.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo));
            this.lkpOgrenci.Size = new System.Drawing.Size(340, 35);

            // Tarih Label
            this.lblTarih.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTarih.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblTarih.Location = new System.Drawing.Point(30, 165);
            this.lblTarih.Text = "Tarih";

            // Tarih Seçimi
            this.dateTarih.Location = new System.Drawing.Point(30, 190);
            this.dateTarih.Name = "dateTarih";
            this.dateTarih.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dateTarih.Properties.AutoHeight = false;
            this.dateTarih.Properties.CalendarTimeProperties.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo));
            this.dateTarih.Properties.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo));
            this.dateTarih.Size = new System.Drawing.Size(340, 35);

            // Checkbox (Gelmedi)
            this.chkDurum.Location = new System.Drawing.Point(30, 240);
            this.chkDurum.Name = "chkDurum";
            this.chkDurum.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.chkDurum.Properties.Caption = "Öğrenci Devamsız (Gelmedi)";
            this.chkDurum.Properties.CheckBoxOptions.Style = DevExpress.XtraEditors.Controls.CheckBoxStyle.SvgToggle1; // Modern Switch
            this.chkDurum.Size = new System.Drawing.Size(340, 30);

            // Açıklama Label
            this.lblAciklama.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAciklama.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblAciklama.Location = new System.Drawing.Point(30, 285);
            this.lblAciklama.Text = "Açıklama (Opsiyonel)";

            // Açıklama
            this.txtAciklama.Location = new System.Drawing.Point(30, 310);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAciklama.Size = new System.Drawing.Size(340, 80);

            // Kaydet Butonu
            this.btnKaydet.Appearance.BackColor = System.Drawing.Color.FromArgb(192, 57, 43); // Kırmızı
            this.btnKaydet.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Appearance.Options.UseBackColor = true;
            this.btnKaydet.Appearance.Options.UseFont = true;
            this.btnKaydet.Appearance.Options.UseForeColor = true;
            this.btnKaydet.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.Location = new System.Drawing.Point(30, 420);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(340, 50);
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            // 
            // FrmDevamsizlikEkle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 600);
            this.Controls.Add(this.pnlAna);
            this.Name = "FrmDevamsizlikEkle";
            this.Text = "Devamsızlık Girişi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FrmDevamsizlikEkle_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlAna)).EndInit();
            this.pnlAna.ResumeLayout(false);
            this.pnlAna.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpOgrenci.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTarih.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateTarih.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkDurum.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAciklama.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}