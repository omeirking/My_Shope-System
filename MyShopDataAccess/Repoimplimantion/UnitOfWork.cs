
using MyShope.Models.models;
using MyShope.Models.Repository;


namespace MyShop.DataAccess.Repoimplimantion
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _appDbContext;
        public UnitOfWork(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
            Category = new CategoryRepo(appDbContext);
            Product = new ProductRepo(appDbContext);
            Shopingcart = new ShopingCartRepo(appDbContext);
            OrderHeader = new OrderHeadreRepo(appDbContext);
            OrderDetails = new OrderDetailsRepo(appDbContext);
            ApplicationUSer = new ApplicationUserRepo(appDbContext);
        }
        public IRepoCategory Category { get; private set; }

        public IRepoProduct Product  { get; private set; }

        public IRepoShopingcart Shopingcart { get; private set; }

        public IRepoOrderDetails OrderDetails { get; private set; }

        public IRepoOrderHeader OrderHeader { get; private set; }
        public IRepoApplicationUSer ApplicationUSer { get; private set; }

        public int Compleate()
        {
           return  _appDbContext.SaveChanges();
        }

        public void Dispose()
        {
            _appDbContext.Dispose();
        }
    }
}
