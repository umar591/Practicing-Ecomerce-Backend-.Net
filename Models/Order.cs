using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecomerce.Models
{
    [Table("Order")]
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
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

        public ICollection<OrderItem>? OrderItems { get; set; }


    }
}