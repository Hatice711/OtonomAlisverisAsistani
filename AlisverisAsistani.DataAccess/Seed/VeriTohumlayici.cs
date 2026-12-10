using AlisverisAsistani.DataAccess.Context;
using AlisverisAsistani.Entities;

namespace AlisverisAsistani.DataAccess.Seed;

/// <summary>
/// Veritabanı boşsa örnek mağaza, kategori, ürün ve fiyat verilerini ekler.
/// Uygulama her açıldığında çağrılır ama veri zaten varsa hiçbir şey yapmaz.
/// </summary>
public static class VeriTohumlayici
{
    public static void Doldur(AppDbContext db)
    {
        // Daha önce doldurulduysa tekrar ekleme
        if (db.Magazalar.Any())
            return;

        // ---------- Mağazalar ----------
        var magazalar = new List<Magaza>
        {
            new Magaza { Ad = "A101",        Adres = "Elazığ Merkez" },
            new Magaza { Ad = "BİM",         Adres = "Elazığ Merkez" },
            new Magaza { Ad = "Migros",      Adres = "Elazığ Park AVM" },
            new Magaza { Ad = "ŞOK",         Adres = "Elazığ Üniversite Mah." },
            new Magaza { Ad = "CarrefourSA", Adres = "Elazığ Kipa AVM" }
        };

        // Mağazaların genel fiyat seviyesi (1.00 = ortalama)
        var magazaCarpanlari = new Dictionary<string, decimal>
        {
            ["A101"] = 0.97m,
            ["BİM"] = 0.95m,
            ["Migros"] = 1.08m,
            ["ŞOK"] = 0.98m,
            ["CarrefourSA"] = 1.04m
        };

        // ---------- Kategoriler ----------
        var kategoriler = new Dictionary<string, Kategori>
        {
            ["Kahvaltılık"]   = new Kategori { Ad = "Kahvaltılık",   Aciklama = "Peynir, zeytin, bal, reçel, yumurta" },
            ["Süt Ürünleri"]  = new Kategori { Ad = "Süt Ürünleri",  Aciklama = "Süt, yoğurt, ayran, kefir" },
            ["Temel Gıda"]    = new Kategori { Ad = "Temel Gıda",    Aciklama = "Makarna, pirinç, bakliyat, yağ, un" },
            ["İçecek"]        = new Kategori { Ad = "İçecek",        Aciklama = "Çay, kahve, su, meyve suyu" },
            ["Atıştırmalık"]  = new Kategori { Ad = "Atıştırmalık",  Aciklama = "Çikolata, bisküvi, cips, kuruyemiş" },
            ["Temizlik"]      = new Kategori { Ad = "Temizlik",      Aciklama = "Deterjan ve ev temizlik ürünleri" },
            ["Kişisel Bakım"] = new Kategori { Ad = "Kişisel Bakım", Aciklama = "Şampuan, diş macunu, sabun" }
        };

        // ---------- Ürünler: (Ad, Marka, Kategori, Ortalama fiyat, Puan) ----------
        var urunBilgileri = new List<(string Ad, string Marka, string Kategori, decimal Fiyat, double Puan)>
        {
            // Kahvaltılık
            ("Beyaz Peynir 500 g",        "Pınar",           "Kahvaltılık", 189.90m, 4.6),
            ("Kaşar Peyniri 400 g",       "Sütaş",           "Kahvaltılık", 219.90m, 4.5),
            ("Siyah Zeytin 500 g",        "Marmarabirlik",   "Kahvaltılık", 149.90m, 4.4),
            ("Yeşil Zeytin 500 g",        "Tariş",           "Kahvaltılık", 129.90m, 4.2),
            ("Çiçek Balı 450 g",          "Balparmak",       "Kahvaltılık", 279.90m, 4.7),
            ("Fındık Kreması 350 g",      "Sarelle",         "Kahvaltılık", 119.90m, 4.3),
            ("Vişne Reçeli 380 g",        "Tamek",           "Kahvaltılık",  64.90m, 4.1),
            ("Tereyağı 250 g",            "Sütaş",           "Kahvaltılık", 169.90m, 4.6),
            ("Yumurta 15'li",             "Keskinoğlu",      "Kahvaltılık", 119.90m, 4.5),
            ("Sucuk 250 g",               "Namet",           "Kahvaltılık", 189.90m, 4.4),

            // Süt Ürünleri
            ("Süt 1 L",                   "Pınar",           "Süt Ürünleri", 39.90m, 4.5),
            ("Yoğurt 1 kg",               "Sütaş",           "Süt Ürünleri", 64.90m, 4.4),
            ("Ayran 1 L",                 "Sütaş",           "Süt Ürünleri", 34.90m, 4.3),
            ("Kefir 1 L",                 "Altınkılıç",      "Süt Ürünleri", 49.90m, 4.2),

            // Temel Gıda
            ("Tam Buğday Ekmeği 400 g",   "Uno",             "Temel Gıda",  24.90m, 4.0),
            ("Spagetti Makarna 500 g",    "Filiz",           "Temel Gıda",  22.90m, 4.3),
            ("Baldo Pirinç 1 kg",         "Reis",            "Temel Gıda",  74.90m, 4.4),
            ("Kırmızı Mercimek 1 kg",     "Duru",            "Temel Gıda",  64.90m, 4.3),
            ("Ayçiçek Yağı 1 L",          "Yudum",           "Temel Gıda",  89.90m, 4.5),
            ("Toz Şeker 1 kg",            "Torku",           "Temel Gıda",  44.90m, 4.1),
            ("Buğday Unu 1 kg",           "Söke",            "Temel Gıda",  32.90m, 4.2),
            ("Domates Salçası 830 g",     "Tat",             "Temel Gıda",  79.90m, 4.6),

            // İçecek
            ("Siyah Çay 1 kg",            "Çaykur",          "İçecek",     249.90m, 4.7),
            ("Türk Kahvesi 100 g",        "Kurukahveci Mehmet Efendi", "İçecek", 89.90m, 4.8),
            ("Maden Suyu 6'lı",           "Beypazarı",       "İçecek",      49.90m, 4.5),
            ("Portakal Suyu 1 L",         "Cappy",           "İçecek",      54.90m, 4.1),
            ("İçme Suyu 5 L",             "Erikli",          "İçecek",      29.90m, 4.4),

            // Atıştırmalık
            ("Sütlü Çikolata 80 g",       "Ülker",           "Atıştırmalık", 29.90m, 4.6),
            ("Burçak Bisküvi",            "Eti",             "Atıştırmalık", 24.90m, 4.4),
            ("Mısır Cipsi",               "Doritos",         "Atıştırmalık", 39.90m, 4.2),
            ("Crax Kraker",               "Eti",             "Atıştırmalık", 19.90m, 4.1),
            ("Karışık Kuruyemiş 200 g",   "Peyman",          "Atıştırmalık", 119.90m, 4.5),

            // Temizlik
            ("Bulaşık Deterjanı 1 L",     "Fairy",           "Temizlik",    69.90m, 4.6),
            ("Çamaşır Deterjanı 4 kg",    "Omo",             "Temizlik",   299.90m, 4.5),
            ("Yüzey Temizleyici 1 L",     "Cif",             "Temizlik",    64.90m, 4.3),
            ("Çamaşır Suyu 1 L",          "ACE",             "Temizlik",    34.90m, 4.2),
            ("Tuvalet Kağıdı 16'lı",      "Selpak",          "Temizlik",   189.90m, 4.5),

            // Kişisel Bakım
            ("Şampuan 500 ml",            "Elidor",          "Kişisel Bakım", 99.90m, 4.3),
            ("Diş Macunu 75 ml",          "Colgate",         "Kişisel Bakım", 59.90m, 4.4),
            ("Duş Jeli 500 ml",           "Duru",            "Kişisel Bakım", 79.90m, 4.2),
            ("Sıvı Sabun 1 L",            "Hacı Şakir",      "Kişisel Bakım", 69.90m, 4.3)
        };

        var urunler = urunBilgileri.Select(u => new Urun
        {
            Ad = u.Ad,
            Marka = u.Marka,
            Puan = u.Puan,
            Kategori = kategoriler[u.Kategori]
        }).ToList();

        // ---------- Mağaza-ürün fiyat ve stokları ----------
        // Her mağazada fiyat biraz farklı olsun, bazı ürünler bazı mağazalarda bulunmasın.
        var magazaUrunleri = new List<MagazaUrun>();
        for (int i = 0; i < urunler.Count; i++)
        {
            for (int j = 0; j < magazalar.Count; j++)
            {
                // Her ürün bir mağazada bulunmasın (en ucuz mağaza seçimi daha anlamlı olsun)
                if ((i + j * 3) % 8 == 0)
                    continue;

                decimal carpan = magazaCarpanlari[magazalar[j].Ad];
                decimal oynama = (((i * 7 + j * 13) % 9) - 4) / 100m;   // -%4 ile +%4 arası
                decimal hamFiyat = urunBilgileri[i].Fiyat * (carpan + oynama);
                decimal fiyat = Math.Floor(hamFiyat) + 0.90m;              // ...,90 TL ile biten fiyat

                magazaUrunleri.Add(new MagazaUrun
                {
                    Magaza = magazalar[j],
                    Urun = urunler[i],
                    Fiyat = fiyat,
                    Stok = 15 + (i * 11 + j * 17) % 86
                });
            }
        }

        // ---------- Örnek kullanıcı ----------
        var kullanici = new Kullanici
        {
            AdSoyad = "Hatice Kırmızıgül",
            Email = "hatice@ornek.com",
            AylikButce = 3000m
        };
        kullanici.Tercihler.Add(new KullaniciTercih { Tur = TercihTuru.FavoriMarka, Deger = "Pınar" });
        kullanici.Tercihler.Add(new KullaniciTercih { Tur = TercihTuru.FavoriMarka, Deger = "Ülker" });

        // ---------- Kaydet ----------
        db.Magazalar.AddRange(magazalar);
        db.Kategoriler.AddRange(kategoriler.Values);
        db.Urunler.AddRange(urunler);
        db.MagazaUrunleri.AddRange(magazaUrunleri);
        db.Kullanicilar.Add(kullanici);
        db.SaveChanges();
    }
}
