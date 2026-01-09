using System.ComponentModel.DataAnnotations;

namespace MyShope.Models.models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Description { get; set; }

        public DateTime CreatedTime = DateTime.UtcNow;
    }
}
