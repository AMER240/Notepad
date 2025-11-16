namespace NotepadApp;

public partial class Form1 : Form
{
    private string currentFilePath = string.Empty;
    private bool isModified = false;

    public Form1()
    {
        InitializeComponent();
        UpdateTitle();
    }

    private void UpdateTitle()
    {
        string title = "Not Defteri";
        if (!string.IsNullOrEmpty(currentFilePath))
        {
            title += " - " + Path.GetFileName(currentFilePath);
        }
        if (isModified)
        {
            title += "*";
        }
        this.Text = title;
    }

    private bool SaveIfModified()
    {
        if (isModified)
        {
            DialogResult result = MessageBox.Show(
                "Değişiklikler kaydedilsin mi?",
                "Not Defteri",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                return SaveFile();
            }
            else if (result == DialogResult.Cancel)
            {
                return false;
            }
        }
        return true;
    }

    private bool SaveFile()
    {
        if (string.IsNullOrEmpty(currentFilePath))
        {
            return SaveFileAs();
        }
        else
        {
            try
            {
                richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);
                isModified = false;
                UpdateTitle();
                toolStripStatusLabel1.Text = "Dosya kaydedildi: " + Path.GetFileName(currentFilePath);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Dosya kaydedilemedi: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }
    }

    private bool SaveFileAs()
    {
        if (saveFileDialog1.ShowDialog() == DialogResult.OK)
        {
            currentFilePath = saveFileDialog1.FileName;
            return SaveFile();
        }
        return false;
    }

    // Dosya Menüsü Event Handler'ları
    private void yeniToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (SaveIfModified())
        {
            richTextBox1.Clear();
            currentFilePath = string.Empty;
            isModified = false;
            UpdateTitle();
            toolStripStatusLabel1.Text = "Yeni dosya oluşturuldu";
        }
    }

    private void acToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (SaveIfModified())
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    richTextBox1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.PlainText);
                    currentFilePath = openFileDialog1.FileName;
                    isModified = false;
                    UpdateTitle();
                    toolStripStatusLabel1.Text = "Dosya açıldı: " + Path.GetFileName(currentFilePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Dosya açılamadı: " + ex.Message,
                        "Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
    }

    private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
    {
        SaveFile();
    }

    private void farkliKaydetToolStripMenuItem_Click(object sender, EventArgs e)
    {
        SaveFileAs();
    }

    private void cikisToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (SaveIfModified())
        {
            Application.Exit();
        }
    }

    // Düzenle Menüsü Event Handler'ları
    private void geriAlToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (richTextBox1.CanUndo)
        {
            richTextBox1.Undo();
        }
    }

    private void kesToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (richTextBox1.SelectionLength > 0)
        {
            richTextBox1.Cut();
        }
    }

    private void kopyalaToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (richTextBox1.SelectionLength > 0)
        {
            richTextBox1.Copy();
        }
    }

    private void yapistirToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (Clipboard.ContainsText())
        {
            richTextBox1.Paste();
        }
    }

    private void tumunuSecToolStripMenuItem_Click(object sender, EventArgs e)
    {
        richTextBox1.SelectAll();
    }

    // Biçim Menüsü Event Handler'ları
    private void yaziTipiToolStripMenuItem_Click(object sender, EventArgs e)
    {
        fontDialog1.Font = richTextBox1.SelectionFont ?? richTextBox1.Font;
        if (fontDialog1.ShowDialog() == DialogResult.OK)
        {
            if (richTextBox1.SelectionLength > 0)
            {
                richTextBox1.SelectionFont = fontDialog1.Font;
            }
            else
            {
                richTextBox1.Font = fontDialog1.Font;
            }
        }
    }

    private void renkToolStripMenuItem_Click(object sender, EventArgs e)
    {
        colorDialog1.Color = richTextBox1.SelectionColor;
        if (colorDialog1.ShowDialog() == DialogResult.OK)
        {
            if (richTextBox1.SelectionLength > 0)
            {
                richTextBox1.SelectionColor = colorDialog1.Color;
            }
            else
            {
                richTextBox1.ForeColor = colorDialog1.Color;
            }
        }
    }

    // Görünüm Menüsü Event Handler'ları
    private void durumCubuguToolStripMenuItem_Click(object sender, EventArgs e)
    {
        statusStrip1.Visible = durumCubuguToolStripMenuItem.Checked;
    }

    // Yardım Menüsü Event Handler'ları
    private void hakkindaToolStripMenuItem_Click(object sender, EventArgs e)
    {
        MessageBox.Show(
            "Not Defteri Uygulaması\n\n" +
            "C# Windows Forms ile geliştirilmiştir.\n" +
            "Metin dosyalarını düzenlemek için basit ve kullanışlı bir uygulamadır.\n\n" +
            "Versiyon: 1.0",
            "Hakkında",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    // RichTextBox Event Handler'ları
    private void richTextBox1_TextChanged(object sender, EventArgs e)
    {
        if (!isModified)
        {
            isModified = true;
            UpdateTitle();
        }
        
        // Karakter sayısını durum çubuğunda göster
        int charCount = richTextBox1.Text.Length;
        int lineCount = richTextBox1.Lines.Length;
        toolStripStatusLabel1.Text = $"Karakter: {charCount} | Satır: {lineCount}";
    }
}
