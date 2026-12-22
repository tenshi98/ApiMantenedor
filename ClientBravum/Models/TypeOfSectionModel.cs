using ClientBravum.Data.Implementations;
using ClientBravum.Data.Interfaces;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClientBravum.Models
{
    public class TypeOfSectionModel
    {
        private ITypeOfSectionsService model = (ITypeOfSectionsService)TypeOfSectionsService.Instance;

        public ResponseDTO<TypeOfSectionsDTO> CreateTypeOfSection(
          TypeOfSectionsDTO data)
        {
            return this.model.CreateTypeOfSection(data);
        }

        public ResponseDTO<List<CTypeOfSectionsDTO>> ReadTypeOfSection() => this.model.ReadTypeOfSection();

        public ResponseDTO<CTypeOfSectionsDTO> UpdateTypeOfSection(
          CTypeOfSectionsDTO data)
        {
            return this.model.UpdateTypeOfSection(data);
        }

        public ResponseDTO<TypeOfSectionsDTO> DeleteTypeOfSection(int id) => this.model.DeleteTypeOfSection(id);
    }
}