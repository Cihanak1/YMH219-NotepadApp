namespace NotepadApp;

public partial class Form1 : Form
{
    // Bellekteki notları saklayan liste
    private List<Not> notlar = new List<Not>();

    // Şu an seçili olan not
    private Not? seciliNot = null;

    // Liste yenilenirken seçim olayının form alanlarını ezmesini önleyen bayrak
    private bool listeGuncelleniyor = false;

    public Form1()
    {
        InitializeComponent();

        // Buton olaylarını bağla
        btnYeni.Click += btnYeni_Click;
        btnKaydet.Click += btnKaydet_Click;
        btnSil.Click += btnSil_Click;
        lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;

        // Menü olaylarını bağla
        tsmiYeni.Click += btnYeni_Click;
        tsmiKaydet.Click += btnKaydet_Click;
        tsmiCikis.Click += (s, e) => Close();
    }

    // Yeni not oluşturma butonuna tıklandığında
    private void btnYeni_Click(object? sender, EventArgs e)
    {
        YeniNotAlanlariniTemizle();
        tsslDurum.Text = "Yeni not için hazır.";
    }

    // Metin alanlarını ve seçim durumunu sıfırlar
    private void YeniNotAlanlariniTemizle()
    {
        seciliNot = null;
        txtBaslik.Clear();
        rtbIcerik.Clear();
        lblOlusturmaTarihi.Text = "Oluşturma Tarihi: -";
        lblDuzenlemeTarihi.Text = "Son Düzenleme Tarihi: -";

        listeGuncelleniyor = true;
        lstNotlar.SelectedIndex = -1;
        listeGuncelleniyor = false;

        txtBaslik.Focus();
    }

    // Kaydet butonuna tıklandığında (Ekleme veya Güncelleme)
    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        string baslik = txtBaslik.Text.Trim();

        // Başlık boş olamaz
        if (string.IsNullOrWhiteSpace(baslik))
        {
            MessageBox.Show("Lütfen not için bir başlık girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtBaslik.Focus();
            return;
        }

        string icerik = rtbIcerik.Text;

        if (seciliNot == null)
        {
            // Yeni not oluşturuluyor
            Not yeniNot = new Not
            {
                Baslik = baslik,
                Icerik = icerik,
                OlusturmaTarihi = DateTime.Now,
                DuzenlemeTarihi = DateTime.Now
            };

            notlar.Add(yeniNot);
            seciliNot = yeniNot;

            tsslDurum.Text = "Yeni not belleğe eklendi.";
        }
        else
        {
            // Mevcut not güncelleniyor (Oluşturma tarihi korunur)
            seciliNot.Baslik = baslik;
            seciliNot.Icerik = icerik;
            seciliNot.DuzenlemeTarihi = DateTime.Now;

            tsslDurum.Text = "Not güncellendi (bellekte saklandı).";
        }

        // Arayüzü ve listeyi güncelle
        TarihleriGoster(seciliNot);
        NotListesiniYenile();
    }

    // ListBox içeriğini günceller
    private void NotListesiniYenile()
    {
        listeGuncelleniyor = true;

        lstNotlar.Items.Clear();
        foreach (Not n in notlar)
        {
            lstNotlar.Items.Add(n);
        }

        // Seçili notu listede de seçili tut
        if (seciliNot != null)
        {
            lstNotlar.SelectedItem = seciliNot;
        }

        listeGuncelleniyor = false;
    }

    // Listeden bir not seçildiğinde
    private void lstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (listeGuncelleniyor)
        {
            return;
        }

        if (lstNotlar.SelectedItem is Not secilen)
        {
            seciliNot = secilen;
            txtBaslik.Text = seciliNot.Baslik;
            rtbIcerik.Text = seciliNot.Icerik;
            TarihleriGoster(seciliNot);
            tsslDurum.Text = "Not yüklendi.";
        }
    }

    // Sil butonuna tıklandığında
    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (seciliNot == null)
        {
            MessageBox.Show("Lütfen silmek istediğiniz bir notu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult sonuc = MessageBox.Show(
            $"\"{seciliNot.Baslik}\" başlıklı notu silmek istediğinize emin misiniz?",
            "Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (sonuc == DialogResult.Yes)
        {
            notlar.Remove(seciliNot);
            YeniNotAlanlariniTemizle();
            NotListesiniYenile();
            tsslDurum.Text = "Not silindi.";
        }
        else
        {
            tsslDurum.Text = "Silme işlemi iptal edildi.";
        }
    }

    // Tarih etiketlerini ekrana yansıtır
    private void TarihleriGoster(Not n)
    {
        lblOlusturmaTarihi.Text = $"Oluşturma Tarihi: {n.OlusturmaTarihi:dd.MM.yyyy HH:mm}";
        lblDuzenlemeTarihi.Text = $"Son Düzenleme Tarihi: {n.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
    }
}
