using AlisverisAsistani.Business.Services;
using AlisverisAsistani.Entities;
using DevExpress.XtraEditors;

namespace AlisverisAsistani.UI.Diyaloglar;

public class KategoriForm : BasitDialog
{
    private readonly TextEdit _ad = new();
    private readonly TextEdit _aciklama = new();
    private readonly Kategori _kategori;

    public KategoriForm(Kategori? kategori = null)
        : base(kategori == null ? "Yeni Kategori" : "Kategoriyi Düzenle")
    {
        _kategori = kategori ?? new Kategori();

        AlanEkle("Kategori adı", _ad);
        AlanEkle("Açıklama", _aciklama);

        if (kategori != null)
        {
            _ad.Text = kategori.Ad;
            _aciklama.Text = kategori.Aciklama;
        }
    }

    protected override bool KaydetmeyiDene()
    {
        _kategori.Ad = _ad.Text;   // boşsa entity hata fırlatır
        _kategori.Aciklama = string.IsNullOrWhiteSpace(_aciklama.Text) ? null : _aciklama.Text.Trim();

        var servis = new KategoriServisi();
        if (_kategori.Id == 0)
            servis.Ekle(_kategori);
        else
            servis.Guncelle(_kategori);

        return true;
    }
}
