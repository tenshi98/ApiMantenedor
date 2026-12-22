using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Objects
{
    public class RolxUserDTO : User
    {
        public List<RolDTO> roles { get; set; }
    }
}
