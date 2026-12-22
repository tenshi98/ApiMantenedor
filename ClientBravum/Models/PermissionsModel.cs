using ClientBravum.Data.Implementations;
using ClientBravum.Data.Interfaces;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClientBravum.Models
{
    public class PermissionsModel
    {
        private IPermissionService model = (IPermissionService)PermissionService.Instance;

        public ResponseDTO<List<LPermissionDTO>> GetPermissions() => this.model.GetPermissions();

        public ResponseDTO<List<PermissionsRolesDTO>> GetPermissionsRoles() => this.model.GetPermissionsRoles();

        public ResponseDTO<CPermissionRolDTO> CreatePermissionRol(
          CPermissionRolDTO data)
        {
            return this.model.CreatePermissionRol(data);
        }

        public ResponseDTO<UPermissionsRolDTO> UpdatePermissionRol(
          UPermissionsRolDTO data)
        {
            return this.model.UpdatePermissionRol(data);
        }

        public ResponseDTO<PermissionsRolesDTO> DeletePermissionRol(
          int idRol,
          int idPermission)
        {
            return this.model.DeletePermissionRol(idRol, idPermission);
        }

        public ResponseDTO<List<User>> DeleteRolPermission(int idRol) => this.model.DeleteRolPermission(idRol);

        public ResponseDTO<PermissionsRolesDTO> DeleteRol(int idRol) => this.model.DeleteRol(idRol);
    }
}