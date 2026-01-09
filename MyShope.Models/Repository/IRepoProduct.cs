using MyShope.Models.models;


namespace MyShope.Models.Repository
{
    public interface IRepoProduct:IGenericRepository<Produtc>
    {
        void Update(Produtc product);
    }
}
