using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace QLTV.DataAccess.Repositories
{
    /// <summary>Repository dung Entity Framework Core.</summary>
    public class EfRepository<T> : IRepository<T> where T : class
    {
        private readonly DbSet<T> set;

        public EfRepository(QLTVDBContext context)
        {
            set = context.Set<T>();
        }

        public IQueryable<T> Query() { return set; }
        public T Find(params object[] keys) { return set.Find(keys); }
        public void Add(T entity) { set.Add(entity); }
        public void Update(T entity) { set.Update(entity); }
        public void Remove(T entity) { set.Remove(entity); }
    }
}
