using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.Entities;

namespace AlisverisAsistani.Business.Payments;

public class KrediKartiOdeme : OdemeYontemi
{
    private readonly string _sonDortHane;

    public KrediKartiOdeme(string kartNumarasi)
    {
        var rakamlar = new string(kartNumarasi.Where(char.IsDigit).ToArray());
        if (rakamlar.Length != 16)
            throw new IsKuraliException("Kart numarası 16 haneli olmalıdır.");

        // Güvenlik: kart numarasının tamamını saklamıyoruz, sadece son 4 hane
        _sonDortHane = rakamlar[^4..];
    }

    public override OdemeTuru Tur => OdemeTuru.KrediKarti;
    public override string Aciklama => $"Kredi kartı (**** {_sonDortHane})";

    public override string OdemeYap(decimal tutar)
        => $"{ToplamHesapla(tutar):N2} TL, **** {_sonDortHane} numaralı karttan çekildi. (Simülasyon)";
}