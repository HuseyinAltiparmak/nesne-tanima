namespace AkilliEgitimOtomasyonu._04_UI
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        // --- ANA PANELLER ---
        private DevExpress.XtraEditors.PanelControl pnlHeader;
        private DevExpress.XtraEditors.PanelControl pnlSolBilgi;
        private DevExpress.XtraEditors.PanelControl pnlSag;
        private DevExpress.XtraEditors.TileControl tileControlAna;

        // --- HEADER ---
        private DevExpress.XtraEditors.PictureEdit peProfil;
        private DevExpress.XtraEditors.LabelControl lblHosgeldin;
        private DevExpress.XtraEditors.LabelControl lblRol;
        private DevExpress.XtraEditors.SimpleButton btnCikis;
        private DevExpress.XtraEditors.LabelControl lblSaat;
        private DevExpress.XtraEditors.LabelControl lblTarih;

        // --- SOL WIDGETLAR ---
        private DevExpress.XtraEditors.GroupControl grpBasari;
        private DevExpress.XtraEditors.LabelControl lblBasariPuan;
        private DevExpress.XtraEditors.ProgressBarControl progBasari;

        private DevExpress.XtraEditors.GroupControl grpDevamsizlik;
        private DevExpress.XtraEditors.LabelControl lblDevamsizlikSayi;
        private DevExpress.XtraEditors.LabelControl lblDevamsizlikUyari;

        private DevExpress.XtraEditors.GroupControl grpTrend;
        private DevExpress.XtraEditors.LabelControl lblTrendIcon;
        private DevExpress.XtraEditors.LabelControl lblTrendYazi;

        private DevExpress.XtraEditors.GroupControl grpMotivasyon;
        private DevExpress.XtraEditors.LabelControl lblMotivasyonSozu;

        // --- SAĞ PANEL ---
        private DevExpress.XtraEditors.Controls.CalendarControl calendarControl1;
        private DevExpress.XtraEditors.GroupControl groupDuyurular;
        private DevExpress.XtraEditors.LabelControl lblDuyuru1;
        private DevExpress.XtraEditors.LabelControl lblDuyuru2;
        private DevExpress.XtraEditors.SeparatorControl separatorControl1;

        // --- GRUPLAR ---
        public DevExpress.XtraEditors.TileGroup groupOgretmen;
        public DevExpress.XtraEditors.TileGroup groupOgrenci;
        public DevExpress.XtraEditors.TileGroup groupVeli;

        // --- TILE ITEMLARI ---
        public DevExpress.XtraEditors.TileItem tileNotGiris, tileDevamsizlikEkle, tileDersProgramiDuzenle, tilePdfYukle, tileMateryalOgretmen;
        public DevExpress.XtraEditors.TileItem tileChatbot, tileNotlarim, tileDevamsizlikDurumu, tileDersProgramiGor, tileMateryalOgrenci;
        public DevExpress.XtraEditors.TileItem tileVeliNotlar, tileVeliDevamsizlik;

        private System.Windows.Forms.Timer timerSaat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            DevExpress.XtraEditors.TileItemElement tileItemElement1 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement2 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement3 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement4 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement5 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement6 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement7 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement8 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement9 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement10 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement11 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement12 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement13 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement14 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement15 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement16 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement17 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement18 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement19 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement20 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement21 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement22 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement23 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement24 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement25 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement26 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement27 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement28 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement29 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement30 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement31 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement32 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement33 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement34 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraEditors.TileItemElement tileItemElement35 = new DevExpress.XtraEditors.TileItemElement();
            this.pnlHeader = new DevExpress.XtraEditors.PanelControl();
            this.lblTarih = new DevExpress.XtraEditors.LabelControl();
            this.lblSaat = new DevExpress.XtraEditors.LabelControl();
            this.btnCikis = new DevExpress.XtraEditors.SimpleButton();
            this.lblRol = new DevExpress.XtraEditors.LabelControl();
            this.lblHosgeldin = new DevExpress.XtraEditors.LabelControl();
            this.peProfil = new DevExpress.XtraEditors.PictureEdit();
            this.pnlSolBilgi = new DevExpress.XtraEditors.PanelControl();
            this.grpMotivasyon = new DevExpress.XtraEditors.GroupControl();
            this.lblMotivasyonSozu = new DevExpress.XtraEditors.LabelControl();
            this.grpTrend = new DevExpress.XtraEditors.GroupControl();
            this.lblTrendYazi = new DevExpress.XtraEditors.LabelControl();
            this.lblTrendIcon = new DevExpress.XtraEditors.LabelControl();
            this.grpDevamsizlik = new DevExpress.XtraEditors.GroupControl();
            this.lblDevamsizlikUyari = new DevExpress.XtraEditors.LabelControl();
            this.lblDevamsizlikSayi = new DevExpress.XtraEditors.LabelControl();
            this.grpBasari = new DevExpress.XtraEditors.GroupControl();
            this.progBasari = new DevExpress.XtraEditors.ProgressBarControl();
            this.lblBasariPuan = new DevExpress.XtraEditors.LabelControl();
            this.pnlSag = new DevExpress.XtraEditors.PanelControl();
            this.groupDuyurular = new DevExpress.XtraEditors.GroupControl();
            this.lblDuyuru2 = new DevExpress.XtraEditors.LabelControl();
            this.separatorControl1 = new DevExpress.XtraEditors.SeparatorControl();
            this.lblDuyuru1 = new DevExpress.XtraEditors.LabelControl();
            this.calendarControl1 = new DevExpress.XtraEditors.Controls.CalendarControl();
            this.tileControlAna = new DevExpress.XtraEditors.TileControl();
            this.groupOgretmen = new DevExpress.XtraEditors.TileGroup();
            this.tileNotGiris = new DevExpress.XtraEditors.TileItem();
            this.tileDevamsizlikEkle = new DevExpress.XtraEditors.TileItem();
            this.tileDersProgramiDuzenle = new DevExpress.XtraEditors.TileItem();
            this.tilePdfYukle = new DevExpress.XtraEditors.TileItem();
            this.tileMateryalOgretmen = new DevExpress.XtraEditors.TileItem();
            this.groupOgrenci = new DevExpress.XtraEditors.TileGroup();
            this.tileChatbot = new DevExpress.XtraEditors.TileItem();
            this.tileNotlarim = new DevExpress.XtraEditors.TileItem();
            this.tileDevamsizlikDurumu = new DevExpress.XtraEditors.TileItem();
            this.tileDersProgramiGor = new DevExpress.XtraEditors.TileItem();
            this.tileMateryalOgrenci = new DevExpress.XtraEditors.TileItem();
            this.groupVeli = new DevExpress.XtraEditors.TileGroup();
            this.tileVeliNotlar = new DevExpress.XtraEditors.TileItem();
            this.tileVeliDevamsizlik = new DevExpress.XtraEditors.TileItem();
            this.timerSaat = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pnlHeader)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.peProfil.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSolBilgi)).BeginInit();
            this.pnlSolBilgi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpMotivasyon)).BeginInit();
            this.grpMotivasyon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpTrend)).BeginInit();
            this.grpTrend.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpDevamsizlik)).BeginInit();
            this.grpDevamsizlik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpBasari)).BeginInit();
            this.grpBasari.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.progBasari.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSag)).BeginInit();
            this.pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupDuyurular)).BeginInit();
            this.groupDuyurular.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.separatorControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calendarControl1.CalendarTimeProperties)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(30)))));
            this.pnlHeader.Appearance.Options.UseBackColor = true;
            this.pnlHeader.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlHeader.Controls.Add(this.lblTarih);
            this.pnlHeader.Controls.Add(this.lblSaat);
            this.pnlHeader.Controls.Add(this.btnCikis);
            this.pnlHeader.Controls.Add(this.lblRol);
            this.pnlHeader.Controls.Add(this.lblHosgeldin);
            this.pnlHeader.Controls.Add(this.peProfil);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1633, 135);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTarih
            // 
            this.lblTarih.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTarih.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTarih.Appearance.ForeColor = System.Drawing.Color.Silver;
            this.lblTarih.Appearance.Options.UseFont = true;
            this.lblTarih.Appearance.Options.UseForeColor = true;
            this.lblTarih.Location = new System.Drawing.Point(1348, 92);
            this.lblTarih.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(38, 25);
            this.lblTarih.TabIndex = 0;
            this.lblTarih.Text = "Tarih";
            // 
            // lblSaat
            // 
            this.lblSaat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSaat.Appearance.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblSaat.Appearance.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblSaat.Appearance.Options.UseFont = true;
            this.lblSaat.Appearance.Options.UseForeColor = true;
            this.lblSaat.Location = new System.Drawing.Point(1342, 12);
            this.lblSaat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblSaat.Name = "lblSaat";
            this.lblSaat.Size = new System.Drawing.Size(156, 81);
            this.lblSaat.TabIndex = 1;
            this.lblSaat.Text = "00:00";
            // 
            // btnCikis
            // 
            this.btnCikis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCikis.Appearance.BackColor = System.Drawing.Color.Crimson;
            this.btnCikis.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCikis.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Appearance.Options.UseBackColor = true;
            this.btnCikis.Appearance.Options.UseFont = true;
            this.btnCikis.Appearance.Options.UseForeColor = true;
            this.btnCikis.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.btnCikis.Location = new System.Drawing.Point(1154, 50);
            this.btnCikis.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(105, 43);
            this.btnCikis.TabIndex = 2;
            this.btnCikis.Text = "ÇIKIŞ";
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // lblRol
            // 
            this.lblRol.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblRol.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.lblRol.Appearance.Options.UseFont = true;
            this.lblRol.Appearance.Options.UseForeColor = true;
            this.lblRol.Location = new System.Drawing.Point(148, 80);
            this.lblRol.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(98, 28);
            this.lblRol.TabIndex = 3;
            this.lblRol.Text = "Hesap Türü";
            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.Appearance.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldin.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblHosgeldin.Appearance.Options.UseFont = true;
            this.lblHosgeldin.Appearance.Options.UseForeColor = true;
            this.lblHosgeldin.Location = new System.Drawing.Point(146, 25);
            this.lblHosgeldin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(155, 50);
            this.lblHosgeldin.TabIndex = 4;
            this.lblHosgeldin.Text = "Merhaba";
            // 
            // peProfil
            // 
            this.peProfil.Location = new System.Drawing.Point(29, 18);
            this.peProfil.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.peProfil.Name = "peProfil";
            this.peProfil.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.peProfil.Properties.Appearance.Options.UseBackColor = true;
            this.peProfil.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.peProfil.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.peProfil.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            this.peProfil.Size = new System.Drawing.Size(93, 98);
            this.peProfil.TabIndex = 5;
            // 
            // pnlSolBilgi
            // 
            this.pnlSolBilgi.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.pnlSolBilgi.Appearance.Options.UseBackColor = true;
            this.pnlSolBilgi.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlSolBilgi.Controls.Add(this.grpMotivasyon);
            this.pnlSolBilgi.Controls.Add(this.grpTrend);
            this.pnlSolBilgi.Controls.Add(this.grpDevamsizlik);
            this.pnlSolBilgi.Controls.Add(this.grpBasari);
            this.pnlSolBilgi.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSolBilgi.Location = new System.Drawing.Point(0, 135);
            this.pnlSolBilgi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSolBilgi.Name = "pnlSolBilgi";
            this.pnlSolBilgi.Padding = new System.Windows.Forms.Padding(18, 18, 18, 18);
            this.pnlSolBilgi.Size = new System.Drawing.Size(327, 850);
            this.pnlSolBilgi.TabIndex = 2;
            // 
            // grpMotivasyon
            // 
            this.grpMotivasyon.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.grpMotivasyon.Appearance.Options.UseBackColor = true;
            this.grpMotivasyon.AppearanceCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpMotivasyon.AppearanceCaption.Options.UseFont = true;
            this.grpMotivasyon.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.grpMotivasyon.Controls.Add(this.lblMotivasyonSozu);
            this.grpMotivasyon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpMotivasyon.Location = new System.Drawing.Point(18, 423);
            this.grpMotivasyon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpMotivasyon.Name = "grpMotivasyon";
            this.grpMotivasyon.Size = new System.Drawing.Size(291, 409);
            this.grpMotivasyon.TabIndex = 0;
            this.grpMotivasyon.Text = "Günün İpucu";
            // 
            // lblMotivasyonSozu
            // 
            this.lblMotivasyonSozu.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic);
            this.lblMotivasyonSozu.Appearance.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblMotivasyonSozu.Appearance.Options.UseFont = true;
            this.lblMotivasyonSozu.Appearance.Options.UseForeColor = true;
            this.lblMotivasyonSozu.Appearance.Options.UseTextOptions = true;
            this.lblMotivasyonSozu.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblMotivasyonSozu.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblMotivasyonSozu.Location = new System.Drawing.Point(18, 55);
            this.lblMotivasyonSozu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblMotivasyonSozu.Name = "lblMotivasyonSozu";
            this.lblMotivasyonSozu.Size = new System.Drawing.Size(257, 50);
            this.lblMotivasyonSozu.TabIndex = 0;
            this.lblMotivasyonSozu.Text = "\"Başarı, her gün tekrarlanan küçük çabaların toplamıdır.\"";
            // 
            // grpTrend
            // 
            this.grpTrend.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.grpTrend.Appearance.Options.UseBackColor = true;
            this.grpTrend.AppearanceCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpTrend.AppearanceCaption.Options.UseFont = true;
            this.grpTrend.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.grpTrend.Controls.Add(this.lblTrendYazi);
            this.grpTrend.Controls.Add(this.lblTrendIcon);
            this.grpTrend.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpTrend.Location = new System.Drawing.Point(18, 288);
            this.grpTrend.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpTrend.Name = "grpTrend";
            this.grpTrend.Size = new System.Drawing.Size(291, 135);
            this.grpTrend.TabIndex = 1;
            this.grpTrend.Text = "Performans";
            // 
            // lblTrendYazi
            // 
            this.lblTrendYazi.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTrendYazi.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblTrendYazi.Appearance.Options.UseFont = true;
            this.lblTrendYazi.Appearance.Options.UseForeColor = true;
            this.lblTrendYazi.Location = new System.Drawing.Point(93, 68);
            this.lblTrendYazi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblTrendYazi.Name = "lblTrendYazi";
            this.lblTrendYazi.Size = new System.Drawing.Size(95, 28);
            this.lblTrendYazi.TabIndex = 0;
            this.lblTrendYazi.Text = "Yükselişte";
            // 
            // lblTrendIcon
            // 
            this.lblTrendIcon.Appearance.Font = new System.Drawing.Font("Segoe UI Emoji", 30F);
            this.lblTrendIcon.Appearance.Options.UseFont = true;
            this.lblTrendIcon.Location = new System.Drawing.Point(23, 49);
            this.lblTrendIcon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblTrendIcon.Name = "lblTrendIcon";
            this.lblTrendIcon.Size = new System.Drawing.Size(69, 67);
            this.lblTrendIcon.TabIndex = 1;
            this.lblTrendIcon.Text = "📈";
            // 
            // grpDevamsizlik
            // 
            this.grpDevamsizlik.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.grpDevamsizlik.Appearance.Options.UseBackColor = true;
            this.grpDevamsizlik.AppearanceCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpDevamsizlik.AppearanceCaption.Options.UseFont = true;
            this.grpDevamsizlik.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.grpDevamsizlik.Controls.Add(this.lblDevamsizlikUyari);
            this.grpDevamsizlik.Controls.Add(this.lblDevamsizlikSayi);
            this.grpDevamsizlik.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpDevamsizlik.Location = new System.Drawing.Point(18, 153);
            this.grpDevamsizlik.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpDevamsizlik.Name = "grpDevamsizlik";
            this.grpDevamsizlik.Size = new System.Drawing.Size(291, 135);
            this.grpDevamsizlik.TabIndex = 2;
            this.grpDevamsizlik.Text = "Devamsızlık";
            // 
            // lblDevamsizlikUyari
            // 
            this.lblDevamsizlikUyari.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDevamsizlikUyari.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblDevamsizlikUyari.Appearance.Options.UseFont = true;
            this.lblDevamsizlikUyari.Appearance.Options.UseForeColor = true;
            this.lblDevamsizlikUyari.Location = new System.Drawing.Point(23, 98);
            this.lblDevamsizlikUyari.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblDevamsizlikUyari.Name = "lblDevamsizlikUyari";
            this.lblDevamsizlikUyari.Size = new System.Drawing.Size(95, 20);
            this.lblDevamsizlikUyari.TabIndex = 0;
            this.lblDevamsizlikUyari.Text = "Durum: Risksiz";
            // 
            // lblDevamsizlikSayi
            // 
            this.lblDevamsizlikSayi.Appearance.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblDevamsizlikSayi.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblDevamsizlikSayi.Appearance.Options.UseFont = true;
            this.lblDevamsizlikSayi.Appearance.Options.UseForeColor = true;
            this.lblDevamsizlikSayi.Location = new System.Drawing.Point(23, 43);
            this.lblDevamsizlikSayi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblDevamsizlikSayi.Name = "lblDevamsizlikSayi";
            this.lblDevamsizlikSayi.Size = new System.Drawing.Size(144, 54);
            this.lblDevamsizlikSayi.TabIndex = 1;
            this.lblDevamsizlikSayi.Text = "2.5 Gün";
            // 
            // grpBasari
            // 
            this.grpBasari.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.grpBasari.Appearance.Options.UseBackColor = true;
            this.grpBasari.AppearanceCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpBasari.AppearanceCaption.Options.UseFont = true;
            this.grpBasari.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.grpBasari.Controls.Add(this.progBasari);
            this.grpBasari.Controls.Add(this.lblBasariPuan);
            this.grpBasari.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpBasari.Location = new System.Drawing.Point(18, 18);
            this.grpBasari.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBasari.Name = "grpBasari";
            this.grpBasari.Size = new System.Drawing.Size(291, 135);
            this.grpBasari.TabIndex = 3;
            this.grpBasari.Text = "Genel Başarı";
            // 
            // progBasari
            // 
            this.progBasari.EditValue = 85;
            this.progBasari.Location = new System.Drawing.Point(23, 98);
            this.progBasari.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.progBasari.Name = "progBasari";
            this.progBasari.Properties.ShowTitle = true;
            this.progBasari.Size = new System.Drawing.Size(245, 18);
            this.progBasari.TabIndex = 0;
            // 
            // lblBasariPuan
            // 
            this.lblBasariPuan.Appearance.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblBasariPuan.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblBasariPuan.Appearance.Options.UseFont = true;
            this.lblBasariPuan.Appearance.Options.UseForeColor = true;
            this.lblBasariPuan.Location = new System.Drawing.Point(23, 43);
            this.lblBasariPuan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblBasariPuan.Name = "lblBasariPuan";
            this.lblBasariPuan.Size = new System.Drawing.Size(80, 54);
            this.lblBasariPuan.TabIndex = 1;
            this.lblBasariPuan.Text = "85.4";
            // 
            // pnlSag
            // 
            this.pnlSag.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.pnlSag.Appearance.Options.UseBackColor = true;
            this.pnlSag.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlSag.Controls.Add(this.groupDuyurular);
            this.pnlSag.Controls.Add(this.calendarControl1);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSag.Location = new System.Drawing.Point(1306, 135);
            this.pnlSag.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Padding = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.pnlSag.Size = new System.Drawing.Size(327, 850);
            this.pnlSag.TabIndex = 1;
            // 
            // groupDuyurular
            // 
            this.groupDuyurular.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.groupDuyurular.Appearance.Options.UseBackColor = true;
            this.groupDuyurular.AppearanceCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupDuyurular.AppearanceCaption.Options.UseFont = true;
            this.groupDuyurular.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.groupDuyurular.Controls.Add(this.lblDuyuru2);
            this.groupDuyurular.Controls.Add(this.separatorControl1);
            this.groupDuyurular.Controls.Add(this.lblDuyuru1);
            this.groupDuyurular.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupDuyurular.Location = new System.Drawing.Point(12, 314);
            this.groupDuyurular.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupDuyurular.Name = "groupDuyurular";
            this.groupDuyurular.Size = new System.Drawing.Size(303, 524);
            this.groupDuyurular.TabIndex = 0;
            this.groupDuyurular.Text = "Son Duyurular";
            // 
            // lblDuyuru2
            // 
            this.lblDuyuru2.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDuyuru2.Appearance.ForeColor = System.Drawing.Color.Silver;
            this.lblDuyuru2.Appearance.Options.UseFont = true;
            this.lblDuyuru2.Appearance.Options.UseForeColor = true;
            this.lblDuyuru2.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblDuyuru2.Location = new System.Drawing.Point(18, 123);
            this.lblDuyuru2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblDuyuru2.Name = "lblDuyuru2";
            this.lblDuyuru2.Size = new System.Drawing.Size(268, 20);
            this.lblDuyuru2.TabIndex = 0;
            this.lblDuyuru2.Text = "📅 Kütüphane yarın kapalı.";
            // 
            // separatorControl1
            // 
            this.separatorControl1.Location = new System.Drawing.Point(18, 98);
            this.separatorControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.separatorControl1.Name = "separatorControl1";
            this.separatorControl1.Padding = new System.Windows.Forms.Padding(10, 11, 10, 11);
            this.separatorControl1.Size = new System.Drawing.Size(268, 25);
            this.separatorControl1.TabIndex = 1;
            // 
            // lblDuyuru1
            // 
            this.lblDuyuru1.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDuyuru1.Appearance.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblDuyuru1.Appearance.Options.UseFont = true;
            this.lblDuyuru1.Appearance.Options.UseForeColor = true;
            this.lblDuyuru1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblDuyuru1.Location = new System.Drawing.Point(18, 49);
            this.lblDuyuru1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblDuyuru1.Name = "lblDuyuru1";
            this.lblDuyuru1.Size = new System.Drawing.Size(268, 20);
            this.lblDuyuru1.TabIndex = 2;
            this.lblDuyuru1.Text = "📢 Sınav takvimi açıklandı.";
            // 
            // calendarControl1
            // 
            this.calendarControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.calendarControl1.Appearance.Options.UseBackColor = true;
            this.calendarControl1.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calendarControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.calendarControl1.Location = new System.Drawing.Point(12, 12);
            this.calendarControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.calendarControl1.Name = "calendarControl1";
            this.calendarControl1.Size = new System.Drawing.Size(303, 302);
            this.calendarControl1.TabIndex = 1;
            // 
            // tileControlAna
            // 
            this.tileControlAna.AppearanceItem.Normal.BorderColor = System.Drawing.Color.Transparent;
            this.tileControlAna.AppearanceItem.Normal.Options.UseBorderColor = true;
            this.tileControlAna.BackColor = System.Drawing.Color.Transparent;
            this.tileControlAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tileControlAna.Groups.Add(this.groupOgretmen);
            this.tileControlAna.Groups.Add(this.groupOgrenci);
            this.tileControlAna.Groups.Add(this.groupVeli);
            this.tileControlAna.IndentBetweenItems = 20;
            this.tileControlAna.ItemSize = 160;
            this.tileControlAna.Location = new System.Drawing.Point(327, 135);
            this.tileControlAna.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tileControlAna.Name = "tileControlAna";
            this.tileControlAna.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.tileControlAna.Padding = new System.Windows.Forms.Padding(21, 22, 21, 22);
            this.tileControlAna.RowCount = 3;
            this.tileControlAna.Size = new System.Drawing.Size(979, 850);
            this.tileControlAna.TabIndex = 0;
            // 
            // groupOgretmen
            // 
            this.groupOgretmen.Items.Add(this.tileNotGiris);
            this.groupOgretmen.Items.Add(this.tileDevamsizlikEkle);
            this.groupOgretmen.Items.Add(this.tileDersProgramiDuzenle);
            this.groupOgretmen.Items.Add(this.tilePdfYukle);
            this.groupOgretmen.Items.Add(this.tileMateryalOgretmen);
            this.groupOgretmen.Name = "groupOgretmen";
            this.groupOgretmen.Text = "HIZLI İŞLEMLER";
            // 
            // tileNotGiris
            // 
            this.tileNotGiris.AppearanceItem.Normal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.tileNotGiris.AppearanceItem.Normal.Options.UseBackColor = true;
            tileItemElement1.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            tileItemElement1.Appearance.Normal.Options.UseFont = true;
            tileItemElement1.Text = "NOT GİRİŞİ";
            tileItemElement1.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.TopLeft;
            tileItemElement2.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI", 12F);
            tileItemElement2.Appearance.Normal.Options.UseFont = true;
            tileItemElement2.Text = "Sınav";
            tileItemElement2.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.BottomLeft;
            tileItemElement3.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI Emoji", 50F);
            tileItemElement3.Appearance.Normal.Options.UseFont = true;
            tileItemElement3.Text = "📝";
            tileItemElement3.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleRight;
            this.tileNotGiris.Elements.Add(tileItemElement1);
            this.tileNotGiris.Elements.Add(tileItemElement2);
            this.tileNotGiris.Elements.Add(tileItemElement3);
            this.tileNotGiris.ItemSize = DevExpress.XtraEditors.TileItemSize.Wide;
            this.tileNotGiris.Name = "tileNotGiris";
            // 
            // tileDevamsizlikEkle
            // 
            this.tileDevamsizlikEkle.AppearanceItem.Normal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.tileDevamsizlikEkle.AppearanceItem.Normal.Options.UseBackColor = true;
            tileItemElement4.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            tileItemElement4.Appearance.Normal.Options.UseFont = true;
            tileItemElement4.Text = "YOKLAMA";
            tileItemElement4.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.TopLeft;
            tileItemElement5.Text = "Giriş";
            tileItemElement5.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.BottomLeft;
            tileItemElement6.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI Emoji", 50F);
            tileItemElement6.Appearance.Normal.Options.UseFont = true;
            tileItemElement6.Text = "🚫";
            tileItemElement6.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleRight;
            this.tileDevamsizlikEkle.Elements.Add(tileItemElement4);
            this.tileDevamsizlikEkle.Elements.Add(tileItemElement5);
            this.tileDevamsizlikEkle.Elements.Add(tileItemElement6);
            this.tileDevamsizlikEkle.ItemSize = DevExpress.XtraEditors.TileItemSize.Wide;
            this.tileDevamsizlikEkle.Name = "tileDevamsizlikEkle";
            // 
            // tileDersProgramiDuzenle
            // 
            this.tileDersProgramiDuzenle.AppearanceItem.Normal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.tileDersProgramiDuzenle.AppearanceItem.Normal.Options.UseBackColor = true;
            tileItemElement7.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            tileItemElement7.Appearance.Normal.Options.UseFont = true;
            tileItemElement7.Text = "PROGRAM";
            tileItemElement7.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.TopLeft;
            tileItemElement8.Text = "Düzenle";
            tileItemElement8.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.BottomLeft;
            tileItemElement9.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI Emoji", 50F);
            tileItemElement9.Appearance.Normal.Options.UseFont = true;
            tileItemElement9.Text = "📅";
            tileItemElement9.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleRight;
            this.tileDersProgramiDuzenle.Elements.Add(tileItemElement7);
            this.tileDersProgramiDuzenle.Elements.Add(tileItemElement8);
            this.tileDersProgramiDuzenle.Elements.Add(tileItemElement9);
            this.tileDersProgramiDuzenle.ItemSize = DevExpress.XtraEditors.TileItemSize.Wide;
            this.tileDersProgramiDuzenle.Name = "tileDersProgramiDuzenle";
            // 
            // tilePdfYukle
            // 
            this.tilePdfYukle.AppearanceItem.Normal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.tilePdfYukle.AppearanceItem.Normal.Options.UseBackColor = true;
            tileItemElement10.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            tileItemElement10.Appearance.Normal.Options.UseFont = true;
            tileItemElement10.Text = "MATERYAL";
            tileItemElement10.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.TopLeft;
            tileItemElement11.Text = "Yükle";
            tileItemElement11.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.BottomLeft;
            tileItemElement12.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI Emoji", 50F);
            tileItemElement12.Appearance.Normal.Options.UseFont = true;
            tileItemElement12.Text = "📎";
            tileItemElement12.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleRight;
            this.tilePdfYukle.Elements.Add(tileItemElement10);
            this.tilePdfYukle.Elements.Add(tileItemElement11);
            this.tilePdfYukle.Elements.Add(tileItemElement12);
            this.tilePdfYukle.ItemSize = DevExpress.XtraEditors.TileItemSize.Wide;
            this.tilePdfYukle.Name = "tilePdfYukle";
            // 
            // tileMateryalOgretmen
            // 
            this.tileMateryalOgretmen.AppearanceItem.Normal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.tileMateryalOgretmen.AppearanceItem.Normal.Options.UseBackColor = true;
            tileItemElement13.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            tileItemElement13.Appearance.Normal.Options.UseFont = true;
            tileItemElement13.Text = "LİSTE";
            tileItemElement13.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.TopLeft;
            tileItemElement14.Text = "Dosyalar";
            tileItemElement14.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.BottomLeft;
            tileItemElement15.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI Emoji", 50F);
            tileItemElement15.Appearance.Normal.Options.UseFont = true;
            tileItemElement15.Text = "📂";
            tileItemElement15.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleRight;
            this.tileMateryalOgretmen.Elements.Add(tileItemElement13);
            this.tileMateryalOgretmen.Elements.Add(tileItemElement14);
            this.tileMateryalOgretmen.Elements.Add(tileItemElement15);
            this.tileMateryalOgretmen.ItemSize = DevExpress.XtraEditors.TileItemSize.Wide;
            this.tileMateryalOgretmen.Name = "tileMateryalOgretmen";
            // 
            // groupOgrenci
            // 
            this.groupOgrenci.Items.Add(this.tileChatbot);
            this.groupOgrenci.Items.Add(this.tileNotlarim);
            this.groupOgrenci.Items.Add(this.tileDevamsizlikDurumu);
            this.groupOgrenci.Items.Add(this.tileDersProgramiGor);
            this.groupOgrenci.Items.Add(this.tileMateryalOgrenci);
            this.groupOgrenci.Name = "groupOgrenci";
            this.groupOgrenci.Text = "PORTAL";
            // 
            // tileChatbot
            // 
            this.tileChatbot.AppearanceItem.Normal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
            this.tileChatbot.AppearanceItem.Normal.Options.UseBackColor = true;
            tileItemElement16.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            tileItemElement16.Appearance.Normal.Options.UseFont = true;
            tileItemElement16.Text = "AI ASİSTAN\n🤖";
            tileItemElement16.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleCenter;
            tileItemElement17.Text = "Sohbet Başlat";
            tileItemElement17.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.BottomCenter;
            this.tileChatbot.Elements.Add(tileItemElement16);
            this.tileChatbot.Elements.Add(tileItemElement17);
            this.tileChatbot.ItemSize = DevExpress.XtraEditors.TileItemSize.Large;
            this.tileChatbot.Name = "tileChatbot";
            // 
            // tileNotlarim
            // 
            this.tileNotlarim.AppearanceItem.Normal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            this.tileNotlarim.AppearanceItem.Normal.Options.UseBackColor = true;
            tileItemElement18.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            tileItemElement18.Appearance.Normal.Options.UseFont = true;
            tileItemElement18.Text = "NOTLARIM";
            tileItemElement18.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.TopLeft;
            tileItemElement19.Text = "Sonuçlar";
            tileItemElement19.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.BottomLeft;
            tileItemElement20.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI", 50F, System.Drawing.FontStyle.Bold);
            tileItemElement20.Appearance.Normal.Options.UseFont = true;
            tileItemElement20.Text = "A+";
            tileItemElement20.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleRight;
            this.tileNotlarim.Elements.Add(tileItemElement18);
            this.tileNotlarim.Elements.Add(tileItemElement19);
            this.tileNotlarim.Elements.Add(tileItemElement20);
            this.tileNotlarim.ItemSize = DevExpress.XtraEditors.TileItemSize.Wide;
            this.tileNotlarim.Name = "tileNotlarim";
            // 
            // tileDevamsizlikDurumu
            // 
            this.tileDevamsizlikDurumu.AppearanceItem.Normal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(84)))), ((int)(((byte)(0)))));
            this.tileDevamsizlikDurumu.AppearanceItem.Normal.Options.UseBackColor = true;
            tileItemElement21.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            tileItemElement21.Appearance.Normal.Options.UseFont = true;
            tileItemElement21.Text = "DEVAMSIZLIK";
            tileItemElement21.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.TopLeft;
            tileItemElement22.Text = "Durum";
            tileItemElement22.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.BottomLeft;
            tileItemElement23.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI Emoji", 50F);
            tileItemElement23.Appearance.Normal.Options.UseFont = true;
            tileItemElement23.Text = "🚶";
            tileItemElement23.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleRight;
            this.tileDevamsizlikDurumu.Elements.Add(tileItemElement21);
            this.tileDevamsizlikDurumu.Elements.Add(tileItemElement22);
            this.tileDevamsizlikDurumu.Elements.Add(tileItemElement23);
            this.tileDevamsizlikDurumu.ItemSize = DevExpress.XtraEditors.TileItemSize.Wide;
            this.tileDevamsizlikDurumu.Name = "tileDevamsizlikDurumu";
            // 
            // tileDersProgramiGor
            // 
            this.tileDersProgramiGor.AppearanceItem.Normal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.tileDersProgramiGor.AppearanceItem.Normal.Options.UseBackColor = true;
            tileItemElement24.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            tileItemElement24.Appearance.Normal.Options.UseFont = true;
            tileItemElement24.Text = "PROGRAM";
            tileItemElement24.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.TopLeft;
            tileItemElement25.Text = "Haftalık";
            tileItemElement25.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.BottomLeft;
            tileItemElement26.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI Emoji", 50F);
            tileItemElement26.Appearance.Normal.Options.UseFont = true;
            tileItemElement26.Text = "🗓️";
            tileItemElement26.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleRight;
            this.tileDersProgramiGor.Elements.Add(tileItemElement24);
            this.tileDersProgramiGor.Elements.Add(tileItemElement25);
            this.tileDersProgramiGor.Elements.Add(tileItemElement26);
            this.tileDersProgramiGor.ItemSize = DevExpress.XtraEditors.TileItemSize.Wide;
            this.tileDersProgramiGor.Name = "tileDersProgramiGor";
            // 
            // tileMateryalOgrenci
            // 
            this.tileMateryalOgrenci.AppearanceItem.Normal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.tileMateryalOgrenci.AppearanceItem.Normal.Options.UseBackColor = true;
            tileItemElement27.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            tileItemElement27.Appearance.Normal.Options.UseFont = true;
            tileItemElement27.Text = "İÇERİKLER";
            tileItemElement27.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.TopLeft;
            tileItemElement28.Text = "PDF";
            tileItemElement28.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.BottomLeft;
            tileItemElement29.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI Emoji", 50F);
            tileItemElement29.Appearance.Normal.Options.UseFont = true;
            tileItemElement29.Text = "📚";
            tileItemElement29.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleRight;
            this.tileMateryalOgrenci.Elements.Add(tileItemElement27);
            this.tileMateryalOgrenci.Elements.Add(tileItemElement28);
            this.tileMateryalOgrenci.Elements.Add(tileItemElement29);
            this.tileMateryalOgrenci.ItemSize = DevExpress.XtraEditors.TileItemSize.Wide;
            this.tileMateryalOgrenci.Name = "tileMateryalOgrenci";
            // 
            // groupVeli
            // 
            this.groupVeli.Items.Add(this.tileVeliNotlar);
            this.groupVeli.Items.Add(this.tileVeliDevamsizlik);
            this.groupVeli.Name = "groupVeli";
            this.groupVeli.Text = "DURUM";
            // 
            // tileVeliNotlar
            // 
            this.tileVeliNotlar.AppearanceItem.Normal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.tileVeliNotlar.AppearanceItem.Normal.Options.UseBackColor = true;
            tileItemElement30.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            tileItemElement30.Appearance.Normal.Options.UseFont = true;
            tileItemElement30.Text = "ÖĞRENCİ\nNOTLARI";
            tileItemElement30.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleLeft;
            tileItemElement31.Text = "Detaylar >";
            tileItemElement31.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.BottomLeft;
            tileItemElement32.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI Emoji", 50F);
            tileItemElement32.Appearance.Normal.Options.UseFont = true;
            tileItemElement32.Text = "📊";
            tileItemElement32.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleRight;
            this.tileVeliNotlar.Elements.Add(tileItemElement30);
            this.tileVeliNotlar.Elements.Add(tileItemElement31);
            this.tileVeliNotlar.Elements.Add(tileItemElement32);
            this.tileVeliNotlar.ItemSize = DevExpress.XtraEditors.TileItemSize.Wide;
            this.tileVeliNotlar.Name = "tileVeliNotlar";
            // 
            // tileVeliDevamsizlik
            // 
            this.tileVeliDevamsizlik.AppearanceItem.Normal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(48)))), ((int)(((byte)(49)))));
            this.tileVeliDevamsizlik.AppearanceItem.Normal.Options.UseBackColor = true;
            tileItemElement33.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            tileItemElement33.Appearance.Normal.Options.UseFont = true;
            tileItemElement33.Text = "DEVAMSIZLIK\nDURUMU";
            tileItemElement33.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleLeft;
            tileItemElement34.Text = "Detaylar >";
            tileItemElement34.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.BottomLeft;
            tileItemElement35.Appearance.Normal.Font = new System.Drawing.Font("Segoe UI Emoji", 50F);
            tileItemElement35.Appearance.Normal.Options.UseFont = true;
            tileItemElement35.Text = "❗";
            tileItemElement35.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.MiddleRight;
            this.tileVeliDevamsizlik.Elements.Add(tileItemElement33);
            this.tileVeliDevamsizlik.Elements.Add(tileItemElement34);
            this.tileVeliDevamsizlik.Elements.Add(tileItemElement35);
            this.tileVeliDevamsizlik.ItemSize = DevExpress.XtraEditors.TileItemSize.Wide;
            this.tileVeliDevamsizlik.Name = "tileVeliDevamsizlik";
            // 
            // AnaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1633, 985);
            this.Controls.Add(this.tileControlAna);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlSolBilgi);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Akıllı Eğitim Otomasyonu";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.pnlHeader)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.peProfil.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSolBilgi)).EndInit();
            this.pnlSolBilgi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpMotivasyon)).EndInit();
            this.grpMotivasyon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpTrend)).EndInit();
            this.grpTrend.ResumeLayout(false);
            this.grpTrend.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpDevamsizlik)).EndInit();
            this.grpDevamsizlik.ResumeLayout(false);
            this.grpDevamsizlik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpBasari)).EndInit();
            this.grpBasari.ResumeLayout(false);
            this.grpBasari.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.progBasari.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSag)).EndInit();
            this.pnlSag.ResumeLayout(false);
            this.pnlSag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupDuyurular)).EndInit();
            this.groupDuyurular.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.separatorControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calendarControl1.CalendarTimeProperties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}