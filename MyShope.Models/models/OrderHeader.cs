using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyShope.Models.models
{
    public class OrderHeader
    {
        public int ID { get; set; }

        public string AppliCationUSerID { get; set; }

        public ApplicationUser ApplicationUser { get; set; }

        public DateTime OrderDate = DateTime.UtcNow;

        public DateTime ShippingDate = DateTime.UtcNow;
        public decimal TotalPrice { get; set; }


        public string? OrderStatus { get; set; } // on or off 
        public string? PaymentStatus { get; set; } // paid or not 
        public string? TrackingNumber { get; set; } // where the order 
        public string  Carrier { get; set; } // who arrived the order 

        public DateTime PaymentDate { get; set; }

    

        //user
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
       

    }
}
