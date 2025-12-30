using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Ecomerce.DTOs.Order;
using Ecomerce.Enums;


namespace Ecomerce.DTOs.Order
{
    public class CreateOrderRequestDto
    {   
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        [Required]
        public string PaymentStatus { get; set; } = string.Empty;
        [Required]
        public string PaymentType { get; set; } = string.Empty;
        
        public List<CreateOrderDto> ProductList {get;set;} = new List<CreateOrderDto>();

    }
}