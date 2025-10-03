using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Talabat.Application.Abstraction.Services;
using Talabat.Application.Abstraction.Services.ProductService;
using Talabat.Application.Services.ProductsService;
using Talabat.Domain.Contracts;

namespace Talabat.Application.Services
{
    public class ServiceManager : IServiceManager
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly Lazy<IProductService>_productService;

        public ServiceManager(IUnitOfWork unitOfWork,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _productService = new Lazy<IProductService>(() => new ProductService(_unitOfWork,_mapper));
        }
        public IProductService ProductService => _productService.Value;

        //IProductService IServiceManager.ProductService { get => ProductService; set => throw new NotImplementedException(); }
    }
}
