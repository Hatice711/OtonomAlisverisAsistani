using AlisverisAsistani.Entities;

namespace AlisverisAsistani.Business.Strategies;

public class EnUcuzMagazaStratejisi : IMagazaSecimStratejisi
{
    public string Ad => "Her ürünü en ucuz mağazadan al";

    public List<UrunSecimi> Sec(Dictionary<int, int> istenenler, List<MagazaUrun> teklifler)
    {
        var sonuc = new List<UrunSecimi>();

        foreach (var (urunId, adet) in istenenler)
        {
            var enUcuz = teklifler
                .Where(t => t.UrunId == urunId && t.Aktif && t.StokYeterliMi(adet))
                .OrderBy(t => t.Fiyat)
                .FirstOrDefault();

            if (enUcuz != null)
                sonuc.Add(new UrunSecimi(enUcuz, adet));
        }

        return sonuc;
    }
}