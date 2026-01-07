using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace NotDefteri
{
    public partial class Form1 : Form
    {
        private string currentFilePath;
        private bool isTextChanged = false;

        public Form1()
        {
            InitializeComponent();
            UpdateStatusBar();
            this.Text = "Not Defteri - Yeni Dosya";
        }

        private void yeniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isTextChanged)
            {
                DialogResult result = MessageBox.Show("Deðiþiklikleri kaydetmek istiyor musunuz?", "Not Defteri",
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Kaydet();
                }
                else if (result == DialogResult.Cancel)
                {
                    return;
                }
            }

            richTextBox1.Clear();
            currentFilePath = null;
            isTextChanged = false;
            this.Text = "Not Defteri - Yeni Dosya";
            UpdateStatusBar();
        }

        private void açToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isTextChanged)
            {
                DialogResult result = MessageBox.Show("Deðiþiklikleri kaydetmek istiyor musunuz?", "Not Defteri",
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Kaydet();
                }
                else if (result == DialogResult.Cancel)
                {
                    return;
                }
            }

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filePath = openFileDialog1.FileName;
                    string content = File.ReadAllText(filePath);
                    richTextBox1.Text = content;
                    currentFilePath = filePath;
                    isTextChanged = false;
                    this.Text = "Not Defteri - " + Path.GetFileName(filePath);
                    UpdateStatusBar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya açýlýrken hata oluþtu: " + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Kaydet();
        }

        private void farklýKaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FarkliKaydet();
        }

        private void Kaydet()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                FarkliKaydet();
            }
            else
            {
                try
                {
                    File.WriteAllText(currentFilePath, richTextBox1.Text);
                    isTextChanged = false;
                    this.Text = "Not Defteri - " + Path.GetFileName(currentFilePath);
                    MessageBox.Show("Dosya baþarýyla kaydedildi.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilirken hata oluþtu: " + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FarkliKaydet()
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filePath = saveFileDialog1.FileName;
                    File.WriteAllText(filePath, richTextBox1.Text);
                    currentFilePath = filePath;
                    isTextChanged = false;
                    this.Text = "Not Defteri - " + Path.GetFileName(filePath);
                    MessageBox.Show("Dosya baþarýyla kaydedildi.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilirken hata oluþtu: " + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void çýkýþToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isTextChanged)
            {
                DialogResult result = MessageBox.Show("Deðiþiklikleri kaydetmek istiyor musunuz?", "Not Defteri",
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Kaydet();
                    Application.Exit();
                }
                else if (result == DialogResult.No)
                {
                    Application.Exit();
                }
            }
            else
            {
                Application.Exit();
            }
        }

        private void kesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void kopyalaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void yapýþtýrToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void silToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectedText = "";
        }

        private void tümünüSeçToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectAll();
        }

        private void yazýTipiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = richTextBox1.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.Font = fontDialog1.Font;
            }
        }

        private void renkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = richTextBox1.ForeColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.ForeColor = colorDialog1.Color;
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            isTextChanged = true;
            if (!string.IsNullOrEmpty(currentFilePath))
            {
                this.Text = "Not Defteri - " + Path.GetFileName(currentFilePath) + " *";
            }
            else
            {
                this.Text = "Not Defteri - Yeni Dosya *";
            }
            UpdateStatusBar();
        }

        private void UpdateStatusBar()
        {
            int karakterSayisi = richTextBox1.Text.Length;
            int kelimeSayisi = richTextBox1.Text.Split(new char[] { ' ', '\n', '\r', '\t' },
                StringSplitOptions.RemoveEmptyEntries).Length;
            int satirSayisi = richTextBox1.Lines.Length;

            toolStripStatusLabel1.Text = $"Karakter: {karakterSayisi} | Kelime: {kelimeSayisi} | Satýr: {satirSayisi}";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (isTextChanged)
            {
                DialogResult result = MessageBox.Show("Deðiþiklikleri kaydetmek istiyor musunuz?", "Not Defteri",
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Kaydet();
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }
            base.OnFormClosing(e);
        }
    }
}