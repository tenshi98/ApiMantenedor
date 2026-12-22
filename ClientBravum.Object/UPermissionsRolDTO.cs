using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Objects
{
    public class UPermissionsRolDTO
    {
        public int idRol { get; set; }

        public string name { get; set; }

        public List<CRPermissionDTO> permissions { get; set; }
    }
}
