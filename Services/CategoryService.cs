using Ecomerce.Data;
using Ecomerce.DTOs.Category;
using Ecomerce.Exceptions;
using Ecomerce.DTOs.Product;
using Ecomerce.Models;
using Microsoft.EntityFrameworkCore;
using Ecomerce.Services.Interfaces;

namespace Ecomerce.Services
{
   
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Category> AddCategoryAsync(AddCategoryRequestDto dto)
        {
            var category = new Category
            {
                CategoryName = dto.CategoryName
            };

            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();

            return category;
        }

        public async Task<List<GetAllCategoryResponseDto>> GetAllCategoriesAsync()
        {
            var categories = await _context.Categories
                .Select(c => new GetAllCategoryResponseDto
                {
                    CategoryName = c.CategoryName
                }).ToListAsync();

            if (!categories.Any())
                throw new NotFoundException("No categories found");

            return categories;
        }

        public async Task<List<GetCategoryDto>> GetAllCategoryWithProductsAsync()
        {
            var categories = await _context.Categories
                .Include(c => c.Products)
                .ToListAsync();

            if (!categories.Any())
                throw new NotFoundException("No categories found");

            return categories.Select(c => new GetCategoryDto
            {
                CategoryId = c.Id,
                CategoryName = c.CategoryName,
                AllProduct = c.Products.Select(p => new GetProductDto
                {
                    ProductName = p.ProductName,
                    ProductPrice = p.ProductPrice,
                    ProductDetail = p.ProductDetail,
                    Quantity = p.Quantity
                }).ToList()
            }).ToList();
        }
    }
}
