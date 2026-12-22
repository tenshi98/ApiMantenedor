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
    [EnableCors("*",       // Origin
                 "Accept, Origin, Content-Type", // Request headers
                 "POST, GET",                         // HTTP methods
                 PreflightMaxAge = 600             // Preflight cache duration
           )]
    public class UserController : ApiController
    {
        private UserModel model = new UserModel();

        [ResponseType(typeof(ResponseDTO<UserInformationDTO>))]
        [HttpPost]
        [Route("users")]
        public IHttpActionResult CreateUser(UserInformationDTO data) => (IHttpActionResult)this.Ok<ResponseDTO<UserInformationDTO>>(this.model.CreateUser(data));

        [ResponseType(typeof(ResponseDTO<List<RolxUserDTO>>))]
        [HttpGet]
        [Route("users")]
        public IHttpActionResult Users() => (IHttpActionResult)this.Ok<ResponseDTO<List<RolxUserDTO>>>(this.model.Users());

        [ResponseType(typeof(ResponseDTO<User>))]
        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login(UserSession data) => (IHttpActionResult)this.Ok<ResponseDTO<User>>(this.model.Login(data));

        [ResponseType(typeof(ResponseDTO<CRolxUsuarioDTO>))]
        [HttpPost]
        [Route("CreateRolxUser")]
        public IHttpActionResult CreateRolxUser(CRolxUsuarioDTO data) => (IHttpActionResult)this.Ok<ResponseDTO<CRolxUsuarioDTO>>(this.model.CreateRol(data));
    }
}
