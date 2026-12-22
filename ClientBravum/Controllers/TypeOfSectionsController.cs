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
    public class TypeOfSectionsController : ApiController
    {
        private TypeOfSectionModel model = new TypeOfSectionModel();

        [ResponseType(typeof(ResponseDTO<TypeOfSectionsDTO>))]
        [HttpPost]
        [Route("sections")]
        public IHttpActionResult CreateTypeOfSection(TypeOfSectionsDTO data) => (IHttpActionResult)this.Ok<ResponseDTO<TypeOfSectionsDTO>>(this.model.CreateTypeOfSection(data));

        [ResponseType(typeof(ResponseDTO<List<CTypeOfSectionsDTO>>))]
        [HttpGet]
        [Route("sections")]
        public IHttpActionResult ReadTypeOfSection() => (IHttpActionResult)this.Ok<ResponseDTO<List<CTypeOfSectionsDTO>>>(this.model.ReadTypeOfSection());

        [ResponseType(typeof(ResponseDTO<TypeOfSectionsDTO>))]
        [HttpGet]
        [Route("deleteSections/{id}")]
        public IHttpActionResult DeleteTypeOfSection(int id) => (IHttpActionResult)this.Ok<ResponseDTO<TypeOfSectionsDTO>>(this.model.DeleteTypeOfSection(id));

        [ResponseType(typeof(ResponseDTO<BranchOfficeDTO>))]
        [HttpPost]
        [Route("updateSections")]
        public IHttpActionResult UpdateTypeOfSection(CTypeOfSectionsDTO data) => (IHttpActionResult)this.Ok<ResponseDTO<CTypeOfSectionsDTO>>(this.model.UpdateTypeOfSection(data));
    }
}
