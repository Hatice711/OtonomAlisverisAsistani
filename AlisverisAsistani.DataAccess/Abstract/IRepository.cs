using System.Linq.Expressions;
using AlisverisAsistani.Entities;

namespace AlisverisAsistani.DataAccess.Abstract;

public interface IRepository<T> where T : BaseEntity
{
    List<T> GetirHepsi(Expression<Func<T, bool>>? filtre = null,
                       params Expression<Func<T, object>>[] dahilEt);
    T? GetirIdIle(int id);
    void Ekle(T varlik);
    void Guncelle(T varlik);
    void Sil(int id);
}