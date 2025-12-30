using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Ecomerce.Models;
using Ecomerce.DTOs.Product;

namespace Ecomerce.DTOs.Category
{
    public class GetCategoryDto
    {
        [Required]
        public int CategoryId {get;set;}
        public string CategoryName { get; set; } = string.Empty;
         public List<GetProductDto> AllProduct {get;set;} = new List<GetProductDto>();
    }
}