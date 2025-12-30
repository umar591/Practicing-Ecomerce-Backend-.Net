using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecomerce.DTOs.Product
{
    public class UpdateProductDto
    {
        public int ProductId {get;set;}

        public string? ProductName { get; set; } 
        
        public int? ProductPrice { get; set; } 
       
        public int? Quantity {get;set;}
        
        [MaxLength(100, ErrorMessage = "Description Shoult not be greate than 100 Character")]
        public string? ProductDetail { get; set; } = string.Empty;
       
        public int? CategoryId { get; set; }
       
    }
}