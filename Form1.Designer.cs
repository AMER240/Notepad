namespace NotepadApp;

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
        this.menuStrip1 = new System.Windows.Forms.MenuStrip();
        this.dosyaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.yeniToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.acToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.kaydetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.farkliKaydetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
        this.cikisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.duzenleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.geriAlToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
        this.kesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.kopyalaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.yapistirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
        this.tumunuSecToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.bicimToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.yaziTipiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.renkToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.gorunumToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.durumCubuguToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.yardimToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.hakkindaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
        this.richTextBox1 = new System.Windows.Forms.RichTextBox();
        this.statusStrip1 = new System.Windows.Forms.StatusStrip();
        this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
        this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
        this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
        this.fontDialog1 = new System.Windows.Forms.FontDialog();
        this.colorDialog1 = new System.Windows.Forms.ColorDialog();
        this.menuStrip1.SuspendLayout();
        this.statusStrip1.SuspendLayout();
        this.SuspendLayout();
        // 
        // menuStrip1
        // 
        this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
        this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.dosyaToolStripMenuItem,
        this.duzenleToolStripMenuItem,
        this.bicimToolStripMenuItem,
        this.gorunumToolStripMenuItem,
        this.yardimToolStripMenuItem});
        this.menuStrip1.Location = new System.Drawing.Point(0, 0);
        this.menuStrip1.Name = "menuStrip1";
        this.menuStrip1.Size = new System.Drawing.Size(1000, 28);
        this.menuStrip1.TabIndex = 0;
        this.menuStrip1.Text = "menuStrip1";
        // 
        // dosyaToolStripMenuItem
        // 
        this.dosyaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.yeniToolStripMenuItem,
        this.acToolStripMenuItem,
        this.kaydetToolStripMenuItem,
        this.farkliKaydetToolStripMenuItem,
        this.toolStripSeparator1,
        this.cikisToolStripMenuItem});
        this.dosyaToolStripMenuItem.Name = "dosyaToolStripMenuItem";
        this.dosyaToolStripMenuItem.Size = new System.Drawing.Size(60, 24);
        this.dosyaToolStripMenuItem.Text = "Dosya";
        // 
        // yeniToolStripMenuItem
        // 
        this.yeniToolStripMenuItem.Name = "yeniToolStripMenuItem";
        this.yeniToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
        this.yeniToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
        this.yeniToolStripMenuItem.Text = "Yeni";
        this.yeniToolStripMenuItem.Click += new System.EventHandler(this.yeniToolStripMenuItem_Click);
        // 
        // acToolStripMenuItem
        // 
        this.acToolStripMenuItem.Name = "acToolStripMenuItem";
        this.acToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
        this.acToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
        this.acToolStripMenuItem.Text = "Aç...";
        this.acToolStripMenuItem.Click += new System.EventHandler(this.acToolStripMenuItem_Click);
        // 
        // kaydetToolStripMenuItem
        // 
        this.kaydetToolStripMenuItem.Name = "kaydetToolStripMenuItem";
        this.kaydetToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
        this.kaydetToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
        this.kaydetToolStripMenuItem.Text = "Kaydet";
        this.kaydetToolStripMenuItem.Click += new System.EventHandler(this.kaydetToolStripMenuItem_Click);
        // 
        // farkliKaydetToolStripMenuItem
        // 
        this.farkliKaydetToolStripMenuItem.Name = "farkliKaydetToolStripMenuItem";
        this.farkliKaydetToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
        | System.Windows.Forms.Keys.S)));
        this.farkliKaydetToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
        this.farkliKaydetToolStripMenuItem.Text = "Farklı Kaydet...";
        this.farkliKaydetToolStripMenuItem.Click += new System.EventHandler(this.farkliKaydetToolStripMenuItem_Click);
        // 
        // toolStripSeparator1
        // 
        this.toolStripSeparator1.Name = "toolStripSeparator1";
        this.toolStripSeparator1.Size = new System.Drawing.Size(221, 6);
        // 
        // cikisToolStripMenuItem
        // 
        this.cikisToolStripMenuItem.Name = "cikisToolStripMenuItem";
        this.cikisToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
        this.cikisToolStripMenuItem.Text = "Çıkış";
        this.cikisToolStripMenuItem.Click += new System.EventHandler(this.cikisToolStripMenuItem_Click);
        // 
        // duzenleToolStripMenuItem
        // 
        this.duzenleToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.geriAlToolStripMenuItem,
        this.toolStripSeparator2,
        this.kesToolStripMenuItem,
        this.kopyalaToolStripMenuItem,
        this.yapistirToolStripMenuItem,
        this.toolStripSeparator3,
        this.tumunuSecToolStripMenuItem});
        this.duzenleToolStripMenuItem.Name = "duzenleToolStripMenuItem";
        this.duzenleToolStripMenuItem.Size = new System.Drawing.Size(70, 24);
        this.duzenleToolStripMenuItem.Text = "Düzenle";
        // 
        // geriAlToolStripMenuItem
        // 
        this.geriAlToolStripMenuItem.Name = "geriAlToolStripMenuItem";
        this.geriAlToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z)));
        this.geriAlToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
        this.geriAlToolStripMenuItem.Text = "Geri Al";
        this.geriAlToolStripMenuItem.Click += new System.EventHandler(this.geriAlToolStripMenuItem_Click);
        // 
        // toolStripSeparator2
        // 
        this.toolStripSeparator2.Name = "toolStripSeparator2";
        this.toolStripSeparator2.Size = new System.Drawing.Size(221, 6);
        // 
        // kesToolStripMenuItem
        // 
        this.kesToolStripMenuItem.Name = "kesToolStripMenuItem";
        this.kesToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
        this.kesToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
        this.kesToolStripMenuItem.Text = "Kes";
        this.kesToolStripMenuItem.Click += new System.EventHandler(this.kesToolStripMenuItem_Click);
        // 
        // kopyalaToolStripMenuItem
        // 
        this.kopyalaToolStripMenuItem.Name = "kopyalaToolStripMenuItem";
        this.kopyalaToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
        this.kopyalaToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
        this.kopyalaToolStripMenuItem.Text = "Kopyala";
        this.kopyalaToolStripMenuItem.Click += new System.EventHandler(this.kopyalaToolStripMenuItem_Click);
        // 
        // yapistirToolStripMenuItem
        // 
        this.yapistirToolStripMenuItem.Name = "yapistirToolStripMenuItem";
        this.yapistirToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
        this.yapistirToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
        this.yapistirToolStripMenuItem.Text = "Yapıştır";
        this.yapistirToolStripMenuItem.Click += new System.EventHandler(this.yapistirToolStripMenuItem_Click);
        // 
        // toolStripSeparator3
        // 
        this.toolStripSeparator3.Name = "toolStripSeparator3";
        this.toolStripSeparator3.Size = new System.Drawing.Size(221, 6);
        // 
        // tumunuSecToolStripMenuItem
        // 
        this.tumunuSecToolStripMenuItem.Name = "tumunuSecToolStripMenuItem";
        this.tumunuSecToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A)));
        this.tumunuSecToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
        this.tumunuSecToolStripMenuItem.Text = "Tümünü Seç";
        this.tumunuSecToolStripMenuItem.Click += new System.EventHandler(this.tumunuSecToolStripMenuItem_Click);
        // 
        // bicimToolStripMenuItem
        // 
        this.bicimToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.yaziTipiToolStripMenuItem,
        this.renkToolStripMenuItem});
        this.bicimToolStripMenuItem.Name = "bicimToolStripMenuItem";
        this.bicimToolStripMenuItem.Size = new System.Drawing.Size(60, 24);
        this.bicimToolStripMenuItem.Text = "Biçim";
        // 
        // yaziTipiToolStripMenuItem
        // 
        this.yaziTipiToolStripMenuItem.Name = "yaziTipiToolStripMenuItem";
        this.yaziTipiToolStripMenuItem.Size = new System.Drawing.Size(140, 26);
        this.yaziTipiToolStripMenuItem.Text = "Yazı Tipi...";
        this.yaziTipiToolStripMenuItem.Click += new System.EventHandler(this.yaziTipiToolStripMenuItem_Click);
        // 
        // renkToolStripMenuItem
        // 
        this.renkToolStripMenuItem.Name = "renkToolStripMenuItem";
        this.renkToolStripMenuItem.Size = new System.Drawing.Size(140, 26);
        this.renkToolStripMenuItem.Text = "Renk...";
        this.renkToolStripMenuItem.Click += new System.EventHandler(this.renkToolStripMenuItem_Click);
        // 
        // gorunumToolStripMenuItem
        // 
        this.gorunumToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.durumCubuguToolStripMenuItem});
        this.gorunumToolStripMenuItem.Name = "gorunumToolStripMenuItem";
        this.gorunumToolStripMenuItem.Size = new System.Drawing.Size(78, 24);
        this.gorunumToolStripMenuItem.Text = "Görünüm";
        // 
        // durumCubuguToolStripMenuItem
        // 
        this.durumCubuguToolStripMenuItem.Checked = true;
        this.durumCubuguToolStripMenuItem.CheckOnClick = true;
        this.durumCubuguToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
        this.durumCubuguToolStripMenuItem.Name = "durumCubuguToolStripMenuItem";
        this.durumCubuguToolStripMenuItem.Size = new System.Drawing.Size(180, 26);
        this.durumCubuguToolStripMenuItem.Text = "Durum Çubuğu";
        this.durumCubuguToolStripMenuItem.Click += new System.EventHandler(this.durumCubuguToolStripMenuItem_Click);
        // 
        // yardimToolStripMenuItem
        // 
        this.yardimToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.hakkindaToolStripMenuItem});
        this.yardimToolStripMenuItem.Name = "yardimToolStripMenuItem";
        this.yardimToolStripMenuItem.Size = new System.Drawing.Size(66, 24);
        this.yardimToolStripMenuItem.Text = "Yardım";
        // 
        // hakkindaToolStripMenuItem
        // 
        this.hakkindaToolStripMenuItem.Name = "hakkindaToolStripMenuItem";
        this.hakkindaToolStripMenuItem.Size = new System.Drawing.Size(150, 26);
        this.hakkindaToolStripMenuItem.Text = "Hakkında...";
        this.hakkindaToolStripMenuItem.Click += new System.EventHandler(this.hakkindaToolStripMenuItem_Click);
        // 
        // richTextBox1
        // 
        this.richTextBox1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.richTextBox1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.richTextBox1.Location = new System.Drawing.Point(0, 28);
        this.richTextBox1.Name = "richTextBox1";
        this.richTextBox1.Size = new System.Drawing.Size(1000, 422);
        this.richTextBox1.TabIndex = 1;
        this.richTextBox1.Text = "";
        this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
        // 
        // statusStrip1
        // 
        this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
        this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.toolStripStatusLabel1});
        this.statusStrip1.Location = new System.Drawing.Point(0, 450);
        this.statusStrip1.Name = "statusStrip1";
        this.statusStrip1.Size = new System.Drawing.Size(1000, 22);
        this.statusStrip1.TabIndex = 2;
        this.statusStrip1.Text = "statusStrip1";
        // 
        // toolStripStatusLabel1
        // 
        this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
        this.toolStripStatusLabel1.Size = new System.Drawing.Size(50, 17);
        this.toolStripStatusLabel1.Text = "Hazır";
        // 
        // openFileDialog1
        // 
        this.openFileDialog1.Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
        this.openFileDialog1.Title = "Dosya Aç";
        // 
        // saveFileDialog1
        // 
        this.saveFileDialog1.Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
        this.saveFileDialog1.Title = "Dosya Kaydet";
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1000, 472);
        this.Controls.Add(this.richTextBox1);
        this.Controls.Add(this.statusStrip1);
        this.Controls.Add(this.menuStrip1);
        this.MainMenuStrip = this.menuStrip1;
        this.Name = "Form1";
        this.Text = "Not Defteri";
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.menuStrip1.ResumeLayout(false);
        this.menuStrip1.PerformLayout();
        this.statusStrip1.ResumeLayout(false);
        this.statusStrip1.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem dosyaToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem yeniToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem acToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem kaydetToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem farkliKaydetToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ToolStripMenuItem cikisToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem duzenleToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem geriAlToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    private System.Windows.Forms.ToolStripMenuItem kesToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem kopyalaToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem yapistirToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
    private System.Windows.Forms.ToolStripMenuItem tumunuSecToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem bicimToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem yaziTipiToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem renkToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem gorunumToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem durumCubuguToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem yardimToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem hakkindaToolStripMenuItem;
    private System.Windows.Forms.RichTextBox richTextBox1;
    private System.Windows.Forms.StatusStrip statusStrip1;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
    private System.Windows.Forms.OpenFileDialog openFileDialog1;
    private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    private System.Windows.Forms.FontDialog fontDialog1;
    private System.Windows.Forms.ColorDialog colorDialog1;
}
