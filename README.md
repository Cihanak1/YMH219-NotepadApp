# Not Defteri Uygulaması (NotepadApp)

Bu proje, YMH219 Nesne Tabanlı Programlama dersi kapsamında C# ve Windows Forms (.NET 8) kullanılarak geliştirilen bir not defteri uygulamasıdır.

## Kullanılan Teknolojiler
- C#
- Windows Forms (.NET 8)
- System.Text.Json (JSON serileştirme)
- System.IO (Dosya işlemleri)

## Özellikler (Aşama 4)
- `Not` sınıfı ile nesne tabanlı not modeli (`Baslik`, `Icerik`, `OlusturmaTarihi`, `DuzenlemeTarihi`).
- `List<Not>` koleksiyonu kullanılarak notların bellekte yönetimi.
- **Canlı Not Arama ve Filtreleme:** Arama kutusuna yazıldıkça başlık ve içerik üzerinde büyük/küçük harf duyarsız, Türkçe karakter kurallarına (`I`, `İ`, `ı`, `i`) uygun filtreleme yapılır; arama kutusu temizlendiğinde tüm notlar tekrar listelenir.
- **Kaydedilmemiş Değişiklik Koruması:** Yeni nota geçerken, listeden başka bir not seçerken, arama filtresi nedeniyle seçili not gizlenirken veya uygulama kapatılırken kaydedilmemiş değişiklik varsa kullanıcıya onay penceresi sunulur (Evet: Kaydet, Hayır: Yoksay, İptal: İşlemi durdur ve metni koru).
- **Güvenli Dosya Yazımı (Atomic Write):** Notlar doğrudan asıl dosyanın üzerine değil, önce geçici bir `.tmp` dosyasına yazılır; yazma başarılı olduğunda asıl dosya güncellenir. Olası bir hata durumunda mevcut JSON dosyası korunur.
- **Bozuk Dosya Koruması ve Otomatik Yedekleme:** JSON dosyası bozuk veya geçersiz olduğunda dosya ezilmez; kullanıcı onayıyla bozuk dosya zaman damgalı olarak yedeklenir. Kullanıcı onay vermezse dosyaya yazma engellenerek veri kaybı önlenir.
- **Kalıcı JSON Depolama:** Notlar kullanıcının yerel uygulama veri klasöründe (`%LocalAppData%\NotepadApp\notlar.json`) girintili ve UTF-8 formatında saklanır.
- **TXT Olarak Dışa Aktarma:** Seçili not, `SaveFileDialog` ile başlık, oluşturma tarihi, son düzenleme tarihi ve içerik bilgileriyle `.txt` dosyası olarak kaydedilebilir.
- **Kısayol Tuşları:** `Ctrl+N` ile yeni not oluşturma ve `Ctrl+S` ile hızlı kaydetme desteği.
- **Kullanıcı Deneyimi:** ListBox ile notlar arasında gezinme, minimum pencere boyutu sınırlaması (`700x480`) ve durum çubuğu bildirimleri.

## JSON Dosya Konumu
Uygulamanın verileri kullanıcının yerel uygulama dizininde saklanır:
`%LocalAppData%\NotepadApp\notlar.json`

## Çalıştırma
Projeyi Visual Studio ile açıp `F5` tuşuna basarak veya terminalde `dotnet run` komutuyla çalıştırabilirsiniz.
