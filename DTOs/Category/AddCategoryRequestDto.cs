using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecomerce.DTOs.Category
{
    public class AddCategoryRequestDto
    {
        [Required]
        public string CategoryName { get; set; } = string.Empty;
    }
}