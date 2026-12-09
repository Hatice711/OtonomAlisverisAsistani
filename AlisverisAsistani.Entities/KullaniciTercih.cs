namespace AlisverisAsistani.Entities;

public class KullaniciTercih : BaseEntity
{
    private string _deger = string.Empty;

    public int KullaniciId { get; set; }
    public Kullanici? Kullanici { get; set; }

    public TercihTuru Tur { get; set; }

    public string Deger
    {
        get => _deger;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Tercih değeri boş olamaz.");
            _deger = value.Trim();
        }
    }
}