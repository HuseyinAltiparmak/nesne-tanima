using System.Text;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;

public class PdfManager
{
    public string PdfToText(string pdfPath)
    {
        StringBuilder text = new StringBuilder();
        try
        {
            using (PdfReader reader = new PdfReader(pdfPath))
            {
                using (PdfDocument pdf = new PdfDocument(reader))
                {
                    for (int i = 1; i <= pdf.GetNumberOfPages(); i++)
                    {
                        text.Append(PdfTextExtractor.GetTextFromPage(pdf.GetPage(i)));
                    }
                }
            }
        }
        catch { return "Hata: PDF okunamadı."; }
        return text.ToString();
    }
}