using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.Business.Services;
using AlisverisAsistani.UI.Diyaloglar;

namespace AlisverisAsistani.UI.Ekranlar;

public class KategorilerEkrani : ListeEkrani
{
    private readonly KategoriServisi _kategoriServisi = new();

    public KategorilerEkrani() : base("Kategori ara...")
    {
    }

    protected override object VerileriGetir()
    {
        var urunSayilari = new UrunServisi().Listele()
            .GroupBy(u => u.KategoriId)
            .ToDictionary(g => g.Key, g => g.Count());

        return _kategoriServisi.Listele()
            .Select(k => new KategoriSatiri
            {
                Id = k.Id,
                Ad = k.Ad,
                Aciklama = k.Aciklama,
                UrunSayisi = urunSayilari.GetValueOrDefault(k.Id)
            })
            .ToList();
    }

    protected override void Ekle()
    {
        using var pencere = new KategoriForm();
        pencere.ShowDialog(this);
    }

    protected override void Duzenle(int id)
    {
        var kategori = _kategoriServisi.Getir(id) ?? throw new IsKuraliException("Kategori bulunamadı.");
        using var pencere = new KategoriForm(kategori);
        pencere.ShowDialog(this);
    }

    protected override void Sil(int id) => _kategoriServisi.Sil(id);

    protected override string SeciliAd => (Gorunum.GetFocusedRow() as KategoriSatiri)?.Ad ?? "";

    private class KategoriSatiri : ISatir
    {
        [Browsable(false)] public int Id { get; set; }
        [Display(Name = "Kategori")] public string Ad { get; set; } = "";
        [Display(Name = "Açıklama")] public string? Aciklama { get; set; }
        [Display(Name = "Ürün Sayısı")] public int UrunSayisi { get; set; }
    }
}
