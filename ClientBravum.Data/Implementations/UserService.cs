using ClientBravum.CommonUtility;
using ClientBravum.Data.Interfaces;
using ClientBravum.Modelo;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Implementations
{
    public class UserService : IUserService
    {
        private GetToken token = new GetToken();
        private static UserService instance;

        private UserService()
        {
        }

        public static UserService Instance
        {
            get
            {
                if (UserService.instance == null)
                    UserService.instance = new UserService();
                return UserService.instance;
            }
        }

        public ResponseDTO<UserInformationDTO> CreateUser(
          UserInformationDTO data)
        {
            ResponseDTO<UserInformationDTO> responseDto = new ResponseDTO<UserInformationDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SPCREA_USUARIO(data.name, data.firstName, data.lastName, data.email, data.password);
                responseDto.error = false;
                responseDto.message = "Usuario creado";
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

        public ResponseDTO<User> Login(UserSession data)
        {
            ResponseDTO<User> responseDto = new ResponseDTO<User>();
            User user = new User();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    SPCONSULTA_USUARIO_Result spconsultaUsuarioResult = bravumEntities.SPCONSULTA_USUARIO(data.email, data.password).FirstOrDefault<SPCONSULTA_USUARIO_Result>();
                    if (!object.Equals((object)spconsultaUsuarioResult, (object)null))
                    {
                        user.id = spconsultaUsuarioResult.Id;
                        user.email = spconsultaUsuarioResult.Correo;
                        user.name = spconsultaUsuarioResult.Nombre + " " + spconsultaUsuarioResult.APaterno;
                        responseDto.error = false;
                        responseDto.message = "Acceso correcto";
                        responseDto.token = this.token.Token();
                        responseDto.details = user;
                    }
                    else
                    {
                        responseDto.error = true;
                        responseDto.message = "Usuario y/o contraseña invalidos.";
                    }
                }
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<List<RolxUserDTO>> Users()
        {
            ResponseDTO<List<RolxUserDTO>> responseDto = new ResponseDTO<List<RolxUserDTO>>();
            List<RolxUserDTO> rolxUserDtoList1 = new List<RolxUserDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    List<SPLISTA_ROLES_X_USUARIO_Result> list1 = bravumEntities.SPLISTA_ROLES_X_USUARIO().ToList<SPLISTA_ROLES_X_USUARIO_Result>();
                    List<SPLISTA_ROLES_Result> list2 = bravumEntities.SPLISTA_ROLES().ToList<SPLISTA_ROLES_Result>();
                    ObjectResult<SPLISTA_USUARIOS_Result> objectResult = bravumEntities.SPLISTA_USUARIOS();
                    var source = list1.GroupBy(p => p.IdUsuario).Select(g => new
                    {
                        Person = g.Key,
                        Roles = g.ToList()
                    });
                    foreach (SPLISTA_USUARIOS_Result splistaUsuariosResult in objectResult)
                    {
                        SPLISTA_USUARIOS_Result item = splistaUsuariosResult;
                        List<RolDTO> rolDtoList = new List<RolDTO>();
                        var data = source.Where(x =>
                        {
                            int? person = x.Person;
                            int id = item.Id;
                            return person.GetValueOrDefault() == id & person.HasValue;
                        }).FirstOrDefault();
                        if (!object.Equals((object)data, (object)null))
                        {
                            foreach (var role in data.Roles)
                            {
                                int? rol = role.IdRol;
                                SPLISTA_ROLES_Result splistaRolesResult = list2.Where<SPLISTA_ROLES_Result>((Func<SPLISTA_ROLES_Result, bool>)(x =>
                                {
                                    int id = x.Id;
                                    int? nullable = rol;
                                    int valueOrDefault = nullable.GetValueOrDefault();
                                    return id == valueOrDefault & nullable.HasValue;
                                })).FirstOrDefault<SPLISTA_ROLES_Result>();
                                if (!object.Equals((object)splistaRolesResult, (object)null))
                                    rolDtoList.Add(new RolDTO()
                                    {
                                        id = splistaRolesResult.Id,
                                        name = splistaRolesResult.Nombre
                                    });
                            }
                        }
                        List<RolxUserDTO> rolxUserDtoList2 = rolxUserDtoList1;
                        RolxUserDTO rolxUserDto = new RolxUserDTO();
                        rolxUserDto.id = item.Id;
                        rolxUserDto.name = item.Nombre + " " + item.APaterno;
                        rolxUserDto.email = item.Correo;
                        rolxUserDto.roles = rolDtoList;
                        rolxUserDtoList2.Add(rolxUserDto);
                    }
                    responseDto.error = false;
                    responseDto.message = "Listado éxitoso.";
                    responseDto.token = this.token.Token();
                    responseDto.details = rolxUserDtoList1;
                }
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<CRolxUsuarioDTO> CreateRol(CRolxUsuarioDTO data)
        {
            ResponseDTO<CRolxUsuarioDTO> responseDto = new ResponseDTO<CRolxUsuarioDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    foreach (int role in data.roles)
                        bravumEntities.SPCREA_ROL_USUARIO(new int?(data.idUser), new int?(role));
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
    }
}
