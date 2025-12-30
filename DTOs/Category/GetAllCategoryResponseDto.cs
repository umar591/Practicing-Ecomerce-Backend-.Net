using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Ecomerce.Models;

namespace Ecomerce.DTOs.Category
{
    public class GetAllCategoryResponseDto
    {
        [Required]
        public string CategoryName { get; set; } = string.Empty;
    }
}