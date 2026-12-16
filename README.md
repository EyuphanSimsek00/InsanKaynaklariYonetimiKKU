# İnsan Kaynakları Yönetim Sistemi

[![Derleme](https://github.com/EyuphanSimsek00/InsanKaynaklariYonetimiKKU/actions/workflows/ci.yml/badge.svg)](https://github.com/EyuphanSimsek00/InsanKaynaklariYonetimiKKU/actions/workflows/ci.yml)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927)
![Platform](https://img.shields.io/badge/platform-Windows-0078D6)
![Lisans](https://img.shields.io/badge/lisans-MIT-blue)

Personel, kadro, özlük, izin, vardiya ve maaş kayıtlarını tek yerden yöneten bir masaüstü uygulaması. Kırıkkale Üniversitesi **Sistem Analizi ve Tasarım 2** dersi kapsamında geliştirildi.

> **In English:** A Windows Forms desktop application for small-company human resources: employee records, positions, employment history, leave, shifts and payroll, with a summary dashboard. Built with C# on .NET Framework 4.7.2 and SQL Server, using parameterized queries throughout. Passwords are stored as salted PBKDF2 hashes, and the first administrator account is created on first launch instead of shipping a default password. Developed as a course project for Systems Analysis and Design 2 at Kırıkkale University. The interface is in Turkish.

<p align="center">
  <img src="docs/ekranlar/ozet.png" width="760" alt="Özet ekranı: personel, maaş gideri, çalışan ve izinli sayıları, birimlere göre dağılım">
</p>

## Özellikler

- **Özet ekranı:** Toplam personel, aktif çalışan, bugün izinde olanlar ve bu ayın net maaş gideri; birimlere göre personel dağılımı grafiği.
- **Personel:** Kayıt, güncelleme, silme. TC kimlik numarası 11 hane olmalı ve aynı numarayla ikinci kayıt açılamaz; e-posta biçimi denetlenir.
- **Kadro:** Birim ve unvan tanımları. Kadroya bağlı çalışan varken kadro silinemez.
- **Özlük:** Personelin hangi kadroda, hangi tarihler arasında çalıştığı. Bitiş tarihi başlangıçtan önce olamaz; ad ya da TC numarasıyla arama yapılabilir.
- **İzin:** Gün sayısı seçilen tarih aralığından hesaplanır; ters tarih aralığı ve 0 günlük izin kabul edilmez.
- **Vardiya:** Sabah, gündüz, akşam ve gece vardiyaları. Aynı personele çakışan saatlerde ikinci vardiya yazılamaz.
- **Muhasebe:** Brüt maaş, kesinti ve ek ödemeden net maaş kendiliğinden hesaplanır. Aynı personele aynı ay için ikinci bordro açılamaz, net maaş eksiye düşemez.

<p align="center">
  <img src="docs/ekranlar/personel.png" width="420" alt="Personel işlemleri">
  <img src="docs/ekranlar/vardiya.png" width="420" alt="Vardiya işlemleri">
</p>
<p align="center">
  <img src="docs/ekranlar/ozluk.png" width="420" alt="Özlük işlemleri">
  <img src="docs/ekranlar/muhasebe.png" width="420" alt="Muhasebe işlemleri">
</p>
<p align="center">
  <img src="docs/ekranlar/giris.png" width="200" alt="Giriş ekranı">
  <img src="docs/ekranlar/ilk-kurulum.png" width="200" alt="İlk açılışta yönetici hesabı oluşturma">
</p>

## Güvenlik

- **Parolalar düz metin saklanmaz.** Her parola rastgele tuzla PBKDF2 (SHA-256, 100.000 tekrar) özetine çevrilir; giriş sırasında özetler sabit sürede karşılaştırılır.
- **Hazır parola yok.** Kurulum betiği kullanıcı eklemez; uygulama ilk açılışta yönetici hesabını oluşturmanı ister.
- **Bütün sorgular parametrelidir**, kullanıcıdan gelen değer SQL metnine eklenmez.
- Bağlantı bilgisi kodda değil `App.config` dosyasındadır ve Windows kimlik doğrulaması kullanır; depoda parola ya da sunucu adı yoktur.

## Teknik yapı

| Katman | Kullanılan |
|---|---|
| Arayüz | Windows Forms (MDI), System.Windows.Forms.DataVisualization grafikleri |
| Veri erişimi | ADO.NET, System.Data.SqlClient |
| Veritabanı | Microsoft SQL Server (Türkçe harmanlama) |
| Hedef | .NET Framework 4.7.2, Windows |

```
InsanKaynaklariYonetimSistemi/
└── InsanKaynaklariYonetimSistemi/
    ├── Class/      Bağlantı, parola özeti, tema, giriş noktası
    ├── Formlar/    Giriş, ilk kurulum, ana pencere ve işlem formları
    └── App.config  Veritabanı bağlantı bilgisi
veritabani/
└── kurulum.sql     Veritabanını, tabloları ve örnek veriyi kurar
```

## Kurulum

Gerekenler: Windows, Visual Studio (".NET masaüstü geliştirme" iş yüküyle) ve SQL Server (Express ya da Developer).

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/EyuphanSimsek00/InsanKaynaklariYonetimiKKU.git
   ```
2. Veritabanını kurun. SQL Server Management Studio'da `veritabani/kurulum.sql` dosyasını açıp çalıştırın ya da:
   ```bash
   sqlcmd -S . -E -f 65001 -i veritabani\kurulum.sql
   ```
   SQL Server Express kullanıyorsanız `-S .\SQLEXPRESS` yazın. Betik, veritabanı zaten varsa hiçbir şeyi değiştirmeden durur.
3. SQL Server Express kullanıyorsanız `App.config` içindeki bağlantıda `Data Source=.` yerine `Data Source=.\SQLEXPRESS` yazın.
4. `InsanKaynaklariYonetimSistemi.sln` dosyasını Visual Studio ile açıp çalıştırın.
5. İlk açılışta yönetici kullanıcı adını ve parolasını (en az 8 karakter) belirleyin, ardından giriş yapın.

Örnek verideki kişiler, TC numaraları, e-postalar ve telefonlar uydurmadır. İzin, maaş ve vardiya kayıtları betiğin çalıştığı güne göre üretildiği için özet ekranı her kurulumda dolu görünür.

## Lisans

[MIT](LICENSE) © Eyüphan Şimşek
