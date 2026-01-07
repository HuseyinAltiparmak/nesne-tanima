namespace AkilliEgitimOtomasyonu._04_UI.Moduller.Ogrenci
{
    partial class FrmChatbot
    {
        private System.ComponentModel.IContainer components = null;

        // --- PANELLER ---
        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.PanelControl pnlAlt;
        private DevExpress.XtraEditors.PanelControl pnlOrta;

        // --- KONTROLLER ---
        private DevExpress.XtraEditors.MemoEdit memoChat;
        private DevExpress.XtraEditors.TextEdit txtSoru;
        private DevExpress.XtraEditors.SimpleButton btnGonder;
        private DevExpress.XtraEditors.LookUpEdit lkpDersler;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblDersSec;
        private DevExpress.XtraEditors.LabelControl lblDurum;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlUst = new DevExpress.XtraEditors.PanelControl();
            this.lblDersSec = new DevExpress.XtraEditors.LabelControl();
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lkpDersler = new DevExpress.XtraEditors.LookUpEdit();

            this.pnlOrta = new DevExpress.XtraEditors.PanelControl();
            this.memoChat = new DevExpress.XtraEditors.MemoEdit();

            this.pnlAlt = new DevExpress.XtraEditors.PanelControl();
            this.lblDurum = new DevExpress.XtraEditors.LabelControl();
            this.btnGonder = new DevExpress.XtraEditors.SimpleButton();
            this.txtSoru = new DevExpress.XtraEditors.TextEdit();

            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).BeginInit();
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpDersler.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlOrta)).BeginInit();
            this.pnlOrta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memoChat.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).BeginInit();
            this.pnlAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoru.Properties)).BeginInit();
            this.SuspendLayout();

            // 
            // PNL UST (Header)
            // 
            this.pnlUst.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.pnlUst.Appearance.Options.UseBackColor = true;
            this.pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlUst.Controls.Add(this.lblDersSec);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.lkpDersler);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Padding = new System.Windows.Forms.Padding(20);
            this.pnlUst.Size = new System.Drawing.Size(900, 80);
            this.pnlUst.TabIndex = 0;

            // Başlık
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(20, 20);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(185, 32);
            this.lblBaslik.Text = "AI ASİSTAN 🤖";

            // Ders Seç Label
            this.lblDersSec.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDersSec.Appearance.ForeColor = System.Drawing.Color.Silver;
            this.lblDersSec.Location = new System.Drawing.Point(500, 30);
            this.lblDersSec.Name = "lblDersSec";
            this.lblDersSec.Size = new System.Drawing.Size(76, 17);
            this.lblDersSec.Text = "Ders Seçiniz:";

            // LookUpEdit (Ders Seçimi)
            this.lkpDersler.Location = new System.Drawing.Point(590, 25);
            this.lkpDersler.Name = "lkpDersler";
            this.lkpDersler.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lkpDersler.Properties.Appearance.Options.UseFont = true;
            this.lkpDersler.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkpDersler.Properties.NullText = "Ders Seçin...";
            this.lkpDersler.Size = new System.Drawing.Size(280, 26);
            this.lkpDersler.TabIndex = 1;

            // 
            // PNL ORTA (Chat Alanı)
            // 
            this.pnlOrta.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.pnlOrta.Appearance.Options.UseBackColor = true;
            this.pnlOrta.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlOrta.Controls.Add(this.memoChat);
            this.pnlOrta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOrta.Location = new System.Drawing.Point(0, 80);
            this.pnlOrta.Name = "pnlOrta";
            this.pnlOrta.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.pnlOrta.Size = new System.Drawing.Size(900, 420);
            this.pnlOrta.TabIndex = 1;

            // MemoChat
            this.memoChat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoChat.Location = new System.Drawing.Point(20, 0);
            this.memoChat.Name = "memoChat";
            this.memoChat.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(40, 45, 55); // Koyu Gri
            this.memoChat.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.memoChat.Properties.Appearance.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.memoChat.Properties.Appearance.Options.UseBackColor = true;
            this.memoChat.Properties.Appearance.Options.UseFont = true;
            this.memoChat.Properties.Appearance.Options.UseForeColor = true;
            this.memoChat.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.memoChat.Properties.ReadOnly = true;
            this.memoChat.Properties.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.memoChat.Size = new System.Drawing.Size(860, 420);
            this.memoChat.TabIndex = 0;

            // 
            // PNL ALT (Input Alanı)
            // 
            this.pnlAlt.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.pnlAlt.Appearance.Options.UseBackColor = true;
            this.pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlAlt.Controls.Add(this.lblDurum);
            this.pnlAlt.Controls.Add(this.btnGonder);
            this.pnlAlt.Controls.Add(this.txtSoru);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(0, 500);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new System.Drawing.Size(900, 100);
            this.pnlAlt.TabIndex = 2;

            // TxtSoru
            this.txtSoru.Location = new System.Drawing.Point(20, 20);
            this.txtSoru.Name = "txtSoru";
            this.txtSoru.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSoru.Properties.Appearance.Options.UseFont = true;
            this.txtSoru.Properties.AutoHeight = false;
            this.txtSoru.Properties.NullValuePrompt = "Sorunuzu buraya yazın...";
            this.txtSoru.Size = new System.Drawing.Size(700, 45);
            this.txtSoru.TabIndex = 0;

            // BtnGonder
            this.btnGonder.Appearance.BackColor = System.Drawing.Color.FromArgb(108, 92, 231); // Mor
            this.btnGonder.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnGonder.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnGonder.Appearance.Options.UseBackColor = true;
            this.btnGonder.Appearance.Options.UseFont = true;
            this.btnGonder.Appearance.Options.UseForeColor = true;
            this.btnGonder.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnGonder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGonder.Location = new System.Drawing.Point(730, 20);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(150, 45);
            this.btnGonder.TabIndex = 1;
            this.btnGonder.Text = "GÖNDER";
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);

            // LblDurum
            this.lblDurum.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDurum.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblDurum.Location = new System.Drawing.Point(22, 75);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(132, 15);
            this.lblDurum.Text = "Yapay zeka yanıt bekliyor...";

            // 
            // FrmChatbot
            // 
            this.Appearance.BackColor = System.Drawing.Color.FromArgb(30, 30, 40); // Yedek Arka Plan
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.pnlOrta);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.pnlUst);
            this.Name = "FrmChatbot";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AI Eğitim Asistanı";
            this.Load += new System.EventHandler(this.FrmChatbot_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).EndInit();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpDersler.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlOrta)).EndInit();
            this.pnlOrta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.memoChat.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).EndInit();
            this.pnlAlt.ResumeLayout(false);
            this.pnlAlt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoru.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}