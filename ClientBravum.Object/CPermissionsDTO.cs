using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Objects
{
    public class CPermissionsDTO : PermissionDTO
    {
        public int idPermission { get; set; }

        public bool create { get; set; }

        public bool read { get; set; }

        public bool update { get; set; }

        public bool delete { get; set; }

        public bool isChecked { get; set; }

    }
}
