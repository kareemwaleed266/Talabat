using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.Abstraction.Services.ProductService;

namespace Talabat.Application.Abstraction.Services
{
    public interface IServiceManager
    {
        IProductService ProductService { get; }
    }
}
