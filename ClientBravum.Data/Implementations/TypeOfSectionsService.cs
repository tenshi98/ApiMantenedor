using ClientBravum.CommonUtility;
using ClientBravum.Data.Interfaces;
using ClientBravum.Modelo;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Implementations
{
    public class TypeOfSectionsService : ITypeOfSectionsService
    {
        private GetToken token = new GetToken();
        private static TypeOfSectionsService instance;

        private TypeOfSectionsService()
        {
        }

        public static TypeOfSectionsService Instance
        {
            get
            {
                if (TypeOfSectionsService.instance == null)
                    TypeOfSectionsService.instance = new TypeOfSectionsService();
                return TypeOfSectionsService.instance;
            }
        }

        public ResponseDTO<TypeOfSectionsDTO> CreateTypeOfSection(
          TypeOfSectionsDTO data)
        {
            ResponseDTO<TypeOfSectionsDTO> responseDto = new ResponseDTO<TypeOfSectionsDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SPCREA_TIPO_SECCIONES(data.idLanguage, new int?(data.tradeType), new int?(int.Parse(data.ubication)), data.name, data.quarantine, data.iconOn, data.iconOff);
                responseDto.error = false;
                responseDto.message = "Elemento Creado";
                responseDto.token = this.token.Token();
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.ToString();
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<TypeOfSectionsDTO> DeleteTypeOfSection(int id)
        {
            ResponseDTO<TypeOfSectionsDTO> responseDto = new ResponseDTO<TypeOfSectionsDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SPELIMINA_TIPO_SECCIONES(new int?(id));
                responseDto.error = false;
                responseDto.message = "Elemento elimando";
                responseDto.token = this.token.Token();
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.ToString();
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<List<CTypeOfSectionsDTO>> ReadTypeOfSection()
        {
            ResponseDTO<List<CTypeOfSectionsDTO>> responseDto = new ResponseDTO<List<CTypeOfSectionsDTO>>();
            List<CTypeOfSectionsDTO> ctypeOfSectionsDtoList1 = new List<CTypeOfSectionsDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    foreach (SPLISTA_TIPO_SECCIONES_Result tipoSeccionesResult in bravumEntities.SPLISTA_TIPO_SECCIONES())
                    {
                        List<CTypeOfSectionsDTO> ctypeOfSectionsDtoList2 = ctypeOfSectionsDtoList1;
                        CTypeOfSectionsDTO ctypeOfSectionsDto = new CTypeOfSectionsDTO();
                        ctypeOfSectionsDto.idSection = tipoSeccionesResult.IdSeccion;
                        int num = tipoSeccionesResult.IdIdioma;
                        ctypeOfSectionsDto.idLanguage = num.ToString();
                        ctypeOfSectionsDto.tradeType = tipoSeccionesResult.TipoComercio;
                        ctypeOfSectionsDto.ubication = tipoSeccionesResult.Nombre;
                        num = tipoSeccionesResult.Cuarentena;
                        ctypeOfSectionsDto.quarantine = num.ToString();
                        ctypeOfSectionsDto.iconOn = tipoSeccionesResult.IconoOn;
                        ctypeOfSectionsDto.iconOff = tipoSeccionesResult.IconoOff;
                        ctypeOfSectionsDtoList2.Add(ctypeOfSectionsDto);
                    }
                }
                responseDto.error = false;
                responseDto.message = "Elementos listados";
                responseDto.token = this.token.Token();
                responseDto.details = ctypeOfSectionsDtoList1;
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.ToString();
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<CTypeOfSectionsDTO> UpdateTypeOfSection(
          CTypeOfSectionsDTO data)
        {
            ResponseDTO<CTypeOfSectionsDTO> responseDto = new ResponseDTO<CTypeOfSectionsDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SPEDITA_TIPO_SECCIONES(new int?(data.idSection), data.idLanguage, new int?(data.tradeType), new int?(int.Parse(data.ubication)), data.name, data.quarantine, data.iconOn, data.iconOff);
                responseDto.error = false;
                responseDto.message = "Elemento editado";
                responseDto.token = this.token.Token();
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.ToString();
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }
    }
}
