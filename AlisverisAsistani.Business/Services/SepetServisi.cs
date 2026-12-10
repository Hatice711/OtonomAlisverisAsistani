using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.Business.Strategies;
using AlisverisAsistani.DataAccess.Context;
using AlisverisAsistani.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlisverisAsistani.Business.Services;

public class SepetServisi
{
    // Kullanıcının aktif sepetini ürün ve mağaza bilgileriyle getirir, yoksa yenisini açar
    public Sepet AktifSepetiGetir(int kullaniciId)
    {
        using var db = new AppDbContext();

        var sepet = db.Sepetler
            .Include(s => s.Kalemler).ThenInclude(k => k.MagazaUrun!).ThenInclude(m => m.Urun)
            .Include(s => s.Kalemler).ThenInclude(k => k.MagazaUrun!).ThenInclude(m => m.Magaza)
            .AsNoTracking()
            .FirstOrDefault(s => s.KullaniciId == kullaniciId && s.Durum == SepetDurumu.Aktif);

        if (sepet != null)
            return sepet;

        sepet = new Sepet { KullaniciId = kullaniciId };
        db.Sepetler.Add(sepet);
        db.SaveChanges();
        return sepet;
    }

    public void UrunEkle(int kullaniciId, int magazaUrunId, int adet)
    {
        using var db = new AppDbContext();
        var sepet = TakipEdilenAktifSepet(db, kullaniciId);

        var magazaUrun = db.MagazaUrunleri.Include(m => m.Urun)
                             .FirstOrDefault(m => m.Id == magazaUrunId)
                         ?? throw new IsKuraliException("Ürün bulunamadı.");

        int sepettekiAdet = sepet.Kalemler.FirstOrDefault(k => k.MagazaUrunId == magazaUrunId)?.Adet ?? 0;
        if (!magazaUrun.StokYeterliMi(sepettekiAdet + adet))
            throw new StokYetersizException(magazaUrun.Urun!.Ad, sepettekiAdet + adet, magazaUrun.Stok);

        sepet.UrunEkle(magazaUrun, adet);   // kuralları entity kendisi uygular
        db.SaveChanges();
    }

    public void UrunCikar(int kullaniciId, int magazaUrunId)
    {
        using var db = new AppDbContext();
        var sepet = TakipEdilenAktifSepet(db, kullaniciId);
        sepet.UrunCikar(magazaUrunId);
        db.SaveChanges();
    }

    public void SepetiBosalt(int kullaniciId)
    {
        using var db = new AppDbContext();
        var sepet = TakipEdilenAktifSepet(db, kullaniciId);
        sepet.Kalemler.Clear();
        sepet.AsistanOlusturdu = false;
        db.SaveChanges();
    }

    // İstenen ürünleri seçilen stratejiye göre mağazalardan seçip sepeti baştan doldurur
    public List<UrunSecimi> StratejiIleDoldur(int kullaniciId,
                                              Dictionary<int, int> istenenler,
                                              IMagazaSecimStratejisi strateji,
                                              bool asistanTarafindan = false)
    {
        var teklifler = new UrunServisi().TumTeklifler();
        var secimler = strateji.Sec(istenenler, teklifler);   // çok biçimlilik: hangi strateji olduğunu bilmiyoruz

        using var db = new AppDbContext();
        var sepet = TakipEdilenAktifSepet(db, kullaniciId);
        sepet.Kalemler.Clear();

        foreach (var secim in secimler)
        {
            var magazaUrun = db.MagazaUrunleri.Find(secim.MagazaUrun.Id)!;
            sepet.UrunEkle(magazaUrun, secim.Adet);
        }

        sepet.AsistanOlusturdu = asistanTarafindan;
        db.SaveChanges();
        return secimler;
    }

    // Bu ay kalan bütçe = aylık bütçe - bu ay verilen siparişler
    public decimal KalanButce(int kullaniciId)
    {
        using var db = new AppDbContext();
        var kullanici = db.Kullanicilar.Find(kullaniciId)
                        ?? throw new IsKuraliException("Kullanıcı bulunamadı.");

        var ayBasi = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        decimal harcanan = db.Siparisler
            .Where(s => s.Sepet!.KullaniciId == kullaniciId && s.OlusturmaTarihi >= ayBasi)
            .Sum(s => (decimal?)s.ToplamTutar) ?? 0m;

        return kullanici.AylikButce - harcanan;
    }

    public void ButceKontrol(int kullaniciId, decimal tutar)
    {
        decimal kalan = KalanButce(kullaniciId);
        if (tutar > kalan)
            throw new ButceAsildiException(kalan, tutar);
    }

    // Her ürünü en pahalı mağazadan alsaydı ne öderdi? Aradaki fark = tasarruf
    public decimal TasarrufHesapla(Sepet sepet)
    {
        var teklifler = new UrunServisi().TumTeklifler();
        decimal enPahaliToplam = 0m;

        foreach (var kalem in sepet.Kalemler)
        {
            int urunId = kalem.MagazaUrun!.UrunId;
            decimal enPahali = teklifler.Where(t => t.UrunId == urunId).Max(t => t.Fiyat);
            enPahaliToplam += enPahali * kalem.Adet;
        }

        return enPahaliToplam - sepet.ToplamTutar;
    }

    // Değişiklik yapılacak sepeti EF Core'un takip ettiği şekilde getirir
    private static Sepet TakipEdilenAktifSepet(AppDbContext db, int kullaniciId)
    {
        var sepet = db.Sepetler
            .Include(s => s.Kalemler)
            .FirstOrDefault(s => s.KullaniciId == kullaniciId && s.Durum == SepetDurumu.Aktif);

        if (sepet == null)
        {
            sepet = new Sepet { KullaniciId = kullaniciId };
            db.Sepetler.Add(sepet);
        }

        return sepet;
    }
}