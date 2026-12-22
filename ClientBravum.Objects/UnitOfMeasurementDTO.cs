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

        public int pattern { get; set; }

        public string initials { get; set; }

        public string metricAnglasajon { get; set; }

        public double conversionCoefficient { get; set; }
    }
}
