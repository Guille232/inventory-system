using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IProductService
    {
        List<ProductDto> GetAll();
        ProductDto? GetById(Guid id);
        ProductDto Create(CreateProductDto dto);
        bool Update(Guid id, UpdateProductDto dto);
        bool Delete(Guid id);

            
    
    }
}
