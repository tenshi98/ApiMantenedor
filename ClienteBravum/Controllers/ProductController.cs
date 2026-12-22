using ClientBravum.Models;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;

namespace ClientBravum.Controllers
{
    public class ProductController : ApiController
    {
        private ProductModel model = new ProductModel();

        [ResponseType(typeof(ResponseDTO<List<ProductDTO>>))]
        [HttpGet]
        [Route("products")]
        public IHttpActionResult GetProducts() => (IHttpActionResult)this.Ok<ResponseDTO<List<ProductDTO>>>(this.model.GetProducts());

        [ResponseType(typeof(ResponseDTO<ProductDTO>))]
        [HttpPost]
        [Route("products")]
        public IHttpActionResult UpdateProducts(ProductDTO data) => (IHttpActionResult)this.Ok<ResponseDTO<ProductDTO>>(this.model.UpdateProducts(data));
    }
}
