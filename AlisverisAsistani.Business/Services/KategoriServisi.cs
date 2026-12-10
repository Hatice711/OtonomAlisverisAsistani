using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.Entities;

namespace AlisverisAsistani.Business.Services;

public class KategoriServisi : BaseServis<Kategori>
{
    public override List<Kategori> Listele()
        => base.Listele().OrderBy(k => k.Ad).ToList();

    protected override void Dogrula(Kategori kategori)
    {
        bool ayniAdVar = Repo.GetirHepsi(k => k.Ad == kategori.Ad && k.Id != kategori.Id).Any();
        if (ayniAdVar)
            throw new IsKuraliException($"'{kategori.Ad}' adında bir kategori zaten var.");
    }

    protected override string SilmeEngeliMesaji
        => "Bu kategoride ürünler bulunduğu için silinemez. Önce ürünleri başka bir kategoriye taşıyın.";
}