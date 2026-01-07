namespace AkıllıEgitim
{
    partial class Form1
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
            this.txtKadi = new DevExpress.XtraEditors.TextEdit();
            this.Form1layoutControl1ConvertedLayout = new DevExpress.XtraLayout.LayoutControl();
            this.btnGiris = new DevExpress.XtraEditors.SimpleButton();
            this.txtSifre = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.btnGirisitem = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtKadiitem = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtSifreitem = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.txtKadi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Form1layoutControl1ConvertedLayout)).BeginInit();
            this.Form1layoutControl1ConvertedLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnGirisitem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKadiitem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifreitem)).BeginInit();
            this.SuspendLayout();
            // 
            // txtKadi
            // 
            this.txtKadi.Location = new System.Drawing.Point(334, 12);
            this.txtKadi.Name = "txtKadi";
            this.txtKadi.Size = new System.Drawing.Size(391, 22);
            this.txtKadi.StyleController = this.Form1layoutControl1ConvertedLayout;
            this.txtKadi.TabIndex = 0;
            this.txtKadi.EditValueChanged += new System.EventHandler(this.textEdit1_EditValueChanged);
            // 
            // Form1layoutControl1ConvertedLayout
            // 
            this.Form1layoutControl1ConvertedLayout.Controls.Add(this.btnGiris);
            this.Form1layoutControl1ConvertedLayout.Controls.Add(this.txtKadi);
            this.Form1layoutControl1ConvertedLayout.Controls.Add(this.txtSifre);
            this.Form1layoutControl1ConvertedLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Form1layoutControl1ConvertedLayout.Location = new System.Drawing.Point(0, 0);
            this.Form1layoutControl1ConvertedLayout.Name = "Form1layoutControl1ConvertedLayout";
            this.Form1layoutControl1ConvertedLayout.Root = this.layoutControlGroup1;
            this.Form1layoutControl1ConvertedLayout.Size = new System.Drawing.Size(737, 342);
            this.Form1layoutControl1ConvertedLayout.TabIndex = 5;
            // 
            // btnGiris
            // 
            this.btnGiris.Location = new System.Drawing.Point(12, 57);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(713, 27);
            this.btnGiris.StyleController = this.Form1layoutControl1ConvertedLayout;
            this.btnGiris.TabIndex = 2;
            this.btnGiris.Text = "Giriş Yap";
            // 
            // txtSifre
            // 
            this.txtSifre.Location = new System.Drawing.Point(12, 12);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(238, 22);
            this.txtSifre.StyleController = this.Form1layoutControl1ConvertedLayout;
            this.txtSifre.TabIndex = 1;
            this.txtSifre.EditValueChanged += new System.EventHandler(this.txtSifre_EditValueChanged);
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.btnGirisitem,
            this.txtKadiitem,
            this.txtSifreitem});
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new System.Drawing.Size(737, 342);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // btnGirisitem
            // 
            this.btnGirisitem.Control = this.btnGiris;
            this.btnGirisitem.Location = new System.Drawing.Point(0, 26);
            this.btnGirisitem.Name = "btnGirisitem";
            this.btnGirisitem.Size = new System.Drawing.Size(717, 296);
            this.btnGirisitem.Text = "Şifre";
            this.btnGirisitem.TextLocation = DevExpress.Utils.Locations.Top;
            this.btnGirisitem.TextSize = new System.Drawing.Size(68, 16);
            // 
            // txtKadiitem
            // 
            this.txtKadiitem.Control = this.txtKadi;
            this.txtKadiitem.Location = new System.Drawing.Point(242, 0);
            this.txtKadiitem.Name = "txtKadiitem";
            this.txtKadiitem.Size = new System.Drawing.Size(475, 26);
            this.txtKadiitem.Text = "Kullanıcı Adı";
            this.txtKadiitem.TextLocation = DevExpress.Utils.Locations.Left;
            this.txtKadiitem.TextSize = new System.Drawing.Size(68, 16);
            // 
            // txtSifreitem
            // 
            this.txtSifreitem.Control = this.txtSifre;
            this.txtSifreitem.Location = new System.Drawing.Point(0, 0);
            this.txtSifreitem.Name = "txtSifreitem";
            this.txtSifreitem.Size = new System.Drawing.Size(242, 26);
            this.txtSifreitem.TextSize = new System.Drawing.Size(0, 0);
            this.txtSifreitem.TextVisible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(737, 342);
            this.Controls.Add(this.Form1layoutControl1ConvertedLayout);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtKadi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Form1layoutControl1ConvertedLayout)).EndInit();
            this.Form1layoutControl1ConvertedLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtSifre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnGirisitem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKadiitem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSifreitem)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit txtKadi;
        private DevExpress.XtraEditors.TextEdit txtSifre;
        private DevExpress.XtraEditors.SimpleButton btnGiris;
        private DevExpress.XtraLayout.LayoutControl Form1layoutControl1ConvertedLayout;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem btnGirisitem;
        private DevExpress.XtraLayout.LayoutControlItem txtKadiitem;
        private DevExpress.XtraLayout.LayoutControlItem txtSifreitem;
    }
}

