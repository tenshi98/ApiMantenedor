using ClientBravum.Object;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Interfaces
{
    public interface ITableOfTableService
    {
        ResponseDTO<List<TableNameDTO>> IdTables();
        ResponseDTO<List<CTableOfTableDTO>> GetTableOfTable();

        ResponseDTO<List<CTableOfTableDTO>> GetTableOfTable(int id);

        ResponseDTO<TableOfTableDTO> CreateTableOfTable(TableOfTableDTO data);

        ResponseDTO<CTableOfTableDTO> UpdateTableOfTable(
          CTableOfTableDTO data);

        ResponseDTO<CTableOfTableDTO> DeleteTableOfTable(int id);

        bool countElements(int id);
    }
}
