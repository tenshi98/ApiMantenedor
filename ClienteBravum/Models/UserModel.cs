using ClientBravum.Data.Implementations;
using ClientBravum.Data.Interfaces;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClientBravum.Models
{
    public class UserModel
    {
        private IUserService model = (IUserService)UserService.Instance;

        public ResponseDTO<User> Login(UserSession data) => this.model.Login(data);

        public ResponseDTO<List<RolxUserDTO>> Users() => this.model.Users();

        public ResponseDTO<UserInformationDTO> CreateUser(
          UserInformationDTO data)
        {
            return this.model.CreateUser(data);
        }

        public ResponseDTO<CRolxUsuarioDTO> CreateRol(CRolxUsuarioDTO data) => this.model.CreateRol(data);
    }
}