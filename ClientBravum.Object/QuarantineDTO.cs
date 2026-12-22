using ClientBravum.Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Objects
{
    public class QuarantineDTO : CQuarantineDTO
    {
        public int idElement { get; set; }

        public string name { get; set; }
    }
}
