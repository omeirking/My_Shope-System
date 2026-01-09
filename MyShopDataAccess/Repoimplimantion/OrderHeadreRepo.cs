using MyShope.Models.models;
using MyShope.Models.Repository;


namespace MyShop.DataAccess.Repoimplimantion
{
    public class OrderHeadreRepo : GenericRepository<OrderHeader>, IRepoOrderHeader
    {
        private readonly AppDbContext _appDbContext;
        public OrderHeadreRepo(AppDbContext appDbContext) : base(appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void update(OrderHeader orderHeader)
        {
            _appDbContext.orderHeaders.Update(orderHeader);
        }

        public void updateOrderStatus(int Orderrid, string ?OrderStatus, string ?PaymentStatus)
        {
            var OrderHeaderInDb = _appDbContext.orderHeaders.FirstOrDefault(i=>i.ID == Orderrid);
            if(OrderHeaderInDb is null)
            {
                Console.WriteLine($"the order has this id {Orderrid} not found ");
            }
            OrderHeaderInDb.OrderStatus = OrderStatus;
            OrderHeaderInDb.PaymentDate = DateTime.Now;
            if (OrderHeaderInDb.PaymentStatus is not null)
            {
                OrderHeaderInDb.PaymentStatus = PaymentStatus;
            }
            
        }
    }
}
