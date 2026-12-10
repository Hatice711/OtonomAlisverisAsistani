using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.Entities;

namespace AlisverisAsistani.Business.Services;

public class MagazaServisi : BaseServis<Magaza>
{
    public override List<Magaza> Listele()
        => base.Listele().OrderBy(m => m.Ad).ToList();

    protected override void Dogrula(Magaza magaza)
    {
        bool ayniAdVar = Repo.GetirHepsi(m => m.Ad == magaza.Ad && m.Id != magaza.Id).Any();
        if (ayniAdVar)
            throw new IsKuraliException($"'{magaza.Ad}' adında bir mağaza zaten var.");
    }

    protected override string SilmeEngeliMesaji
        => "Bu mağazada satışta olan ürünler bulunduğu için silinemez.";
}