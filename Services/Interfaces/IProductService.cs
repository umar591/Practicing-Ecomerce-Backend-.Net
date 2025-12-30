using Ecomerce.DTOs.Product;
using Ecomerce.Models;
using Ecomerce.DTOs.Order;
using Ecomerce.DTOs.Category;



namespace Ecomerce.Services.Interfaces
{
    public interface IProductService
    {
       Task<Product> AddProductAsync(AddProductRequestDto dto);
        Task<List<GetAllProductResponseDto>> GetAllProductsAsync();
        Task<GetCategoryDto> BulkUploadProductsAsync(CategoryBulkUploadDto dto);
        Task<Product> UpdateProductAsync(UpdateProductDto dto);
        Task<Product> UpdateAllProductAsync(UpdateAllProductDto dto);
    }
}