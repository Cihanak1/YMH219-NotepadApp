# Not Defteri Uygulaması (NotepadApp)

Bu proje, YMH219 Nesne Tabanlı Programlama dersi kapsamında C# ve Windows Forms (.NET 8) kullanılarak geliştirilen bir not defteri uygulamasıdır.

## Kullanılan Teknolojiler
- C#
- Windows Forms (.NET 8)
- System.Text.Json (JSON serileştirme)
- System.IO (Dosya işlemleri)

## Özellikler (Aşama 3)
- `Not` sınıfı ile nesne tabanlı not modeli (`Baslik`, `Icerik`, `OlusturmaTarihi`, `DuzenlemeTarihi`).
- `List<Not>` koleksiyonu kullanılarak notların bellekte yönetimi.
- **Kalıcı JSON Depolama:** Notlar kullanıcının yerel uygulama veri klasöründe (`%LocalAppData%\NotepadApp\notlar.json`) JSON formatında saklanır.
- **Otomatik Yükleme:** Uygulama açıldığında kayıtlı notlar otomatik olarak yüklenir; ilk çalıştırmada dosya yoksa temiz bir listeyle başlar.
- **Otomatik Kaydetme:** Not ekleme, güncelleme ve silme işlemleri tamamlandıktan sonra dosya otomatik olarak güncellenir.
- **Güvenli Hata Yönetimi:** Dosya okuma/yazma hataları ve bozuk JSON durumları `try-catch` blokları ile kontrol edilir; bozuk dosyaların üzerine yazılmaz ve orijinal içerik korunur.
- **TXT Olarak Dışa Aktarma:** Seçili not, `SaveFileDialog` penceresi açılarak başlık, oluşturma tarihi, son düzenleme tarihi ve içeriğiyle birlikte UTF-8 formatında `.txt` dosyası olarak kaydedilebilir.
- **Karakter ve Değişiklik Kontrolleri:** Dosya adındaki geçersiz karakterler otomatik temizlenir; kaydedilmemiş değişiklikler varken dışa aktarma yapılırsa kullanıcı uyarılır.
- **Türkçe Karakter Desteği:** JSON ve metin dosyalarında Türkçe karakterler bozulmadan UTF-8 formatında korunur.
- ListBox ile notlar arasında geçiş, seçim ve detay görüntüleme.
- Dosya menüsü ve durum çubuğu bildirimleri.

## JSON Dosya Konumu
Uygulamanın verileri kullanıcının yerel uygulama dizininde saklanır:
`%LocalAppData%\NotepadApp\notlar.json`

## Çalıştırma
Projeyi Visual Studio ile açıp `F5` tuşuna basarak veya terminalde `dotnet run` komutuyla çalıştırabilirsiniz.
