using AlisverisAsistani.Entities;

namespace AlisverisAsistani.Business.Payments;

public class KapidaOdeme : OdemeYontemi
{
    public const decimal HizmetBedeli = 15m;

    public override OdemeTuru Tur => OdemeTuru.KapidaOdeme;
    public override string Aciklama => $"Kapıda ödeme (+{HizmetBedeli:N2} TL hizmet bedeli)";

    public override decimal EkUcret(decimal tutar) => HizmetBedeli;

    public override string OdemeYap(decimal tutar)
        => $"Siparişiniz alındı. Teslimatta {ToplamHesapla(tutar):N2} TL ödeyeceksiniz.";
}