namespace Ml_Math_Image_Prossess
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
            pbImage = new PictureBox();
            btnLoad = new Button();
            btnProcess = new Button();
            btnPredict = new Button();
            lblResult = new Label();
            ((System.ComponentModel.ISupportInitialize)pbImage).BeginInit();
            SuspendLayout();
            // 
            // pbImage
            // 
            pbImage.Location = new Point(275, 105);
            pbImage.Name = "pbImage";
            pbImage.Size = new Size(125, 62);
            pbImage.SizeMode = PictureBoxSizeMode.Zoom;
            pbImage.TabIndex = 0;
            pbImage.TabStop = false;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(532, 62);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(94, 29);
            btnLoad.TabIndex = 1;
            btnLoad.Text = "Görüntü Seç";
            btnLoad.UseVisualStyleBackColor = true;
            // 
            // btnProcess
            // 
            btnProcess.Location = new Point(574, 109);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(94, 29);
            btnProcess.TabIndex = 2;
            btnProcess.Text = "Gri Tonla";
            btnProcess.UseVisualStyleBackColor = true;
            // 
            // btnPredict
            // 
            btnPredict.Location = new Point(634, 176);
            btnPredict.Name = "btnPredict";
            btnPredict.Size = new Size(94, 29);
            btnPredict.TabIndex = 3;
            btnPredict.Text = "ML ile Tahmin Et";
            btnPredict.UseVisualStyleBackColor = true;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(467, 300);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(173, 20);
            lblResult.TabIndex = 4;
            lblResult.Text = "Sonuç burada görünecek";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnPredict);
            Controls.Add(btnProcess);
            Controls.Add(btnLoad);
            Controls.Add(pbImage);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pbImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbImage;
        private Button btnLoad;
        private Button btnProcess;
        private Button btnPredict;
        private Label lblResult;
    }
}
