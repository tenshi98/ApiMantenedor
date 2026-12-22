using ClientBravum.Data.Implementations;
using ClientBravum.Data.Interfaces;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClientBravum.Models
{
    public class ProductModel
    {
        private IProductService model = (IProductService)ProductService.Instance;

        public ResponseDTO<List<ProductDTO>> GetProducts() => this.model.GetProducts();

        public ResponseDTO<ProductDTO> UpdateProducts(ProductDTO data) => this.model.UpdateProducts(data);
    }
}