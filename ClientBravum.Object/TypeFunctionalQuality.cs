using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Objects
{
    public class TypeFunctionalQuality : CTypeFunctionalQuality
    {
        public int id { get; set; }

        public string tradeName { get; set; }

        public string unitMeasurementName { get; set; }
        public bool check { get; set; }
    }
}
