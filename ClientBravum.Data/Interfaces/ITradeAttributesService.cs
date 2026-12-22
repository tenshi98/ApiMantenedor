using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Interfaces
{
    public interface ITradeAttributesService
    {
        ResponseDTO<List<BranchOfficeDTO>> GetBranches();

        ResponseDTO<BranchOfficeDTO> UpdateBranch(BranchOfficeDTO data);

        ResponseDTO<BranchOfficeDTO> DeleteBranch(int id);
    }
}
