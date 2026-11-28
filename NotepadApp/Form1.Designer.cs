namespace NotepadApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private MenuStrip menuStrip1;
    private ToolStripMenuItem tsmiDosya;
    private ToolStripMenuItem tsmiYeni;
    private ToolStripMenuItem tsmiKaydet;
    private ToolStripMenuItem tsmiTxtAktar;
    private ToolStripSeparator toolStripSeparator1;
    private ToolStripMenuItem tsmiCikis;

    private Label lblArama;
    private TextBox txtArama;
    private Label lblNotlar;
    private ListBox lstNotlar;

    private Label lblBaslik;
    private TextBox txtBaslik;
    private Label lblIcerik;
    private RichTextBox rtbIcerik;

    private Label lblOlusturmaTarihi;
    private Label lblDuzenlemeTarihi;

    private Button btnYeni;
    private Button btnKaydet;
    private Button btnSil;
    private Button btnTxtAktar;

    private StatusStrip statusStrip1;
    private ToolStripStatusLabel tsslDurum;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        menuStrip1 = new MenuStrip();
        tsmiDosya = new ToolStripMenuItem();
        tsmiYeni = new ToolStripMenuItem();
        tsmiKaydet = new ToolStripMenuItem();
        tsmiTxtAktar = new ToolStripMenuItem();
        toolStripSeparator1 = new ToolStripSeparator();
        tsmiCikis = new ToolStripMenuItem();

        lblArama = new Label();
        txtArama = new TextBox();
        lblNotlar = new Label();
        lstNotlar = new ListBox();

        lblBaslik = new Label();
        txtBaslik = new TextBox();
        lblIcerik = new Label();
        rtbIcerik = new RichTextBox();

        lblOlusturmaTarihi = new Label();
        lblDuzenlemeTarihi = new Label();

        btnYeni = new Button();
        btnKaydet = new Button();
        btnSil = new Button();
        btnTxtAktar = new Button();

        statusStrip1 = new StatusStrip();
        tsslDurum = new ToolStripStatusLabel();

        menuStrip1.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();

        // 
        // menuStrip1
        // 
        menuStrip1.Items.AddRange(new ToolStripItem[] { tsmiDosya });
        menuStrip1.Location = new Point(0, 0);
        menuStrip1.Name = "menuStrip1";
        menuStrip1.Size = new Size(834, 24);
        menuStrip1.TabIndex = 0;
        menuStrip1.Text = "menuStrip1";

        // 
        // tsmiDosya
        // 
        tsmiDosya.DropDownItems.AddRange(new ToolStripItem[] {
            tsmiYeni,
            tsmiKaydet,
            tsmiTxtAktar,
            toolStripSeparator1,
            tsmiCikis
        });
        tsmiDosya.Name = "tsmiDosya";
        tsmiDosya.Size = new Size(51, 20);
        tsmiDosya.Text = "&Dosya";

        // 
        // tsmiYeni
        // 
        tsmiYeni.Name = "tsmiYeni";
        tsmiYeni.ShortcutKeys = Keys.Control | Keys.N;
        tsmiYeni.Size = new Size(180, 22);
        tsmiYeni.Text = "&Yeni Not";

        // 
        // tsmiKaydet
        // 
        tsmiKaydet.Name = "tsmiKaydet";
        tsmiKaydet.ShortcutKeys = Keys.Control | Keys.S;
        tsmiKaydet.Size = new Size(180, 22);
        tsmiKaydet.Text = "&Kaydet";

        // 
        // tsmiTxtAktar
        // 
        tsmiTxtAktar.Name = "tsmiTxtAktar";
        tsmiTxtAktar.Size = new Size(160, 22);
        tsmiTxtAktar.Text = "&TXT Olarak Aktar";

        // 
        // toolStripSeparator1
        // 
        toolStripSeparator1.Name = "toolStripSeparator1";
        toolStripSeparator1.Size = new Size(157, 6);

        // 
        // tsmiCikis
        // 
        tsmiCikis.Name = "tsmiCikis";
        tsmiCikis.Size = new Size(160, 22);
        tsmiCikis.Text = "Çı&kış";

        // 
        // lblArama
        // 
        lblArama.AutoSize = true;
        lblArama.Location = new Point(12, 33);
        lblArama.Name = "lblArama";
        lblArama.Size = new Size(57, 15);
        lblArama.TabIndex = 1;
        lblArama.Text = "Not Ara:";

        // 
        // txtArama
        // 
        txtArama.Location = new Point(12, 53);
        txtArama.Name = "txtArama";
        txtArama.PlaceholderText = "Başlık veya içerikte ara...";
        txtArama.Size = new Size(230, 23);
        txtArama.TabIndex = 2;

        // 
        // lblNotlar
        // 
        lblNotlar.AutoSize = true;
        lblNotlar.Location = new Point(12, 85);
        lblNotlar.Name = "lblNotlar";
        lblNotlar.Size = new Size(43, 15);
        lblNotlar.TabIndex = 3;
        lblNotlar.Text = "Notlar:";

        // 
        // lstNotlar
        // 
        lstNotlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        lstNotlar.FormattingEnabled = true;
        lstNotlar.ItemHeight = 15;
        lstNotlar.Location = new Point(12, 105);
        lstNotlar.Name = "lstNotlar";
        lstNotlar.Size = new Size(230, 349);
        lstNotlar.TabIndex = 4;

        // 
        // lblBaslik
        // 
        lblBaslik.AutoSize = true;
        lblBaslik.Location = new Point(255, 33);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(40, 15);
        lblBaslik.TabIndex = 5;
        lblBaslik.Text = "Başlık:";

        // 
        // txtBaslik
        // 
        txtBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtBaslik.Location = new Point(255, 53);
        txtBaslik.Name = "txtBaslik";
        txtBaslik.Size = new Size(567, 23);
        txtBaslik.TabIndex = 6;

        // 
        // lblIcerik
        // 
        lblIcerik.AutoSize = true;
        lblIcerik.Location = new Point(255, 85);
        lblIcerik.Name = "lblIcerik";
        lblIcerik.Size = new Size(38, 15);
        lblIcerik.TabIndex = 7;
        lblIcerik.Text = "İçerik:";

        // 
        // rtbIcerik
        // 
        rtbIcerik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbIcerik.Location = new Point(255, 105);
        rtbIcerik.Name = "rtbIcerik";
        rtbIcerik.Size = new Size(567, 305);
        rtbIcerik.TabIndex = 8;
        rtbIcerik.Text = "";

        // 
        // lblOlusturmaTarihi
        // 
        lblOlusturmaTarihi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblOlusturmaTarihi.AutoSize = true;
        lblOlusturmaTarihi.ForeColor = Color.DimGray;
        lblOlusturmaTarihi.Location = new Point(255, 418);
        lblOlusturmaTarihi.Name = "lblOlusturmaTarihi";
        lblOlusturmaTarihi.Size = new Size(111, 15);
        lblOlusturmaTarihi.TabIndex = 9;
        lblOlusturmaTarihi.Text = "Oluşturma Tarihi: -";

        // 
        // lblDuzenlemeTarihi
        // 
        lblDuzenlemeTarihi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblDuzenlemeTarihi.AutoSize = true;
        lblDuzenlemeTarihi.ForeColor = Color.DimGray;
        lblDuzenlemeTarihi.Location = new Point(255, 439);
        lblDuzenlemeTarihi.Name = "lblDuzenlemeTarihi";
        lblDuzenlemeTarihi.Size = new Size(130, 15);
        lblDuzenlemeTarihi.TabIndex = 10;
        lblDuzenlemeTarihi.Text = "Son Düzenleme Tarihi: -";

        // 
        // btnYeni
        // 
        btnYeni.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnYeni.Location = new Point(255, 465);
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new Size(100, 32);
        btnYeni.TabIndex = 11;
        btnYeni.Text = "Yeni Not";
        btnYeni.UseVisualStyleBackColor = true;

        // 
        // btnKaydet
        // 
        btnKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnKaydet.Location = new Point(365, 465);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(100, 32);
        btnKaydet.TabIndex = 12;
        btnKaydet.Text = "Kaydet";
        btnKaydet.UseVisualStyleBackColor = true;

        // 
        // btnSil
        // 
        btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSil.Location = new Point(475, 465);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(100, 32);
        btnSil.TabIndex = 13;
        btnSil.Text = "Sil";
        btnSil.UseVisualStyleBackColor = true;

        // 
        // btnTxtAktar
        // 
        btnTxtAktar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnTxtAktar.Location = new Point(585, 465);
        btnTxtAktar.Name = "btnTxtAktar";
        btnTxtAktar.Size = new Size(140, 32);
        btnTxtAktar.TabIndex = 14;
        btnTxtAktar.Text = "TXT Olarak Aktar";
        btnTxtAktar.UseVisualStyleBackColor = true;

        // 
        // statusStrip1
        // 
        statusStrip1.Items.AddRange(new ToolStripItem[] { tsslDurum });
        statusStrip1.Location = new Point(0, 509);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Size = new Size(834, 22);
        statusStrip1.TabIndex = 15;
        statusStrip1.Text = "statusStrip1";

        // 
        // tsslDurum
        // 
        tsslDurum.Name = "tsslDurum";
        tsslDurum.Size = new Size(35, 17);
        tsslDurum.Text = "Hazır";

        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(834, 531);
        Controls.Add(statusStrip1);
        Controls.Add(btnTxtAktar);
        Controls.Add(btnSil);
        Controls.Add(btnKaydet);
        Controls.Add(btnYeni);
        Controls.Add(lblDuzenlemeTarihi);
        Controls.Add(lblOlusturmaTarihi);
        Controls.Add(rtbIcerik);
        Controls.Add(lblIcerik);
        Controls.Add(txtBaslik);
        Controls.Add(lblBaslik);
        Controls.Add(lstNotlar);
        Controls.Add(lblNotlar);
        Controls.Add(txtArama);
        Controls.Add(lblArama);
        Controls.Add(menuStrip1);
        MainMenuStrip = menuStrip1;
        MinimumSize = new Size(700, 480);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Not Defteri";
        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
