
using MyShope.Models.models;
using MyShope.Models.Repository;


namespace MyShop.DataAccess.Repoimplimantion
{
    public class ShopingCartRepo:GenericRepository<ShoppingCart>,IRepoShopingcart
    {
        private readonly AppDbContext _appDbContext;
     

        public ShopingCartRepo(AppDbContext appDbContext) : base(appDbContext)
        {
            _appDbContext = appDbContext;
           
        }

        public int DecreseCount(ShoppingCart shopingcart, int Count)
        {
            
            if(shopingcart is null)
            {
                Console.WriteLine($"the cart has this id not correct {shopingcart.ID}");
                return shopingcart.ID;
            }
            else
            {
                shopingcart.Count+=Count;
                
                return shopingcart.ID;
            }
        }

        public int increaseCount(ShoppingCart shopingcart, int Count)
        {
            if (shopingcart is null)
            {
                Console.WriteLine($"the cart has this id not correct {shopingcart.ID}");
                return shopingcart.ID;
            }
            else
            {
                shopingcart.Count -= Count;
               
                return shopingcart.ID;
            }
        }
    }
}
