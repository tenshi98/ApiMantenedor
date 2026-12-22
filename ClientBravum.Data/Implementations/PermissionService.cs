using ClientBravum.CommonUtility;
using ClientBravum.Data.Interfaces;
using ClientBravum.Modelo;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Implementations
{
    public class PermissionService : IPermissionService
    {
        private GetToken token = new GetToken();
        private static PermissionService instance;

        private PermissionService()
        {
        }

        public static PermissionService Instance
        {
            get
            {
                if (PermissionService.instance == null)
                    PermissionService.instance = new PermissionService();
                return PermissionService.instance;
            }
        }

        public ResponseDTO<List<LPermissionDTO>> GetPermissions()
        {
            ResponseDTO<List<LPermissionDTO>> responseDto = new ResponseDTO<List<LPermissionDTO>>();
            List<LPermissionDTO> lpermissionDtoList1 = new List<LPermissionDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    foreach (SPLISTA_PERMISOS_Result splistaPermisosResult in bravumEntities.SPLISTA_PERMISOS().ToList<SPLISTA_PERMISOS_Result>())
                    {
                        List<LPermissionDTO> lpermissionDtoList2 = lpermissionDtoList1;
                        LPermissionDTO lpermissionDto = new LPermissionDTO();
                        lpermissionDto.idPermission = splistaPermisosResult.IdPermiso;
                        lpermissionDto.namePermission = splistaPermisosResult.Nombre;
                        lpermissionDto.descriptionPermission = splistaPermisosResult.Descripcion;
                        lpermissionDto.isChecked = true;
                        lpermissionDtoList2.Add(lpermissionDto);
                    }
                }
                responseDto.error = false;
                responseDto.message = "Listado correcto";
                responseDto.token = this.token.Token();
                responseDto.details = lpermissionDtoList1;
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<List<PermissionsRolesDTO>> GetPermissionsRoles()
        {
            ResponseDTO<List<PermissionsRolesDTO>> responseDto = new ResponseDTO<List<PermissionsRolesDTO>>();
            List<PermissionsRolesDTO> permissionsRolesDtoList1 = new List<PermissionsRolesDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    DbSet<Roles_Permisos> rolesPermisos1 = bravumEntities.Roles_Permisos;
                    Expression<Func<Roles_Permisos, bool>> predicate = (Expression<Func<Roles_Permisos, bool>>)(x => x.Estatus == (bool?)true);
                    foreach (List<Roles_Permisos> rolesPermisosList in rolesPermisos1.Where<Roles_Permisos>(predicate).ToList<Roles_Permisos>().GroupBy<Roles_Permisos, int?>((Func<Roles_Permisos, int?>)(u => u.IdRol)).Select<IGrouping<int?, Roles_Permisos>, List<Roles_Permisos>>((Func<IGrouping<int?, Roles_Permisos>, List<Roles_Permisos>>)(grp => grp.ToList<Roles_Permisos>())).ToList<List<Roles_Permisos>>())
                    {
                        List<CPermissionsDTO> cpermissionsDtoList1 = new List<CPermissionsDTO>();
                        int? nullable;
                        foreach (Roles_Permisos rolesPermisos2 in rolesPermisosList)
                        {
                            List<CPermissionsDTO> cpermissionsDtoList2 = cpermissionsDtoList1;
                            CPermissionsDTO cpermissionsDto = new CPermissionsDTO();
                            nullable = rolesPermisos2.IdPermiso;
                            cpermissionsDto.idPermission = nullable.Value;
                            cpermissionsDto.namePermission = rolesPermisos2.Permisos.Nombre;
                            cpermissionsDto.descriptionPermission = rolesPermisos2.Permisos.Descripcion;
                            cpermissionsDto.create = rolesPermisos2.Create.Value;
                            cpermissionsDto.read = rolesPermisos2.Read.Value;
                            cpermissionsDto.update = rolesPermisos2.Update.Value;
                            cpermissionsDto.delete = rolesPermisos2.Delete.Value;
                            cpermissionsDto.isChecked = true;
                            cpermissionsDtoList2.Add(cpermissionsDto);
                        }
                        List<PermissionsRolesDTO> permissionsRolesDtoList2 = permissionsRolesDtoList1;
                        PermissionsRolesDTO permissionsRolesDto = new PermissionsRolesDTO();
                        nullable = rolesPermisosList[0].IdRol;
                        permissionsRolesDto.idRol = nullable.Value;
                        permissionsRolesDto.nameRol = rolesPermisosList[0].Roles.Nombre;
                        permissionsRolesDto.permissions = cpermissionsDtoList1;
                        permissionsRolesDtoList2.Add(permissionsRolesDto);
                    }
                }
                responseDto.error = false;
                responseDto.message = "Listado correcto";
                responseDto.token = this.token.Token();
                responseDto.details = permissionsRolesDtoList1;
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<CPermissionRolDTO> CreatePermissionRol(
          CPermissionRolDTO data)
        {
            ResponseDTO<CPermissionRolDTO> responseDto = new ResponseDTO<CPermissionRolDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    int num = int.Parse(bravumEntities.SPCREA_ROL_PERMISO(data.name).FirstOrDefault<Decimal?>().ToString());
                    foreach (CRPermissionDTO permission in data.permissions)
                        bravumEntities.SPCREA_ROLPERMISO(new int?(num), new int?(permission.idPermission), new bool?(permission.create), new bool?(permission.read), new bool?(permission.update), new bool?(permission.delete));
                }
                responseDto.error = false;
                responseDto.message = "Elemento creado";
                responseDto.token = this.token.Token();
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<UPermissionsRolDTO> UpdatePermissionRol(
          UPermissionsRolDTO data)
        {
            ResponseDTO<UPermissionsRolDTO> responseDto = new ResponseDTO<UPermissionsRolDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    bravumEntities.SPEDITA_ROL(new int?(data.idRol), data.name);
                    bravumEntities.SPELIMINAPERMISOS_POR_ROL(new int?(data.idRol));
                    foreach (CRPermissionDTO permission in data.permissions)
                        bravumEntities.SPCREA_ROLPERMISO(new int?(data.idRol), new int?(permission.idPermission), new bool?(permission.create), new bool?(permission.read), new bool?(permission.update), new bool?(permission.delete));
                }
                responseDto.error = false;
                responseDto.message = "Elemento actualizado";
                responseDto.token = this.token.Token();
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<PermissionsRolesDTO> DeletePermissionRol(
          int idRol,
          int idPermission)
        {
            ResponseDTO<PermissionsRolesDTO> responseDto = new ResponseDTO<PermissionsRolesDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SPELIMINA_ROL_PERMISO(new int?(idRol), new int?(idPermission));
                responseDto.error = false;
                responseDto.message = "Elemento borrado";
                responseDto.token = this.token.Token();
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<List<User>> DeleteRolPermission(int idRol)
        {
            ResponseDTO<List<User>> responseDto = new ResponseDTO<List<User>>();
            List<User> userList = new List<User>();
            try
            {
                userList.Add(new User()
                {
                    id = 1,
                    name = "Efraín López"
                });
                userList.Add(new User()
                {
                    id = 2,
                    name = "Marcelo Can"
                });
                responseDto.error = false;
                responseDto.message = "Listado correcto";
                responseDto.token = this.token.Token();
                responseDto.details = userList;
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.ToString();
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<PermissionsRolesDTO> DeleteRol(int idRol)
        {
            ResponseDTO<PermissionsRolesDTO> responseDto = new ResponseDTO<PermissionsRolesDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SP_DELETE_ROL(new int?(idRol));
                responseDto.error = false;
                responseDto.message = "Rol eliminado.";
                responseDto.token = this.token.Token();
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.ToString();
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }
    }
}