namespace AlisverisAsistani.Entities;

public class Siparis : BaseEntity
{
    public int SepetId { get; set; }
    public Sepet? Sepet { get; set; }

    public decimal ToplamTutar { get; set; }
    public OdemeTuru OdemeTuru { get; set; }
}