using System;
using System.Text;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;

namespace AkilliEgitimOtomasyonu._03_Business
{
    public class PdfYoneticisi
    {
        // Dosya yolunu alır, içindeki metni string olarak döner
        public string PdfMetinCikar(string dosyaYolu)
        {
            StringBuilder metin = new StringBuilder();

            try
            {
                // PDF dosyasını okuma modunda aç
                using (PdfReader pdfOkuyucu = new PdfReader(dosyaYolu))
                {
                    using (PdfDocument pdfDokuman = new PdfDocument(pdfOkuyucu))
                    {
                        // Sayfa sayfa gezerek metinleri al
                        for (int i = 1; i <= pdfDokuman.GetNumberOfPages(); i++)
                        {
                            // iText7 stratejisi ile metni çıkar
                            ITextExtractionStrategy strateji = new LocationTextExtractionStrategy();
                            string sayfaMetni = PdfTextExtractor.GetTextFromPage(pdfDokuman.GetPage(i), strateji);
                            metin.Append(sayfaMetni);
                            metin.Append(" "); // Sayfalar arası boşluk
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return "Hata: PDF okunamadı. " + ex.Message;
            }

            return metin.ToString();
        }
    }
}