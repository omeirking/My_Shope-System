using Microsoft.EntityFrameworkCore;
using MyShope.Models.Repository;

using System.Linq.Expressions;


namespace MyShop.DataAccess.Repoimplimantion
{
    
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly AppDbContext _appDbContext;
        private DbSet<T> _dbset;
        public GenericRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
            _dbset = _appDbContext.Set<T>();
        }


        public  void Create(T entity)
        {
             _dbset.Add(entity);
        }

        public IEnumerable<T> GetAll(Expression<Func<T, bool>> perdicate = null
            , string? includeword = null)
        {
            IQueryable<T> query = _dbset;
            if (perdicate != null)
            {
                query = query.Where(perdicate);
            }
            if (includeword != null)
            {
                foreach (var item in includeword.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(item);
                }
            }
            return  query.ToList();

        }

        public T GetByID(Expression<Func<T, bool>> perdicate =null, string? includeword = null)
        {
            IQueryable<T> query = _dbset;
            if (perdicate != null)
            {
                query = query.Where(perdicate);
            }
            if (includeword != null)
            {
                foreach (var item in includeword.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(item);
                }
            }
            return  query.SingleOrDefault();
        }

        public void Remove(T entity)
        {
            _dbset.Remove(entity);
        }

        public void RemoveRange(IEnumerable<T> entity)
        {
            _dbset.RemoveRange(entity);
        }
    }
}
