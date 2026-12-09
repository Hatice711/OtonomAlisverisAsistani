namespace AlisverisAsistani.Entities;

public class FiyatGecmisi : BaseEntity
{
    public int MagazaUrunId { get; set; }
    public MagazaUrun? MagazaUrun { get; set; }

    public decimal EskiFiyat { get; set; }
    public decimal YeniFiyat { get; set; }
}