using ClientBravum.Object;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Interfaces
{
    public interface  IQuarantineService
    {
        List<QuarantineDTO> ListaElementosCuatena();

        bool EditElements(List<CQuarantineDTO> data);
    }
}
