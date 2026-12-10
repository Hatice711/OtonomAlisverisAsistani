using AlisverisAsistani.Business.Strategies;

namespace AlisverisAsistani.Business.AI;

public record AsistanSonucu(
    string Aciklama,              // yapay zekanın kullanıcıya mesajı
    List<UrunSecimi> Secimler,    // sepete giren ürünler (mağaza ve fiyatlarıyla)
    List<string> Cikarilanlar,    // bütçe yetmediği için çıkarılan ürünler
    List<string> Bulunamayanlar,  // stokta olmadığı için alınamayan ürünler
    decimal Butce)                // uyulan bütçe
{
    public decimal Toplam => Secimler.Sum(s => s.AraToplam);
}