using AlisverisAsistani.Entities;

namespace AlisverisAsistani.Business.Payments;

public abstract class OdemeYontemi
{
    public abstract OdemeTuru Tur { get; }
    public abstract string Aciklama { get; }

    // Varsayılan olarak ek ücret yok, alt sınıflar isterse değiştirir
    public virtual decimal EkUcret(decimal tutar) => 0m;

    public decimal ToplamHesapla(decimal tutar) => tutar + EkUcret(tutar);

    public abstract string OdemeYap(decimal tutar);
}