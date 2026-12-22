using ClientBravum.Data.Interfaces;
using ClientBravum.Modelo;
using ClientBravum.Object;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Implementations
{
    public class QuarantineService : IQuarantineService
    {
        private static QuarantineService instance;

        private QuarantineService()
        {
        }

        public static QuarantineService Instance
        {
            get
            {
                if (QuarantineService.instance == null)
                    QuarantineService.instance = new QuarantineService();
                return QuarantineService.instance;
            }
        }

        public List<QuarantineDTO> ListaElementosCuatena()
        {
            List<QuarantineDTO> quarantineDtoList = new List<QuarantineDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    ObjectResult<splista_cuarentena_cualidades_funcionales_Result> objectResult1 = bravumEntities.splista_cuarentena_cualidades_funcionales();
                    ObjectResult<splista_cuarentena_tipo_categoria_Result> objectResult2 = bravumEntities.splista_cuarentena_tipo_categoria();
                    foreach (splista_cuarentena_cualidades_funcionales_Result funcionalesResult in objectResult1)
                        quarantineDtoList.Add(new QuarantineDTO()
                        {
                            idElement = funcionalesResult.IdCualidad,
                            name = funcionalesResult.Nombre,
                            idTable = 1
                        });
                    foreach (splista_cuarentena_tipo_categoria_Result tipoCategoriaResult in objectResult2)
                        quarantineDtoList.Add(new QuarantineDTO()
                        {
                            idElement = tipoCategoriaResult.IdRegistro,
                            name = tipoCategoriaResult.Nombre,
                            idTable = 2
                        });
                }
            }
            catch (Exception ex)
            {
            }
            return quarantineDtoList;
        }

        public bool EditElements(List<CQuarantineDTO> data)
        {
            try
            {
                List<CQuarantineDTO> list1 = data.Where<CQuarantineDTO>((Func<CQuarantineDTO, bool>)(x => x.idTable == 1)).ToList<CQuarantineDTO>();
                List<CQuarantineDTO> list2 = data.Where<CQuarantineDTO>((Func<CQuarantineDTO, bool>)(x => x.idTable == 2)).ToList<CQuarantineDTO>();
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    foreach (CQuarantineDTO cquarantineDto in list1)
                        bravumEntities.spedita_cuarentena(new int?(cquarantineDto.idElement), new int?(cquarantineDto.status));
                    foreach (CQuarantineDTO cquarantineDto in list2)
                        bravumEntities.spedita_cuarentena_categoria(new int?(cquarantineDto.idElement), new int?(cquarantineDto.status));
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
    }
}
