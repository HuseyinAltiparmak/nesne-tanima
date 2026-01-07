using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace LLMChatBot
{
    public partial class Form1 : Form
    {
        // API ve model ayarları
        private string apiKey = "sk-test-apikey123456789";
        private string selectedModel = "GPT-3.5 (Simüle)";
        private bool isProcessing = false;
        private List<ChatMessage> chatHistory = new List<ChatMessage>();

        // Renkler için
        private Color userColor = Color.FromArgb(0, 123, 255);    // Mavi
        private Color botColor = Color.FromArgb(40, 167, 69);     // Yeşil
        private Color systemColor = Color.FromArgb(108, 117, 125); // Gri

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Başlangıç ayarları
            cmbModel.SelectedIndex = 0;
            txtApiKey.Text = apiKey;
            UpdateStatus("Hazır - Mesajınızı yazın");

            // Hoşgeldin mesajı
            AddMessageToChat("Sistem", $"Merhaba! Ben {selectedModel} asistanıyım. Size nasıl yardımcı olabilirim?", systemColor);
        }

        private void InitializeChat()
        {
            // Chat history'i temizle
            rtbChatHistory.Clear();

            // Sistem prompt'u ekle
            chatHistory.Add(new ChatMessage
            {
                Role = "system",
                Content = "Sen kullanıcı dostu, yardımsever bir AI asistansın. Türkçe konuşuyorsun."
            });
        }

        // Mesaj gönderme butonu
        private async void btnSend_Click(object sender, EventArgs e)
        {
            await SendMessage();
        }

        private async Task SendMessage()
        {
            if (isProcessing) return;

            string message = txtMessage.Text.Trim();
            if (string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show("Lütfen bir mesaj yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                isProcessing = true;
                UpdateStatus("Mesaj işleniyor...");
                ShowProgress(true);

                // Kullanıcı mesajını chat'e ekle
                AddMessageToChat("Kullanıcı", message, userColor);

                // Chat history'e ekle
                chatHistory.Add(new ChatMessage { Role = "user", Content = message });

                // Mesaj kutusunu temizle
                txtMessage.Clear();

                // Yanıtı al (simüle veya gerçek API)
                string response = await GetAIResponse(message);

                // Bot yanıtını chat'e ekle
                AddMessageToChat("Asistan", response, botColor);

                // Chat history'e ekle
                chatHistory.Add(new ChatMessage { Role = "assistant", Content = response });

                UpdateStatus("Hazır");
            }
            catch (Exception ex)
            {
                AddMessageToChat("Sistem", $"Hata: {ex.Message}", Color.Red);
                UpdateStatus("Hata oluştu");
            }
            finally
            {
                isProcessing = false;
                ShowProgress(false);
                txtMessage.Focus();
            }
        }

        // AI yanıtını alma
        private async Task<string> GetAIResponse(string userMessage)
        {
            // Simüle edilmiş gecikme
            await Task.Delay(1000);

            // Seçilen modele göre farklı yanıtlar
            switch (selectedModel)
            {
                case "GPT-4 (Simüle)":
                    return SimulateGPT4Response(userMessage);
                case "Claude (Simüle)":
                    return SimulateClaudeResponse(userMessage);
                case "Llama 3 (Simüle)":
                    return SimulateLlamaResponse(userMessage);
                case "Yerel Model":
                    return await CallLocalModel(userMessage);
                default: // GPT-3.5 (Simüle)
                    return SimulateGPT35Response(userMessage);
            }
        }

        // Simüle edilmiş yanıtlar
        private string SimulateGPT35Response(string message)
        {
            string lowerMessage = message.ToLower();

            if (lowerMessage.Contains("merhaba") || lowerMessage.Contains("selam"))
                return "Merhaba! Size nasıl yardımcı olabilirim?";
            else if (lowerMessage.Contains("nasılsın"))
                return "Teşekkür ederim, ben bir yapay zeka asistanıyım. Siz nasılsınız?";
            else if (lowerMessage.Contains("adın ne"))
                return "Ben GPT-3.5 simulasyonu olan bir AI asistanım. Sizin için buradayım!";
            else if (lowerMessage.Contains("teşekkür"))
                return "Rica ederim! Başka nasıl yardımcı olabilirim?";
            else if (lowerMessage.Contains("saat"))
                return $"Şu an saat: {DateTime.Now:HH:mm}";
            else if (lowerMessage.Contains("tarih"))
                return $"Bugün: {DateTime.Now:dd MMMM yyyy, dddd}";
            else if (lowerMessage.Contains("hava durumu"))
                return "Hava durumu bilgisi için gerçek bir API'ye bağlanmanız gerekir. Şu an simülasyon modundayım.";
            else
                return $"'{message}' hakkında size yardımcı olmak isterim. Bu konuda daha spesifik bilgi verebilir misiniz?";
        }

        private string SimulateGPT4Response(string message)
        {
            string lowerMessage = message.ToLower();

            if (lowerMessage.Contains("programlama") || lowerMessage.Contains("kod"))
                return "Programlama hakkında konuşabiliriz! Hangi dil ile ilgileniyorsunuz? C#, Python, JavaScript gibi dillerde yardımcı olabilirim.";
            else if (lowerMessage.Contains("yapay zeka") || lowerMessage.Contains("ai"))
                return "Yapay zeka, makine öğrenimi ve derin öğrenme konularında bilgi verebilirim. Özellikle GPT modelleri, bilgisayarlı görü veya doğal dil işleme hakkında sorularınız varsa cevaplayabilirim.";
            else if (lowerMessage.Contains("matematik") || lowerMessage.Contains("hesap"))
                return "Matematiksel problemlerde yardımcı olabilirim. Cebir, geometri, analiz veya istatistik konularında sorularınızı yanıtlayabilirim.";
            else
                return $"GPT-4 simülasyonu olarak, '{message}' hakkında detaylı ve kapsamlı bilgi verebilirim. Bu konuda özel olarak ne öğrenmek istiyorsunuz?";
        }

        private string SimulateClaudeResponse(string message)
        {
            string lowerMessage = message.ToLower();

            if (lowerMessage.Contains("etik") || lowerMessage.Contains("felsefe"))
                return "Etik ve felsefe konularında derinlemesine tartışabilirim. AI etiği, varoluş felsefesi veya ahlak felsefesi hakkında konuşalım.";
            else if (lowerMessage.Contains("yazı") || lowerMessage.Contains("kompozisyon"))
                return "Yazı yazma konusunda yardımcı olabilirim. Makale, hikaye, şiir veya teknik doküman yazmanızda size rehberlik edebilirim.";
            else if (lowerMessage.Contains("analiz") || lowerMessage.Contains("değerlendirme"))
                return "Detaylı analiz yapabilirim. Veri analizi, metin analizi veya durum değerlendirmesi konularında yardımcı olabilirim.";
            else
                return $"Claude simülasyonu olarak, '{message}' konusunda detaylı ve düşünceli bir yanıt vermeye çalışacağım. Konuyu biraz daha açabilir misiniz?";
        }

        private string SimulateLlamaResponse(string message)
        {
            string lowerMessage = message.ToLower();

            if (lowerMessage.Contains("açık kaynak") || lowerMessage.Contains("open source"))
                return "Açık kaynak yazılımlar ve topluluklar hakkında konuşabilirim. Llama açık kaynak bir modeldir ve bu konuda detaylı bilgi verebilirim.";
            else if (lowerMessage.Contains("yerel") || lowerMessage.Contains("offline"))
                return "Yerel çalışan AI modelleri hakkında bilgi verebilirim. Kendi sunucunuzda çalıştırabileceğiniz açık kaynak modeller konusunda rehberlik edebilirim.";
            else if (lowerMessage.Contains("performans") || lowerMessage.Contains("optimizasyon"))
                return "Model performansı ve optimizasyon teknikleri hakkında konuşabilirim. Donanım gereksinimleri ve optimizasyon ipuçları verebilirim.";
            else
                return $"Llama 3 simülasyonu olarak, '{message}' hakkında açık kaynak odaklı ve teknik bir perspektiften yanıt verebilirim. Özellikle hangi yönüyle ilgileniyorsunuz?";
        }

        private async Task<string> CallLocalModel(string message)
        {
            // Yerel model simülasyonu
            UpdateStatus("Yerel model başlatılıyor...");
            await Task.Delay(1500);

            return $"Yerel model simülasyonu: '{message}' mesajınızı aldım. Yerel modeller genellikle daha fazla özelleştirme ve gizlilik sunar. Bu konuda size nasıl yardımcı olabilirim?";
        }

        // Chat'e mesaj ekleme
        private void AddMessageToChat(string sender, string message, Color color)
        {
            if (rtbChatHistory.InvokeRequired)
            {
                rtbChatHistory.Invoke(new Action(() =>
                {
                    AppendMessage(sender, message, color);
                }));
            }
            else
            {
                AppendMessage(sender, message, color);
            }
        }

        private void AppendMessage(string sender, string message, Color color)
        {
            string timestamp = DateTime.Now.ToString("HH:mm");
            string formattedMessage = $"[{timestamp}] {sender}:\n{message}\n\n";

            rtbChatHistory.SelectionStart = rtbChatHistory.TextLength;
            rtbChatHistory.SelectionLength = 0;

            rtbChatHistory.SelectionColor = color;
            rtbChatHistory.AppendText(formattedMessage);
            rtbChatHistory.SelectionColor = rtbChatHistory.ForeColor;

            // Scroll to bottom
            rtbChatHistory.ScrollToCaret();
        }

        // Sohbet temizleme butonu
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Sohbet geçmişini temizlemek istediğinize emin misiniz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                rtbChatHistory.Clear();
                chatHistory.Clear();
                InitializeChat();
                AddMessageToChat("Sistem", "Sohbet temizlendi. Yeniden başlıyoruz!", systemColor);
            }
        }

        // Ayarlar butonu
        private void btnSettings_Click(object sender, EventArgs e)
        {
            using (SettingsForm settingsForm = new SettingsForm())
            {
                settingsForm.ApiKey = apiKey;
                settingsForm.SelectedModel = selectedModel;
                settingsForm.UserColor = userColor;
                settingsForm.BotColor = botColor;

                if (settingsForm.ShowDialog() == DialogResult.OK)
                {
                    apiKey = settingsForm.ApiKey;
                    selectedModel = settingsForm.SelectedModel;
                    userColor = settingsForm.UserColor;
                    botColor = settingsForm.BotColor;
                    txtApiKey.Text = apiKey;

                    // ComboBox'ta bu model varsa seç
                    if (cmbModel.Items.Contains(selectedModel))
                    {
                        cmbModel.SelectedItem = selectedModel;
                    }

                    AddMessageToChat("Sistem", $"Ayarlar güncellendi: {selectedModel}", systemColor);
                }
            }
        }

        // Model değiştiğinde
        private void cmbModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbModel.SelectedItem != null)
            {
                selectedModel = cmbModel.SelectedItem.ToString();
                AddMessageToChat("Sistem", $"Model değiştirildi: {selectedModel}", systemColor);
                UpdateStatus($"{selectedModel} modeli seçildi");
            }
        }

        // Enter tuşu ile gönderme
        private void txtMessage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter && !isProcessing)
            {
                if (Control.ModifierKeys == Keys.Shift)
                {
                    // Shift+Enter ile yeni satır
                    return;
                }
                e.Handled = true;
                _ = SendMessage();
            }
        }

        // Sesli giriş butonu (simüle)
        private void btnVoiceInput_Click(object sender, EventArgs e)
        {
            if (isProcessing) return;

            // Sesli giriş simülasyonu
            using (VoiceInputForm voiceForm = new VoiceInputForm())
            {
                if (voiceForm.ShowDialog() == DialogResult.OK)
                {
                    txtMessage.Text = voiceForm.RecognizedText;
                    txtMessage.Focus();
                    txtMessage.SelectAll();
                }
            }
        }

        // Sohbeti dışa aktarma
        private void btnExportChat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Text Dosyası|*.txt|RTF Dosyası|*.rtf|HTML Dosyası|*.html";
            saveDialog.Title = "Sohbeti Kaydet";
            saveDialog.FileName = $"chat_{DateTime.Now:yyyyMMdd_HHmmss}";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string extension = Path.GetExtension(saveDialog.FileName).ToLower();

                    switch (extension)
                    {
                        case ".rtf":
                            rtbChatHistory.SaveFile(saveDialog.FileName, RichTextBoxStreamType.RichText);
                            break;
                        case ".html":
                            ExportAsHtml(saveDialog.FileName);
                            break;
                        default: // .txt
                            rtbChatHistory.SaveFile(saveDialog.FileName, RichTextBoxStreamType.PlainText);
                            break;
                    }

                    MessageBox.Show($"Sohbet başarıyla kaydedildi: {saveDialog.FileName}",
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Kaydetme hatası: {ex.Message}", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportAsHtml(string filePath)
        {
            // Basit HTML export
            string html = $@"<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <title>AI ChatBot Sohbet Geçmişi</title>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 20px; line-height: 1.6; }}
        .header {{ background: #f0f0f0; padding: 15px; border-radius: 5px; margin-bottom: 20px; }}
        .message {{ margin: 10px 0; padding: 10px; border-radius: 5px; }}
        .user {{ background: #e7f1ff; border-left: 4px solid #007bff; }}
        .assistant {{ background: #e7f5e9; border-left: 4px solid #28a745; }}
        .system {{ background: #f8f9fa; border-left: 4px solid #6c757d; }}
        .timestamp {{ color: #666; font-size: 0.9em; font-weight: bold; }}
        .sender {{ font-weight: bold; margin-bottom: 5px; }}
    </style>
</head>
<body>
    <div class='header'>
        <h1>🤖 AI ChatBot Sohbet Geçmişi</h1>
        <p><strong>Tarih:</strong> {DateTime.Now:dd MMMM yyyy HH:mm} | <strong>Model:</strong> {selectedModel}</p>
    </div>
    <div id='chat'>
        {FormatChatForHtml()}
    </div>
</body>
</html>";

            File.WriteAllText(filePath, html, Encoding.UTF8);
        }

        private string FormatChatForHtml()
        {
            // RichTextBox içeriğini HTML'e dönüştür
            string plainText = rtbChatHistory.Text;
            string[] lines = plainText.Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries);

            StringBuilder htmlBuilder = new StringBuilder();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string cssClass = "message";
                if (line.Contains("[Kullanıcı]:"))
                    cssClass += " user";
                else if (line.Contains("[Asistan]:"))
                    cssClass += " assistant";
                else if (line.Contains("[Sistem]:"))
                    cssClass += " system";

                string formattedLine = line.Replace("\n", "<br>");
                htmlBuilder.AppendLine($"<div class='{cssClass}'>");
                htmlBuilder.AppendLine(formattedLine);
                htmlBuilder.AppendLine("</div>");
            }

            return htmlBuilder.ToString();
        }

        // Model yükleme butonu
        private void btnLoadModel_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Model Dosyaları|*.onnx;*.gguf;*.bin|Tüm Dosyalar|*.*";
            openDialog.Title = "Model Dosyası Seç";

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    UpdateStatus("Model yükleniyor...");
                    ShowProgress(true);

                    // Simüle edilmiş model yükleme
                    Task.Run(async () =>
                    {
                        await Task.Delay(2000); // Simüle gecikme

                        this.Invoke(new Action(() =>
                        {
                            string fileName = Path.GetFileName(openDialog.FileName);
                            long fileSize = new FileInfo(openDialog.FileName).Length / 1024 / 1024;

                            AddMessageToChat("Sistem",
                                $"✅ Model dosyası yüklendi: {fileName}\n" +
                                $"📦 Boyut: {fileSize} MB",
                                systemColor);

                            // Yeni modeli listeye ekle
                            string modelName = $"Yerel: {Path.GetFileNameWithoutExtension(fileName)}";
                            if (!cmbModel.Items.Contains(modelName))
                            {
                                cmbModel.Items.Add(modelName);
                            }
                            cmbModel.SelectedItem = modelName;

                            ShowProgress(false);
                            UpdateStatus("Model yüklendi");
                        }));
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Model yükleme hatası: {ex.Message}", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ShowProgress(false);
                }
            }
        }

        // Yardımcı metodlar
        private void UpdateStatus(string status)
        {
            lblStatus.Text = status;
        }

        private void ShowProgress(bool show)
        {
            progressBar1.Visible = show;
            btnSend.Enabled = !show;
        }

        // Chat mesajı sınıfı
        public class ChatMessage
        {
            public string Role { get; set; }
            public string Content { get; set; }
            public DateTime Timestamp { get; set; } = DateTime.Now;
        }
    }

    // Ayarlar formu
    public class SettingsForm : Form
    {
        private TextBox txtApiKey;
        private ComboBox cmbModel;
        private Button btnUserColor;
        private Button btnBotColor;
        private ColorDialog colorDialog;
        private Button btnSave;
        private Button btnCancel;
        private Label label1, label2, label3, label4;

        public string ApiKey { get; set; }
        public string SelectedModel { get; set; }
        public Color UserColor { get; set; }
        public Color BotColor { get; set; }

        public SettingsForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "ChatBot Ayarları";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Kontroller
            label1 = new Label { Text = "API Key:", Location = new Point(20, 20), Size = new Size(100, 25) };
            txtApiKey = new TextBox { Location = new Point(120, 20), Size = new Size(240, 25), Text = ApiKey };

            label2 = new Label { Text = "Model:", Location = new Point(20, 60), Size = new Size(100, 25) };
            cmbModel = new ComboBox { Location = new Point(120, 60), Size = new Size(240, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbModel.Items.AddRange(new[] { "GPT-3.5 (Simüle)", "GPT-4 (Simüle)", "Claude (Simüle)", "Llama 3 (Simüle)", "Yerel Model" });

            label3 = new Label { Text = "Kullanıcı Rengi:", Location = new Point(20, 100), Size = new Size(100, 25) };
            btnUserColor = new Button
            {
                Location = new Point(120, 100),
                Size = new Size(100, 25),
                Text = "Renk Seç",
                BackColor = UserColor,
                ForeColor = GetContrastColor(UserColor)
            };
            btnUserColor.Click += BtnUserColor_Click;

            label4 = new Label { Text = "Bot Rengi:", Location = new Point(20, 140), Size = new Size(100, 25) };
            btnBotColor = new Button
            {
                Location = new Point(120, 140),
                Size = new Size(100, 25),
                Text = "Renk Seç",
                BackColor = BotColor,
                ForeColor = GetContrastColor(BotColor)
            };
            btnBotColor.Click += BtnBotColor_Click;

            btnSave = new Button { Text = "Kaydet", Location = new Point(180, 200), Size = new Size(80, 30), DialogResult = DialogResult.OK };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button { Text = "İptal", Location = new Point(270, 200), Size = new Size(80, 30), DialogResult = DialogResult.Cancel };

            colorDialog = new ColorDialog();

            // Forma ekle
            this.Controls.AddRange(new Control[] { label1, txtApiKey, label2, cmbModel, label3, btnUserColor, label4, btnBotColor, btnSave, btnCancel });

            // Başlangıç değerleri
            if (!string.IsNullOrEmpty(SelectedModel))
                cmbModel.SelectedItem = SelectedModel;
            else
                cmbModel.SelectedIndex = 0;
        }

        private void BtnUserColor_Click(object sender, EventArgs e)
        {
            colorDialog.Color = UserColor;
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                UserColor = colorDialog.Color;
                btnUserColor.BackColor = UserColor;
                btnUserColor.ForeColor = GetContrastColor(UserColor);
            }
        }

        private void BtnBotColor_Click(object sender, EventArgs e)
        {
            colorDialog.Color = BotColor;
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                BotColor = colorDialog.Color;
                btnBotColor.BackColor = BotColor;
                btnBotColor.ForeColor = GetContrastColor(BotColor);
            }
        }

        private Color GetContrastColor(Color color)
        {
            // Renk kontrastı için siyah/beyaz seçimi
            double luminance = (0.299 * color.R + 0.587 * color.G + 0.114 * color.B) / 255;
            return luminance > 0.5 ? Color.Black : Color.White;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            ApiKey = txtApiKey.Text;
            SelectedModel = cmbModel.SelectedItem?.ToString();
        }
    }

    // Sesli giriş formu (simüle)
    public class VoiceInputForm : Form
    {
        private TextBox txtResult;
        private Button btnStart;
        private Button btnUse;
        private Button btnCancel;
        private System.Windows.Forms.Timer timer;
        private Random random;
        private string[] samplePhrases = {
            "Merhaba nasılsın",
            "Bugün hava nasıl",
            "Yapay zeka nedir",
            "Bana bir şarkı öner",
            "Programlama öğrenmek istiyorum",
            "En iyi filmler hangileri",
            "Sağlıklı beslenme önerileri",
            "Seyahat planı yapıyorum",
            "Kitap önerisi istiyorum",
            "Yarın için hatırlatıcı oluştur"
        };

        public string RecognizedText { get; private set; }

        public VoiceInputForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Sesli Giriş (Simülasyon)";
            this.Size = new Size(400, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            txtResult = new TextBox
            {
                Multiline = true,
                Location = new Point(10, 10),
                Size = new Size(365, 100),
                ReadOnly = true
            };

            btnStart = new Button
            {
                Text = "Sesli Giriş Başlat",
                Location = new Point(10, 120),
                Size = new Size(120, 30)
            };
            btnStart.Click += BtnStart_Click;

            btnUse = new Button
            {
                Text = "Kullan",
                Location = new Point(140, 120),
                Size = new Size(80, 30),
                Enabled = false,
                DialogResult = DialogResult.OK
            };
            btnUse.Click += BtnUse_Click;

            btnCancel = new Button
            {
                Text = "İptal",
                Location = new Point(230, 120),
                Size = new Size(80, 30),
                DialogResult = DialogResult.Cancel
            };

            timer = new System.Windows.Forms.Timer { Interval = 100 };
            timer.Tick += Timer_Tick;
            random = new Random();

            this.Controls.AddRange(new Control[] { txtResult, btnStart, btnUse, btnCancel });
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            txtResult.Text = "🎤 Dinleniyor... Konuşmaya başlayın.";
            btnStart.Enabled = false;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // Simüle edilmiş ses tanıma
            timer.Stop();
            string randomPhrase = samplePhrases[random.Next(samplePhrases.Length)];
            txtResult.Text = $"✅ Tanındı: {randomPhrase}";
            RecognizedText = randomPhrase;
            btnUse.Enabled = true;
            btnStart.Enabled = true;
        }

        private void BtnUse_Click(object sender, EventArgs e)
        {
            RecognizedText = txtResult.Text.Replace("✅ Tanındı: ", "").Replace("🎤 Dinleniyor... ", "");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}