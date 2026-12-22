using ClientBravum.Models;
using ClientBravum.Object;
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
    public class TypeCommercialOfferController : ApiController
    {
        private TypeCommercialOfferModel model = new TypeCommercialOfferModel();

        [ResponseType(typeof(ResponseDTO<List<CTypeCommercialOfferDTO>>))]
        [HttpGet]
        [Route("TypeCommercialOffer")]
        public IHttpActionResult GetTypeCommercialOffer() => (IHttpActionResult)this.Ok<ResponseDTO<List<CTypeCommercialOfferDTO>>>(this.model.GetTypeCommercialOffer());

        [ResponseType(typeof(ResponseDTO<TypeCommercialOfferDTO>))]
        [HttpPost]
        [Route("TypeCommercialOffer")]
        public IHttpActionResult CreateTypeCommercialOffer(TypeCommercialOfferDTO data) => (IHttpActionResult)this.Ok<ResponseDTO<TypeCommercialOfferDTO>>(this.model.CreateTypeCommercialOffer(data));

        [ResponseType(typeof(ResponseDTO<CTypeCommercialOfferDTO>))]
        [HttpPost]
        [Route("UpdateTypeCommercialOffer")]
        public IHttpActionResult UpdateTypeCommercialOffer(CTypeCommercialOfferDTO data) => (IHttpActionResult)this.Ok<ResponseDTO<CTypeCommercialOfferDTO>>(this.model.UpdateTypeCommercialOffer(data));

        [ResponseType(typeof(ResponseDTO<TypeCommercialOfferDTO>))]
        [HttpGet]
        [Route("DeleteTypeCommercialOffer/{id}")]
        public IHttpActionResult DeleteTypeCommercialOffer(int id) => (IHttpActionResult)this.Ok<ResponseDTO<TypeCommercialOfferDTO>>(this.model.DeleteTypeCommercialOffer(id));

        [ResponseType(typeof(ResponseDTO<List<TradeTypeDTO>>))]
        [HttpGet]
        [Route("GetListTradeType")]
        public IHttpActionResult GetListTradeType() => (IHttpActionResult)this.Ok<ResponseDTO<List<TradeTypeDTO>>>(this.model.GetListTradeType());

        //ResponseDTO<List<CTypeCommercialOfferDTO>> GetTypeCommercialOfferQuarentine()
        [ResponseType(typeof(ResponseDTO<List<TradeTypeDTO>>))]
        [HttpGet]
        [Route("GetTypeCommercialOfferQuarentine")]
        public IHttpActionResult GetTypeCommercialOfferQuarentine() => (IHttpActionResult)this.Ok<ResponseDTO<List<CTypeCommercialOfferDTO>>>(this.model.GetTypeCommercialOfferQuarentine());


        [ResponseType(typeof(ResponseDTO<CTypeCommercialOfferDTO>))]
        [HttpPost]
        [Route("UpdateTypeCommercialOfferQuarentine/{quarentine}")]
        public IHttpActionResult UpdateTypeCommercialOfferQuarentine(List<CTypeCommercialOfferDTO> data, int quarentine) => (IHttpActionResult)this.Ok<ResponseDTO<CTypeCommercialOfferDTO>>(this.model.UpdateTypeCommercialOfferQuarentine(data, quarentine));

        [ResponseType(typeof(ResponseDTO<CTypeCommercialOfferDTO>))]
        [HttpPost]
        [Route("CreateTypeCommerciaQuarentine")]
        public IHttpActionResult CreateTypeCommercialOfferQuarentine(List<CTypeCommercialOfferDTO> data) => (IHttpActionResult)this.Ok<ResponseDTO<CTypeCommercialOfferDTO>>(this.model.CreateFunctionalQualityQuarentine(data));

    }
}
