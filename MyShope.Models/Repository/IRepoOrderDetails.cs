using MyShope.Models.models;



namespace MyShope.Models.Repository
{
    public interface IRepoOrderDetails :IGenericRepository<OrderDetails>
    {
        public void update(OrderDetails orderDetails);
    }
}
