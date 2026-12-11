using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.Business.Services;
using AlisverisAsistani.UI.Diyaloglar;
using AlisverisAsistani.UI.Yardimcilar;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AlisverisAsistani.UI.Ekranlar;

// Ürünler ekranı: üstte ürün listesi, altta seçili ürünün mağaza fiyatları
public class UrunlerEkrani : XtraUserControl
{
    private readonly UrunServisi _urunServisi = new();

    private readonly GridControl _urunTablosu = new() { Dock = DockStyle.Fill };
    private readonly GridView _urunGorunumu;

    private readonly GridControl _fiyatTablosu = new() { Dock = DockStyle.Fill };
    private readonly GridView _fiyatGorunumu;

    private readonly LabelControl _fiyatBasligi = new();

    public UrunlerEkrani()
    {
        // ---- Ürün tablosu (DevExpress GridControl) ----
        _urunGorunumu = new GridView(_urunTablosu);
        _urunTablosu.MainView = _urunGorunumu;
        _urunGorunumu.OptionsBehavior.Editable = false;      // değişiklik sadece butonlarla
        _urunGorunumu.OptionsFind.AlwaysVisible = true;      // üstte arama kutusu
        _urunGorunumu.OptionsView.ShowGroupPanel = true;     // sütun sürükleyerek gruplama
        _urunGorunumu.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
        _urunGorunumu.OptionsFind.FindNullPrompt = "Ürün, marka veya kategori ara...";
        _urunGorunumu.OptionsFind.ShowFindButton = false;    // yazdıkça arasın
        _urunGorunumu.OptionsFind.ShowClearButton = false;
        _urunGorunumu.FocusedRowChanged += (_, _) => FiyatlariGoster();
        _urunGorunumu.DoubleClick += (_, _) => Mesaj.Calistir(Duzenle);

        // ---- Fiyat tablosu ----
        _fiyatGorunumu = new GridView(_fiyatTablosu);
        _fiyatTablosu.MainView = _fiyatGorunumu;
        _fiyatGorunumu.OptionsBehavior.Editable = false;
        _fiyatGorunumu.OptionsView.ShowGroupPanel = false;
        _fiyatGorunumu.DoubleClick += (_, _) => Mesaj.Calistir(FiyatGuncelle);

        // ---- Üst buton çubuğu ----
        var ustCubuk = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(6) };
        ustCubuk.Controls.Add(Buton("Yeni Ürün", Ekle));
        ustCubuk.Controls.Add(Buton("Düzenle", Duzenle));
        ustCubuk.Controls.Add(Buton("Sil", Sil));
        ustCubuk.Controls.Add(Buton("Yenile", Yenile));
        ustCubuk.Controls.Add(Buton("Excel'e Aktar", ExceleAktar));

        // ---- Alt bölüm: fiyatlar ----
        _fiyatBasligi.Appearance.Font = new Font("Segoe UI Semibold", 11);
        _fiyatBasligi.Padding = new Padding(4, 8, 16, 0);

        var fiyatCubugu = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(6) };
        fiyatCubugu.Controls.Add(_fiyatBasligi);
        fiyatCubugu.Controls.Add(Buton("Mağazaya Ekle", MagazayaEkle));
        fiyatCubugu.Controls.Add(Buton("Fiyat Güncelle", FiyatGuncelle));
        fiyatCubugu.Controls.Add(Buton("Fiyat Geçmişi", FiyatGecmisiniGoster));

        // ---- Ekranı ikiye böl: üstte ürünler, altta fiyatlar ----
        var bolme = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            Horizontal = false,
            FixedPanel = SplitFixedPanel.Panel2,   // alt bölüm sabit yükseklikte, kalan alan ürünlere
            SplitterPosition = 300
        };
        bolme.Panel1.Controls.Add(_urunTablosu);
        bolme.Panel2.Controls.Add(_fiyatTablosu);
        bolme.Panel2.Controls.Add(fiyatCubugu);
        _fiyatTablosu.BringToFront();

        Controls.Add(bolme);
        Controls.Add(ustCubuk);
        bolme.BringToFront();

        Mesaj.Calistir(Yenile);
    }

    private static SimpleButton Buton(string yazi, Action islem)
    {
        var buton = new SimpleButton { Text = yazi, Width = 130, Height = 34 };
        buton.Click += (_, _) => Mesaj.Calistir(islem);
        return buton;
    }

    private UrunSatiri? SeciliUrun => _urunGorunumu.GetFocusedRow() as UrunSatiri;
    private FiyatSatiri? SeciliFiyat => _fiyatGorunumu.GetFocusedRow() as FiyatSatiri;

    // ---------------- Listeleme ----------------

    private void Yenile()
    {
        var teklifler = _urunServisi.TumTeklifler();

        _urunTablosu.DataSource = _urunServisi.Listele().Select(urun =>
        {
            var urununTeklifleri = teklifler.Where(t => t.UrunId == urun.Id).OrderBy(t => t.Fiyat).ToList();
            var enUcuz = urununTeklifleri.FirstOrDefault();

            return new UrunSatiri
            {
                Id = urun.Id,
                Ad = urun.Ad,
                Marka = urun.Marka,
                Kategori = urun.Kategori!.Ad,
                Puan = urun.Puan,
                EnUcuzFiyat = enUcuz?.Fiyat,
                EnUcuzMagaza = enUcuz?.Magaza?.Ad ?? "-",
                MagazaSayisi = urununTeklifleri.Count
            };
        }).ToList();

        _urunGorunumu.BestFitColumns();
        FiyatlariGoster();
    }

    private void FiyatlariGoster()
    {
        var urun = SeciliUrun;
        if (urun == null)
        {
            _fiyatBasligi.Text = "Fiyatlarını görmek için bir ürün seçin";
            _fiyatTablosu.DataSource = null;
            return;
        }

        _fiyatBasligi.Text = $"{urun.Ad} - mağaza fiyatları";
        _fiyatTablosu.DataSource = _urunServisi.FiyatlariGetir(urun.Id)
            .Select(m => new FiyatSatiri { Id = m.Id, Magaza = m.Magaza!.Ad, Fiyat = m.Fiyat, Stok = m.Stok })
            .ToList();
        _fiyatGorunumu.BestFitColumns();
    }

    // ---------------- Ürün işlemleri ----------------

    private void Ekle()
    {
        using var pencere = new UrunDuzenleForm();
        if (pencere.ShowDialog(this) == DialogResult.OK)
            Yenile();
    }

    private void Duzenle()
    {
        var secili = SeciliUrun ?? throw new IsKuraliException("Önce listeden bir ürün seçin.");
        var urun = _urunServisi.Getir(secili.Id) ?? throw new IsKuraliException("Ürün bulunamadı.");

        using var pencere = new UrunDuzenleForm(urun);
        if (pencere.ShowDialog(this) == DialogResult.OK)
            Yenile();
    }

    private void Sil()
    {
        var secili = SeciliUrun ?? throw new IsKuraliException("Önce listeden bir ürün seçin.");
        if (!Mesaj.Onay($"'{secili.Ad}' silinsin mi?"))
            return;

        try
        {
            _urunServisi.Sil(secili.Id);
        }
        catch (IsKuraliException)
        {
            // Ürün mağazalarda satışta olduğu için silinemedi: satıştan kaldırmayı öner
            if (!Mesaj.Onay($"'{secili.Ad}' mağazalarda satışta olduğu için tamamen silinemez.\n\n" +
                            "Bunun yerine satıştan kaldırılsın mı? (Listede ve asistanda artık görünmez)"))
                return;

            _urunServisi.SatistanKaldir(secili.Id);
        }

        Yenile();
    }

    private void ExceleAktar()
    {
        using var kaydet = new SaveFileDialog
        {
            Filter = "Excel dosyası (*.xlsx)|*.xlsx",
            FileName = $"Urunler_{DateTime.Now:yyyyMMdd}.xlsx"
        };

        if (kaydet.ShowDialog(this) != DialogResult.OK)
            return;

        _urunTablosu.ExportToXlsx(kaydet.FileName);
        Mesaj.Bilgi("Ürün listesi Excel'e aktarıldı:\n" + kaydet.FileName);
    }

    // ---------------- Fiyat işlemleri ----------------

    private void MagazayaEkle()
    {
        var secili = SeciliUrun ?? throw new IsKuraliException("Önce listeden bir ürün seçin.");

        using var pencere = new MagazaFiyatForm(secili.Id, secili.Ad);
        if (pencere.ShowDialog(this) == DialogResult.OK)
            Yenile();
    }

    private void FiyatGuncelle()
    {
        var fiyat = SeciliFiyat ?? throw new IsKuraliException("Önce alttaki listeden bir mağaza fiyatı seçin.");

        string? girdi = XtraInputBox.Show($"{fiyat.Magaza} için yeni fiyat (TL):", "Fiyat Güncelle",
                                          fiyat.Fiyat.ToString("0.00"));
        if (string.IsNullOrWhiteSpace(girdi))
            return;

        if (!decimal.TryParse(girdi.Replace('.', ','), out decimal yeniFiyat))
            throw new IsKuraliException("Geçerli bir fiyat girin. Örnek: 49,90");

        _urunServisi.FiyatGuncelle(fiyat.Id, yeniFiyat);
        Yenile();
    }

    private void FiyatGecmisiniGoster()
    {
        var fiyat = SeciliFiyat ?? throw new IsKuraliException("Önce alttaki listeden bir mağaza fiyatı seçin.");
        var gecmis = _urunServisi.FiyatGecmisiniGetir(fiyat.Id);

        if (gecmis.Count == 0)
        {
            Mesaj.Bilgi($"{fiyat.Magaza} fiyatı henüz hiç değişmemiş.");
            return;
        }

        Mesaj.Bilgi($"{fiyat.Magaza} fiyat geçmişi:\n\n" + string.Join("\n", gecmis.Select(g =>
            $"{g.OlusturmaTarihi:dd.MM.yyyy HH:mm}   {g.EskiFiyat:N2} TL  →  {g.YeniFiyat:N2} TL")));
    }

    // ---------------- Tablolarda gösterilen satırlar ----------------
    // [Display] sütun başlığını, [Browsable(false)] gizli sütunu belirler

    private class UrunSatiri
    {
        [Browsable(false)] public int Id { get; set; }
        [Display(Name = "Ürün")] public string Ad { get; set; } = "";
        public string? Marka { get; set; }
        public string Kategori { get; set; } = "";
        [DisplayFormat(DataFormatString = "0.0")] public double Puan { get; set; }
        [Display(Name = "En Ucuz Fiyat"), DisplayFormat(DataFormatString = "{0:N2} TL")] public decimal? EnUcuzFiyat { get; set; }
        [Display(Name = "En Ucuz Mağaza")] public string EnUcuzMagaza { get; set; } = "";
        [Display(Name = "Mağaza Sayısı")] public int MagazaSayisi { get; set; }
    }

    private class FiyatSatiri
    {
        [Browsable(false)] public int Id { get; set; }
        [Display(Name = "Mağaza")] public string Magaza { get; set; } = "";
        [DisplayFormat(DataFormatString = "{0:N2} TL")] public decimal Fiyat { get; set; }
        public int Stok { get; set; }
    }
}
