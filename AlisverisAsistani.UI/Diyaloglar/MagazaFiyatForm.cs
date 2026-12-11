using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.Business.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AlisverisAsistani.UI.Diyaloglar;

// Bir ürünü bir mağazada satışa koyma penceresi (fiyat ve stok ile)
public class MagazaFiyatForm : BasitDialog
{
    private readonly LookUpEdit _magaza = new();
    private readonly SpinEdit _fiyat = new();
    private readonly SpinEdit _stok = new();
    private readonly int _urunId;

    public MagazaFiyatForm(int urunId, string urunAdi)
        : base($"{urunAdi} - Mağazaya Ekle")
    {
        _urunId = urunId;

        _magaza.Properties.DataSource = new MagazaServisi().Listele();
        _magaza.Properties.DisplayMember = "Ad";
        _magaza.Properties.ValueMember = "Id";
        _magaza.Properties.NullText = "Mağaza seçin";
        _magaza.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Mağaza"));

        _fiyat.Properties.IsFloatValue = true;
        _fiyat.Properties.MinValue = 0;
        _fiyat.Properties.MaxValue = 100000;
        _fiyat.Properties.Increment = 1;

        _stok.Properties.IsFloatValue = false;
        _stok.Properties.MinValue = 0;
        _stok.Properties.MaxValue = 100000;
        _stok.Value = 50;

        AlanEkle("Mağaza", _magaza);
        AlanEkle("Fiyat (TL)", _fiyat);
        AlanEkle("Stok", _stok);
    }

    protected override bool KaydetmeyiDene()
    {
        if (_magaza.EditValue is not int magazaId)
            throw new IsKuraliException("Lütfen bir mağaza seçin.");

        new UrunServisi().MagazayaEkle(_urunId, magazaId, _fiyat.Value, (int)_stok.Value);
        return true;
    }
}
