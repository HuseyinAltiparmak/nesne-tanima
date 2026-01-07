using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace MLImageProcessor
{
    public partial class Form1 : Form
    {
        // ML.NET bileþenleri
        private MLContext mlContext;

        // Resim deðiþkenleri
        private Bitmap originalImage;
        private Bitmap processedImage;
        private string currentImagePath;

        public Form1()
        {
            InitializeComponent();
            InitializeML();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Form yüklendiðinde yapýlacak iþlemler
            progressBar1.Visible = false;
            txtResult.Text = "Hoþgeldiniz! Resim yüklemek için 'Resim Yükle' butonunu kullanýn." + Environment.NewLine;
        }

        private void InitializeML()
        {
            try
            {
                mlContext = new MLContext();
                txtResult.AppendText("ML.NET baþlatýldý." + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ML baþlatma hatasý: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Resim yükleme butonu
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            try
            {
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    currentImagePath = openFileDialog1.FileName;

                    // Resmi yükle
                    originalImage = new Bitmap(currentImagePath);
                    pictureBoxInput.Image = originalImage;
                    pictureBoxOutput.Image = null;

                    txtResult.AppendText($"Resim yüklendi: {Path.GetFileName(currentImagePath)}" + Environment.NewLine);
                    txtResult.AppendText($"Boyut: {originalImage.Width}x{originalImage.Height}" + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Resim yükleme hatasý: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Ön iþleme butonu
        private void btnPreprocess_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Lütfen önce bir resim yükleyin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                progressBar1.Visible = true;
                progressBar1.Value = 0;

                // 1. Gri tonlama
                processedImage = ConvertToGrayscale(originalImage);
                progressBar1.Value = 25;

                // 2. Yeniden boyutlandýrma
                processedImage = ResizeImage(processedImage, 224, 224);
                progressBar1.Value = 50;

                // 3. Kenar tespiti
                processedImage = DetectEdges(processedImage);
                progressBar1.Value = 75;

                // 4. Histogram eþitleme
                processedImage = ApplyHistogramEqualization(processedImage);
                progressBar1.Value = 100;

                pictureBoxOutput.Image = processedImage;
                txtResult.AppendText("Ön iþleme tamamlandý." + Environment.NewLine);

                // ProgressBar'ý gizle
                System.Threading.Timer timer = null;
                timer = new System.Threading.Timer((state) =>
                {
                    progressBar1.Visible = false;
                    timer?.Dispose();
                }, null, 1000, System.Threading.Timeout.Infinite);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ön iþleme hatasý: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                progressBar1.Visible = false;
            }
        }

        // Sýnýflandýrma butonu
        private void btnClassify_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Lütfen önce bir resim yükleyin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                txtResult.AppendText("Basit sýnýflandýrma yapýlýyor..." + Environment.NewLine);

                // Özellik çýkarýmý yap
                var features = ExtractImageFeatures(originalImage);

                // Basit bir kural tabanlý sýnýflandýrma
                string classification = SimpleClassify(features);

                txtResult.AppendText($"Sýnýflandýrma Sonucu: {classification}" + Environment.NewLine);
                txtResult.AppendText("Sýnýflandýrma tamamlandý." + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sýnýflandýrma hatasý: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nesne tespiti butonu
        private void btnDetectObjects_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Lütfen önce bir resim yükleyin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                txtResult.AppendText("Nesne tespiti baþlatýlýyor..." + Environment.NewLine);

                // Orijinal resmin kopyasýný al
                processedImage = (Bitmap)originalImage.Clone();

                // Basit nesne tespiti uygula
                DetectObjectsByColor(processedImage);

                pictureBoxOutput.Image = processedImage;
                txtResult.AppendText("Nesne tespiti tamamlandý. Kýrmýzý kutular tespit edilen nesneleri gösterir." + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nesne tespiti hatasý: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sonuç kaydetme butonu
        private void btnSaveResult_Click(object sender, EventArgs e)
        {
            if (processedImage == null)
            {
                MessageBox.Show("Kaydedilecek iþlenmiþ resim bulunamadý.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "JPEG Image|*.jpg|PNG Image|*.png|Bitmap Image|*.bmp";
                saveDialog.Title = "Resmi Kaydet";
                saveDialog.FileName = "processed_image";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string extension = Path.GetExtension(saveDialog.FileName).ToLower();
                    ImageFormat format = ImageFormat.Jpeg;

                    switch (extension)
                    {
                        case ".png":
                            format = ImageFormat.Png;
                            break;
                        case ".bmp":
                            format = ImageFormat.Bmp;
                            break;
                    }

                    processedImage.Save(saveDialog.FileName, format);
                    txtResult.AppendText($"Resim kaydedildi: {saveDialog.FileName}" + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kaydetme hatasý: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sýfýrlama butonu
        private void btnReset_Click(object sender, EventArgs e)
        {
            pictureBoxInput.Image = null;
            pictureBoxOutput.Image = null;
            originalImage?.Dispose();
            processedImage?.Dispose();
            originalImage = null;
            processedImage = null;
            txtResult.Clear();
            progressBar1.Value = 0;
            txtResult.Text = "Sistem sýfýrlandý. Yeni resim yükleyebilirsiniz." + Environment.NewLine;
        }

        #region Yardýmcý Metodlar

        private Bitmap ConvertToGrayscale(Bitmap original)
        {
            Bitmap grayScale = new Bitmap(original.Width, original.Height);

            for (int x = 0; x < original.Width; x++)
            {
                for (int y = 0; y < original.Height; y++)
                {
                    Color originalColor = original.GetPixel(x, y);
                    int grayScaleValue = (int)((originalColor.R * 0.3) +
                                               (originalColor.G * 0.59) +
                                               (originalColor.B * 0.11));
                    Color grayColor = Color.FromArgb(grayScaleValue, grayScaleValue, grayScaleValue);
                    grayScale.SetPixel(x, y, grayColor);
                }
            }

            return grayScale;
        }

        private Bitmap ResizeImage(Bitmap image, int width, int height)
        {
            Bitmap resizedImage = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(resizedImage))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(image, 0, 0, width, height);
            }
            return resizedImage;
        }

        private Bitmap DetectEdges(Bitmap image)
        {
            Bitmap edgeImage = new Bitmap(image.Width, image.Height);

            for (int x = 1; x < image.Width - 1; x++)
            {
                for (int y = 1; y < image.Height - 1; y++)
                {
                    Color center = image.GetPixel(x, y);
                    Color right = image.GetPixel(x + 1, y);
                    Color bottom = image.GetPixel(x, y + 1);

                    int diffX = Math.Abs(center.R - right.R);
                    int diffY = Math.Abs(center.R - bottom.R);

                    int edgeValue = Math.Min(255, diffX + diffY);
                    edgeImage.SetPixel(x, y, Color.FromArgb(edgeValue, edgeValue, edgeValue));
                }
            }

            return edgeImage;
        }

        private Bitmap ApplyHistogramEqualization(Bitmap image)
        {
            Bitmap result = new Bitmap(image.Width, image.Height);

            // Histogram hesapla
            int[] histogram = new int[256];
            for (int x = 0; x < image.Width; x++)
            {
                for (int y = 0; y < image.Height; y++)
                {
                    Color pixel = image.GetPixel(x, y);
                    histogram[pixel.R]++; // R, G, B ayný olduðu için R'yi kullan
                }
            }

            // Kümülatif histogram
            int[] cumulativeHistogram = new int[256];
            cumulativeHistogram[0] = histogram[0];
            for (int i = 1; i < 256; i++)
            {
                cumulativeHistogram[i] = cumulativeHistogram[i - 1] + histogram[i];
            }

            // Histogram eþitleme uygula
            int totalPixels = image.Width * image.Height;
            for (int x = 0; x < image.Width; x++)
            {
                for (int y = 0; y < image.Height; y++)
                {
                    Color pixel = image.GetPixel(x, y);
                    int intensity = pixel.R;
                    int newIntensity = (int)((cumulativeHistogram[intensity] / (float)totalPixels) * 255);
                    newIntensity = Math.Max(0, Math.Min(255, newIntensity));
                    result.SetPixel(x, y, Color.FromArgb(newIntensity, newIntensity, newIntensity));
                }
            }

            return result;
        }

        private void DetectObjectsByColor(Bitmap image)
        {
            using (Graphics g = Graphics.FromImage(image))
            {
                Pen redPen = new Pen(Color.Red, 2);
                SolidBrush transparentRed = new SolidBrush(Color.FromArgb(50, Color.Red));

                // Resmi 50x50 bloklara böl ve analiz et
                int blockSize = 50;
                for (int x = 0; x < image.Width - blockSize; x += blockSize / 2)
                {
                    for (int y = 0; y < image.Height - blockSize; y += blockSize / 2)
                    {
                        // Blok için ortalama renk hesapla
                        int totalR = 0, totalG = 0, totalB = 0;
                        int count = 0;

                        for (int i = 0; i < blockSize; i++)
                        {
                            for (int j = 0; j < blockSize; j++)
                            {
                                if (x + i < image.Width && y + j < image.Height)
                                {
                                    Color pixel = image.GetPixel(x + i, y + j);
                                    totalR += pixel.R;
                                    totalG += pixel.G;
                                    totalB += pixel.B;
                                    count++;
                                }
                            }
                        }

                        if (count > 0)
                        {
                            int avgR = totalR / count;
                            int avgG = totalG / count;
                            int avgB = totalB / count;

                            // Parlaklýk hesapla
                            double brightness = 0.299 * avgR + 0.587 * avgG + 0.114 * avgB;

                            // Eðer blok yeterince parlak veya renkliyse, nesne olarak iþaretle
                            if (brightness > 150 || Math.Abs(avgR - avgG) > 30 || Math.Abs(avgR - avgB) > 30)
                            {
                                // Þeffaf kýrmýzý dolgu
                                g.FillRectangle(transparentRed, x, y, blockSize, blockSize);
                                // Kenar çizgisi
                                g.DrawRectangle(redPen, x, y, blockSize, blockSize);
                            }
                        }
                    }
                }

                redPen.Dispose();
                transparentRed.Dispose();
            }
        }

        private Dictionary<string, float> ExtractImageFeatures(Bitmap image)
        {
            var features = new Dictionary<string, float>();

            // Renk özellikleri
            float totalBrightness = 0;
            float totalSaturation = 0;
            int pixelCount = image.Width * image.Height;

            for (int x = 0; x < image.Width; x += 10) // Her 10 pikselde bir örnekle
            {
                for (int y = 0; y < image.Height; y += 10)
                {
                    if (x < image.Width && y < image.Height)
                    {
                        Color pixel = image.GetPixel(x, y);

                        // Parlaklýk
                        float brightness = (pixel.R + pixel.G + pixel.B) / 3.0f;
                        totalBrightness += brightness;

                        // Doygunluk
                        int max = Math.Max(pixel.R, Math.Max(pixel.G, pixel.B));
                        int min = Math.Min(pixel.R, Math.Min(pixel.G, pixel.B));
                        float saturation = max == 0 ? 0 : (max - min) / (float)max;
                        totalSaturation += saturation;
                    }
                }
            }

            features["Brightness"] = totalBrightness / (pixelCount / 100);
            features["Saturation"] = totalSaturation / (pixelCount / 100);
            features["Width"] = image.Width;
            features["Height"] = image.Height;
            features["AspectRatio"] = image.Width / (float)image.Height;

            return features;
        }

        private string SimpleClassify(Dictionary<string, float> features)
        {
            float brightness = features["Brightness"];
            float saturation = features["Saturation"];
            float aspectRatio = features["AspectRatio"];

            if (brightness > 200 && saturation < 0.3)
                return "Karýþýk/Gürültülü";
            else if (aspectRatio > 1.5)
                return "Manzara (Yatay)";
            else if (aspectRatio < 0.7)
                return "Portre (Dikey)";
            else if (saturation > 0.6)
                return "Renkli Resim";
            else if (brightness < 100)
                return "Karanlýk Resim";
            else
                return "Standart Resim";
        }

        #endregion
    }
}