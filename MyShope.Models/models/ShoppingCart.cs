
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;


namespace MyShope.Models.models
{
    public class ShoppingCart
    {
        public int ID { get; set; }
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
       
        public Produtc Product { get; set; }
        [Range(1,100,ErrorMessageResourceName ="Enter betwen 1 to 100") ]
        public int Count { get; set; }
        public string ApplicationUserID { get; set; }
        [ForeignKey("ApplicationUserID")]
      
        public ApplicationUser ApplicationUser { get; set; } 
    }
}
