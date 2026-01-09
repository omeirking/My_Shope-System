using MyShope.Models.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyShope.Models.ModelVM
{
    public class OrderHandD
    {
        public OrderHeader OrderHeader { get; set; }
        public IEnumerable<OrderDetails> orderDetails { get; set; }
    }
}
