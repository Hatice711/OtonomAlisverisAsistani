using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.Business.Payments;
using AlisverisAsistani.DataAccess.Context;
using AlisverisAsistani.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlisverisAsistani.Business.Services;

public class SiparisServisi
{
    private readonly SepetServisi _sepetServisi = new();

    // Aktif sepeti siparişe dönüştürür: bütçe kontrolü, stok düşme, ödeme
    public (Siparis Siparis, string OdemeMesaji) SiparisVer(int kullaniciId, OdemeYontemi odeme)
    {
        var sepetOnizleme = _sepetServisi.AktifSepetiGetir(kullaniciId);
        if (!sepetOnizleme.Kalemler.Any())
            throw new IsKuraliException("Sepetiniz boş. Önce ürün ekleyin.");

        // Kapıda ödemede hizmet bedeli de eklenir (çok biçimlilik)
        decimal odenecek = odeme.ToplamHesapla(sepetOnizleme.ToplamTutar);
        _sepetServisi.ButceKontrol(kullaniciId, odenecek);

        using var db = new AppDbContext();
        var sepet = db.Sepetler
            .Include(s => s.Kalemler).ThenInclude(k => k.MagazaUrun!).ThenInclude(m => m.Urun)
            .First(s => s.Id == sepetOnizleme.Id);

        // Stokları düş
        foreach (var kalem in sepet.Kalemler)
        {
            var magazaUrun = kalem.MagazaUrun!;
            if (!magazaUrun.StokYeterliMi(kalem.Adet))
                throw new StokYetersizException(magazaUrun.Urun!.Ad, kalem.Adet, magazaUrun.Stok);

            magazaUrun.Stok -= kalem.Adet;
        }

        string odemeMesaji = odeme.OdemeYap(sepet.ToplamTutar);

        var siparis = new Siparis
        {
            SepetId = sepet.Id,
            ToplamTutar = odenecek,
            OdemeTuru = odeme.Tur
        };
        db.Siparisler.Add(siparis);
        sepet.Durum = SepetDurumu.SiparisVerildi;

        // Stok düşme, sipariş kaydı ve sepet durumu TEK SEFERDE kaydedilir.
        // Biri başarısız olursa hiçbiri kaydedilmez.
        db.SaveChanges();

        return (siparis, odemeMesaji);
    }

    // Kullanıcının geçmiş siparişleri (en yeni en üstte)
    public List<Siparis> SiparisleriGetir(int kullaniciId)
    {
        using var db = new AppDbContext();
        return db.Siparisler.AsNoTracking()
            .Include(s => s.Sepet!).ThenInclude(se => se.Kalemler)
                .ThenInclude(k => k.MagazaUrun!).ThenInclude(m => m.Urun!).ThenInclude(u => u.Kategori)
            .Include(s => s.Sepet!).ThenInclude(se => se.Kalemler)
                .ThenInclude(k => k.MagazaUrun!).ThenInclude(m => m.Magaza)
            .Where(s => s.Sepet!.KullaniciId == kullaniciId)
            .OrderByDescending(s => s.OlusturmaTarihi)
            .ToList();
    }

    // Rapor ekranındaki pasta grafiği için: hangi kategoriye ne kadar harcandı
    public Dictionary<string, decimal> KategoriBazliHarcama(int kullaniciId)
    {
        return SiparisleriGetir(kullaniciId)
            .SelectMany(s => s.Sepet!.Kalemler)
            .GroupBy(k => k.MagazaUrun!.Urun!.Kategori!.Ad)
            .ToDictionary(g => g.Key, g => g.Sum(k => k.AraToplam));
    }
}