# Not Defteri Uygulaması

## Projenin Amacı
Bu proje, YMH219 Nesne Tabanlı Programlama dersi kapsamında C# ve Windows Forms kullanılarak geliştirilmiş bir masaüstü not defteri uygulamasıdır. Uygulama; nesne tabanlı programlama prensiplerini, koleksiyon yönetimini, System.Text.Json ile dosya serileştirmeyi ve hata yönetimini uygulamalı olarak pekiştirmek amacıyla hazırlanmıştır.

## Kullanılan Teknolojiler
- C#
- .NET 8
- Windows Forms
- System.IO
- System.Text.Json

Projede harici hiçbir üçüncü parti NuGet paketi veya veritabanı kütüphanesi kullanılmamıştır.

## Uygulamanın Özellikleri
- **Not Yönetimi:** Başlık ve içerikten oluşan yeni notlar oluşturma, düzenleme ve onaylı silme.
- **Kalıcı JSON Kayıt:** Notlar yerel diskte `%LocalAppData%\NotepadApp\notlar.json` dosyasında okunabilir, girintili ve UTF-8 formatında saklanır.
- **Güvenli Dosya Yazma:** Kaydetme işlemi doğrudan ana dosya yerine önce geçici `.tmp` dosyasına yazılır, başarıyla tamamlandığında asıl dosya güncellenir.
- **Bozuk Dosya Koruması:** JSON dosyası bozulduğunda veya geçersiz olduğunda dosyanın üzerine yazılmaz; kullanıcı onayıyla zaman damgalı olarak yedeklenir.
- **Canlı Arama ve Filtreleme:** Arama kutusuna yazıldıkça başlık ve içerik üzerinde büyük/küçük harf duyarsız ve Türkçe karakter (`I`, `İ`, `ı`, `i`) kurallarına uygun anlık arama yapılır.
- **Kaydedilmemiş Değişiklik Uyarısı:** Yeni nota geçerken, listeden başka not seçerken, arama filtresi uygularken veya uygulama kapatılırken kaydedilmemiş metinler için kullanıcıya kaydetme onayı sorulur.
- **TXT Dışa Aktarma:** Seçili not, dosya adı karakterleri temizlenerek başlık, oluşturma tarihi, son düzenleme tarihi ve içeriğiyle birlikte `.txt` dosyası olarak kaydedilebilir.
- **Kısayol Tuşları:** Yeni not için `Ctrl+N` ve hızlı kaydetme için `Ctrl+S` kısayolları.
- **Arayüz:** Minimum pencere boyutu sınırlaması (`700x480`), tarih etiketleri ve bilgilendirici durum çubuğu.

## Kurulum ve Çalıştırma

Projeyi çalıştırmak için bilgisayarınızda .NET 8 SDK yüklü olmalıdır.

### Visual Studio ile Çalıştırma:
1. `NotepadApp.sln` çözüm dosyasını Visual Studio ile açın.
2. Üst menüden `Başlat` butonuna basın veya klavyeden `F5` tuşuna basın.

### Terminal ile Çalıştırma:
Proje kök dizininde aşağıdaki komutu çalıştırabilirsiniz:

```bash
dotnet run --project NotepadApp/NotepadApp.csproj
```

## Ekran Görüntüleri

![Ana Uygulama Ekranı](screenshots/ekran1.png)

![Arama ve Filtreleme](screenshots/ekran2.png)

## Bilinen Sınırlamalar ve Geliştirme Notları
- Uygulama Windows Forms teknolojisi ile geliştirildiği için yalnızca Windows işletim sistemlerinde çalışmaktadır.
- Notlar yerel bilgisayardaki JSON dosyasında saklanmaktadır; bulut veya cihazlar arası senkronizasyon özelliği bulunmamaktadır.
- Basit ve anlaşılır bir ders projesi olarak tasarlandığı için zengin metin biçimlendirmesi (kalın, italik vb.) veya etiketleme sistemi içermemektedir.

## Öğrenci Bilgileri
- **Ad Soyad:** Cihan Akalın
- **Öğrenci Numarası:** [Doğrulama Bekleniyor]
- **Ders:** YMH219 Nesne Tabanlı Programlama
