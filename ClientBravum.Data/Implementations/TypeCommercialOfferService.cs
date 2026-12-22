using ClientBravum.CommonUtility;
using ClientBravum.Data.Interfaces;
using ClientBravum.Modelo;
using ClientBravum.Object;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Implementations
{
    public class TypeCommercialOfferService : ITypeCommercialOfferService
    {
        private GetToken token = new GetToken();
        private Connector conn = new Connector("");

        private static TypeCommercialOfferService instance;

        private TypeCommercialOfferService()
        {
        }

        public static TypeCommercialOfferService Instance
        {
            get
            {
                if (TypeCommercialOfferService.instance == null)
                    TypeCommercialOfferService.instance = new TypeCommercialOfferService();
                return TypeCommercialOfferService.instance;
            }
        }


        public ResponseDTO<List<TradeTypeDTO>> GetListTradeType()
        {
            ResponseDTO<List<TradeTypeDTO>> responseDto = new ResponseDTO<List<TradeTypeDTO>>();
            List<TradeTypeDTO> tradeTypeList = new List<TradeTypeDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    foreach (var comercialesResult in bravumEntities.SPLISTA_TIPO_COMERCIO().ToList())
                    {
                        TradeTypeDTO commercialOfferDto = new TradeTypeDTO();
                        commercialOfferDto.idTrade = comercialesResult.IdComercio;
                        commercialOfferDto.nameTrade = comercialesResult.NombreComercio;
                        tradeTypeList.Add(commercialOfferDto);
                    }
                }
                responseDto.error = false;
                responseDto.message = "Listado correcto";
                responseDto.token = this.token.Token();
                responseDto.details = tradeTypeList;
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<TypeCommercialOfferDTO> CreateTypeCommercialOffer(
          TypeCommercialOfferDTO data)
        {
            ResponseDTO<TypeCommercialOfferDTO> responseDto = new ResponseDTO<TypeCommercialOfferDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SPCREA_TIPO_OFERTA_COMERCIAL(data.tradeType, 152, data.idLanguage, data.name, data.idTrade, data.quarantine);
                responseDto.error = false;
                responseDto.message = "Elemento creado";
                responseDto.token = this.token.Token();
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<TypeCommercialOfferDTO> DeleteTypeCommercialOffer(
          int id)
        {
            ResponseDTO<TypeCommercialOfferDTO> responseDto = new ResponseDTO<TypeCommercialOfferDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SPELIMINA_TIPO_DE_OFERTA_COMERCIAL(new int?(id));
                responseDto.error = false;
                responseDto.message = "Elemento eliminado";
                responseDto.token = this.token.Token();
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<List<CTypeCommercialOfferDTO>> GetTypeCommercialOffer()
        {
            ResponseDTO<List<CTypeCommercialOfferDTO>> responseDto = new ResponseDTO<List<CTypeCommercialOfferDTO>>();
            List<CTypeCommercialOfferDTO> commercialOfferDtoList1 = new List<CTypeCommercialOfferDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    foreach (SPLISTA_TIPO_OFERTA_COMERCIALES_Result comercialesResult in bravumEntities.SPLISTA_TIPO_OFERTA_COMERCIALES().ToList<SPLISTA_TIPO_OFERTA_COMERCIALES_Result>())
                    {
                        List<CTypeCommercialOfferDTO> commercialOfferDtoList2 = commercialOfferDtoList1;
                        CTypeCommercialOfferDTO commercialOfferDto = new CTypeCommercialOfferDTO();
                        commercialOfferDto.id = comercialesResult.IdOferta;
                        commercialOfferDto.tradeType = comercialesResult.TipoDeComercio;
                        commercialOfferDto.idCountry = (int)comercialesResult.IdPais;
                        commercialOfferDto.idLanguage = comercialesResult.IdIdioma;
                        commercialOfferDto.name = comercialesResult.Nombre;
                        commercialOfferDto.idTrade = comercialesResult.IdComercio;
                        commercialOfferDto.quarantine = comercialesResult.Cuarentena;
                        commercialOfferDtoList2.Add(commercialOfferDto);
                    }
                }
                responseDto.error = false;
                responseDto.message = "Listado correcto";
                responseDto.token = this.token.Token();
                responseDto.details = commercialOfferDtoList1;
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<CTypeCommercialOfferDTO> UpdateTypeCommercialOffer(
          CTypeCommercialOfferDTO data)
        {
            ResponseDTO<CTypeCommercialOfferDTO> responseDto = new ResponseDTO<CTypeCommercialOfferDTO>();
            try
            {

                List<SqlParameter> Params = new List<SqlParameter>()
                {
                    new SqlParameter() { ParameterName =  "@IdOferta", DbType = DbType.Int32, Value = data.id },
                    new SqlParameter() { ParameterName =  "@TipoComercio", DbType = DbType.Int32, Value = data.tradeType  },
                    new SqlParameter() { ParameterName =  "@IdIdioma", DbType = DbType.String, Value = data.idLanguage },
                    new SqlParameter() { ParameterName =  "@Nombre", DbType = DbType.String, Value = data.name },
                    new SqlParameter() { ParameterName =  "@IdComercio", DbType = DbType.Int32, Value = data.idTrade},
                    new SqlParameter() { ParameterName =  "@Cuarentena", DbType = DbType.Int32, Value = data.quarantine },

                };

                DataTable dt = conn.DataInformation("client.SPEDITA_OFERTA_COMERCIAL", Params);


              
                responseDto.error = false;
                responseDto.message = "Elemento actualizado";
                responseDto.token = this.token.Token();
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<List<CTypeCommercialOfferDTO>> GetTypeCommercialOfferQuarentine()
        {
            ResponseDTO<List<CTypeCommercialOfferDTO>> responseDto = new ResponseDTO<List<CTypeCommercialOfferDTO>>();
            List<CTypeCommercialOfferDTO> list = new List<CTypeCommercialOfferDTO>();
            try
            {
                DataTable dt = conn.DataInformation("client.SPLISTA_CUARENTENA_TIPOOFERTA_COMERCIAL");

                foreach(DataRow item in dt.Rows)
                {
                    list.Add(new CTypeCommercialOfferDTO
                    {
                        id = int.Parse(item["IdOferta"].ToString()),
                        tradeType = int.Parse(item["TipoDeComercio"].ToString()),
                        idCountry = int.Parse("152"),
                        idLanguage = item["IdIdioma"].ToString(),
                        name = item["Nombre"].ToString(),
                        quarantine = int.Parse(item["Cuarentena"].ToString())
                    });
                }

                responseDto.error = false;
                responseDto.message = "Listado correcto";
                responseDto.token = this.token.Token();
                responseDto.details = list;
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }


        public ResponseDTO<CTypeCommercialOfferDTO> UpdateTypeCommercialOfferQuarentine(
          List<CTypeCommercialOfferDTO> data, int quarentine)
        {
            ResponseDTO<CTypeCommercialOfferDTO> responseDto = new ResponseDTO<CTypeCommercialOfferDTO>();
            try
            {

                foreach(var item in data)
                {
                    List<SqlParameter> Params = new List<SqlParameter>()
                    {
                        new SqlParameter() { ParameterName =  "@IdOferta", DbType = DbType.Int32, Value = item.id },
                        new SqlParameter() { ParameterName =  "@Cuarentena", DbType = DbType.Int32, Value = quarentine},

                    };

                    DataTable dt = conn.DataInformation("client.SPACTUALIZA_CUARENTENA_OFERTACOMERCIAL", Params);
                }



                responseDto.error = false;
                responseDto.message = "Elemento actualizado";
                responseDto.token = this.token.Token();
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<CTypeCommercialOfferDTO> CreateFunctionalQualityQuarentine(List<CTypeCommercialOfferDTO> data)
        {
            ResponseDTO<CTypeCommercialOfferDTO> response = new ResponseDTO<CTypeCommercialOfferDTO>();

            try
            {
                var tam = data.Count;
                var newElement = data[tam - 1];
                data.RemoveAt(tam - 1);

                foreach (var element in data)
                {
                    DeleteTypeCommercialOffer(element.id);
                }

                //CREA NUEVO REGISTRO
                TypeCommercialOfferDTO item = new TypeCommercialOfferDTO();
                item.tradeType = newElement.tradeType;
                item.idCountry = 152;
                item.idLanguage = newElement.idLanguage;
                item.name = newElement.name;
                item.idTrade = 0;
                item.quarantine = 1;

                CreateTypeCommercialOffer(item);

            }
            catch (Exception ex)
            {
                response.error = true;
                response.message = ex.ToString();
                response.token = Guid.NewGuid().ToString();
            }

            return response;
        }
    }
}
