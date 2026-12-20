using System.Linq;

namespace QLTV.DataAccess.Repositories
{
    /// <summary>Thao tac co ban voi mot bang: truy van, tim theo khoa, them, sua, xoa.</summary>
    public interface IRepository<T> where T : class
    {
        IQueryable<T> Query();
        T Find(params object[] keys);
        void Add(T entity);
        void Update(T entity);
        void Remove(T entity);
    }
}
