namespace AlisverisAsistani.Entities;

public class SepetKalemi : BaseEntity
{
    private int _adet;

    public int SepetId { get; set; }
    public Sepet? Sepet { get; set; }

    public int MagazaUrunId { get; set; }
    public MagazaUrun? MagazaUrun { get; set; }

    public int Adet
    {
        get => _adet;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Adet), "Adet en az 1 olmalıdır.");
            _adet = value;
        }
    }

    public decimal BirimFiyat { get; set; }

    public decimal AraToplam => Adet * BirimFiyat;
}