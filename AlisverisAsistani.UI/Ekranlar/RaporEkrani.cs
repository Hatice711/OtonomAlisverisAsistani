using AlisverisAsistani.Business.Services;
using AlisverisAsistani.UI.Yardimcilar;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;

namespace AlisverisAsistani.UI.Ekranlar;

// Harcama raporu: kategorilere göre pasta grafik, mağazalara göre çubuk grafik, özet bilgiler
public class RaporEkrani : XtraUserControl
{
    private readonly SiparisServisi _siparisServisi = new();
    private readonly SepetServisi _sepetServisi = new();

    private readonly ChartControl _kategoriGrafigi = new() { Dock = DockStyle.Fill };
    private readonly ChartControl _magazaGrafigi = new() { Dock = DockStyle.Fill };
    private readonly LabelControl _ozet = new();

    public RaporEkrani()
    {
        _ozet.Appearance.Font = new Font("Segoe UI", 12);
        _ozet.AutoSizeMode = LabelAutoSizeMode.None;
        _ozet.Dock = DockStyle.Top;
        _ozet.Height = 64;
        _ozet.Padding = new Padding(12, 10, 12, 0);

        var cubuk = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(6) };
        var yenile = new SimpleButton { Text = "Yenile", Width = 130, Height = 34 };
        yenile.Click += (_, _) => Mesaj.Calistir(Yenile);
        var pdf = new SimpleButton { Text = "Grafikleri Yazdır / PDF", Width = 200, Height = 34 };
        pdf.Click += (_, _) => Mesaj.Calistir(() => _kategoriGrafigi.ShowRibbonPrintPreview());
        cubuk.Controls.Add(yenile);
        cubuk.Controls.Add(pdf);

        // İki grafik yan yana, her biri ekranın yarısı
        var bolme = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        bolme.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        bolme.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        bolme.Controls.Add(_kategoriGrafigi, 0, 0);
        bolme.Controls.Add(_magazaGrafigi, 1, 0);

        Controls.Add(bolme);
        Controls.Add(_ozet);
        Controls.Add(cubuk);
        bolme.BringToFront();

        Load += (_, _) => Mesaj.Calistir(Yenile);
    }

    private void Yenile()
    {
        int kullaniciId = AnaForm.AktifKullanici.Id;
        var siparisler = _siparisServisi.SiparisleriGetir(kullaniciId);
        var kalemler = siparisler.SelectMany(s => s.Sepet!.Kalemler).ToList();

        // ---- Özet ----
        decimal toplamHarcama = siparisler.Sum(s => s.ToplamTutar);
        decimal kalanButce = _sepetServisi.KalanButce(kullaniciId);
        int asistanSiparisi = siparisler.Count(s => s.Sepet!.AsistanOlusturdu);
        _ozet.Text = $"Toplam sipariş: {siparisler.Count}   •   Toplam harcama: {toplamHarcama:N2} TL   •   " +
                     $"Asistanın hazırladığı: {asistanSiparisi}   •   Bu ay kalan bütçe: {kalanButce:N2} TL";

        // ---- Kategorilere göre harcama (pasta) ----
        GrafigiDoldur(_kategoriGrafigi, "Kategorilere Göre Harcama", ViewType.Pie,
            _siparisServisi.KategoriBazliHarcama(kullaniciId));

        // ---- Mağazalara göre harcama (çubuk) ----
        var magazaBazli = kalemler
            .GroupBy(k => k.MagazaUrun!.Magaza!.Ad)
            .ToDictionary(g => g.Key, g => g.Sum(k => k.AraToplam));
        GrafigiDoldur(_magazaGrafigi, "Mağazalara Göre Harcama", ViewType.Bar, magazaBazli);
    }

    private static void GrafigiDoldur(ChartControl grafik, string baslik, ViewType tur, Dictionary<string, decimal> veriler)
    {
        grafik.Series.Clear();
        grafik.Titles.Clear();
        grafik.Titles.Add(new ChartTitle { Text = baslik });

        var seri = new Series(baslik, tur);
        foreach (var (ad, tutar) in veriler.OrderByDescending(v => v.Value))
            seri.Points.Add(new SeriesPoint(ad, (double)tutar));

        seri.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
        seri.Label.TextPattern = tur == ViewType.Pie ? "{A}: {VP:P0}" : "{V:N2} TL";
        grafik.Series.Add(seri);

        if (tur == ViewType.Bar)
        {
            seri.ColorDataMember = "Argument";   // her mağaza farklı renk
            grafik.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
        }

        if (veriler.Count == 0)
            grafik.Titles.Add(new ChartTitle { Text = "Henüz sipariş verisi yok", Font = new Font("Segoe UI", 10) });
    }
}
