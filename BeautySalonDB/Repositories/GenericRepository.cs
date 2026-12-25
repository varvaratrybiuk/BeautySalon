using BeautySalonDB.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BeautySalonDB.Repositories
{
    public class GenericRepository<T>(ApplicationConfig dbContext) : IRepository<T> where T : class
    {
        protected readonly ApplicationConfig dbContext  = dbContext;

        public virtual void Add(T entity)
        {
            dbContext.Set<T>().Add(entity);
        }
    
       
        public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<T>().AsNoTracking().ToListAsync(ct);
        }
      

        public virtual void AddRange(IEnumerable<T> entities)
        {
            dbContext.Set<T>().AddRange(entities);
        }

        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
           await dbContext.SaveChangesAsync(ct);
        }

       
    }
}
