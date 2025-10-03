using AutoMapper;
using Talabat.Application.Abstraction.Dtos.Products;
using Talabat.Domain.Entities.Product;

namespace Talabat.Application.Mapping
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            //CreateMap<Source, Destination>();
            CreateMap<Product, ProductReturnDto>()
                .ForMember(d => d.Brand, o => o.MapFrom(s => s.Brand!.Name))
                .ForMember(d => d.Category, o => o.MapFrom(s => s.Category!.Name))
                .ForMember(d => d.PictureUrl, o => o.MapFrom<ProductPictureUrlResolver>());
           
            
            CreateMap<ProductBrand, BrandReturnDto>().ReverseMap();
            CreateMap<ProductCategory, CategoryReturnDto>().ReverseMap();
        }
    }
}
