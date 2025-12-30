using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecomerce.DTOs.Order
{
    public class CreateOrderDto
    {
        [Required]
        public int ProductId { get; set; } 
        [Required]
        public int Quantity {get;set;}
               
    }
}