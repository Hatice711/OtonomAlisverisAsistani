using AlisverisAsistani.Entities;

namespace AlisverisAsistani.Business.Strategies;

public record UrunSecimi(MagazaUrun MagazaUrun, int Adet)
{
    public decimal AraToplam => MagazaUrun.Fiyat * Adet;
}