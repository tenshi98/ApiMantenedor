using ClientBravum.Data.Implementations;
using ClientBravum.Data.Interfaces;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClientBravum.Models
{
    public class BranchModel
    {
        private ITradeAttributesService model = (ITradeAttributesService)TradeAttributesService.Instance;

        public ResponseDTO<List<BranchOfficeDTO>> GetBranches() => this.model.GetBranches();

        public ResponseDTO<BranchOfficeDTO> UpdateBranch(BranchOfficeDTO data) => this.model.UpdateBranch(data);

        public ResponseDTO<BranchOfficeDTO> DeleteBranch(int id) => this.model.DeleteBranch(id);
    }
}