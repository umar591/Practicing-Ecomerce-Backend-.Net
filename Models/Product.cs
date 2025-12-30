using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecomerce.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string ProductName { get; set; } = string.Empty;
        [Required]
        public int ProductPrice { get; set; } 
        [Required]
        [MaxLength(100, ErrorMessage = "Description Shoult not be greate than 100 Character")]
        public string ProductDetail { get; set; } = string.Empty;
        [Required]
        public int Quantity {get;set;}

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();


    }
}