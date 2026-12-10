using System.Text.Json;
using AlisverisAsistani.Business.Services;
using AlisverisAsistani.Business.Strategies;
using AlisverisAsistani.DataAccess.Concrete;
using AlisverisAsistani.Entities;

namespace AlisverisAsistani.Business.AI;

public class AlisverisAsistaniServisi
{
    private readonly IYapayZekaServisi _yapayZeka;
    private readonly UrunServisi _urunServisi = new();
    private readonly SepetServisi _sepetServisi = new();

    // Hangi yapay zeka kullanılacağı dışarıdan verilir (Ollama ya da başka biri)
    public AlisverisAsistaniServisi(IYapayZekaServisi yapayZeka)
    {
        _yapayZeka = yapayZeka;
    }

    public async Task<AsistanSonucu> SepetOlusturAsync(int kullaniciId, string istek,
                                                       IMagazaSecimStratejisi strateji,
                                                       CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(istek))
            throw new YapayZekaException("Lütfen asistana ne almak istediğinizi yazın.");

        // 1) Ürün listesini hazırla
        var teklifler = _urunServisi.TumTeklifler();
        var urunler = _urunServisi.Listele()
                                  .Where(u => teklifler.Any(t => t.UrunId == u.Id))
                                  .ToList();

        string katalog = string.Join("\n", urunler.Select(u =>
            $"{u.Id} | {u.Ad} | {u.Marka} | {u.Kategori!.Ad} | puan {u.Puan:0.0} | " +
            $"en düşük {teklifler.Where(t => t.UrunId == u.Id).Min(t => t.Fiyat):N2} TL"));

        var tercihler = new Repository<KullaniciTercih>().GetirHepsi(t => t.KullaniciId == kullaniciId);
        string favoriler = TercihleriYaz(tercihler, TercihTuru.FavoriMarka);
        string kacinilanlar = TercihleriYaz(tercihler, TercihTuru.KacinilanUrun);
        decimal kalanButce = _sepetServisi.KalanButce(kullaniciId);

        // 2) Yapay zekaya rolünü ve kurallarını anlat
        string sistemMesaji = $$"""
            Sen Türkçe konuşan bir alışveriş asistanısın. Kullanıcının isteğine göre
            AŞAĞIDAKİ ÜRÜN LİSTESİNDEN ürün seçersin.

            KURALLAR:
            - Sadece listedeki ürünlerin id değerlerini kullan. Listede olmayan ürün uydurma.
            - Her ürün için mantıklı bir adet belirle (genelde 1, en fazla 5).
            - Kullanıcı bir tutar söylerse (ör. "300 TL ile") bu tutarı "butce" alanına sayı olarak yaz. Söylemezse null yaz.
            - Seçtiğin ürünlerin "en düşük" fiyatları toplamı bütçeyi geçmesin.
            - Puanı yüksek ürünleri tercih et.
            - Favori markalar: {{favoriler}}
            - Kaçınılacak ürünler: {{kacinilanlar}}
            - Kullanıcının bu ay kalan bütçesi: {{kalanButce:N2}} TL
            - "aciklama" alanına kullanıcıya Türkçe, kısa ve samimi bir açıklama yaz.

            SADECE şu JSON formatında cevap ver:
            {"urunler":[{"id":1,"adet":1}],"butce":300,"aciklama":"..."}

            ÜRÜN LİSTESİ (id | ad | marka | kategori | puan | en düşük fiyat):
            {{katalog}}
            """;

        // 3) Yapay zekaya sor
        string cevapJson = await _yapayZeka.SorAsync(sistemMesaji, istek, iptal);

        // 4) Cevabı oku ve kontrol et
        var gecerliIdler = urunler.Select(u => u.Id).ToHashSet();
        var (istenenler, istenenButce, aciklama) = CevabiCoz(cevapJson, gecerliIdler);

        if (istenenler.Count == 0)
            throw new YapayZekaException("Asistan isteğinize uygun ürün bulamadı. İsteğinizi farklı şekilde yazmayı deneyin.");

        // 5) Bütçeyi kontrol et: kullanıcının söylediği tutar ile kalan aylık bütçeden küçük olanı
        decimal butce = istenenButce is > 0 ? Math.Min(istenenButce.Value, kalanButce) : kalanButce;

        var secimler = strateji.Sec(istenenler, teklifler);
        var cikarilanlar = new List<string>();

        while (secimler.Count > 0 && secimler.Sum(s => s.AraToplam) > butce)
        {
            // Bütçe aşılıyorsa en pahalı kalemden bir adet azalt
            var enPahali = secimler.OrderByDescending(s => s.AraToplam).First();
            int urunId = enPahali.MagazaUrun.UrunId;

            if (istenenler[urunId] > 1)
                istenenler[urunId]--;
            else
            {
                istenenler.Remove(urunId);
                cikarilanlar.Add(enPahali.MagazaUrun.Urun!.Ad);
            }

            secimler = strateji.Sec(istenenler, teklifler);
        }

        // Asistanın seçtiği ama stokta bulunamayan ürünler
        var bulunamayanlar = istenenler.Keys
            .Where(id => secimler.All(s => s.MagazaUrun.UrunId != id))
            .Select(id => urunler.First(u => u.Id == id).Ad)
            .ToList();

        // 6) Sepeti doldur
        _sepetServisi.StratejiIleDoldur(kullaniciId, istenenler, strateji, asistanTarafindan: true);

        // 7) Konuşmayı kaydet
        new Repository<AsistanKaydi>().Ekle(new AsistanKaydi
        {
            KullaniciId = kullaniciId,
            Istek = istek.Length > 1000 ? istek[..1000] : istek,
            Cevap = cevapJson
        });

        return new AsistanSonucu(aciklama, secimler, cikarilanlar, bulunamayanlar, butce);
    }

    private static string TercihleriYaz(List<KullaniciTercih> tercihler, TercihTuru tur)
    {
        var degerler = tercihler.Where(t => t.Tur == tur).Select(t => t.Deger).ToList();
        return degerler.Count > 0 ? string.Join(", ", degerler) : "yok";
    }

    // Yapay zekanın JSON cevabını güvenli şekilde okur, hatalı kısımları atlar
    private static (Dictionary<int, int> Urunler, decimal? Butce, string Aciklama) CevabiCoz(
        string json, HashSet<int> gecerliIdler)
    {
        try
        {
            using var belge = JsonDocument.Parse(json);
            var kok = belge.RootElement;

            var urunler = new Dictionary<int, int>();
            if (kok.TryGetProperty("urunler", out var liste) && liste.ValueKind == JsonValueKind.Array)
            {
                foreach (var oge in liste.EnumerateArray())
                {
                    int? id = oge.TryGetProperty("id", out var idOge) ? SayiOku(idOge) : null;
                    int adet = (oge.TryGetProperty("adet", out var adetOge) ? SayiOku(adetOge) : null) ?? 1;

                    // Uydurma ürünleri ve saçma adetleri atla
                    if (id is null || !gecerliIdler.Contains(id.Value) || adet <= 0)
                        continue;

                    urunler[id.Value] = Math.Min(urunler.GetValueOrDefault(id.Value) + adet, 10);
                }
            }

            decimal? butce = kok.TryGetProperty("butce", out var butceOge) ? SayiOku(butceOge) : null;

            string aciklama = kok.TryGetProperty("aciklama", out var aciklamaOge)
                              && aciklamaOge.ValueKind == JsonValueKind.String
                ? aciklamaOge.GetString()!
                : "Sepetiniz hazır.";

            return (urunler, butce, aciklama);
        }
        catch (JsonException)
        {
            throw new YapayZekaException("Asistanın cevabı anlaşılamadı. Lütfen tekrar deneyin.");
        }
    }

    // Yapay zeka sayıyı bazen 5, bazen "5", bazen "300 TL" diye yazabilir
    private static int? SayiOku(JsonElement oge)
    {
        if (oge.ValueKind == JsonValueKind.Number && oge.TryGetDecimal(out decimal sayi))
            return (int)sayi;

        if (oge.ValueKind == JsonValueKind.String)
        {
            string rakamlar = new(oge.GetString()!.Where(char.IsDigit).ToArray());
            if (int.TryParse(rakamlar, out int deger))
                return deger;
        }

        return null;
    }
}