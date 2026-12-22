using ClientBravum.CommonUtility;
using ClientBravum.Data.Interfaces;
using ClientBravum.Modelo;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Implementations
{
    public class ProductService : IProductService
    {
        private GetToken token = new GetToken();
        private static ProductService instance;

        private ProductService()
        {
        }

        public static ProductService Instance
        {
            get
            {
                if (ProductService.instance == null)
                    ProductService.instance = new ProductService();
                return ProductService.instance;
            }
        }

        public ResponseDTO<List<ProductDTO>> GetProducts()
        {
            ResponseDTO<List<ProductDTO>> responseDto = new ResponseDTO<List<ProductDTO>>();
            List<ProductDTO> productDtoList = new List<ProductDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    foreach (SPLISTA_PRODUCTOS_Result splistaProductosResult in bravumEntities.SPLISTA_PRODUCTOS())
                        productDtoList.Add(new ProductDTO()
                        {
                            idProduct = splistaProductosResult.IdProducto,
                            nameProduct = splistaProductosResult.Nombre,
                            fancyName = splistaProductosResult.NombredeFantasiaInterno,
                            image = splistaProductosResult.FotoPrincipalAlta
                        });
                }
                responseDto.error = false;
                responseDto.message = "Listado correcto";
                responseDto.token = this.token.Token();
                responseDto.details = productDtoList;
            }
            catch (Exception ex)
            {
                responseDto.error = false;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<ProductDTO> UpdateProducts(ProductDTO data)
        {
            ResponseDTO<ProductDTO> responseDto = new ResponseDTO<ProductDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SPEDITA_PRODUCTOS(new int?(data.idProduct), data.nameProduct, "", data.fancyName, data.image);
                responseDto.error = false;
                responseDto.message = "Listado correcto";
                responseDto.token = this.token.Token();
            }
            catch (Exception ex)
            {
                responseDto.error = false;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }
    }
}
