
using Ecomerce.DTOs.Product;
using Ecomerce.DTOs.Category;
using Ecomerce.Enums;
using Ecomerce.Exceptions;
using System.Text.Json;
using Ecomerce.Models;
using Ecomerce.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ecomerce.Services.Interfaces;
using Ecomerce.Exceptions;

namespace Ecomerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [Authorize(Roles = nameof(UserRoleEnum.SuperAdmin))]
        [HttpPost("add-product")]
        public async Task<Product> AddProduct([FromBody] AddProductRequestDto dto)
        {
            if (dto == null)
                throw new ValidationException("Body is null");

            if (!ModelState.IsValid)
             {
               throw new ValidationException("Complete Body is Required");
             }

            return await _service.AddProductAsync(dto);
        }

        [HttpGet("get-all-product")]
        public async Task<List<GetAllProductResponseDto>> GetAllProduct()
        {
            return await _service.GetAllProductsAsync();
        }

        [Authorize(Roles = nameof(UserRoleEnum.SuperAdmin))]
        [HttpPost("bulkUpload-productcategory")]
        public async Task<GetCategoryDto> BulkUpload([FromBody] CategoryBulkUploadDto dto)
        {
            if (dto == null)
                throw new ValidationException("Body is null");

            if (!ModelState.IsValid)
                throw new ValidationException("Invalid model");

            return await _service.BulkUploadProductsAsync(dto);
        }

        [Authorize(Roles = nameof(UserRoleEnum.SuperAdmin))]
        [HttpPut("update-product")]
        public async Task<Product> UpdateProduct([FromBody] UpdateProductDto dto)
        {
            
            if (dto == null)
                throw new ValidationException("Body is null");

            if (!ModelState.IsValid)
                throw new ValidationException("Validation failed. Please provide valid data");

            return await _service.UpdateProductAsync(dto);
        }

        [Authorize(Roles = nameof(UserRoleEnum.SuperAdmin))]
        [HttpPost("update-products")]
        public async Task<Product> UpdateAllProduct([FromBody] UpdateAllProductDto dto)
        {
            
            if (!ModelState.IsValid)
            {
                throw new ValidationException("Invalid data provided");
            }
            return await _service.UpdateAllProductAsync(dto);
        }
    }
}
