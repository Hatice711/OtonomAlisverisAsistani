using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.DataAccess.Abstract;
using AlisverisAsistani.DataAccess.Concrete;
using AlisverisAsistani.Entities;

namespace AlisverisAsistani.Business.Services;

public class UrunServisi : BaseServis<Urun>
{
    private readonly IRepository<MagazaUrun> _magazaUrunRepo = new Repository<MagazaUrun>();
    private readonly IRepository<FiyatGecmisi> _fiyatGecmisiRepo = new Repository<FiyatGecmisi>();

    public override List<Urun> Listele()
        => Repo.GetirHepsi(u => u.Aktif, u => u.Kategori!)
               .OrderBy(u => u.Kategori!.Ad)
               .ThenBy(u => u.Ad)
               .ToList();

    protected override void Dogrula(Urun urun)
    {
        if (urun.KategoriId <= 0)
            throw new IsKuraliException("Lütfen ürün için bir kategori seçin.");
    }

    protected override string SilmeEngeliMesaji
        => "Bu ürün mağazalarda satışta olduğu için silinemez. Önce mağaza fiyatlarını kaldırın.";

    // Mağazalarda satışta olan ürün tamamen silinemez; onun yerine pasife alınır
    public void SatistanKaldir(int urunId)
    {
        var urun = Repo.GetirIdIle(urunId) ?? throw new IsKuraliException("Ürün bulunamadı.");
        urun.Aktif = false;
        Repo.Guncelle(urun);
    }

    // ---- Mağaza fiyatları ----

    // Bir ürünün tüm mağazalardaki fiyatları (ucuzdan pahalıya)
    public List<MagazaUrun> FiyatlariGetir(int urunId)
        => _magazaUrunRepo.GetirHepsi(m => m.UrunId == urunId && m.Aktif, m => m.Magaza!)
                          .OrderBy(m => m.Fiyat)
                          .ToList();

    // Asistanın ve stratejilerin kullanacağı tüm teklifler
    public List<MagazaUrun> TumTeklifler()
        => _magazaUrunRepo.GetirHepsi(m => m.Aktif, m => m.Magaza!, m => m.Urun!);

    public void MagazayaEkle(int urunId, int magazaId, decimal fiyat, int stok)
    {
        bool zatenVar = _magazaUrunRepo.GetirHepsi(m => m.UrunId == urunId && m.MagazaId == magazaId).Any();
        if (zatenVar)
            throw new IsKuraliException("Bu ürün bu mağazada zaten satışta. Fiyatını güncelleyebilirsiniz.");

        _magazaUrunRepo.Ekle(new MagazaUrun
        {
            UrunId = urunId,
            MagazaId = magazaId,
            Fiyat = fiyat,
            Stok = stok
        });
    }

    public void FiyatGuncelle(int magazaUrunId, decimal yeniFiyat)
    {
        var magazaUrun = _magazaUrunRepo.GetirIdIle(magazaUrunId)
            ?? throw new IsKuraliException("Fiyat kaydı bulunamadı.");

        if (magazaUrun.Fiyat == yeniFiyat)
            return;

        magazaUrun.FiyatGuncelle(yeniFiyat);   // eski fiyatı otomatik olarak geçmişe yazar
        _magazaUrunRepo.Guncelle(magazaUrun);
    }

    public List<FiyatGecmisi> FiyatGecmisiniGetir(int magazaUrunId)
        => _fiyatGecmisiRepo.GetirHepsi(f => f.MagazaUrunId == magazaUrunId)
                            .OrderBy(f => f.OlusturmaTarihi)
                            .ToList();
}