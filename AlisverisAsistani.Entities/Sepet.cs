namespace AlisverisAsistani.Entities;

public class Sepet : BaseEntity
{
    public int KullaniciId { get; set; }
    public Kullanici? Kullanici { get; set; }

    public SepetDurumu Durum { get; set; } = SepetDurumu.Aktif;
    public bool AsistanOlusturdu { get; set; }

    public List<SepetKalemi> Kalemler { get; set; } = new();
    public Siparis? Siparis { get; set; }

    public decimal ToplamTutar => Kalemler.Sum(k => k.AraToplam);

    public void UrunEkle(MagazaUrun magazaUrun, int adet)
    {
        if (Durum != SepetDurumu.Aktif)
            throw new InvalidOperationException("Sipariş verilmiş bir sepete ürün eklenemez.");

        if (adet <= 0)
            throw new ArgumentOutOfRangeException(nameof(adet), "Adet en az 1 olmalıdır.");

        var mevcutKalem = Kalemler.FirstOrDefault(k => k.MagazaUrunId == magazaUrun.Id);
        int toplamAdet = (mevcutKalem?.Adet ?? 0) + adet;

        if (!magazaUrun.StokYeterliMi(toplamAdet))
            throw new InvalidOperationException("Mağazada yeterli stok yok.");

        if (mevcutKalem != null)
        {
            mevcutKalem.Adet = toplamAdet;
        }
        else
        {
            Kalemler.Add(new SepetKalemi
            {
                MagazaUrunId = magazaUrun.Id,
                MagazaUrun = magazaUrun,
                Adet = adet,
                BirimFiyat = magazaUrun.Fiyat
            });
        }
    }

    public void UrunCikar(int magazaUrunId)
    {
        if (Durum != SepetDurumu.Aktif)
            throw new InvalidOperationException("Sipariş verilmiş bir sepetten ürün çıkarılamaz.");

        var kalem = Kalemler.FirstOrDefault(k => k.MagazaUrunId == magazaUrunId);
        if (kalem != null)
            Kalemler.Remove(kalem);
    }
}