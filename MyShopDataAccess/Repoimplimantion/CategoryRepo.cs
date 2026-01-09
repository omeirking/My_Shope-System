using MyShope.Models.models;
using MyShope.Models.Repository;


namespace MyShop.DataAccess.Repoimplimantion
{
    public class CategoryRepo : GenericRepository<Category>, IRepoCategory
    {
        private readonly AppDbContext _appDbContext;
        public CategoryRepo(AppDbContext appDbContext) : base(appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void update(Category category)
        {
            var CategoryInDb = _appDbContext.categories.FirstOrDefault(t => t.Id == category.Id);
            if(CategoryInDb != null)
            {
                CategoryInDb.Name = category.Name;
                CategoryInDb.Description = category.Description;
                CategoryInDb.CreatedTime = DateTime.UtcNow;
              
            }
        }
    }
}
