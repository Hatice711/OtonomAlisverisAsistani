using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.Business.Services;
using AlisverisAsistani.Entities;
using AlisverisAsistani.UI.Yardimcilar;
using DevExpress.Data;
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

    // DevExpress yazdırma sistemiyle sipariş fişini PDF'e çevirir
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

        decimal urunlerToplami = siparis.Sepet!.ToplamTutar;
        decimal ekUcret = siparis.ToplamTutar - urunlerToplami;

        using var yazdirmaSistemi = new PrintingSystem();
        var link = new PrintableComponentLink(yazdirmaSistemi)
        {
            Component = _detayTablosu,
            Landscape = false
        };

        // Fişin üst kısmı: başlık ve sipariş bilgileri
        link.CreateReportHeaderArea += (_, e) =>
        {
            e.Graph.BorderWidth = 0;
            e.Graph.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            e.Graph.DrawString("Otonom Alışveriş Asistanı - Sipariş Fişi", Color.FromArgb(0, 90, 180),
                new RectangleF(0, 0, 700, 36), BorderSide.None);

            e.Graph.Font = new Font("Segoe UI", 10);
            string bilgi = $"Sipariş No: #{siparis.Id}\n" +
                           $"Tarih: {siparis.OlusturmaTarihi:dd.MM.yyyy HH:mm}\n" +
                           $"Müşteri: {AnaForm.AktifKullanici.AdSoyad}\n" +
                           $"Ödeme: {(siparis.OdemeTuru == OdemeTuru.KrediKarti ? "Kredi kartı" : "Kapıda ödeme")}";
            e.Graph.DrawString(bilgi, Color.Black, new RectangleF(0, 44, 700, 80), BorderSide.None);
        };

        // Fişin alt kısmı: toplamlar
        link.CreateReportFooterArea += (_, e) =>
        {
            e.Graph.BorderWidth = 0;
            e.Graph.Font = new Font("Segoe UI", 11);
            string toplamlar = $"Ürünler toplamı: {urunlerToplami:N2} TL" +
                               (ekUcret > 0 ? $"\nKapıda ödeme hizmet bedeli: {ekUcret:N2} TL" : "") +
                               $"\nÖDENEN TUTAR: {siparis.ToplamTutar:N2} TL";
            e.Graph.DrawString(toplamlar, Color.Black, new RectangleF(0, 16, 700, 70), BorderSide.None);

            e.Graph.Font = new Font("Segoe UI", 8, FontStyle.Italic);
            e.Graph.DrawString("Bu fiş bir ders projesi kapsamında oluşturulmuştur; fiyatlar temsilidir.",
                Color.Gray, new RectangleF(0, 92, 700, 20), BorderSide.None);
        };

        link.CreateDocument();
        link.ExportToPdf(kaydet.FileName);

        if (Mesaj.Onay("Fiş PDF olarak kaydedildi.\n\nŞimdi açılsın mı?"))
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(kaydet.FileName) { UseShellExecute = true });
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
