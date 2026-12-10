using AlisverisAsistani.Entities;

namespace AlisverisAsistani.Business.Strategies;

public class TekMagazaStratejisi : IMagazaSecimStratejisi
{
    public string Ad => "Hepsini tek mağazadan al";

    public List<UrunSecimi> Sec(Dictionary<int, int> istenenler, List<MagazaUrun> teklifler)
    {
        var enIyiMagaza = teklifler
            .Where(t => t.Aktif)
            .GroupBy(t => t.MagazaId)
            .Select(magaza =>
            {
                var secimler = new List<UrunSecimi>();
                foreach (var (urunId, adet) in istenenler)
                {
                    var teklif = magaza.FirstOrDefault(t => t.UrunId == urunId && t.StokYeterliMi(adet));
                    if (teklif != null)
                        secimler.Add(new UrunSecimi(teklif, adet));
                }
                return new { Secimler = secimler, Toplam = secimler.Sum(s => s.AraToplam) };
            })
            .OrderByDescending(m => m.Secimler.Count)   // önce en çok ürünü bulunduran
            .ThenBy(m => m.Toplam)                      // eşitse toplamı en ucuz olan
            .FirstOrDefault();

        return enIyiMagaza?.Secimler ?? new List<UrunSecimi>();
    }
}