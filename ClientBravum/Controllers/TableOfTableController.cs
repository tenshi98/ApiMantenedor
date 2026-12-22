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
    public class TableOfTableController : ApiController
    {
        private TableOfTableModel model = new TableOfTableModel();


        [ResponseType(typeof(ResponseDTO<List<TableNameDTO>>))]
        [HttpGet]
        [Route("TableOfTableId")]
        public IHttpActionResult GetIds() => (IHttpActionResult)this.Ok<ResponseDTO<List<TableNameDTO>>>(this.model.IdTables());

        [ResponseType(typeof(ResponseDTO<List<CTableOfTableDTO>>))]
        [HttpGet]
        [Route("TableOfTable")]
        public IHttpActionResult GetTableOfTable() => (IHttpActionResult)this.Ok<ResponseDTO<List<CTableOfTableDTO>>>(this.model.GetTableOfTable());

        [ResponseType(typeof(ResponseDTO<List<CTableOfTableDTO>>))]
        [HttpGet]
        [Route("TableOfTable/{id}")]
        public IHttpActionResult GetTableOfTable(int id) => (IHttpActionResult)this.Ok<ResponseDTO<List<CTableOfTableDTO>>>(this.model.GetTableOfTable(id));

        [ResponseType(typeof(ResponseDTO<CTableOfTableDTO>))]
        [HttpGet]
        [Route("DeleteTableOfTable/{id}")]
        public IHttpActionResult DeleteTableOfTable(int id) => (IHttpActionResult)this.Ok<ResponseDTO<CTableOfTableDTO>>(this.model.DeleteTableOfTable(id));

        [ResponseType(typeof(ResponseDTO<CTableOfTableDTO>))]
        [HttpPost]
        [Route("UpdateTableOfTable")]
        public IHttpActionResult UpdateTableOfTable(CTableOfTableDTO data) => (IHttpActionResult)this.Ok<ResponseDTO<CTableOfTableDTO>>(this.model.UpdateTableOfTable(data));

        [ResponseType(typeof(ResponseDTO<TableOfTableDTO>))]
        [HttpPost]
        [Route("TableOfTable")]
        public IHttpActionResult CreateTableOfTable(TableOfTableDTO data) => (IHttpActionResult)this.Ok<ResponseDTO<TableOfTableDTO>>(this.model.CreateTableOfTable(data));


        [ResponseType(typeof(bool))]
        [HttpGet]
        [Route("count/{id}")]
        public IHttpActionResult counElements(int id) => (IHttpActionResult)this.Ok<bool>(this.model.countElements(id));

    }
}
