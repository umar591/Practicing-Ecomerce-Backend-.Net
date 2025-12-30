using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecomerce.DTOs.Order
{
    public class ApprovedOrderDto
    {
        [Required]
        public int OrderId { get; set; }         
               
    }
}