namespace AlisverisAsistani.Business.Exceptions;

public class StokYetersizException : IsKuraliException
{
    public string UrunAdi { get; }
    public int IstenenAdet { get; }
    public int MevcutStok { get; }

    public StokYetersizException(string urunAdi, int istenenAdet, int mevcutStok)
        : base($"'{urunAdi}' için yeterli stok yok. İstenen: {istenenAdet}, mevcut: {mevcutStok}.")
    {
        UrunAdi = urunAdi;
        IstenenAdet = istenenAdet;
        MevcutStok = mevcutStok;
    }
}