namespace AlisverisAsistani.Entities;

public class Kullanici : BaseEntity
{
    private string _adSoyad = string.Empty;
    private string _email = string.Empty;
    private decimal _aylikButce;

    public string AdSoyad
    {
        get => _adSoyad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ad soyad boş olamaz.");
            _adSoyad = value.Trim();
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");
            _email = value.Trim().ToLower();
        }
    }

    public decimal AylikButce
    {
        get => _aylikButce;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(AylikButce), "Bütçe negatif olamaz.");
            _aylikButce = value;
        }
    }

    public List<KullaniciTercih> Tercihler { get; set; } = new();
    public List<Sepet> Sepetler { get; set; } = new();
    public List<AsistanKaydi> AsistanKayitlari { get; set; } = new();
}