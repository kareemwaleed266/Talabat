using AutoMapper;
using Microsoft.Extensions.Configuration;
using Talabat.Application.Abstraction.Dtos.Products;
using Talabat.Domain.Entities.Product;

namespace Talabat.Application.Mapping
{
    public class ProductPictureUrlResolver(IConfiguration configuration) : IValueResolver<Product, ProductReturnDto, string?>
    {
        public string? Resolve(Product source, ProductReturnDto destination, string? destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.PictureUrl))
                return $"{configuration["Urls:ApiBaseUrl"]}{source.PictureUrl}";

            return string.Empty;
        }
    }
}