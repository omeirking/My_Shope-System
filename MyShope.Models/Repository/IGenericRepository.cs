
using System.Linq.Expressions;

namespace MyShope.Models.Repository
{
    public interface IGenericRepository<T> where T : class
    {
         IEnumerable <T> GetAll(Expression<Func<T,bool>> ?perdicate = null,string ?includeword = null);
        T GetByID(Expression<Func<T, bool>>? perdicate = null, string? includeword = null);

        void Create(T entity);

        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entity);



    }
}
