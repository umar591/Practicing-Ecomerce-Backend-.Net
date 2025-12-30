using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Ecomerce.DTOs.Product;
using Ecomerce.Enums;


namespace Ecomerce.DTOs.Order
{
    public class CreateOrderResponseDto
    {   
        [Required]
        public int OrderId {get;set;}
        [Required]
        public int UserId {get;set;}
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        [Required]
        public string OrderStatus { get; set; } = string.Empty;
        [Required]
        public string PaymentStatus { get; set; } = string.Empty;
        [Required]
        public string PaymentType { get; set; } = string.Empty;

        public List<ProductOrderResponseDto> ProductList {get;set;} = new List<ProductOrderResponseDto>();

    }
}