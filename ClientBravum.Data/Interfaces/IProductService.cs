using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Interfaces
{
    public interface IProductService
    {
        ResponseDTO<List<ProductDTO>> GetProducts();

        ResponseDTO<ProductDTO> UpdateProducts(ProductDTO data);            
    }
}
