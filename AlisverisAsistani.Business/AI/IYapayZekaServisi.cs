namespace AlisverisAsistani.Business.AI;

public interface IYapayZekaServisi
{
    string Ad { get; }

    Task<string> SorAsync(string sistemMesaji, string kullaniciMesaji, CancellationToken iptal = default);
}