using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Interfaces
{
    public interface IUnityMesurementService
    {
        ResponseDTO<List<RUnitOfMeasurementDTO>> GetUnitiesMesuremente();

        ResponseDTO<UnitOfMeasurementDTO> CreateUnityMesurementService(
          UnitOfMeasurementDTO data);

        ResponseDTO<RUnitOfMeasurementDTO> UpdateUnityMesurementService(
          RUnitOfMeasurementDTO data);

        ResponseDTO<RUnitOfMeasurementDTO> DeleteUnityMesurementService(
          int id);
    }
}
