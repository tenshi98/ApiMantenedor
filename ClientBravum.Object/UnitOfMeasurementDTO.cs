using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Objects
{

    public class UnitOfMeasurementDTO
    {
        public int idTypeUnityOfMeasure { get; set; }

        public string unitOfMeasurement { get; set; }

        public string initials { get; set; }

        public string metricAnglasajon { get; set; }

        public decimal conversionCoefficient { get; set; }
        public decimal add { get; set; }
        public int max { get; set; }
        public int min { get; set; }
        public bool hasMaxMin { get; set; }
    }
}
