
using Microsoft.EntityFrameworkCore;
using WebApiWithCrudOperation.Data;

namespace WebApiWithCrudOperation.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly DbSet<T> _dbSet;
        private readonly MyDbContext _mydbcontext;
        public Repository(MyDbContext myDbContext) // FIXED
        {
            _dbSet=myDbContext.Set<T>();
            _mydbcontext = myDbContext;
        }
      
        public async Task<T> AddAsync(T Entity)
        {
            await _dbSet.AddAsync(Entity);
            await _mydbcontext.SaveChangesAsync();
            return Entity;
        }

        public async Task DeletAsync(T Entity)
        {
            _dbSet.Remove(Entity);
            await _mydbcontext.SaveChangesAsync();  
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
           return await _dbSet.FindAsync(id);
        }

        public async Task UpdateAsync(T Entity)
        {
           _dbSet.Update(Entity);
            _mydbcontext.Entry(Entity).State = EntityState.Modified;
                await _mydbcontext.SaveChangesAsync();

        }
    }
}
