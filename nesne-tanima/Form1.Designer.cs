namespace nesne_tanima
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pbKamera = new PictureBox();
            btnBaslatDurdur = new Button();
            ((System.ComponentModel.ISupportInitialize)pbKamera).BeginInit();
            SuspendLayout();
            // 
            // pbKamera
            // 
            pbKamera.Dock = DockStyle.Fill;
            pbKamera.Location = new Point(0, 0);
            pbKamera.Name = "pbKamera";
            pbKamera.Size = new Size(800, 450);
            pbKamera.TabIndex = 0;
            pbKamera.TabStop = false;
            // 
            // btnBaslatDurdur
            // 
            btnBaslatDurdur.Location = new Point(12, 12);
            btnBaslatDurdur.Name = "btnBaslatDurdur";
            btnBaslatDurdur.Size = new Size(94, 29);
            btnBaslatDurdur.TabIndex = 1;
            btnBaslatDurdur.Text = "button1";
            btnBaslatDurdur.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBaslatDurdur);
            Controls.Add(pbKamera);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pbKamera).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pbKamera;
        private Button btnBaslatDurdur;
    }
}
