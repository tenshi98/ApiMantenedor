using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Interfaces
{
    public interface IUserService
    {
        ResponseDTO<User> Login(UserSession data);

        ResponseDTO<List<RolxUserDTO>> Users();

        ResponseDTO<CRolxUsuarioDTO> CreateRol(CRolxUsuarioDTO data);

        ResponseDTO<UserInformationDTO> CreateUser(UserInformationDTO data);
    }
}
