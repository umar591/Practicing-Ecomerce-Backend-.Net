using Ecomerce.DTOs.Product;
using Ecomerce.Models;
using Ecomerce.DTOs.Order;
using Ecomerce.DTOs.Category;



namespace Ecomerce.Services.Interfaces
{
    public interface ICategoryService
    {
       Task<Category> AddCategoryAsync(AddCategoryRequestDto dto);
        Task<List<GetAllCategoryResponseDto>> GetAllCategoriesAsync();
        Task<List<GetCategoryDto>> GetAllCategoryWithProductsAsync();
    }
}