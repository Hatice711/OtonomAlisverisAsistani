using System.Drawing.Drawing2D;
using System.Globalization;
using AlisverisAsistani.Business.Services;
using AlisverisAsistani.UI.Yardimcilar;
using DevExpress.XtraEditors;

namespace AlisverisAsistani.UI.Ekranlar;

// Uygulama açılınca gelen karşılama ekranı: selamlama, hızlı soru, özet kartları, hızlı işlemler
public class AnaSayfaEkrani : XtraUserControl
{
    private static readonly Color ArkaPlan = Color.FromArgb(245, 247, 251);
    private static readonly Color Mavi = Color.FromArgb(37, 99, 235);
    private static readonly Color Yesil = Color.FromArgb(22, 163, 74);
    private static readonly Color Turuncu = Color.FromArgb(234, 88, 12);
    private static readonly Color Mor = Color.FromArgb(124, 58, 237);

    private readonly TextEdit _hizliSoru = new();
    private readonly Label _butceDeger = new(), _butceAlt = new();
    private readonly Label _siparisDeger = new(), _siparisAlt = new();
    private readonly Label _tasarrufDeger = new(), _tasarrufAlt = new();
    private readonly Label _sepetDeger = new(), _sepetAlt = new();
    private readonly Label _sonSiparisler = new();

    public AnaSayfaEkrani()
    {
        var kok = new Panel { Dock = DockStyle.Fill, BackColor = ArkaPlan, AutoScroll = true, Padding = new Padding(48, 28, 48, 28) };

        var duzen = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 1, AutoSize = true, BackColor = ArkaPlan };

        // ---- Selamlama ----
        string ad = AnaForm.AktifKullanici.AdSoyad.Split(' ')[0];
        duzen.Controls.Add(Yazi($"{Selam()}, {ad}", 26, FontStyle.Bold, Color.FromArgb(17, 24, 39), 64));
        duzen.Controls.Add(Yazi(DateTime.Now.ToString("d MMMM yyyy, dddd", new CultureInfo("tr-TR")), 11, FontStyle.Regular, Color.Gray, 28));

        // ---- Hızlı soru kutusu ----
        duzen.Controls.Add(Yazi("Bugün ne almak istersin?", 13, FontStyle.Bold, Color.FromArgb(55, 65, 81), 40));

        _hizliSoru.Properties.NullValuePrompt = "Örnek: 500 TL ile kahvaltılık alışveriş yap";
        _hizliSoru.Properties.Appearance.Font = new Font("Segoe UI", 12);
        _hizliSoru.Size = new Size(620, 36);
        _hizliSoru.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) AsistanaGonder(); };

        var sorButonu = new SimpleButton { Text = "Asistana Sor", Size = new Size(160, 36) };
        sorButonu.Appearance.Font = new Font("Segoe UI Semibold", 11);
        sorButonu.Click += (_, _) => AsistanaGonder();

        var soruSatiri = new FlowLayoutPanel { AutoSize = true, BackColor = ArkaPlan, Margin = new Padding(0, 0, 0, 24) };
        soruSatiri.Controls.Add(_hizliSoru);
        soruSatiri.Controls.Add(sorButonu);
        duzen.Controls.Add(soruSatiri);

        // ---- Özet kartları ----
        var kartlar = new TableLayoutPanel { ColumnCount = 4, Height = 156, Width = 1200, BackColor = ArkaPlan, Margin = new Padding(0, 0, 0, 24) };
        for (int i = 0; i < 4; i++)
            kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        kartlar.Controls.Add(Kart("Bu ay kalan bütçe", Mavi, _butceDeger, _butceAlt), 0, 0);
        kartlar.Controls.Add(Kart("Bu ayki siparişler", Yesil, _siparisDeger, _siparisAlt), 1, 0);
        kartlar.Controls.Add(Kart("Toplam tasarruf", Turuncu, _tasarrufDeger, _tasarrufAlt), 2, 0);
        kartlar.Controls.Add(Kart("Sepetim", Mor, _sepetDeger, _sepetAlt), 3, 0);
        duzen.Controls.Add(kartlar);

        // ---- Hızlı işlemler ----
        duzen.Controls.Add(Yazi("Hızlı işlemler", 13, FontStyle.Bold, Color.FromArgb(55, 65, 81), 40));
        var islemler = new FlowLayoutPanel { AutoSize = true, BackColor = ArkaPlan, Margin = new Padding(0, 0, 0, 24) };
        islemler.Controls.Add(HizliButon("Asistan", "Find", () => Ana?.AsistaniAc()));
        islemler.Controls.Add(HizliButon("Sepetim", "BO_Order", () => Ana?.SepetiAc()));
        islemler.Controls.Add(HizliButon("Siparişlerim", "BO_Sale", () => Ana?.SiparisleriAc()));
        islemler.Controls.Add(HizliButon("Ürünler", "BO_Product", () => Ana?.UrunleriAc()));
        islemler.Controls.Add(HizliButon("Harcama Raporu", "Chart", () => Ana?.RaporuAc()));
        duzen.Controls.Add(islemler);

        // ---- Son siparişler ----
        duzen.Controls.Add(Yazi("Son siparişlerin", 13, FontStyle.Bold, Color.FromArgb(55, 65, 81), 40));
        _sonSiparisler.AutoSize = true;
        _sonSiparisler.Font = new Font("Segoe UI", 11);
        _sonSiparisler.ForeColor = Color.FromArgb(55, 65, 81);
        duzen.Controls.Add(_sonSiparisler);

        kok.Controls.Add(duzen);
        Controls.Add(kok);

        // Kartlar ekran genişliğine yayılsın
        kok.Resize += (_, _) => kartlar.Width = kok.ClientSize.Width - kok.Padding.Horizontal;
        Load += (_, _) =>
        {
            kartlar.Width = kok.ClientSize.Width - kok.Padding.Horizontal;
            Mesaj.Calistir(Doldur);
        };
    }

    private AnaForm? Ana => FindForm() as AnaForm;

    private void AsistanaGonder()
    {
        string istek = _hizliSoru.Text.Trim();
        if (istek.Length == 0)
        {
            Mesaj.Uyari("Lütfen ne almak istediğini yaz.");
            return;
        }
        Ana?.AsistaniAc(istek);
    }

    // Kartlardaki sayıları veritabanından doldurur
    private void Doldur()
    {
        int kullaniciId = AnaForm.AktifKullanici.Id;
        var sepetServisi = new SepetServisi();
        var siparisler = new SiparisServisi().SiparisleriGetir(kullaniciId);

        decimal kalan = sepetServisi.KalanButce(kullaniciId);
        _butceDeger.Text = $"{kalan:N2} TL";
        _butceAlt.Text = $"Aylık bütçe: {AnaForm.AktifKullanici.AylikButce:N2} TL";

        var ayBasi = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        var buAy = siparisler.Where(s => s.OlusturmaTarihi >= ayBasi).ToList();
        _siparisDeger.Text = buAy.Count.ToString();
        _siparisAlt.Text = $"{buAy.Sum(s => s.ToplamTutar):N2} TL harcandı";

        decimal tasarruf = siparisler.Sum(s => sepetServisi.TasarrufHesapla(s.Sepet!));
        _tasarrufDeger.Text = $"{tasarruf:N2} TL";
        _tasarrufAlt.Text = "En pahalı mağazalara göre";

        var sepet = sepetServisi.AktifSepetiGetir(kullaniciId);
        _sepetDeger.Text = $"{sepet.Kalemler.Sum(k => k.Adet)} ürün";
        _sepetAlt.Text = $"Toplam {sepet.ToplamTutar:N2} TL";

        _sonSiparisler.Text = siparisler.Count == 0
            ? "Henüz siparişin yok. Asistana bir şey sorarak başlayabilirsin."
            : string.Join(Environment.NewLine, siparisler.Take(3).Select(s =>
                $"#{s.Id}   •   {s.OlusturmaTarihi:dd.MM.yyyy HH:mm}   •   {s.ToplamTutar:N2} TL   •   " +
                string.Join(", ", s.Sepet!.Kalemler.Select(k => k.MagazaUrun!.Magaza!.Ad).Distinct())));
    }

    private static string Selam()
    {
        int saat = DateTime.Now.Hour;
        return saat < 12 ? "Günaydın" : saat < 18 ? "İyi günler" : "İyi akşamlar";
    }

    // ---------- Görsel parçalar ----------

    private static Label Yazi(string metin, float boyut, FontStyle stil, Color renk, int yukseklik)
        => new()
        {
            Text = metin,
            Font = new Font("Segoe UI", boyut, stil),
            ForeColor = renk,
            AutoSize = false,
            Height = yukseklik,
            Width = 1200,
            TextAlign = ContentAlignment.MiddleLeft
        };

    private static Panel Kart(string baslik, Color renk, Label deger, Label alt)
    {
        var kart = new Panel { Dock = DockStyle.Fill, BackColor = renk, Margin = new Padding(0, 0, 16, 0), Padding = new Padding(20, 16, 20, 14) };

        alt.Dock = DockStyle.Top;
        alt.Height = 26;
        alt.Font = new Font("Segoe UI", 9.5f);
        alt.ForeColor = Color.FromArgb(235, 240, 255);

        deger.Dock = DockStyle.Top;
        deger.Height = 58;
        deger.Font = new Font("Segoe UI Semibold", 22);
        deger.ForeColor = Color.White;

        var baslikYazisi = new Label { Text = baslik, Dock = DockStyle.Top, Height = 26, Font = new Font("Segoe UI", 10.5f), ForeColor = Color.White };

        // Dock=Top olanlar ters sırayla eklenir (en alttaki önce)
        kart.Controls.Add(alt);
        kart.Controls.Add(deger);
        kart.Controls.Add(baslikYazisi);

        kart.Resize += (_, _) => kart.Region = Yuvarlak(kart.Size, 18);
        return kart;
    }

    private static SimpleButton HizliButon(string yazi, string ikon, Action tiklaninca)
    {
        var buton = new SimpleButton { Text = yazi, Size = new Size(220, 64), Margin = new Padding(0, 0, 12, 0) };
        buton.ImageOptions.ImageUri.Uri = ikon;
        buton.Appearance.Font = new Font("Segoe UI Semibold", 10.5f);
        buton.Click += (_, _) => Mesaj.Calistir(tiklaninca);
        return buton;
    }

    private static Region Yuvarlak(Size boyut, int yaricap)
    {
        var yol = new GraphicsPath();
        yol.AddArc(0, 0, yaricap, yaricap, 180, 90);
        yol.AddArc(boyut.Width - yaricap, 0, yaricap, yaricap, 270, 90);
        yol.AddArc(boyut.Width - yaricap, boyut.Height - yaricap, yaricap, yaricap, 0, 90);
        yol.AddArc(0, boyut.Height - yaricap, yaricap, yaricap, 90, 90);
        yol.CloseFigure();
        return new Region(yol);
    }
}
