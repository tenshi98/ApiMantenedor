using ClientBravum.Models;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;
using System.Web.Http.Description;

namespace ClientBravum.Controllers
{
    [RoutePrefix("api/v1")]
    [EnableCors("*", "Accept, Origin, Content-Type", "POST, GET", PreflightMaxAge = 600)]
    public class TypeFunctionalQualityController : ApiController
    {
        private TypeFunctionalQualityModel model = new TypeFunctionalQualityModel();

        [ResponseType(typeof(ResponseDTO<List<TypeFunctionalQuality>>))]
        [HttpGet]
        [Route("TypeFunctionalQuality")]
        public IHttpActionResult GetTypeFunctionalQuality() => (IHttpActionResult)this.Ok<ResponseDTO<List<TypeFunctionalQuality>>>(this.model.GetTypeFunctionalQuality());

        [ResponseType(typeof(ResponseDTO<CTypeFunctionalQuality>))]
        [HttpPost]
        [Route("TypeFunctionalQuality")]
        public IHttpActionResult CreateTypeCommercialOffer(CTypeFunctionalQuality data) => (IHttpActionResult)this.Ok<ResponseDTO<CTypeFunctionalQuality>>(this.model.CreateTypeFunctionalQuality(data));

        [ResponseType(typeof(ResponseDTO<CTypeCommercialOfferDTO>))]
        [HttpPost]
        [Route("UpdateTypeFunctionalQuality")]
        public IHttpActionResult UpdateTypeCommercialOffer(TypeFunctionalQuality data) => (IHttpActionResult)this.Ok<ResponseDTO<TypeFunctionalQuality>>(this.model.UpdateTypeFunctionalQuality(data));

        [ResponseType(typeof(ResponseDTO<TypeFunctionalQuality>))]
        [HttpGet]
        [Route("DeleteTypeFunctionalQuality/{id}")]
        public IHttpActionResult DeleteTypeFunctionalQuality(int id) => (IHttpActionResult)this.Ok<ResponseDTO<TypeFunctionalQuality>>(this.model.DeleteTypeFunctionalQuality(id));

        [ResponseType(typeof(ResponseDTO<List<TypeFunctionalQuality>>))]
        [HttpGet]
        [Route("TypeFunctionalQualityQuarentine")]
        public IHttpActionResult GetTypeFunctionalQualityQuarentine() => (IHttpActionResult)this.Ok<ResponseDTO<List<TypeFunctionalQuality>>>(this.model.GetTypeFunctionalQualityQuarentine());
        
        [ResponseType(typeof(ResponseDTO<CTypeFunctionalQuality>))]
        [HttpPost]
        [Route("UpdateTypeFunctionalQualityQuarentine/{quarentine}")]
        public IHttpActionResult UpdateFunctionalQualityQuarentine(List<TypeFunctionalQuality> data, int quarentine) => (IHttpActionResult)this.Ok<ResponseDTO<CTypeFunctionalQuality>>(this.model.UpdateFunctionalQualityQuarentine(data, quarentine));

        [ResponseType(typeof(ResponseDTO<CTypeFunctionalQuality>))]
        [HttpPost]
        [Route("CreateFunctionalQualityQuarentine")]
        public IHttpActionResult CreateFunctionalQualityQuarentine(List<TypeFunctionalQuality> data) => (IHttpActionResult)this.Ok<ResponseDTO<CTypeFunctionalQuality>>(this.model.CreateFunctionalQualityQuarentine(data));
    }
}
