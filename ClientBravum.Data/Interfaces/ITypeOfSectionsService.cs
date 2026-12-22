using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Interfaces
{
    public interface ITypeOfSectionsService
    {
        ResponseDTO<TypeOfSectionsDTO> CreateTypeOfSection(
      TypeOfSectionsDTO data);

        ResponseDTO<List<CTypeOfSectionsDTO>> ReadTypeOfSection();

        ResponseDTO<CTypeOfSectionsDTO> UpdateTypeOfSection(
          CTypeOfSectionsDTO data);

        ResponseDTO<TypeOfSectionsDTO> DeleteTypeOfSection(int id);
    }
}
