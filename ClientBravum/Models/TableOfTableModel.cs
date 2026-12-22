using ClientBravum.Data.Implementations;
using ClientBravum.Data.Interfaces;
using ClientBravum.Object;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClientBravum.Models
{
    public class TableOfTableModel
    {
        private ITableOfTableService model = (ITableOfTableService)TableOfTableService.Instance;

        public ResponseDTO<List<TableNameDTO>> IdTables() => this.model.IdTables();
        public ResponseDTO<List<CTableOfTableDTO>> GetTableOfTable() => this.model.GetTableOfTable();

        public ResponseDTO<List<CTableOfTableDTO>> GetTableOfTable(int id) => this.model.GetTableOfTable(id);

        public ResponseDTO<TableOfTableDTO> CreateTableOfTable(
          TableOfTableDTO data)
        {
            return this.model.CreateTableOfTable(data);
        }

        public ResponseDTO<CTableOfTableDTO> UpdateTableOfTable(
          CTableOfTableDTO data)
        {
            return this.model.UpdateTableOfTable(data);
        }

        public ResponseDTO<CTableOfTableDTO> DeleteTableOfTable(int id) => this.model.DeleteTableOfTable(id);

        public bool countElements(int id) => this.model.countElements(id);

    }
}