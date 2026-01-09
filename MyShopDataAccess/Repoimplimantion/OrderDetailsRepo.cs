using MyShope.Models.models;
using MyShope.Models.Repository;


namespace MyShop.DataAccess.Repoimplimantion
{
    public class OrderDetailsRepo : GenericRepository<OrderDetails>, IRepoOrderDetails
    {
        private readonly AppDbContext _appDbContext;
        public OrderDetailsRepo(AppDbContext appDbContext) : base(appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void update(OrderDetails orderDetails)
        {
            _appDbContext.orderDetails.Update(orderDetails);
        }
    }
}
