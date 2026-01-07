using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AkilliEgitimOtomasyonu._03_Business
{
    public class YapayZekaServisi
    {
        // =============================================================
        // BURAYA KENDİ API KEY'İNİ YAPIŞTIR (Tırnakları silme!)
        // =============================================================
        private const string ApiKey = "AIzaSyBdSMCP7rXKi_6Uk8YFuaLS4Wtu9h5Dtmo";

        // GÜNCELLEME: Senin kullandığın "gemini flash latest" modelinin tam API adresi budur.
        private const string ApiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-flash-latest:generateContent?key=";

        public async Task<string> CevapUret(string dersMetni, string ogrenciSorusu)
        {
            // İçerik kontrolü
            if (string.IsNullOrWhiteSpace(dersMetni))
            {
                return "Ders içeriği bulunamadı. Lütfen öğretmenin materyal yüklediğinden emin olun.";
            }

            using (HttpClient client = new HttpClient())
            {
                // İstek Gövdesi
                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                // Yapay zekaya rol veriyoruz
                                new { text = $"Sen bir eğitim asistanısın. Aşağıdaki ders metnine dayanarak soruyu cevapla.\n\nDERS METNİ:\n{dersMetni}\n\nSORU:\n{ogrenciSorusu}" }
                            }
                        }
                    }
                };

                string jsonContent = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                try
                {
                    // İsteği gönder
                    HttpResponseMessage response = await client.PostAsync(ApiUrl + ApiKey, content);
                    string responseString = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        var jsonResponse = JObject.Parse(responseString);
                        var cevap = jsonResponse["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();
                        return cevap ?? "Yapay zeka cevap veremedi.";
                    }
                    else
                    {
                        // Hata durumunda net mesaj
                        return $"HATA OLUŞTU: {response.StatusCode}\nGOOGLE MESAJI: {responseString}";
                    }
                }
                catch (Exception ex)
                {
                    return "Bağlantı Hatası: " + ex.Message;
                }
            }
        }
    }
}