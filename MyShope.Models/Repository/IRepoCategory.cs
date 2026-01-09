using MyShope.Models.models;


namespace MyShope.Models.Repository
{
    public  interface IRepoCategory:IGenericRepository<Category>
    {
        void update(Category category);
    }
}
