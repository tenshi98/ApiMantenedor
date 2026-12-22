using ClientBravum.Data.Implementations;
using ClientBravum.Data.Interfaces;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClientBravum.Models
{
    public class UnityMesurementModel
    {
        private IUnityMesurementService model = (IUnityMesurementService)UnityMesurementService.Instance;

        public ResponseDTO<List<RUnitOfMeasurementDTO>> GetUnitiesMesuremente() => this.model.GetUnitiesMesuremente();

        public ResponseDTO<UnitOfMeasurementDTO> CreateUnityMesurementService(
          UnitOfMeasurementDTO data)
        {
            return this.model.CreateUnityMesurementService(data);
        }

        public ResponseDTO<RUnitOfMeasurementDTO> UpdateUnityMesurementService(
          RUnitOfMeasurementDTO data)
        {
            return this.model.UpdateUnityMesurementService(data);
        }

        public ResponseDTO<RUnitOfMeasurementDTO> DeleteUnityMesurementService(
          int id)
        {
            return this.model.DeleteUnityMesurementService(id);
        }
    }
}