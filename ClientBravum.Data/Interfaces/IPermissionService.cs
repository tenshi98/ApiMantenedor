using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Interfaces
{
    public interface IPermissionService
    {
        ResponseDTO<List<LPermissionDTO>> GetPermissions();

        ResponseDTO<List<PermissionsRolesDTO>> GetPermissionsRoles();

        ResponseDTO<CPermissionRolDTO> CreatePermissionRol(
          CPermissionRolDTO data);

        ResponseDTO<UPermissionsRolDTO> UpdatePermissionRol(
          UPermissionsRolDTO data);

        ResponseDTO<PermissionsRolesDTO> DeletePermissionRol(
          int idRol,
          int idPermission);

        ResponseDTO<List<User>> DeleteRolPermission(int idRol);

        ResponseDTO<PermissionsRolesDTO> DeleteRol(int idRol);
    }
}
