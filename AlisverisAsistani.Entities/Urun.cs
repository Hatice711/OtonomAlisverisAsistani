namespace AlisverisAsistani.Entities;

public class Urun : BaseEntity
{
    private string _ad = string.Empty;
    private double _puan;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ürün adı boş olamaz.");
            _ad = value.Trim();
        }
    }

    public string? Marka { get; set; }

    public double Puan
    {
        get => _puan;
        set
        {
            if (value < 0 || value > 5)
                throw new ArgumentOutOfRangeException(nameof(Puan), "Puan 0 ile 5 arasında olmalıdır.");
            _puan = value;
        }
    }

    public int KategoriId { get; set; }
    public Kategori? Kategori { get; set; }

    public List<MagazaUrun> MagazaUrunleri { get; set; } = new();
}