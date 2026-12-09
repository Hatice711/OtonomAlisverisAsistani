namespace AlisverisAsistani.Entities;

public class AsistanKaydi : BaseEntity
{
    public int KullaniciId { get; set; }
    public Kullanici? Kullanici { get; set; }

    public string Istek { get; set; } = string.Empty;
    public string Cevap { get; set; } = string.Empty;
}