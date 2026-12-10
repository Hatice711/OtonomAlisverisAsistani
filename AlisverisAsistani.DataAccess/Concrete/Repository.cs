using System.Linq.Expressions;
using AlisverisAsistani.DataAccess.Abstract;
using AlisverisAsistani.DataAccess.Context;
using AlisverisAsistani.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlisverisAsistani.DataAccess.Concrete;

public class Repository<T> : IRepository<T> where T : BaseEntity
{
    public List<T> GetirHepsi(Expression<Func<T, bool>>? filtre = null,
                              params Expression<Func<T, object>>[] dahilEt)
    {
        using var db = new AppDbContext();
        IQueryable<T> sorgu = db.Set<T>().AsNoTracking();

        foreach (var iliski in dahilEt)
            sorgu = sorgu.Include(iliski);

        if (filtre != null)
            sorgu = sorgu.Where(filtre);

        return sorgu.ToList();
    }

    public T? GetirIdIle(int id)
    {
        using var db = new AppDbContext();
        return db.Set<T>().Find(id);
    }

    public void Ekle(T varlik)
    {
        using var db = new AppDbContext();
        db.Set<T>().Add(varlik);
        db.SaveChanges();
    }

    public void Guncelle(T varlik)
    {
        using var db = new AppDbContext();
        db.Set<T>().Update(varlik);
        db.SaveChanges();
    }

    public void Sil(int id)
    {
        using var db = new AppDbContext();
        var varlik = db.Set<T>().Find(id)
            ?? throw new KeyNotFoundException($"{typeof(T).Name} bulunamadı (Id: {id}).");

        db.Set<T>().Remove(varlik);
        db.SaveChanges();
    }
}