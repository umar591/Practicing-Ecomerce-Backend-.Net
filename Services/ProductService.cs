using Ecomerce.Data;
using Ecomerce.DTOs.Product;
using Ecomerce.DTOs.Category;
using Ecomerce.Models;
using Microsoft.EntityFrameworkCore;
using Ecomerce.Services.Interfaces;
using Ecomerce.Exceptions;

namespace Ecomerce.Services
{
    
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Product> AddProductAsync(AddProductRequestDto dto)
        {
            var product = new Product
            {
                ProductName = dto.ProductName,
                ProductPrice = dto.ProductPrice,
                Quantity = dto.Quantity,
                ProductDetail = dto.ProductDetail,
                CategoryId = dto.CategoryId
            };

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<List<GetAllProductResponseDto>> GetAllProductsAsync()
        {
            var products = await _context.Products
                .Select(i => new GetAllProductResponseDto
                {
                    ProductName = i.ProductName,
                    ProductPrice = i.ProductPrice,
                    ProductDetail = i.ProductDetail,
                    Quantity = i.Quantity,
                    CategoryId = i.CategoryId
                }).ToListAsync();

            if (!products.Any())
                throw new NotFoundException("No products found");

            return products;
        }

        public async Task<GetCategoryDto> BulkUploadProductsAsync(CategoryBulkUploadDto dto)
        {
            var productsToAdd = dto.ProductList.Select(p => new Product
            {
                CategoryId = dto.CategoryId,
                ProductName = p.ProductName,
                ProductPrice = p.ProductPrice,
                ProductDetail = p.ProductDetail,
                Quantity = p.Quantity
            }).ToList();

            await _context.Products.AddRangeAsync(productsToAdd);
            await _context.SaveChangesAsync();

            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == dto.CategoryId);

            if (category == null)
                throw new NotFoundException("Category not found");

            return new GetCategoryDto
            {
                CategoryId = category.Id,
                CategoryName = category.CategoryName,
                AllProduct = category.Products
                    .Where(p => dto.ProductList.Any(dp => dp.ProductName == p.ProductName))
                    .Select(p => new GetProductDto
                    {
                        ProductName = p.ProductName,
                        ProductPrice = p.ProductPrice,
                        ProductDetail = p.ProductDetail,
                        Quantity = p.Quantity
                    }).ToList()
            };
        }

        public async Task<Product> UpdateProductAsync(UpdateProductDto dto)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == dto.ProductId);
            if (product == null)
                throw new NotFoundException("Product not found");

            if (!string.IsNullOrEmpty(dto.ProductName))
                product.ProductName = dto.ProductName;

            if (dto.ProductPrice.HasValue)
                product.ProductPrice = dto.ProductPrice.Value;

            if (dto.Quantity.HasValue)
                product.Quantity = dto.Quantity.Value;

            if (!string.IsNullOrEmpty(dto.ProductDetail))
                product.ProductDetail = dto.ProductDetail;

            if (dto.CategoryId.HasValue)
                product.CategoryId = dto.CategoryId.Value;

            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<Product> UpdateAllProductAsync(UpdateAllProductDto dto)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == dto.ProductId);
             if (product == null)
                throw new NotFoundException("Product not found");

                product.ProductName = dto.ProductName;
                product.ProductPrice = dto.ProductPrice;
                product.ProductDetail = dto.ProductDetail; 
                product.Quantity = dto.Quantity;
                product.CategoryId = dto.CategoryId;  

                await _context.SaveChangesAsync();

                return product; 
        }

    }    



}
