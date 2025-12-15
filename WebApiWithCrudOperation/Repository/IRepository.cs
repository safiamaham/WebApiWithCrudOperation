namespace WebApiWithCrudOperation.Repository
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<T> AddAsync(T Entity);
        Task UpdateAsync(T Entity);
        Task DeletAsync(T Entity);


    }
}
