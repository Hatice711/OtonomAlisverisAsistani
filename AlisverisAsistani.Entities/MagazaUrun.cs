namespace AlisverisAsistani.Entities;

public class MagazaUrun : BaseEntity
{
    private decimal _fiyat;
    private int _stok;

    public int MagazaId { get; set; }
    public Magaza? Magaza { get; set; }

    public int UrunId { get; set; }
    public Urun? Urun { get; set; }

    public decimal Fiyat
    {
        get => _fiyat;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Fiyat), "Fiyat sıfırdan büyük olmalıdır.");
            _fiyat = value;
        }
    }

    public int Stok
    {
        get => _stok;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Stok), "Stok negatif olamaz.");
            _stok = value;
        }
    }

    public List<FiyatGecmisi> FiyatGecmisleri { get; set; } = new();

    public bool StokYeterliMi(int adet) => Stok >= adet;

    public FiyatGecmisi FiyatGuncelle(decimal yeniFiyat)
    {
        var kayit = new FiyatGecmisi
        {
            MagazaUrunId = Id,
            EskiFiyat = Fiyat,
            YeniFiyat = yeniFiyat
        };

        Fiyat = yeniFiyat;
        FiyatGecmisleri.Add(kayit);
        return kayit;
    }
}