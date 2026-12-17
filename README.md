# 🛒 Otonom Alışveriş Asistanı

**Nesne Tabanlı Programlama (YMH 219) – Dönem Projesi**
Fırat Üniversitesi · Yazılım Mühendisliği · Hatice Kırmızıgül

Kullanıcının doğal dille yazdığı isteği (*"300 TL ile kahvaltılık alışveriş yap"*) yapay zekâ ile anlayan, ürünleri **en ucuz mağazalardan** seçerek **bütçeye uygun sepeti otomatik oluşturan** bir Windows masaüstü uygulaması.

---

## ✨ Özellikler

| Özellik | Açıklama |
|---|---|
| 🤖 **Yapay zekâ asistanı** | Doğal dilde yazılan isteğe göre ürün seçer, sepeti kendisi doldurur |
| 🏪 **En ucuz mağaza seçimi** | Aynı ürünü 5 mağaza arasında karşılaştırır (Strateji deseni ile iki farklı seçim yöntemi) |
| 💰 **Bütçe kontrolü** | Aylık bütçeyi takip eder; bütçe aşılıyorsa sepetten otomatik olarak ürün azaltır |
| 🛍️ **Katalog yönetimi** | Ürün, kategori ve mağaza ekleme / listeleme / güncelleme / silme (CRUD) |
| 📈 **Fiyat geçmişi** | Fiyat değiştiğinde eski fiyat otomatik olarak kaydedilir |
| 🛒 **Sepet ve sipariş** | Mağazaya göre gruplu sepet, kredi kartı / kapıda ödeme, sipariş geçmişi |
| 🧾 **PDF fiş** | Siparişin market fişi görünümünde PDF çıktısı |
| 📊 **Harcama raporu** | Kategori ve mağazalara göre harcama grafikleri |
| 📤 **Excel'e aktarma** | Ürün listesini .xlsx olarak dışa aktarma |

---

## 🧰 Kullanılan Teknolojiler

- **Visual Studio 2026** · **C#** · **.NET 10** · **Windows Forms**
- **DevExpress WinForms 26.1** – Ribbon, GridControl, ChartControl, yazdırma/PDF sistemi
- **SQL Server LocalDB** + **Entity Framework Core 10** (Code-First, Migrations)
- **Ollama** + **Qwen 2.5 (7B)** – bilgisayarda yerel çalışan, ücretsiz yapay zekâ modeli
- **GitHub** – sürüm kontrolü

---

## 🏗️ Mimari (Katmanlı Yapı)

```
AlisverisAsistani.UI          →  DevExpress ekranları (Ribbon, tablolar, grafikler)
        │
AlisverisAsistani.Business    →  Servisler, stratejiler, ödeme, yapay zekâ, özel hatalar
        │
AlisverisAsistani.DataAccess  →  AppDbContext, Generic Repository, Migrations, örnek veriler
        │
AlisverisAsistani.Entities    →  11 varlık sınıfı + enum'lar (veritabanı tablolarının karşılığı)
```

Arayüz veritabanına doğrudan erişmez; her istek iş katmanından geçer.

---

## 🧩 Kullanılan OOP Kavramları

| Kavram | Projede nerede? |
|---|---|
| **Sınıf / Nesne** | `Urun`, `Magaza`, `Sepet`, `Siparis` … (11 entity) |
| **Kapsülleme** | Fiyat, stok, puan, e-posta gibi alanlar `private` alan + doğrulamalı property |
| **Soyut sınıf** | `BaseEntity`, `BaseServis<T>`, `OdemeYontemi`, `BasitDialog`, `ListeEkrani` |
| **Kalıtım** | Tüm entity'ler `BaseEntity`'den; `KategoriServisi : BaseServis<Kategori>` … |
| **Çok biçimlilik** | `OdemeYap()` (kart / kapıda), `IMagazaSecimStratejisi.Sec()` |
| **Interface** | `IRepository<T>`, `IMagazaSecimStratejisi`, `IYapayZekaServisi`, `ISatir` |
| **Generic yapılar** | `Repository<T>`, `BaseServis<T>` |
| **Koleksiyonlar / LINQ** | `List<T>`, `Dictionary<,>`, `GroupBy`, `OrderBy`, `Sum` |
| **İstisna yönetimi** | `IsKuraliException` → `ButceAsildiException`, `StokYetersizException`; `YapayZekaException` |
| **Tasarım desenleri** | Strategy (mağaza seçimi), Template Method (`BaseServis`, `BasitDialog`), Repository |

---

## 🗄️ Veritabanı

11 ilişkili tablo: **Kullanicilar, KullaniciTercihleri, Kategoriler, Urunler, Magazalar, MagazaUrunleri, FiyatGecmisleri, Sepetler, SepetKalemleri, Siparisler, AsistanKayitlari**

- Ürün ↔ Mağaza arasında **N–N** ilişki (`MagazaUrunleri`: fiyat ve stok burada)
- Sepet ↔ Sipariş arasında **1–1** ilişki
- Silme kuralları (Restrict / Cascade) ile referans bütünlüğü
- Para alanları `decimal(10,2)`

---

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler
1. **Visual Studio 2026** – ".NET masaüstü geliştirme" ve "Veri depolama ve işleme" iş yükleri
2. **DevExpress WinForms 26.1** (kurulum `C:\Program Files\DevExpress 26.1` klasörüne yapılmış olmalı)
3. **Ollama** – [ollama.com](https://ollama.com)

### Adımlar
1. Repoyu klonlayın:
   ```
   git clone https://github.com/Hatice711/OtonomAlisverisAsistani.git
   ```
2. `AlisverisAsistani.UI` klasöründeki **`appsettings.example.json`** dosyasını kopyalayıp adını **`appsettings.json`** yapın.
   *(Bağlantı dizesi güvenlik gereği repoya yüklenmemiştir.)*
3. Yapay zekâ modelini indirin (komut istemi):
   ```
   ollama pull qwen2.5:7b
   ```
4. `OtonomAlisverisAsistani.slnx` dosyasını Visual Studio ile açın ve **F5** ile çalıştırın.

> İlk açılışta veritabanı **otomatik olarak oluşturulur** ve örnek verilerle (5 mağaza, 7 kategori, 41 ürün) doldurulur.

---

## 💿 Setup ile Kurulum

Uygulama, kaynak kodu derlemeden de kurulabilir:

1. `Kurulum/Cikti/OtonomAlisverisAsistani_Setup.exe` dosyasını indirip çalıştırın.
2. Kurulum yardımcısındaki adımları takip edin (yönetici izni gerekmez, masaüstü kısayolu oluşturulabilir).
3. Gereksinimler: .NET 10 Desktop Runtime, SQL Server Express LocalDB, yapay zekâ için Ollama + `qwen2.5:7b`.

Setup dosyası, `Kurulum/OtonomAlisverisAsistani.iss` betiğinin Inno Setup 7 ile derlenmesiyle oluşturulmuştur.

## 📄 Proje Raporu

Proje raporu repoda **[Proje_Raporu.pdf](Proje_Raporu.pdf)** (Word hâli: `Proje_Raporu.docx`) olarak bulunmaktadır.

---

## 📁 Klasör Yapısı

```
AlisverisAsistani.Entities/      BaseEntity, Urun, Magaza, MagazaUrun, Sepet, Siparis, Enumlar ...
AlisverisAsistani.DataAccess/
  ├─ Context/                    AppDbContext (tablolar, ilişkiler, kurallar)
  ├─ Abstract/ · Concrete/       IRepository<T>, Repository<T>
  ├─ Migrations/                 EF Core migration dosyaları
  └─ Seed/                       Örnek veriler
AlisverisAsistani.Business/
  ├─ Services/                   BaseServis<T>, Urun/Kategori/Magaza/Sepet/Siparis servisleri
  ├─ Strategies/                 EnUcuzMagazaStratejisi, TekMagazaStratejisi
  ├─ Payments/                   OdemeYontemi, KrediKartiOdeme, KapidaOdeme
  ├─ AI/                         OllamaServisi, AlisverisAsistaniServisi
  └─ Exceptions/                 IsKuraliException, ButceAsildiException, StokYetersizException
AlisverisAsistani.UI/
  ├─ AnaForm.cs                  Ribbon menülü ana pencere
  ├─ Ekranlar/                   Ana sayfa, Asistan, Sepet, Siparişler, Ürünler, Kategoriler, Mağazalar, Rapor
  ├─ Diyaloglar/                 Ekle / düzenle pencereleri
  └─ Yardimcilar/                Ortak mesaj ve hata yönetimi
```

---

## 📝 Notlar

- Mağaza ve marka adları gerçek, **fiyatlar ve stoklar temsilidir** (test verisi).
- Ödeme işlemleri **simülasyondur**; kart numarası saklanmaz (yalnızca son 4 hane gösterilir).
- DevExpress **deneme sürümü** kullanıldığı için PDF çıktılarında DevExpress'in değerlendirme notu yer alabilir.
- Geliştirme sürecinde kod yazımı ve örnek veri hazırlığında **yapay zekâ asistanından (Claude) yardım alınmıştır.**
