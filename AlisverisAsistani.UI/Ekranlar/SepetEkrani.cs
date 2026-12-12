using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.Business.Payments;
using AlisverisAsistani.Business.Services;
using AlisverisAsistani.UI.Yardimcilar;
using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AlisverisAsistani.UI.Ekranlar;

// Sepet ekranı: solda sepetteki ürünler (mağazaya göre gruplu), sağda özet ve sipariş
public class SepetEkrani : XtraUserControl
{
    private readonly SepetServisi _sepetServisi = new();
    private readonly SiparisServisi _siparisServisi = new();

    private readonly GridControl _tablo = new() { Dock = DockStyle.Fill };
    private readonly GridView _gorunum;

    private readonly LabelControl _toplamYazisi = Yazi(16, bold: true);
    private readonly LabelControl _tasarrufYazisi = Yazi(11);
    private readonly LabelControl _butceYazisi = Yazi(11);
    private readonly ProgressBarControl _butceCubugu = new() { Width = 380, Height = 24 };
    private readonly LabelControl _asistanYazisi = Yazi(10);

    private readonly RadioGroup _odeme = new() { Width = 380, Height = 64 };
    private readonly TextEdit _kartNo = new() { Width = 380 };
    private readonly LabelControl _odenecekYazisi = Yazi(13, bold: true);
    private readonly SimpleButton _onayla = new() { Text = "Siparişi Onayla", Width = 380, Height = 44 };

    private decimal _sepetToplami;

    public SepetEkrani()
    {
        // ---------- Sol: sepet tablosu ----------
        _gorunum = new GridView(_tablo);
        _tablo.MainView = _gorunum;
        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ShowFooter = true;

        var cubuk = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(6) };
        cubuk.Controls.Add(Buton("Ürünü Çıkar", UrunuCikar));
        cubuk.Controls.Add(Buton("Sepeti Boşalt", SepetiBosalt));
        cubuk.Controls.Add(Buton("Yenile", Yenile));
        cubuk.Controls.Add(Buton("Asistana Dön", () => (FindForm() as AnaForm)?.AsistaniAc()));

        // ---------- Sağ: özet ve sipariş ----------
        _butceCubugu.Properties.Maximum = 100;
        _butceCubugu.Properties.ShowTitle = true;
        _butceCubugu.Properties.PercentView = true;

        _odeme.Properties.Items.Add(new RadioGroupItem(0, "Kredi kartı"));
        _odeme.Properties.Items.Add(new RadioGroupItem(1, $"Kapıda ödeme (+{KapidaOdeme.HizmetBedeli:N2} TL)"));
        _odeme.Properties.Columns = 1;   // seçenekler alt alta, yazılar kesilmesin
        _odeme.EditValue = 0;
        _odeme.EditValueChanged += (_, _) => OdemeDegisti();

        _kartNo.Properties.NullValuePrompt = "16 haneli kart numarası";
        _kartNo.Properties.MaxLength = 19;

        _onayla.Appearance.Font = new Font("Segoe UI Semibold", 11);
        _onayla.Click += (_, _) => Mesaj.Calistir(SiparisVer);

        var sag = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 420,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(16)
        };
        sag.Controls.Add(Yazi(13, bold: true, metin: "Sepet Özeti"));
        sag.Controls.Add(_toplamYazisi);
        sag.Controls.Add(_tasarrufYazisi);
        sag.Controls.Add(Bosluk());
        sag.Controls.Add(_butceYazisi);
        sag.Controls.Add(_butceCubugu);
        sag.Controls.Add(_asistanYazisi);
        sag.Controls.Add(Bosluk());
        sag.Controls.Add(Yazi(13, bold: true, metin: "Ödeme"));
        sag.Controls.Add(_odeme);
        sag.Controls.Add(_kartNo);
        sag.Controls.Add(Yazi(9, metin: "Bu bir simülasyondur, kart numarası saklanmaz."));
        sag.Controls.Add(Bosluk());
        sag.Controls.Add(_odenecekYazisi);
        sag.Controls.Add(_onayla);

        Controls.Add(_tablo);
        Controls.Add(cubuk);
        Controls.Add(sag);
        _tablo.BringToFront();

        Load += (_, _) => Mesaj.Calistir(Yenile);
    }

    private void Yenile()
    {
        int kullaniciId = AnaForm.AktifKullanici.Id;
        var sepet = _sepetServisi.AktifSepetiGetir(kullaniciId);

        _tablo.DataSource = sepet.Kalemler.Select(k => new SepetSatiri
        {
            Id = k.MagazaUrunId,
            Urun = k.MagazaUrun!.Urun!.Ad,
            Magaza = k.MagazaUrun.Magaza!.Ad,
            Adet = k.Adet,
            BirimFiyat = k.BirimFiyat,
            AraToplam = k.AraToplam
        }).ToList();

        // Ürünleri mağazaya göre grupla: "BİM'den şunlar, A101'den şunlar"
        var magazaSutunu = _gorunum.Columns[nameof(SepetSatiri.Magaza)];
        if (magazaSutunu != null)
            magazaSutunu.GroupIndex = 0;

        var araToplamSutunu = _gorunum.Columns[nameof(SepetSatiri.AraToplam)];
        if (araToplamSutunu != null && araToplamSutunu.Summary.Count == 0)
            araToplamSutunu.Summary.Add(SummaryItemType.Sum, nameof(SepetSatiri.AraToplam), "Toplam: {0:N2} TL");

        _gorunum.ExpandAllGroups();
        _gorunum.BestFitColumns();

        // Özet
        _sepetToplami = sepet.ToplamTutar;
        decimal kalanButce = _sepetServisi.KalanButce(kullaniciId);
        decimal tasarruf = sepet.Kalemler.Count > 0 ? _sepetServisi.TasarrufHesapla(sepet) : 0m;

        _toplamYazisi.Text = $"Toplam: {_sepetToplami:N2} TL";
        _tasarrufYazisi.Text = $"En pahalı mağazalara göre tasarruf: {tasarruf:N2} TL";
        _butceYazisi.Text = $"Bu ay kalan bütçe: {kalanButce:N2} TL";
        _butceYazisi.Appearance.ForeColor = _sepetToplami > kalanButce ? Color.Firebrick : Color.Empty;
        _butceCubugu.Position = kalanButce > 0 ? (int)Math.Min(100, _sepetToplami / kalanButce * 100) : 100;
        _asistanYazisi.Text = sepet.AsistanOlusturdu ? "🤖 Bu sepeti asistan hazırladı" : "";

        _onayla.Enabled = sepet.Kalemler.Count > 0;
        OdemeDegisti();
    }

    private OdemeYontemi OdemeYontemiOlustur()
        => (int)_odeme.EditValue == 1 ? new KapidaOdeme() : new KrediKartiOdeme(_kartNo.Text);

    private void OdemeDegisti()
    {
        bool kapida = (int)_odeme.EditValue == 1;
        _kartNo.Visible = !kapida;

        decimal odenecek = kapida ? new KapidaOdeme().ToplamHesapla(_sepetToplami) : _sepetToplami;
        _odenecekYazisi.Text = $"Ödenecek: {odenecek:N2} TL";
    }

    private void SiparisVer()
    {
        var odeme = OdemeYontemiOlustur();   // kart numarası hatalıysa burada uyarı çıkar
        decimal odenecek = odeme.ToplamHesapla(_sepetToplami);

        if (!Mesaj.Onay($"{odenecek:N2} TL tutarındaki sipariş onaylansın mı?\n\nÖdeme: {odeme.Aciklama}"))
            return;

        var (siparis, odemeMesaji) = _siparisServisi.SiparisVer(AnaForm.AktifKullanici.Id, odeme);
        Mesaj.Bilgi($"Sipariş #{siparis.Id} oluşturuldu 🎉\n\n{odemeMesaji}");

        _kartNo.Text = "";
        Yenile();
        (FindForm() as AnaForm)?.DurumCubugunuGuncelle();
    }

    private void UrunuCikar()
    {
        var secili = _gorunum.GetFocusedRow() as SepetSatiri
                     ?? throw new IsKuraliException("Önce sepetten bir ürün seçin.");

        _sepetServisi.UrunCikar(AnaForm.AktifKullanici.Id, secili.Id);
        Yenile();
    }

    private void SepetiBosalt()
    {
        if (!Mesaj.Onay("Sepetteki tüm ürünler çıkarılsın mı?"))
            return;

        _sepetServisi.SepetiBosalt(AnaForm.AktifKullanici.Id);
        Yenile();
    }

    // ---------- Küçük yardımcılar ----------

    private static SimpleButton Buton(string yazi, Action islem)
    {
        var buton = new SimpleButton { Text = yazi, Width = 130, Height = 34 };
        buton.Click += (_, _) => Mesaj.Calistir(islem);
        return buton;
    }

    private static LabelControl Yazi(float boyut, bool bold = false, string metin = "")
    {
        // Genişliği sabit, uzun yazılar alt satıra geçsin (kesilmesin)
        var yazi = new LabelControl
        {
            Text = metin,
            Padding = new Padding(0, 4, 0, 4),
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Width = 380
        };
        yazi.Appearance.Font = new Font(bold ? "Segoe UI Semibold" : "Segoe UI", boyut);
        return yazi;
    }

    private static Control Bosluk() => new Panel { Height = 14, Width = 10 };

    private class SepetSatiri
    {
        [Browsable(false)] public int Id { get; set; }
        [Display(Name = "Ürün")] public string Urun { get; set; } = "";
        [Display(Name = "Mağaza")] public string Magaza { get; set; } = "";
        public int Adet { get; set; }
        [Display(Name = "Birim Fiyat"), DisplayFormat(DataFormatString = "{0:N2} TL")] public decimal BirimFiyat { get; set; }
        [Display(Name = "Ara Toplam"), DisplayFormat(DataFormatString = "{0:N2} TL")] public decimal AraToplam { get; set; }
    }
}
