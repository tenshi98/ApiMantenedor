using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Objects
{
    public class RUnitOfMeasurementDTO : UnitOfMeasurementDTO
    {
        public string code { get; set; }
        public string tableName { get; set; }
        public int idUnity { get; set; }
    }
}
