using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Domain.Entities.Product;

namespace Talabat.Application.Abstraction.Dtos.Products
{
    public class ProductReturnDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string? PictureUrl { get; set; }
        public string? Category { get; set; }
        public int? CategoryId { get; set; }
        public virtual string? Brand { get; set; }
        public int? BrandId { get; set; }
    }
}
