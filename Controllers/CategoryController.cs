// using Ecomerce.Data;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.AspNetCore.Mvc;
// using Ecomerce.DTOs.Category;
// using Ecomerce.DTOs.Product;
// using Ecomerce.Enums;
// using Microsoft.AspNetCore.Authorization;
// using Ecomerce.Models;


// namespace Ecomerce.CategoryController
// {
//     [ApiController]
//     [Route("api/[controller]")]
//     public class CategoryController : ControllerBase
//     {
//         private readonly AppDbContext _context;

//         public CategoryController(AppDbContext context)
//         {
//             _context = context;
//         }

//         [Authorize(Roles = nameof(UserRoleEnum.SuperAdmin))]
//         [HttpPost("add-category")]
//         public async  Task<IActionResult> AddProduct ([FromBody] AddCategoryRequestDto dto )
//         {
//             if (!ModelState.IsValid)
//                 return BadRequest($"This is Bad Request \n {ModelState}");    

//             if(dto == null)
//             {
//                 return BadRequest("Your Body Is Null");
//             }

//             var category = new Category {
//                 CategoryName = dto.CategoryName
                
//             };

//             await _context.Categories.AddAsync(category);
//             await _context.SaveChangesAsync();

//             return Ok(category);    

//         }


//          [HttpGet("get-all-Category")]
//         public async Task<IActionResult> GetAllProduct ()
//         {
//             var categoryCheck = await _context.Categories.ToListAsync();
//             if(categoryCheck.Count <= 0 || categoryCheck == null)
//             {
//                 return BadRequest("No Product Found");
//             }

//             var category = await _context.Categories
//                                 .Select(i => new GetAllCategoryResponseDto {
//                                     CategoryName = i.CategoryName,
                                    
//                                 }).ToListAsync();


//             return Ok(category);
//         }

//          [HttpGet("get-all-CategoryProduct")]
//         public async Task<IActionResult> GetAllCategoryProduct ()
//         {
           
//             var category = await _context.Categories
//                                 .Include(c => c.Products)
//                                 .ToListAsync();
                                    
//             var result = category.Select(c => new GetCategoryDto {
//                                         CategoryId = c.Id,
//                                         CategoryName = c.CategoryName,
//                                         AllProduct = c.Products.Select(p => new GetProductDto {
//                                             ProductName = p.ProductName,
//                                             ProductPrice = p.ProductPrice,
//                                             ProductDetail = p.ProductDetail,
//                                             Quantity = p.Quantity
//                                         }).ToList()
//                 }).ToList();                  


//             return Ok(result);
//         }
//     }
// }


using Ecomerce.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Ecomerce.DTOs.Category;
using Ecomerce.DTOs.Product;
using Ecomerce.Enums;
using Microsoft.AspNetCore.Authorization;
using Ecomerce.Models;
using Ecomerce.Exceptions;
using Ecomerce.Services;
using Ecomerce.Services.Interfaces;
using Ecomerce.Helper;

namespace Ecomerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoryController(ICategoryService service)
        {
            _service = service;
        }

        [Authorize(Roles = nameof(UserRoleEnum.SuperAdmin))]
        [HttpPost("add-category")]
        public async Task<Category> AddCategory([FromBody] AddCategoryRequestDto dto)
        {
            if (dto == null)
                throw new ValidationException("Body is null");

             if (string.IsNullOrWhiteSpace(dto.CategoryName))
                  throw new ValidationException("CategoryName is required");

            return await _service.AddCategoryAsync(dto);
        }




        [HttpGet("get-all-category")]
        public async Task<List<GetAllCategoryResponseDto>> GetAllCategories()
        {
            return await _service.GetAllCategoriesAsync();
        }

        [HttpGet("get-all-category-product")]
        public async Task<List<GetCategoryDto>> GetAllCategoryWithProducts()
        {
            return await _service.GetAllCategoryWithProductsAsync();
        }
    }
}
