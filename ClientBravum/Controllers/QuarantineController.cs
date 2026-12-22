using ClientBravum.Models;
using ClientBravum.Object;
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
    public class QuarantineController : ApiController
    {
        private QuarantineModel model = new QuarantineModel();

        [ResponseType(typeof(List<QuarantineDTO>))]
        [HttpGet]
        [Route("quarantine")]
        public IHttpActionResult GetBranches() => (IHttpActionResult)this.Ok<List<QuarantineDTO>>(this.model.listaElementos());

        [ResponseType(typeof(bool))]
        [HttpPost]
        [Route("quarantine")]
        public IHttpActionResult EditElements(List<CQuarantineDTO> data) => (IHttpActionResult)this.Ok<bool>(this.model.EditElements(data));
    }
}
