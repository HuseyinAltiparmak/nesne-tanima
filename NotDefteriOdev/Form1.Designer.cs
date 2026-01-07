partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem dosyaToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem yeniToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem açToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem kaydetToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem farklıKaydetToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ToolStripMenuItem çıkışToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem düzenleToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem kesToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem kopyalaToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem yapıştırToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem silToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem biçimToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem yazıTipiToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem renkToolStripMenuItem;
    private System.Windows.Forms.RichTextBox richTextBox1;
    private System.Windows.Forms.StatusStrip statusStrip1;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
    private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    private System.Windows.Forms.OpenFileDialog openFileDialog1;
    private System.Windows.Forms.FontDialog fontDialog1;
    private System.Windows.Forms.ColorDialog colorDialog1;
    private System.Windows.Forms.ToolStripMenuItem görünümToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem wordKaydırmaToolStripMenuItem;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.menuStrip1 = new System.Windows.Forms.MenuStrip();
        this.dosyaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.yeniToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.açToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.kaydetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.farklıKaydetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
        this.çıkışToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.düzenleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.kesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.kopyalaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.yapıştırToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.silToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.biçimToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.yazıTipiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.renkToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.görünümToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.wordKaydırmaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.richTextBox1 = new System.Windows.Forms.RichTextBox();
        this.statusStrip1 = new System.Windows.Forms.StatusStrip();
        this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
        this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
        this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
        this.fontDialog1 = new System.Windows.Forms.FontDialog();
        this.colorDialog1 = new System.Windows.Forms.ColorDialog();
        this.menuStrip1.SuspendLayout();
        this.statusStrip1.SuspendLayout();
        this.SuspendLayout();

        this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dosyaToolStripMenuItem,
            this.düzenleToolStripMenuItem,
            this.biçimToolStripMenuItem,
            this.görünümToolStripMenuItem});
        this.menuStrip1.Location = new System.Drawing.Point(0, 0);
        this.menuStrip1.Name = "menuStrip1";
        this.menuStrip1.Size = new System.Drawing.Size(800, 24);
        this.menuStrip1.TabIndex = 0;
        this.menuStrip1.Text = "menuStrip1";

        this.dosyaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yeniToolStripMenuItem,
            this.açToolStripMenuItem,
            this.kaydetToolStripMenuItem,
            this.farklıKaydetToolStripMenuItem,
            this.toolStripSeparator1,
            this.çıkışToolStripMenuItem});
        this.dosyaToolStripMenuItem.Name = "dosyaToolStripMenuItem";
        this.dosyaToolStripMenuItem.Size = new System.Drawing.Size(51, 20);
        this.dosyaToolStripMenuItem.Text = "Dosya";

        this.yeniToolStripMenuItem.Name = "yeniToolStripMenuItem";
        this.yeniToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
        this.yeniToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.yeniToolStripMenuItem.Text = "Yeni";
        this.yeniToolStripMenuItem.Click += new System.EventHandler(this.yeniToolStripMenuItem_Click);

        this.açToolStripMenuItem.Name = "açToolStripMenuItem";
        this.açToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
        this.açToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.açToolStripMenuItem.Text = "Aç";
        this.açToolStripMenuItem.Click += new System.EventHandler(this.açToolStripMenuItem_Click);

        this.kaydetToolStripMenuItem.Name = "kaydetToolStripMenuItem";
        this.kaydetToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
        this.kaydetToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.kaydetToolStripMenuItem.Text = "Kaydet";
        this.kaydetToolStripMenuItem.Click += new System.EventHandler(this.kaydetToolStripMenuItem_Click);

        this.farklıKaydetToolStripMenuItem.Name = "farklıKaydetToolStripMenuItem";
        this.farklıKaydetToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.farklıKaydetToolStripMenuItem.Text = "Farklı Kaydet";
        this.farklıKaydetToolStripMenuItem.Click += new System.EventHandler(this.farklıKaydetToolStripMenuItem_Click);

        this.toolStripSeparator1.Name = "toolStripSeparator1";
        this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);

        this.çıkışToolStripMenuItem.Name = "çıkışToolStripMenuItem";
        this.çıkışToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.çıkışToolStripMenuItem.Text = "Çıkış";
        this.çıkışToolStripMenuItem.Click += new System.EventHandler(this.çıkışToolStripMenuItem_Click);

        this.düzenleToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.kesToolStripMenuItem,
            this.kopyalaToolStripMenuItem,
            this.yapıştırToolStripMenuItem,
            this.silToolStripMenuItem});
        this.düzenleToolStripMenuItem.Name = "düzenleToolStripMenuItem";
        this.düzenleToolStripMenuItem.Size = new System.Drawing.Size(62, 20);
        this.düzenleToolStripMenuItem.Text = "Düzenle";

        this.kesToolStripMenuItem.Name = "kesToolStripMenuItem";
        this.kesToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
        this.kesToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.kesToolStripMenuItem.Text = "Kes";
        this.kesToolStripMenuItem.Click += new System.EventHandler(this.kesToolStripMenuItem_Click);

        this.kopyalaToolStripMenuItem.Name = "kopyalaToolStripMenuItem";
        this.kopyalaToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
        this.kopyalaToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.kopyalaToolStripMenuItem.Text = "Kopyala";
        this.kopyalaToolStripMenuItem.Click += new System.EventHandler(this.kopyalaToolStripMenuItem_Click);

        this.yapıştırToolStripMenuItem.Name = "yapıştırToolStripMenuItem";
        this.yapıştırToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
        this.yapıştırToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.yapıştırToolStripMenuItem.Text = "Yapıştır";
        this.yapıştırToolStripMenuItem.Click += new System.EventHandler(this.yapıştırToolStripMenuItem_Click);

        this.silToolStripMenuItem.Name = "silToolStripMenuItem";
        this.silToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Delete;
        this.silToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.silToolStripMenuItem.Text = "Sil";
        this.silToolStripMenuItem.Click += new System.EventHandler(this.silToolStripMenuItem_Click);

        this.biçimToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yazıTipiToolStripMenuItem,
            this.renkToolStripMenuItem});
        this.biçimToolStripMenuItem.Name = "biçimToolStripMenuItem";
        this.biçimToolStripMenuItem.Size = new System.Drawing.Size(52, 20);
        this.biçimToolStripMenuItem.Text = "Biçim";

        this.yazıTipiToolStripMenuItem.Name = "yazıTipiToolStripMenuItem";
        this.yazıTipiToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.yazıTipiToolStripMenuItem.Text = "Yazı Tipi";
        this.yazıTipiToolStripMenuItem.Click += new System.EventHandler(this.yazıTipiToolStripMenuItem_Click);

        this.renkToolStripMenuItem.Name = "renkToolStripMenuItem";
        this.renkToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.renkToolStripMenuItem.Text = "Renk";
        this.renkToolStripMenuItem.Click += new System.EventHandler(this.renkToolStripMenuItem_Click);

        this.görünümToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.wordKaydırmaToolStripMenuItem});
        this.görünümToolStripMenuItem.Name = "görünümToolStripMenuItem";
        this.görünümToolStripMenuItem.Size = new System.Drawing.Size(70, 20);
        this.görünümToolStripMenuItem.Text = "Görünüm";

        this.wordKaydırmaToolStripMenuItem.Name = "wordKaydırmaToolStripMenuItem";
        this.wordKaydırmaToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
        this.wordKaydırmaToolStripMenuItem.Text = "Word Kaydırma";
        this.wordKaydırmaToolStripMenuItem.Click += new System.EventHandler(this.wordKaydırmaToolStripMenuItem_Click);

        this.richTextBox1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.richTextBox1.Location = new System.Drawing.Point(0, 24);
        this.richTextBox1.Name = "richTextBox1";
        this.richTextBox1.Size = new System.Drawing.Size(800, 402);
        this.richTextBox1.TabIndex = 1;
        this.richTextBox1.Text = "";
        this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);

        this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
        this.statusStrip1.Location = new System.Drawing.Point(0, 426);
        this.statusStrip1.Name = "statusStrip1";
        this.statusStrip1.Size = new System.Drawing.Size(800, 24);
        this.statusStrip1.TabIndex = 2;
        this.statusStrip1.Text = "statusStrip1";

        this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
        this.toolStripStatusLabel1.Size = new System.Drawing.Size(118, 19);
        this.toolStripStatusLabel1.Text = "toolStripStatusLabel1";

        this.openFileDialog1.FileName = "openFileDialog1";
        this.openFileDialog1.Filter = "Metin Dosyaları|*.txt|Tüm Dosyalar|*.*";

        this.saveFileDialog1.Filter = "Metin Dosyaları|*.txt|Tüm Dosyalar|*.*";

        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 450);
        this.Controls.Add(this.richTextBox1);
        this.Controls.Add(this.statusStrip1);
        this.Controls.Add(this.menuStrip1);
        this.MainMenuStrip = this.menuStrip1;
        this.Name = "Form1";
        this.Text = "Not Defteri";
        this.menuStrip1.ResumeLayout(false);
        this.menuStrip1.PerformLayout();
        this.statusStrip1.ResumeLayout(false);
        this.statusStrip1.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}