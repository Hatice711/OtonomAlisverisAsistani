using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.Business.Services;
using AlisverisAsistani.UI.Diyaloglar;

namespace AlisverisAsistani.UI.Ekranlar;

public class MagazalarEkrani : ListeEkrani
{
    private readonly MagazaServisi _magazaServisi = new();

    public MagazalarEkrani() : base("Mağaza ara...")
    {
    }

    protected override object VerileriGetir()
    {
        var urunSayilari = new UrunServisi().TumTeklifler()
            .GroupBy(t => t.MagazaId)
            .ToDictionary(g => g.Key, g => g.Count());

        return _magazaServisi.Listele()
            .Select(m => new MagazaSatiri
            {
                Id = m.Id,
                Ad = m.Ad,
                Adres = m.Adres,
                UrunSayisi = urunSayilari.GetValueOrDefault(m.Id)
            })
            .ToList();
    }

    protected override void Ekle()
    {
        using var pencere = new MagazaForm();
        pencere.ShowDialog(this);
    }

    protected override void Duzenle(int id)
    {
        var magaza = _magazaServisi.Getir(id) ?? throw new IsKuraliException("Mağaza bulunamadı.");
        using var pencere = new MagazaForm(magaza);
        pencere.ShowDialog(this);
    }

    protected override void Sil(int id) => _magazaServisi.Sil(id);

    protected override string SeciliAd => (Gorunum.GetFocusedRow() as MagazaSatiri)?.Ad ?? "";

    private class MagazaSatiri : ISatir
    {
        [Browsable(false)] public int Id { get; set; }
        [Display(Name = "Mağaza")] public string Ad { get; set; } = "";
        public string? Adres { get; set; }
        [Display(Name = "Satıştaki Ürün Sayısı")] public int UrunSayisi { get; set; }
    }
}
