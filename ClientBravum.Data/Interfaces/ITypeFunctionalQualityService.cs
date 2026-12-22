using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Interfaces
{
    public interface ITypeFunctionalQualityService
    {
        ResponseDTO<CTypeFunctionalQuality> CreateTypeFunctionalQuality(
      CTypeFunctionalQuality data);

        ResponseDTO<List<TypeFunctionalQuality>> GetTypeFunctionalQuality();

        ResponseDTO<TypeFunctionalQuality> UpdateTypeFunctionalQuality(
          TypeFunctionalQuality data);

        ResponseDTO<TypeFunctionalQuality> DeleteTypeFunctionalQuality(
          int id);

        ResponseDTO<List<TypeFunctionalQuality>> GetTypeFunctionalQualityQuarentine();

        ResponseDTO<CTypeFunctionalQuality> UpdateFunctionalQualityQuarentine(List<TypeFunctionalQuality> data, int quarentine);

        ResponseDTO<CTypeFunctionalQuality> CreateFunctionalQualityQuarentine(List<TypeFunctionalQuality> data);

    }
}
