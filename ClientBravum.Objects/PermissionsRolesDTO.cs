using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Objects
{
    public class PermissionsRolesDTO
    {
        public int idRol { get; set; }

        public string nameRol { get; set; }

        public List<CPermissionsDTO> permissions { get; set; }
    }
}
