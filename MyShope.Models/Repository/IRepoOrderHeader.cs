using MyShope.Models.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyShope.Models.Repository
{
    public  interface IRepoOrderHeader:IGenericRepository<OrderHeader>
    {
        public void update(OrderHeader orderHeader);

        public void updateOrderStatus(int Ordesrid, string ?OrderStatus, string ?PaymentStatus );
    }
}
