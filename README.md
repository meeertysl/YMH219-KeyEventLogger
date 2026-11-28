# YMH219-KeyEventLogger — Eğitsel Key Event Logger

[![Build](https://github.com/meeertysl/YMH219-KeyEventLogger/actions/workflows/build.yml/badge.svg)](https://github.com/meeertysl/YMH219-KeyEventLogger/actions/workflows/build.yml)

Klavye olaylarının (`KeyDown`, `KeyUp`) Windows Forms'ta nasıl yakalandığını ve işlendiğini gösteren eğitsel bir uygulama.
Basılan tuşları zaman bilgisiyle listeler, istenirse yerel bir `.txt` dosyasına kaydeder.
Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

**Öğrenci:** İsmet Mert Uysal — **No:** 250542017

> ## Kapsam ve Güvenlik Sınırı
> Bu proje **gerçek bir sistem keylogger'ı değildir.**
> - Yalnızca **kendi penceresi etkinken (odaktayken)** yapılan tuş girişleri kaydedilir.
> - Global klavye hook'u **yoktur**; başka uygulamalardaki tuşlar görülmez.
> - Gizli/arka planda çalışmaz, Windows başlangıcında kendiliğinden açılmaz.
> - Parola veya kimlik bilgisi yakalama yapılmaz.
> - Veri **ağ üzerinden gönderilmez**; yalnızca kullanıcı "TXT'ye Kaydet" derse yerel dosyaya yazılır.
> - Kayıt durumu pencerede açıkça gösterilir (KAYIT AÇIK / KAYIT KAPALI / pencere pasif).

## Kullanılan Teknolojiler
- C# / .NET 8 (Windows Forms)
- `KeyDown` / `KeyUp` olayları, `Form.KeyPreview`
- `System.IO` (`StreamWriter`) ile dosya yazma
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma
Gereksinimler: Windows, Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü) veya .NET 8 SDK.

```bash
git clone https://github.com/meeertysl/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet run --project KeyEventLogger
```

Visual Studio ile: `KeyEventLogger.sln` dosyasını açın ve **F5** ile çalıştırın.

## Kullanım
1. **Başlat**'a basın; gösterge **● KAYIT AÇIK** olur.
2. Uygulama penceresi etkinken klavyede tuşlara basın; her olay zaman bilgisiyle listelenir.
3. **Durdur** ile kaydı bitirin, **Temizle** ile listeyi silin.
4. **TXT'ye Kaydet** ile kayıtları bir `.txt` dosyasına yazın.

Örnek satır: `28.11.2026 21:05:09.123 | KeyDown | Ctrl+C`

## Özellikler
- Tuş adı ve milisaniyeli tarih-saat bilgisi, `KeyDown` ve `KeyUp` olayları
- Başlat / Durdur / Temizle butonları ve açık kayıt durumu göstergesi
- Değiştirici tuş bilgisi (Ctrl, Shift, Alt) ve Tab/Enter/Esc/ok tuşlarının yakalanması
- Basılı tutulan tuşun otomatik tekrarlarının tek kayıt olarak işlenmesi
- Kayıtları `.txt` dosyasına kaydetme ve dosya hatalarının kullanıcıya bildirilmesi
- Durum çubuğunda toplam tuş sayısı ve en sık kullanılan tuşlar
- Pencere odağı kaybedilince kaydın alınmadığının gösterilmesi

## Proje Yapısı
```
KeyEventLogger/
├── Models/KeyLogEntry.cs            # Tek bir tuş olayı kaydı
├── Services/KeyLogFileWriter.cs     # StreamWriter ile .txt yazma
├── Services/KeyStatistics.cs        # Toplam ve en sık kullanılan tuşlar
├── Services/LogFileException.cs     # Dosya hataları
├── MainForm.cs                      # Arayüz ve tuş olayları
└── Program.cs
```

## Ekran Görüntüleri
![Kayıt sırasında](KeyEventLogger/ekran1.png)
![Kayıt dosyası](KeyEventLogger/ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Yalnızca uygulama penceresi odaktayken çalışır; bu bilinçli bir güvenlik tercihidir.
- Tarih/saat aralığına göre filtreleme eklenmemiştir.
- Bazı sistem kısayolları (ör. Ctrl+Alt+Del, Windows tuşu) uygulamaya hiç ulaşmaz.
