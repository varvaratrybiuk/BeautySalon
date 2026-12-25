namespace BeautySalonDB.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);
        void Add(T entity);
        void AddRange(IEnumerable<T> entities);

        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
