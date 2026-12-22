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
    public class QuarantineModel
    {
        private IQuarantineService model = (IQuarantineService)QuarantineService.Instance;

        public List<QuarantineDTO> listaElementos() => this.model.ListaElementosCuatena();

        public bool EditElements(List<CQuarantineDTO> data) => this.model.EditElements(data);
    }
}