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
    public class PermissionController : ApiController
    {
        private PermissionsModel model = new PermissionsModel();

        [ResponseType(typeof(ResponseDTO<List<LPermissionDTO>>))]
        [HttpGet]
        [Route("permissions")]
        public IHttpActionResult GetPermissions() => (IHttpActionResult)this.Ok<ResponseDTO<List<LPermissionDTO>>>(this.model.GetPermissions());

        [ResponseType(typeof(ResponseDTO<List<PermissionsRolesDTO>>))]
        [HttpGet]
        [Route("RolesPermission")]
        public IHttpActionResult GetPermissionsRoles() => (IHttpActionResult)this.Ok<ResponseDTO<List<PermissionsRolesDTO>>>(this.model.GetPermissionsRoles());

        [ResponseType(typeof(ResponseDTO<CPermissionRolDTO>))]
        [HttpPost]
        [Route("RolesPermission")]
        public IHttpActionResult CreatePermissionRol(CPermissionRolDTO data) => (IHttpActionResult)this.Ok<ResponseDTO<CPermissionRolDTO>>(this.model.CreatePermissionRol(data));

        [ResponseType(typeof(ResponseDTO<UPermissionsRolDTO>))]
        [HttpPost]
        [Route("UpdateRolesPermission")]
        public IHttpActionResult UpdatePermissionRol(UPermissionsRolDTO data) => (IHttpActionResult)this.Ok<ResponseDTO<UPermissionsRolDTO>>(this.model.UpdatePermissionRol(data));

        [ResponseType(typeof(ResponseDTO<List<PermissionsRolesDTO>>))]
        [HttpGet]
        [Route("DeleteRolesPermission/{idRol}/{idPermission}")]
        public IHttpActionResult DeleteRolPermission(int idRol, int idPermission) => (IHttpActionResult)this.Ok<ResponseDTO<PermissionsRolesDTO>>(this.model.DeletePermissionRol(idRol, idPermission));

        [ResponseType(typeof(ResponseDTO<List<User>>))]
        [HttpGet]
        [Route("DeleteRolPermission/{idRol}")]
        public IHttpActionResult DeleteRolPermission(int idRol) => (IHttpActionResult)this.Ok<ResponseDTO<List<User>>>(this.model.DeleteRolPermission(idRol));

        [ResponseType(typeof(ResponseDTO<PermissionsRolesDTO>))]
        [HttpGet]
        [Route("DeleteRol/{idRol}")]
        public IHttpActionResult DeleteRol(int idRol) => (IHttpActionResult)this.Ok<ResponseDTO<PermissionsRolesDTO>>(this.model.DeleteRol(idRol));
    }
}
