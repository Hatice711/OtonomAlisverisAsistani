using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.Business.Services;
using AlisverisAsistani.Entities;
using AlisverisAsistani.UI.Yardimcilar;
using DevExpress.Data;
using DevExpress.Drawing;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Links;

namespace AlisverisAsistani.UI.Ekranlar;

// Siparişlerim: üstte geçmiş siparişler, altta seçili siparişin ürünleri, PDF fiş
public class SiparislerEkrani : XtraUserControl
{
    private readonly SiparisServisi _siparisServisi = new();
    private List<Siparis> _siparisler = new();

    private readonly GridControl _siparisTablosu = new() { Dock = DockStyle.Fill };
    private readonly GridView _siparisGorunumu;
    private readonly GridControl _detayTablosu = new() { Dock = DockStyle.Fill };
    private readonly GridView _detayGorunumu;
    private readonly LabelControl _detayBasligi = new();

    public SiparislerEkrani()
    {
        _siparisGorunumu = new GridView(_siparisTablosu);
        _siparisTablosu.MainView = _siparisGorunumu;
        _siparisGorunumu.OptionsBehavior.Editable = false;
        _siparisGorunumu.OptionsView.ShowGroupPanel = false;
        _siparisGorunumu.OptionsView.ShowFooter = true;
        _siparisGorunumu.FocusedRowChanged += (_, _) => DetayiGoster();

        _detayGorunumu = new GridView(_detayTablosu);
        _detayTablosu.MainView = _detayGorunumu;
        _detayGorunumu.OptionsBehavior.Editable = false;
        _detayGorunumu.OptionsView.ShowGroupPanel = false;
        _detayGorunumu.OptionsView.ShowFooter = true;

        var ustCubuk = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(6) };
        ustCubuk.Controls.Add(Buton("Fişi PDF Olarak Kaydet", FisiPdfKaydet, 200));
        ustCubuk.Controls.Add(Buton("Yenile", Yenile, 130));

        _detayBasligi.Appearance.Font = new Font("Segoe UI Semibold", 11);
        _detayBasligi.Dock = DockStyle.Top;
        _detayBasligi.Padding = new Padding(6, 8, 0, 8);

        var bolme = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            Horizontal = false,
            FixedPanel = SplitFixedPanel.Panel2,
            SplitterPosition = 320
        };
        bolme.Panel1.Controls.Add(_siparisTablosu);
        bolme.Panel2.Controls.Add(_detayTablosu);
        bolme.Panel2.Controls.Add(_detayBasligi);
        _detayTablosu.BringToFront();

        Controls.Add(bolme);
        Controls.Add(ustCubuk);
        bolme.BringToFront();

        Load += (_, _) => Mesaj.Calistir(Yenile);
    }

    private Siparis? SeciliSiparis
        => (_siparisGorunumu.GetFocusedRow() as SiparisSatiri) is { } satir
            ? _siparisler.FirstOrDefault(s => s.Id == satir.Id)
            : null;

    private void Yenile()
    {
        _siparisler = _siparisServisi.SiparisleriGetir(AnaForm.AktifKullanici.Id);

        _siparisTablosu.DataSource = _siparisler.Select(s => new SiparisSatiri
        {
            Id = s.Id,
            Tarih = s.OlusturmaTarihi,
            UrunSayisi = s.Sepet!.Kalemler.Sum(k => k.Adet),
            Magazalar = string.Join(", ", s.Sepet.Kalemler.Select(k => k.MagazaUrun!.Magaza!.Ad).Distinct()),
            Odeme = s.OdemeTuru == OdemeTuru.KrediKarti ? "Kredi kartı" : "Kapıda ödeme",
            Asistan = s.Sepet.AsistanOlusturdu ? "Evet" : "Hayır",
            Tutar = s.ToplamTutar
        }).ToList();

        var tutarSutunu = _siparisGorunumu.Columns[nameof(SiparisSatiri.Tutar)];
        if (tutarSutunu != null && tutarSutunu.Summary.Count == 0)
            tutarSutunu.Summary.Add(SummaryItemType.Sum, nameof(SiparisSatiri.Tutar), "Toplam harcama: {0:N2} TL");

        var tarihSutunu = _siparisGorunumu.Columns[nameof(SiparisSatiri.Tarih)];
        if (tarihSutunu != null)
        {
            tarihSutunu.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            tarihSutunu.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        }

        _siparisGorunumu.BestFitColumns();
        DetayiGoster();
    }

    private void DetayiGoster()
    {
        var siparis = SeciliSiparis;
        if (siparis == null)
        {
            _detayBasligi.Text = _siparisler.Count == 0 ? "Henüz siparişiniz yok" : "Detayını görmek için bir sipariş seçin";
            _detayTablosu.DataSource = null;
            return;
        }

        _detayBasligi.Text = $"Sipariş #{siparis.Id} - {siparis.OlusturmaTarihi:dd.MM.yyyy HH:mm}";
        _detayTablosu.DataSource = DetaySatirlari(siparis);

        var araToplamSutunu = _detayGorunumu.Columns[nameof(DetaySatiri.AraToplam)];
        if (araToplamSutunu != null && araToplamSutunu.Summary.Count == 0)
            araToplamSutunu.Summary.Add(SummaryItemType.Sum, nameof(DetaySatiri.AraToplam), "Ürünler: {0:N2} TL");

        _detayGorunumu.BestFitColumns();
    }

    private static List<DetaySatiri> DetaySatirlari(Siparis siparis)
        => siparis.Sepet!.Kalemler.Select(k => new DetaySatiri
        {
            Urun = k.MagazaUrun!.Urun!.Ad,
            Magaza = k.MagazaUrun.Magaza!.Ad,
            Adet = k.Adet,
            BirimFiyat = k.BirimFiyat,
            AraToplam = k.AraToplam
        }).ToList();

    // ---------------- PDF Fiş ----------------
    // Market fişi görünümünde, DevExpress yazdırma sistemiyle (PrintingSystem) çizilir

    private const float FisGenisligi = 480;   // fişin eni
    private const float FisSolKenar = 100;    // sayfada ortalamak için soldan boşluk

    private void FisiPdfKaydet()
    {
        var siparis = SeciliSiparis ?? throw new IsKuraliException("Önce listeden bir sipariş seçin.");

        using var kaydet = new SaveFileDialog
        {
            Filter = "PDF dosyası (*.pdf)|*.pdf",
            FileName = $"Siparis_{siparis.Id}_Fis.pdf"
        };
        if (kaydet.ShowDialog(this) != DialogResult.OK)
            return;

        using var yazdirmaSistemi = new PrintingSystem();
        var link = new Link(yazdirmaSistemi);
        link.CreateDetailArea += (_, e) => FisiCiz(e.Graph, siparis);
        link.CreateDocument();
        yazdirmaSistemi.ExportToPdf(kaydet.FileName);

        if (Mesaj.Onay("Fiş PDF olarak kaydedildi.\n\nŞimdi açılsın mı?"))
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(kaydet.FileName) { UseShellExecute = true });
    }

    private static void FisiCiz(BrickGraphics g, Siparis siparis)
    {
        g.BorderWidth = 0;
        g.BackColor = Color.White;
        float y = 0;

        var baslik = new Font("Consolas", 15, FontStyle.Bold);
        var normal = new Font("Consolas", 10);
        var kucuk = new Font("Consolas", 8.5f);
        var kalin = new Font("Consolas", 13, FontStyle.Bold);

        // Üst kısım
        Ortala(g, "OTONOM ALIŞVERİŞ", baslik, ref y, 26);
        Ortala(g, "ASİSTANI", baslik, ref y, 30);
        Ortala(g, "Akıllı alışverişin adresi", kucuk, ref y, 22);
        Cizgi(g, ref y);

        IkiYana(g, $"FİŞ NO: #{siparis.Id:D5}", siparis.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"), normal, ref y);
        Sola(g, $"MÜŞTERİ: {AnaForm.AktifKullanici.AdSoyad}", normal, ref y);
        if (siparis.Sepet!.AsistanOlusturdu)
            Sola(g, "* Bu sepet asistan tarafından hazırlandı", kucuk, ref y);
        Cizgi(g, ref y);

        // Ürünler: mağazaya göre gruplu
        foreach (var magaza in siparis.Sepet.Kalemler.GroupBy(k => k.MagazaUrun!.Magaza!.Ad))
        {
            Sola(g, $"[ {magaza.Key.ToUpper()} ]", new Font("Consolas", 10, FontStyle.Bold), ref y);
            foreach (var kalem in magaza)
            {
                Sola(g, kalem.MagazaUrun!.Urun!.Ad, normal, ref y);
                IkiYana(g, $"   {kalem.Adet} x {kalem.BirimFiyat:N2}", $"{kalem.AraToplam:N2}", normal, ref y);
            }
            y += 4;
        }
        Cizgi(g, ref y);

        // Toplamlar
        decimal urunler = siparis.Sepet.ToplamTutar;
        decimal ekUcret = siparis.ToplamTutar - urunler;
        IkiYana(g, "ARA TOPLAM", $"{urunler:N2}", normal, ref y);
        if (ekUcret > 0)
            IkiYana(g, "HİZMET BEDELİ", $"{ekUcret:N2}", normal, ref y);
        y += 4;
        IkiYana(g, "TOPLAM", $"{siparis.ToplamTutar:N2} TL", kalin, ref y, 26);
        Cizgi(g, ref y);

        string odeme = siparis.OdemeTuru == OdemeTuru.KrediKarti ? "KREDİ KARTI" : "KAPIDA ÖDEME";
        IkiYana(g, "ÖDEME ŞEKLİ", odeme, normal, ref y);
        Cizgi(g, ref y);

        // Alt kısım
        y += 4;
        Ortala(g, "Bizi tercih ettiğiniz için teşekkürler!", normal, ref y, 22);
        Ortala(g, "Ders projesidir, fiyatlar temsilidir.", kucuk, ref y, 20);
    }

    // ---- Fiş çizim yardımcıları ----

    private static void Ortala(BrickGraphics g, string yazi, Font font, ref float y, float yukseklik = 20)
        => Yaz(g, yazi, font, DXStringAlignment.Center, FisSolKenar, FisGenisligi, ref y, yukseklik);

    private static void Sola(BrickGraphics g, string yazi, Font font, ref float y, float yukseklik = 20)
        => Yaz(g, yazi, font, DXStringAlignment.Near, FisSolKenar, FisGenisligi, ref y, yukseklik);

    // Aynı satırda solda bir yazı, sağda bir yazı (ör. "ARA TOPLAM ........ 241,80")
    private static void IkiYana(BrickGraphics g, string sol, string sag, Font font, ref float y, float yukseklik = 20)
    {
        float baslangic = y;
        Yaz(g, sol, font, DXStringAlignment.Near, FisSolKenar, FisGenisligi * 0.55f, ref baslangic, yukseklik);
        Yaz(g, sag, font, DXStringAlignment.Far, FisSolKenar + FisGenisligi * 0.55f, FisGenisligi * 0.45f, ref y, yukseklik);
    }

    private static void Cizgi(BrickGraphics g, ref float y)
    {
        y += 4;
        Yaz(g, new string('-', 52), new Font("Consolas", 10), DXStringAlignment.Center, FisSolKenar, FisGenisligi, ref y, 16);
        y += 4;
    }

    private static void Yaz(BrickGraphics g, string yazi, Font font, DXStringAlignment hiza,
                            float x, float genislik, ref float y, float yukseklik)
    {
        g.Font = font;
        g.StringFormat = new BrickStringFormat(hiza, DXStringAlignment.Center);
        g.DrawString(yazi, Color.Black, new RectangleF(x, y, genislik, yukseklik), BorderSide.None);
        y += yukseklik;
    }

    private static SimpleButton Buton(string yazi, Action islem, int genislik)
    {
        var buton = new SimpleButton { Text = yazi, Width = genislik, Height = 34 };
        buton.Click += (_, _) => Mesaj.Calistir(islem);
        return buton;
    }

    private class SiparisSatiri
    {
        [Display(Name = "Sipariş No")] public int Id { get; set; }
        public DateTime Tarih { get; set; }
        [Display(Name = "Ürün Adedi")] public int UrunSayisi { get; set; }
        [Display(Name = "Mağazalar")] public string Magazalar { get; set; } = "";
        [Display(Name = "Ödeme")] public string Odeme { get; set; } = "";
        [Display(Name = "Asistan Hazırladı")] public string Asistan { get; set; } = "";
        [DisplayFormat(DataFormatString = "{0:N2} TL")] public decimal Tutar { get; set; }
    }

    private class DetaySatiri
    {
        [Display(Name = "Ürün")] public string Urun { get; set; } = "";
        [Display(Name = "Mağaza")] public string Magaza { get; set; } = "";
        public int Adet { get; set; }
        [Display(Name = "Birim Fiyat"), DisplayFormat(DataFormatString = "{0:N2} TL")] public decimal BirimFiyat { get; set; }
        [Display(Name = "Ara Toplam"), DisplayFormat(DataFormatString = "{0:N2} TL")] public decimal AraToplam { get; set; }
    }
}
