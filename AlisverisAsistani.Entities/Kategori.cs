namespace AlisverisAsistani.Entities;

public class Kategori : BaseEntity
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Kategori adı boş olamaz.");
            _ad = value.Trim();
        }
    }

    public string? Aciklama { get; set; }

    public List<Urun> Urunler { get; set; } = new();
}