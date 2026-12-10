using AlisverisAsistani.Business.Exceptions;
using AlisverisAsistani.DataAccess.Abstract;
using AlisverisAsistani.DataAccess.Concrete;
using AlisverisAsistani.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlisverisAsistani.Business.Services;

public abstract class BaseServis<T> where T : BaseEntity
{
    protected readonly IRepository<T> Repo;

    protected BaseServis(IRepository<T>? repo = null)
    {
        Repo = repo ?? new Repository<T>();
    }

    public virtual List<T> Listele() => Repo.GetirHepsi(x => x.Aktif);

    public T? Getir(int id) => Repo.GetirIdIle(id);

    public void Ekle(T varlik)
    {
        Dogrula(varlik);
        Repo.Ekle(varlik);
    }

    public void Guncelle(T varlik)
    {
        Dogrula(varlik);
        Repo.Guncelle(varlik);
    }

    public void Sil(int id)
    {
        try
        {
            Repo.Sil(id);
        }
        catch (DbUpdateException)
        {
            // Veritabanı silmeye izin vermediyse (Restrict kuralı) anlaşılır mesaj ver
            throw new IsKuraliException(SilmeEngeliMesaji);
        }
    }

    // Alt sınıflar kendi kurallarını buraya yazar
    protected virtual void Dogrula(T varlik) { }

    // Her alt sınıf silinemediğinde ne söyleneceğini kendisi belirler
    protected abstract string SilmeEngeliMesaji { get; }
}