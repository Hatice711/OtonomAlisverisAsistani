using AlisverisAsistani.Entities;

namespace AlisverisAsistani.Business.Strategies;

public interface IMagazaSecimStratejisi
{
    string Ad { get; }

    // istenenler: hangi üründen (UrunId) kaç adet isteniyor
    // teklifler: tüm mağazalardaki fiyat ve stok bilgileri
    List<UrunSecimi> Sec(Dictionary<int, int> istenenler, List<MagazaUrun> teklifler);
}