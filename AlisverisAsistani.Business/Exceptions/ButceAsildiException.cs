namespace AlisverisAsistani.Business.Exceptions;

public class ButceAsildiException : IsKuraliException
{
    public decimal Butce { get; }
    public decimal Tutar { get; }
    public decimal AsimMiktari => Tutar - Butce;

    public ButceAsildiException(decimal butce, decimal tutar)
        : base($"Bütçe aşıldı! Bütçeniz {butce:N2} TL, sepet tutarı {tutar:N2} TL ({tutar - butce:N2} TL fazla).")
    {
        Butce = butce;
        Tutar = tutar;
    }
}