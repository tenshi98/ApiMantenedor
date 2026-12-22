using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Objects
{
    public class ResponseDTO<T> where T : class
    {
        public bool error { get; set; }

        public string message { get; set; }

        public string token { get; set; }

        public T details { get; set; }
    }
}
