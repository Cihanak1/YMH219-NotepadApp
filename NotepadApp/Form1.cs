using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace NotepadApp;

public partial class Form1 : Form
{
    // Bellekteki notları saklayan liste
    private List<Not> notlar = new List<Not>();

    // Şu an seçili olan not
    private Not? seciliNot = null;

    // Liste yenilenirken seçim olayının form alanlarını ezmesini önleyen bayrak
    private bool listeGuncelleniyor = false;

    // Notların saklanacağı dosya yolu (AppData/Local/NotepadApp/notlar.json)
    public string DosyaYolu { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "NotepadApp",
        "notlar.json"
    );

    public Form1()
    {
        InitializeComponent();

        // Buton olaylarını bağla
        btnYeni.Click += btnYeni_Click;
        btnKaydet.Click += btnKaydet_Click;
        btnSil.Click += btnSil_Click;
        btnTxtAktar.Click += btnTxtAktar_Click;
        lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;

        // Menü olaylarını bağla
        tsmiYeni.Click += btnYeni_Click;
        tsmiKaydet.Click += btnKaydet_Click;
        tsmiTxtAktar.Click += btnTxtAktar_Click;
        tsmiCikis.Click += (s, e) => Close();

        // Uygulama açılışında kayıtlı notları yükle
        NotlariYukle();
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

    // Kaydet butonuna tıklandığında (Ekleme veya Güncelleme ve Otomatik Kayıt)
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
        bool yeniNotMu = (seciliNot == null);
        Not? yeniEklenen = null;
        string eskiBaslik = "";
        string eskiIcerik = "";
        DateTime eskiDuzenlemeTarihi = DateTime.MinValue;

        if (yeniNotMu)
        {
            // Yeni not nesnesi oluşturuluyor
            yeniEklenen = new Not
            {
                Baslik = baslik,
                Icerik = icerik,
                OlusturmaTarihi = DateTime.Now,
                DuzenlemeTarihi = DateTime.Now
            };

            notlar.Add(yeniEklenen);
        }
        else
        {
            // Mevcut not güncelleniyor (Yedek değerler tutuluyor)
            eskiBaslik = seciliNot!.Baslik;
            eskiIcerik = seciliNot.Icerik;
            eskiDuzenlemeTarihi = seciliNot.DuzenlemeTarihi;

            seciliNot.Baslik = baslik;
            seciliNot.Icerik = icerik;
            seciliNot.DuzenlemeTarihi = DateTime.Now;
        }

        // Değişiklikleri JSON dosyasına kaydet
        bool basarili = NotlariKaydet();

        if (basarili)
        {
            if (yeniNotMu)
            {
                seciliNot = yeniEklenen;
                tsslDurum.Text = "Yeni not kaydedildi.";
            }
            else
            {
                tsslDurum.Text = "Not güncellendi.";
            }

            TarihleriGoster(seciliNot!);
            NotListesiniYenile();
        }
        else
        {
            // Dosyaya yazılamadıysa bellek durumunu geri al, ancak ekrandaki metinleri koru
            if (yeniNotMu && yeniEklenen != null)
            {
                notlar.Remove(yeniEklenen);
            }
            else if (!yeniNotMu && seciliNot != null)
            {
                seciliNot.Baslik = eskiBaslik;
                seciliNot.Icerik = eskiIcerik;
                seciliNot.DuzenlemeTarihi = eskiDuzenlemeTarihi;
            }

            tsslDurum.Text = "Değişiklik kaydedilemedi, metin korundu.";
        }
    }

    // ListBox içeriğini günceller
    public void NotListesiniYenile()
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
            Not silinecek = seciliNot;
            int silinenIndex = notlar.IndexOf(silinecek);
            notlar.Remove(silinecek);

            bool basarili = NotlariKaydet();

            if (basarili)
            {
                YeniNotAlanlariniTemizle();
                NotListesiniYenile();
                tsslDurum.Text = "Not silindi.";
            }
            else
            {
                // Dosyaya yazılamadıysa silinen notu listeye geri ekle
                if (silinenIndex >= 0)
                {
                    notlar.Insert(silinenIndex, silinecek);
                }
                else
                {
                    notlar.Add(silinecek);
                }

                tsslDurum.Text = "Not silinemedi (dosya hatası).";
            }
        }
        else
        {
            tsslDurum.Text = "Silme işlemi iptal edildi.";
        }
    }

    // Notları JSON dosyasına kaydeder
    public bool NotlariKaydet()
    {
        try
        {
            string? klasor = Path.GetDirectoryName(DosyaYolu);
            if (!string.IsNullOrEmpty(klasor) && !Directory.Exists(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            // Türkçe karakterleri bozmayan ve okunaklı JSON ayarı
            var ayarlar = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string jsonMetin = JsonSerializer.Serialize(notlar, ayarlar);
            File.WriteAllText(DosyaYolu, jsonMetin, System.Text.Encoding.UTF8);
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Notlar kaydedilirken bir hata oluştu:\n" + ex.Message, "Dosya Yazma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    // Uygulama açılışında notları JSON dosyasından yükler
    public void NotlariYukle()
    {
        try
        {
            // İlk açılışta dosya yoksa normal karşıla ve boş listeyle başla
            if (!File.Exists(DosyaYolu))
            {
                notlar = new List<Not>();
                NotListesiniYenile();
                return;
            }

            string jsonMetin = File.ReadAllText(DosyaYolu, System.Text.Encoding.UTF8);

            // Dosya içi tamamen boşsa boş liste oluştur
            if (string.IsNullOrWhiteSpace(jsonMetin))
            {
                notlar = new List<Not>();
                NotListesiniYenile();
                return;
            }

            var yuklenenler = JsonSerializer.Deserialize<List<Not>>(jsonMetin);
            notlar = yuklenenler ?? new List<Not>();

            NotListesiniYenile();
            tsslDurum.Text = $"{notlar.Count} not yüklendi.";
        }
        catch (JsonException)
        {
            // Bozuk JSON dosyası: Orijinal dosyayı silme veya üzerine yazma!
            DialogResult cevap = MessageBox.Show(
                "Not dosyası bozuk veya geçersiz biçimde. Orijinal dosya korundu.\n\nBu oturum için boş liste ile başlamak istiyor musunuz?",
                "Bozuk Dosya Uyarısı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (cevap == DialogResult.Yes)
            {
                notlar = new List<Not>();
                NotListesiniYenile();
                tsslDurum.Text = "Bozuk dosya nedeniyle boş liste ile başlatıldı.";
            }
            else
            {
                tsslDurum.Text = "Not dosyası okunamadı.";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Notlar yüklenirken bir hata oluştu:\n" + ex.Message, "Dosya Okuma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            notlar = new List<Not>();
            NotListesiniYenile();
        }
    }

    // Seçili notu TXT dosyası olarak dışa aktarır
    private void btnTxtAktar_Click(object? sender, EventArgs e)
    {
        if (seciliNot == null)
        {
            MessageBox.Show("Lütfen dışa aktarmak için bir not seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Düzenleme alanlarında kaydedilmemiş değişiklik varsa kullanıcıya bilgi ver
        if (txtBaslik.Text.Trim() != seciliNot.Baslik || rtbIcerik.Text != seciliNot.Icerik)
        {
            DialogResult cevap = MessageBox.Show(
                "Düzenleme alanlarında kaydedilmemiş değişiklikler var.\nDışa aktarma işlemi son kaydedilmiş not içeriği ile yapılacaktır.\nDevam etmek istiyor musunuz?",
                "Kaydedilmemiş Değişiklik",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information
            );

            if (cevap != DialogResult.Yes)
            {
                tsslDurum.Text = "Dışa aktarma işlemi iptal edildi.";
                return;
            }
        }

        // Dosya adı için geçersiz karakterleri temizle
        string gecerliDosyaAdi = seciliNot.Baslik;
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            gecerliDosyaAdi = gecerliDosyaAdi.Replace(c.ToString(), "");
        }

        if (string.IsNullOrWhiteSpace(gecerliDosyaAdi))
        {
            gecerliDosyaAdi = "Not";
        }

        using SaveFileDialog sfd = new SaveFileDialog();
        sfd.Filter = "Metin Dosyaları (*.txt)|*.txt";
        sfd.DefaultExt = "txt";
        sfd.FileName = gecerliDosyaAdi;

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                string icerikMetni = $"Başlık: {seciliNot.Baslik}{Environment.NewLine}" +
                                     $"Oluşturma Tarihi: {seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}" +
                                     $"Son Düzenleme Tarihi: {seciliNot.DuzenlemeTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}" +
                                     $"----------------------------------------{Environment.NewLine}" +
                                     seciliNot.Icerik;

                File.WriteAllText(sfd.FileName, icerikMetni, System.Text.Encoding.UTF8);
                tsslDurum.Text = "Not metin dosyası olarak aktarıldı.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Metin dosyası kaydedilirken bir hata oluştu:\n" + ex.Message, "Dışa Aktarma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        else
        {
            tsslDurum.Text = "Dışa aktarma iptal edildi.";
        }
    }

    // Tarih etiketlerini ekrana yansıtır
    private void TarihleriGoster(Not n)
    {
        lblOlusturmaTarihi.Text = $"Oluşturma Tarihi: {n.OlusturmaTarihi:dd.MM.yyyy HH:mm}";
        lblDuzenlemeTarihi.Text = $"Son Düzenleme Tarihi: {n.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
    }
}
