using Talabat.Application.Abstraction.Dtos.Products;
using Talabat.Domain.Entities.Product;

namespace Talabat.Application.Abstraction.Services.ProductService
{
    public interface IProductService
    {
        Task <IEnumerable<ProductReturnDto>> GetAllProductsAsync();
        Task<ProductReturnDto> GetProductByIdAsync(int id);
        Task <IEnumerable<BrandReturnDto>> GetAllBrandsAsync();
        Task <IEnumerable<CategoryReturnDto>> GetAllCategoriesAsync();

    }
}