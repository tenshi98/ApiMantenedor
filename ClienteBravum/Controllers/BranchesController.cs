using ClientBravum.Models;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace ClientBravum.Controllers
{
    public class BranchesController : ApiController
    {
        private BranchModel model = new BranchModel();

        [ResponseType(typeof(ResponseDTO<List<BranchOfficeDTO>>))]
        [HttpGet]
        [Route("branches")]
        public IHttpActionResult GetBranches() => (IHttpActionResult)this.Ok<ResponseDTO<List<BranchOfficeDTO>>>(this.model.GetBranches());

        [ResponseType(typeof(ResponseDTO<BranchOfficeDTO>))]
        [HttpGet]
        [Route("deleteBranch/{id}")]
        public IHttpActionResult DeleteBranch(int id) => (IHttpActionResult)this.Ok<ResponseDTO<BranchOfficeDTO>>(this.model.DeleteBranch(id));

        [ResponseType(typeof(ResponseDTO<BranchOfficeDTO>))]
        [HttpPost]
        [Route("branches")]
        public IHttpActionResult UpdateBranch(BranchOfficeDTO data) => (IHttpActionResult)this.Ok<ResponseDTO<BranchOfficeDTO>>(this.model.UpdateBranch(data));
    }
}
