using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecomerce.DTOs.Product
{
    public class UpdateAllProductDto
    {
        [Required]
        public int ProductId {get;set;}

        [Required]
        public string ProductName { get; set; } 
        
        [Required]
        public int ProductPrice { get; set; } 
       
       [Required]
        public int Quantity {get;set;}
        
        [Required]
        [MaxLength(100, ErrorMessage = "Description Shoult not be greate than 100 Character")]
        public string ProductDetail { get; set; } = string.Empty;
       
       [Required]
        public int CategoryId { get; set; }
       
    }
}