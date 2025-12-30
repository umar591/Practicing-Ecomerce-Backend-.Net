using Ecomerce.DTOs.Product;

namespace Ecomerce.DTOs.Category
{
    public class CategoryBulkUploadDto{
        public int CategoryId {get;set;}        
        public List<ProductBulkUploadDto> ProductList {get;set;} = new List<ProductBulkUploadDto>();
    }
}