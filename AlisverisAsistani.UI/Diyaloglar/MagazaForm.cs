using AlisverisAsistani.Business.Services;
using AlisverisAsistani.Entities;
using DevExpress.XtraEditors;

namespace AlisverisAsistani.UI.Diyaloglar;

public class MagazaForm : BasitDialog
{
    private readonly TextEdit _ad = new();
    private readonly TextEdit _adres = new();
    private readonly Magaza _magaza;

    public MagazaForm(Magaza? magaza = null)
        : base(magaza == null ? "Yeni Mağaza" : "Mağazayı Düzenle")
    {
        _magaza = magaza ?? new Magaza();

        AlanEkle("Mağaza adı", _ad);
        AlanEkle("Adres", _adres);

        if (magaza != null)
        {
            _ad.Text = magaza.Ad;
            _adres.Text = magaza.Adres;
        }
    }

    protected override bool KaydetmeyiDene()
    {
        _magaza.Ad = _ad.Text;   // boşsa entity hata fırlatır
        _magaza.Adres = string.IsNullOrWhiteSpace(_adres.Text) ? null : _adres.Text.Trim();

        var servis = new MagazaServisi();
        if (_magaza.Id == 0)
            servis.Ekle(_magaza);
        else
            servis.Guncelle(_magaza);

        return true;
    }
}
