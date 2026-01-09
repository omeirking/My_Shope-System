

namespace MyShope.Models.models
{
    public class OrderDetails
    {
        public int ID { get; set; }
        public int OrderID { get; set; }
        public OrderHeader HeaderOrder { get; set; }

        public int ProductId { get; set; }
     

        public Produtc Product { get; set; }

        public int Count { get; set; }
        public decimal Price { get; set; }

    }
}
