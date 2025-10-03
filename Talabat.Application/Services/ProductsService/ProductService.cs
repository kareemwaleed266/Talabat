

using AutoMapper;
using Talabat.Application.Abstraction.Dtos.Products;
using Talabat.Application.Abstraction.Services.ProductService;
using Talabat.Domain.Contracts;
using Talabat.Domain.Entities.Product;

namespace Talabat.Application.Services.ProductsService
{
    public class ProductService(IUnitOfWork unitOfWork , IMapper mapper) : IProductService
    {
        public async Task<IEnumerable<ProductReturnDto>> GetAllProductsAsync()
        {
            var products = await unitOfWork.Repository<Product, int>().GetAllAsync();

            var mappedProducts = mapper.Map<IEnumerable<ProductReturnDto>>(products);

            return mappedProducts;
        }

        public async Task<ProductReturnDto> GetProductByIdAsync(int id)
        {
            var product = await unitOfWork.Repository<Product, int>().GetByIdAsync(id);
            var mappedProduct = mapper.Map<ProductReturnDto>(product);
            return mappedProduct;
        }
        public async Task<IEnumerable<BrandReturnDto>> GetAllBrandsAsync()
        {
            var brands = await unitOfWork.Repository<ProductBrand, int>().GetAllAsync();
            var mappedBrands = mapper.Map<IEnumerable<BrandReturnDto>>(brands);
            return mappedBrands;
        }


        public async Task<IEnumerable<CategoryReturnDto>> GetAllCategoriesAsync()
        {
           var categories = await unitOfWork.Repository<ProductCategory, int>().GetAllAsync();
           var mappedCategories = mapper.Map<IEnumerable<CategoryReturnDto>>(categories);
           return mappedCategories;
        }

    }
}
