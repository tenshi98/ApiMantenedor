using ClientBravum.Data.Implementations;
using ClientBravum.Data.Interfaces;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClientBravum.Models
{
    public class TypeFunctionalQualityModel
    {
        private ITypeFunctionalQualityService model = (ITypeFunctionalQualityService)TypeFunctionalQualityService.Instance;

        public ResponseDTO<CTypeFunctionalQuality> CreateTypeFunctionalQuality(
          CTypeFunctionalQuality data)
        {
            return this.model.CreateTypeFunctionalQuality(data);
        }

        public ResponseDTO<List<TypeFunctionalQuality>> GetTypeFunctionalQuality() => this.model.GetTypeFunctionalQuality();

        public ResponseDTO<TypeFunctionalQuality> UpdateTypeFunctionalQuality(
          TypeFunctionalQuality data)
        {
            return this.model.UpdateTypeFunctionalQuality(data);
        }

        public ResponseDTO<TypeFunctionalQuality> DeleteTypeFunctionalQuality(
          int id)
        {
            return this.model.DeleteTypeFunctionalQuality(id);
        }

        public ResponseDTO<List<TypeFunctionalQuality>> GetTypeFunctionalQualityQuarentine()
        {
            return this.model.GetTypeFunctionalQualityQuarentine();
        }

        public ResponseDTO<CTypeFunctionalQuality> UpdateFunctionalQualityQuarentine(List<TypeFunctionalQuality> data, int quarentine)
        {
            return this.model.UpdateFunctionalQualityQuarentine(data, quarentine);
        }

        public ResponseDTO<CTypeFunctionalQuality> CreateFunctionalQualityQuarentine(List<TypeFunctionalQuality> data)
        {
            return this.model.CreateFunctionalQualityQuarentine(data);
        }
    }
}