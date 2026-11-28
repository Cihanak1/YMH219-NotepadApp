using System.Globalization;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace NotepadApp;

public partial class Form1 : Form
{
    // Bellekteki notları saklayan ana liste
    private List<Not> notlar = new List<Not>();

    // Şu an formda seçili veya düzenlenen not
    private Not? seciliNot = null;

    // Liste yenilenirken veya arama yapılırken seçim olayının döngüye girmesini önleyen bayrak
    private bool listeGuncelleniyor = false;

    // Bozuk dosya veya okuma hatası durumunda mevcut dosyayı korumak için yazma izni bayrağı
    private bool dosyaYazilabilirMi = true;

    // Arama kutusundaki bir önceki geçerli arama metni (İptal durumunda geri yüklemek için)
    private string sonGecerliAramaMetni = "";

    // Notların saklanacağı dosya yolu (AppData/Local/NotepadApp/notlar.json)
    public string DosyaYolu { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "NotepadApp",
        "notlar.json"
    );

    public Form1()
    {
        InitializeComponent();

        // Kısayol tuşlarını form düzeyinde yakalamak için
        KeyPreview = true;

        // Buton olaylarını bağla
        btnYeni.Click += btnYeni_Click;
        btnKaydet.Click += btnKaydet_Click;
        btnSil.Click += btnSil_Click;
        btnTxtAktar.Click += btnTxtAktar_Click;

        // Arama ve liste olaylarını bağla
        txtArama.TextChanged += txtArama_TextChanged;
        lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;

        // Menü olaylarını bağla
        tsmiYeni.Click += btnYeni_Click;
        tsmiKaydet.Click += btnKaydet_Click;
        tsmiTxtAktar.Click += btnTxtAktar_Click;
        tsmiCikis.Click += (s, e) => Close();

        // Uygulama açılışında kayıtlı notları yükle
        NotlariYukle();
    }

    // Ctrl+N ve Ctrl+S kısayol tuşlarını yakalar
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Control && e.KeyCode == Keys.N)
        {
            btnYeni_Click(this, EventArgs.Empty);
            e.SuppressKeyPress = true;
        }
        else if (e.Control && e.KeyCode == Keys.S)
        {
            btnKaydet_Click(this, EventArgs.Empty);
            e.SuppressKeyPress = true;
        }
    }

    // Form kapatılırken kaydedilmemiş değişiklik kontrolü yapar
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);

        if (!KaydedilmemisDegisiklikleriKontrolEt())
        {
            e.Cancel = true;
        }
    }

    // Form alanlarında henüz kaydedilmemiş değişiklik olup olmadığını tespit eder
    public bool KaydedilmemisDegisiklikVarMi()
    {
        if (seciliNot == null)
        {
            // Yeni not yazılırken başlık veya içerik girilmiş mi?
            return !string.IsNullOrWhiteSpace(txtBaslik.Text) || !string.IsNullOrWhiteSpace(rtbIcerik.Text);
        }
        else
        {
            // Mevcut not düzenlenirken metinlerde değişiklik yapılmış mı?
            return txtBaslik.Text.Trim() != (seciliNot.Baslik ?? "") || rtbIcerik.Text != (seciliNot.Icerik ?? "");
        }
    }

    // Kaydedilmemiş değişiklik varsa kullanıcıya sorar: Evet (kaydet), Hayır (kaydetme), İptal (işlemi durdur)
    public bool KaydedilmemisDegisiklikleriKontrolEt()
    {
        if (!KaydedilmemisDegisiklikVarMi())
        {
            return true;
        }

        DialogResult cevap = MessageBox.Show(
            "Kaydedilmemiş değişiklikleriniz var. Değişiklikleri kaydetmek istiyor musunuz?",
            "Kaydedilmemiş Değişiklik",
            MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Question
        );

        if (cevap == DialogResult.Yes)
        {
            // Değişiklikleri kaydetmeyi dene
            return NotuKaydet();
        }
        else if (cevap == DialogResult.No)
        {
            // Değişiklikleri kaydetmeden devam et
            return true;
        }
        else
        {
            // İptal: İşlemi durdur ve mevcut hali koru
            return false;
        }
    }

    // Yeni not butonuna basıldığında
    private void btnYeni_Click(object? sender, EventArgs e)
    {
        if (!KaydedilmemisDegisiklikleriKontrolEt())
        {
            return;
        }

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

    // Kaydet butonuna tıklandığında
    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        NotuKaydet();
    }

    // Form alanlarındaki notu belleğe ve JSON dosyasına kaydeder
    public bool NotuKaydet()
    {
        string baslik = txtBaslik.Text.Trim();

        // Başlık boş olamaz
        if (string.IsNullOrWhiteSpace(baslik))
        {
            MessageBox.Show("Lütfen not için bir başlık girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtBaslik.Focus();
            return false;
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
            return true;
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
            return false;
        }
    }

    // ListBox içeriğini arama kutusundaki filtreye göre günceller
    public void NotListesiniYenile()
    {
        listeGuncelleniyor = true;

        lstNotlar.Items.Clear();
        string aramaMetni = txtArama.Text.Trim();
        var compareInfo = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;

        foreach (Not n in notlar)
        {
            if (n == null) continue;

            if (string.IsNullOrWhiteSpace(aramaMetni))
            {
                lstNotlar.Items.Add(n);
            }
            else
            {
                // Hem başlıkta hem içerikte Türkçe kültürüne uygun ve büyük/küçük harf duyarsız arama
                bool baslikEslesiyor = compareInfo.IndexOf(n.Baslik ?? "", aramaMetni, CompareOptions.IgnoreCase) >= 0;
                bool icerikEslesiyor = compareInfo.IndexOf(n.Icerik ?? "", aramaMetni, CompareOptions.IgnoreCase) >= 0;

                if (baslikEslesiyor || icerikEslesiyor)
                {
                    lstNotlar.Items.Add(n);
                }
            }
        }

        // Seçili not listede mevcutsa seçili tut
        if (seciliNot != null && lstNotlar.Items.Contains(seciliNot))
        {
            lstNotlar.SelectedItem = seciliNot;
        }

        listeGuncelleniyor = false;

        // Durum çubuğunu güncelle
        if (!string.IsNullOrWhiteSpace(aramaMetni))
        {
            tsslDurum.Text = $"Arama sonucu: {lstNotlar.Items.Count} not bulundu.";
        }
        else
        {
            tsslDurum.Text = $"Toplam {notlar.Count} not listeleniyor.";
        }
    }

    // Arama kutusuna metin girildikçe veya silindikçe çalışır
    private void txtArama_TextChanged(object? sender, EventArgs e)
    {
        if (listeGuncelleniyor) return;

        string aramaMetni = txtArama.Text.Trim();
        var compareInfo = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;

        // Eğer seçili not üzerinde kaydedilmemiş değişiklik varken not filtreyle görünmez olacaksa uyar
        if (seciliNot != null && KaydedilmemisDegisiklikVarMi())
        {
            bool halaEslesiyor = string.IsNullOrWhiteSpace(aramaMetni) ||
                                 compareInfo.IndexOf(seciliNot.Baslik ?? "", aramaMetni, CompareOptions.IgnoreCase) >= 0 ||
                                 compareInfo.IndexOf(seciliNot.Icerik ?? "", aramaMetni, CompareOptions.IgnoreCase) >= 0;

            if (!halaEslesiyor)
            {
                if (!KaydedilmemisDegisiklikleriKontrolEt())
                {
                    // İptal edildiyse arama kutusunu önceki metne geri döndür
                    listeGuncelleniyor = true;
                    txtArama.Text = sonGecerliAramaMetni;
                    listeGuncelleniyor = false;
                    return;
                }
            }
        }
        else if (seciliNot == null && KaydedilmemisDegisiklikVarMi())
        {
            // Yeni not alanında yazılmış kaydedilmemiş metin varken arama yapılıyorsa uyar
            if (!KaydedilmemisDegisiklikleriKontrolEt())
            {
                listeGuncelleniyor = true;
                txtArama.Text = sonGecerliAramaMetni;
                listeGuncelleniyor = false;
                return;
            }
        }

        sonGecerliAramaMetni = txtArama.Text;
        NotListesiniYenile();

        // Filtreleme sonucu seçili not listeden kalktıysa alanları temizle ki görünmeyen nota yanlış işlem yapılmasın
        if (seciliNot != null && !lstNotlar.Items.Contains(seciliNot))
        {
            YeniNotAlanlariniTemizle();
        }
    }

    // Listeden bir not seçildiğinde
    private void lstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (listeGuncelleniyor)
        {
            return;
        }

        if (lstNotlar.SelectedItem is Not yeniSecilen)
        {
            // Farklı bir nota geçerken kaydedilmemiş değişiklik varsa sor
            if (yeniSecilen != seciliNot && KaydedilmemisDegisiklikVarMi())
            {
                if (!KaydedilmemisDegisiklikleriKontrolEt())
                {
                    // İptal edildiyse eski notu listede tekrar seçili tut ve geçişi iptal et
                    listeGuncelleniyor = true;
                    lstNotlar.SelectedItem = seciliNot;
                    listeGuncelleniyor = false;
                    return;
                }
            }

            seciliNot = yeniSecilen;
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

    // Notları JSON dosyasına güvenli şekilde (geçici dosya üzerinden) kaydeder
    public bool NotlariKaydet()
    {
        // Dosya koruma altındaysa yazmayı engelle
        if (!dosyaYazilabilirMi)
        {
            MessageBox.Show("Dosya koruma altında olduğundan veya okuma hatası oluştuğundan değişiklikler dosyaya kaydedilemez.", "Yazma Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        string geciciDosya = DosyaYolu + ".tmp";

        try
        {
            string? klasor = Path.GetDirectoryName(DosyaYolu);
            if (!string.IsNullOrEmpty(klasor) && !Directory.Exists(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            // Türkçe karakterleri koruyan ve girintili JSON ayarı
            var ayarlar = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string jsonMetin = JsonSerializer.Serialize(notlar, ayarlar);

            // Önce geçici (.tmp) dosyaya yaz
            File.WriteAllText(geciciDosya, jsonMetin, System.Text.Encoding.UTF8);

            // Yazma başarılı olduysa asıl dosyayı güvenli biçimde güncelle
            if (File.Exists(DosyaYolu))
            {
                File.Move(geciciDosya, DosyaYolu, overwrite: true);
            }
            else
            {
                File.Move(geciciDosya, DosyaYolu);
            }

            return true;
        }
        catch (Exception ex)
        {
            // Hata durumunda geçici dosyayı temizle
            try
            {
                if (File.Exists(geciciDosya))
                {
                    File.Delete(geciciDosya);
                }
            }
            catch { }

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
                dosyaYazilabilirMi = true;
                NotListesiniYenile();
                return;
            }

            string jsonMetin = File.ReadAllText(DosyaYolu, System.Text.Encoding.UTF8);

            // Dosya içi tamamen boşsa boş liste oluştur
            if (string.IsNullOrWhiteSpace(jsonMetin))
            {
                notlar = new List<Not>();
                dosyaYazilabilirMi = true;
                NotListesiniYenile();
                return;
            }

            var yuklenenler = JsonSerializer.Deserialize<List<Not>>(jsonMetin);
            // Null elemanları temizle
            notlar = yuklenenler?.Where(n => n != null).ToList() ?? new List<Not>();

            dosyaYazilabilirMi = true;
            NotListesiniYenile();
            tsslDurum.Text = $"{notlar.Count} not yüklendi.";
        }
        catch (JsonException)
        {
            // Bozuk JSON dosyası: Orijinal dosyayı silme veya üzerine yazma!
            DialogResult cevap = MessageBox.Show(
                "Not dosyası bozuk veya geçersiz biçimde. Orijinal dosya korundu.\n\n" +
                "Bozuk dosya yedeklenerek yeni bir boş liste ile başlamak istiyor musunuz?",
                "Bozuk Dosya Uyarısı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (cevap == DialogResult.Yes)
            {
                try
                {
                    // Bozuk dosyayı farklı bir isimle yedekle
                    string klasor = Path.GetDirectoryName(DosyaYolu) ?? "";
                    string yedekDosya = Path.Combine(klasor, $"notlar_bozuk_yedek_{DateTime.Now:yyyyMMdd_HHmmss}.json");
                    File.Copy(DosyaYolu, yedekDosya, true);

                    // Yedekleme başarılı olduğu için yeni temiz dosya yazılabilir
                    notlar = new List<Not>();
                    dosyaYazilabilirMi = true;
                    NotListesiniYenile();
                    tsslDurum.Text = "Bozuk dosya yedeklendi, boş liste ile başlatıldı.";
                }
                catch (Exception ex)
                {
                    // Yedekleme başarısız olursa orijinal dosyanın üzerine yazılmasını engelle!
                    dosyaYazilabilirMi = false;
                    notlar = new List<Not>();
                    NotListesiniYenile();
                    MessageBox.Show("Bozuk dosya yedeklenemediği için dosya korumaya alındı ve üzerine yazma engellendi:\n" + ex.Message, "Yedekleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tsslDurum.Text = "Bozuk dosya koruma altında.";
                }
            }
            else
            {
                // Kullanıcı Hayır dedi: Dosya değiştirilmeyecek, yazma engellendi
                dosyaYazilabilirMi = false;
                notlar = new List<Not>();
                NotListesiniYenile();
                tsslDurum.Text = "Bozuk dosya korundu, değişiklik kaydı engellendi.";
            }
        }
        catch (Exception ex)
        {
            // Dosya okuma veya erişim hatası: Dosyanın üzerine yazmayı engelle
            dosyaYazilabilirMi = false;
            notlar = new List<Not>();
            NotListesiniYenile();
            MessageBox.Show("Notlar yüklenirken bir hata oluştu. Orijinal dosyayı korumak için yazma işlemleri durduruldu:\n" + ex.Message, "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            tsslDurum.Text = "Dosya okunamadı, koruma aktif.";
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
