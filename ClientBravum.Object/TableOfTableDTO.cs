using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Objects
{
    public class TableOfTableDTO
    {
        public int idTable { get; set; }

        public string idLenguage { get; set; }

        public string code { get; set; }

        public string shortDescription { get; set; }

        public string longDescription { get; set; }
        public int value1 { get; set; }
        public int value2 { get; set; }
    }
}
