using MyShope.Models.models;

namespace MyShope.Models.ModelVM
{
    public class ShopingCartVM
    {
        public IEnumerable<ShoppingCart> shopingCarts { get; set; }
        public OrderHeader OrderHeader = new OrderHeader();
        public decimal TotalCarts { get; set; }
    }
}
