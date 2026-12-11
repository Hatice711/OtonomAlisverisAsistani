using AlisverisAsistani.Business.Services;
using AlisverisAsistani.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AlisverisAsistani.UI.Diyaloglar;

// Yeni ürün ekleme ve mevcut ürünü düzenleme penceresi (ikisi aynı form)
public class UrunDuzenleForm : BasitDialog
{
    private readonly TextEdit _ad = new();
    private readonly TextEdit _marka = new();
    private readonly LookUpEdit _kategori = new();
    private readonly SpinEdit _puan = new();
    private readonly Urun _urun;

    public UrunDuzenleForm(Urun? urun = null)
        : base(urun == null ? "Yeni Ürün" : "Ürünü Düzenle")
    {
        _urun = urun ?? new Urun();

        // Kategori açılır listesi
        _kategori.Properties.DataSource = new KategoriServisi().Listele();
        _kategori.Properties.DisplayMember = "Ad";
        _kategori.Properties.ValueMember = "Id";
        _kategori.Properties.NullText = "Kategori seçin";
        _kategori.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Kategori"));

        // Puan: 0 ile 5 arası, 0.1 adımlarla
        _puan.Properties.IsFloatValue = true;
        _puan.Properties.MinValue = 0;
        _puan.Properties.MaxValue = 5;
        _puan.Properties.Increment = 0.1m;

        AlanEkle("Ürün adı", _ad);
        AlanEkle("Marka", _marka);
        AlanEkle("Kategori", _kategori);
        AlanEkle("Puan (0-5)", _puan);

        // Düzenleme ise mevcut bilgileri kutulara doldur
        if (urun != null)
        {
            _ad.Text = urun.Ad;
            _marka.Text = urun.Marka;
            _kategori.EditValue = urun.KategoriId;
            _puan.Value = (decimal)urun.Puan;
        }
    }

    protected override bool KaydetmeyiDene()
    {
        // Entity'deki property'ler kendi doğrulamasını yapar (boş ad, puan aralığı)
        _urun.Ad = _ad.Text;
        _urun.Marka = string.IsNullOrWhiteSpace(_marka.Text) ? null : _marka.Text.Trim();
        _urun.KategoriId = _kategori.EditValue is int kategoriId ? kategoriId : 0;
        _urun.Puan = (double)_puan.Value;

        var servis = new UrunServisi();
        if (_urun.Id == 0)
            servis.Ekle(_urun);
        else
            servis.Guncelle(_urun);

        return true;
    }
}
