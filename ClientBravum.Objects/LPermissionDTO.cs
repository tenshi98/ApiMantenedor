using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Objects
{
    public class LPermissionDTO : PermissionDTO
    {
        public int idPermission { get; set; }

        public bool isChecked { get; set; }
    }
}
