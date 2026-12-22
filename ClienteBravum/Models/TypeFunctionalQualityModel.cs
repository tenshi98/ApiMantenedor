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
    }
}