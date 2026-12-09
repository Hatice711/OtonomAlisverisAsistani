namespace AlisverisAsistani.Entities;

public class Magaza : BaseEntity
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Mağaza adı boş olamaz.");
            _ad = value.Trim();
        }
    }

    public string? Adres { get; set; }

    public List<MagazaUrun> MagazaUrunleri { get; set; } = new();
}