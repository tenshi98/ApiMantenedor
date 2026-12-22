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
    public class UnityMesurementController : ApiController
    {
        private UnityMesurementModel model = new UnityMesurementModel();

        [ResponseType(typeof(ResponseDTO<List<RUnitOfMeasurementDTO>>))]
        [HttpGet]
        [Route("UnitOfMeasurement")]
        public IHttpActionResult GetUnidadesMedida() => (IHttpActionResult)this.Ok<ResponseDTO<List<RUnitOfMeasurementDTO>>>(this.model.GetUnitiesMesuremente());

        [ResponseType(typeof(ResponseDTO<UnitOfMeasurementDTO>))]
        [HttpPost]
        [Route("UnitOfMeasurement")]
        public IHttpActionResult CreateUnidadesMedida(UnitOfMeasurementDTO data) => (IHttpActionResult)this.Ok<ResponseDTO<UnitOfMeasurementDTO>>(this.model.CreateUnityMesurementService(data));

        [ResponseType(typeof(ResponseDTO<RUnitOfMeasurementDTO>))]
        [HttpPost]
        [Route("UpdateUnitOfMeasurement")]
        public IHttpActionResult UpdateUnidadesMedida(RUnitOfMeasurementDTO data) => (IHttpActionResult)this.Ok<ResponseDTO<RUnitOfMeasurementDTO>>(this.model.UpdateUnityMesurementService(data));

        [ResponseType(typeof(ResponseDTO<RUnitOfMeasurementDTO>))]
        [HttpGet]
        [Route("DeleteUnitOfMeasurement/{idUnity}")]
        public IHttpActionResult DeleteUnidadesMedida(int idUnity) => (IHttpActionResult)this.Ok<ResponseDTO<RUnitOfMeasurementDTO>>(this.model.DeleteUnityMesurementService(idUnity));
    }
}
