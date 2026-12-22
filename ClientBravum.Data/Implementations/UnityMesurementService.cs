using ClientBravum.CommonUtility;
using ClientBravum.Data.Interfaces;
using ClientBravum.Modelo;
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
    public class UnityMesurementService : IUnityMesurementService
    {
        private GetToken token = new GetToken();
        private static UnityMesurementService instance;
        private Connector conn = new Connector("");

        private UnityMesurementService()
        {
        }

        public static UnityMesurementService Instance
        {
            get
            {
                if (UnityMesurementService.instance == null)
                    UnityMesurementService.instance = new UnityMesurementService();
                return UnityMesurementService.instance;
            }
        }

        public ResponseDTO<UnitOfMeasurementDTO> CreateUnityMesurementService(
          UnitOfMeasurementDTO data)
        {
            ResponseDTO<UnitOfMeasurementDTO> responseDto = new ResponseDTO<UnitOfMeasurementDTO>();
            try
            {

                decimal valCoeficiente = decimal.Parse(data.conversionCoefficient.ToString());
                decimal valAdicion = decimal.Parse(data.add.ToString());

                List<SqlParameter> Params = new List<SqlParameter>()
                {
                    new SqlParameter() { ParameterName =  "@IdTipoUnidad", DbType = DbType.Int32, Value = data.idTypeUnityOfMeasure },
                    new SqlParameter() { ParameterName =  "@UnidaddeMedida", DbType = DbType.String, Value = data.initials  },
                    new SqlParameter() { ParameterName =  "@Metrico_Anglosajon", DbType = DbType.Int32, Value = data.metricAnglasajon },
                    new SqlParameter() { ParameterName =  "@CoeficientedeConversion", DbType = DbType.Decimal, Value = valCoeficiente },
                    new SqlParameter() { ParameterName =  "@Descripcion", DbType = DbType.String, Value = data.unitOfMeasurement},
                    new SqlParameter() { ParameterName =  "@Adicion", DbType = DbType.Decimal, Value = valAdicion },
                    new SqlParameter() { ParameterName =  "@Max", DbType = DbType.Int32, Value = data.max },
                    new SqlParameter() { ParameterName =  "@Min", DbType = DbType.Int32, Value = data.min },
                    new SqlParameter() { ParameterName =  "@TieneMaxMin", DbType = DbType.Boolean, Value = data.hasMaxMin }

                };

                DataTable dt = conn.DataInformation("client.SPAGREGA_UNIDAD_DE_MEDIDA", Params);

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

        public ResponseDTO<RUnitOfMeasurementDTO> DeleteUnityMesurementService(
          int id)
        {
            ResponseDTO<RUnitOfMeasurementDTO> responseDto = new ResponseDTO<RUnitOfMeasurementDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SPELIMINA_UNIDAD_DE_MEDIDA(new int?(id));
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

        public ResponseDTO<List<RUnitOfMeasurementDTO>> GetUnitiesMesuremente()
        {
            ResponseDTO<List<RUnitOfMeasurementDTO>> responseDto = new ResponseDTO<List<RUnitOfMeasurementDTO>>();
            List<RUnitOfMeasurementDTO> ofMeasurementDtoList1 = new List<RUnitOfMeasurementDTO>();
            try
            {

                DataTable dt = conn.DataInformation("client.SPLISTA_UNIDADES_MEDIA_TABLA");

                foreach(DataRow item in dt.Rows)
                {
                    RUnitOfMeasurementDTO ofMeasurementDto = new RUnitOfMeasurementDTO();
                    ofMeasurementDto.code = item["Codigo"].ToString();
                    ofMeasurementDto.tableName = item["DescripcionCorta"].ToString();
                    ofMeasurementDto.idUnity = (int)item["IdUnidad"];
                    ofMeasurementDto.idTypeUnityOfMeasure = (int)item["IdTipoUnidadMedia"];
                    ofMeasurementDto.unitOfMeasurement = item["Descripcion"].ToString();
                    ofMeasurementDto.initials = item["Sigla"].ToString();
                    ofMeasurementDto.metricAnglasajon = item["MetricoAnglosajón"].ToString();
                    ofMeasurementDto.conversionCoefficient = (decimal)item["CoeficienteConversion"];
                    ofMeasurementDto.add = Equals(item["Adicion"], null) ? (decimal)0 : (decimal)item["Adicion"];
                    ofMeasurementDto.max = (int)item["Maximo"];
                    ofMeasurementDto.min = (int)item["Minimo"];
                    ofMeasurementDto.hasMaxMin = (bool)item["TieneMaxMin"];
                    ofMeasurementDtoList1.Add(ofMeasurementDto);
                }

               
                responseDto.error = false;
                responseDto.message = "Listado correcto";
                responseDto.token = this.token.Token();
                responseDto.details = ofMeasurementDtoList1;
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<RUnitOfMeasurementDTO> UpdateUnityMesurementService(
          RUnitOfMeasurementDTO data)
        {
            ResponseDTO<RUnitOfMeasurementDTO> responseDto = new ResponseDTO<RUnitOfMeasurementDTO>();
            try
            {

                decimal valCoeficiente = decimal.Parse(data.conversionCoefficient.ToString());
                decimal valAdicion = decimal.Parse(data.add.ToString());

                List<SqlParameter> Params = new List<SqlParameter>()
                {
                    new SqlParameter() { ParameterName =  "@IdUnidad", DbType = DbType.Int32, Value = data.idUnity },
                    new SqlParameter() { ParameterName =  "@UnidaddeMedida", DbType = DbType.String, Value = data.initials  },
                    new SqlParameter() { ParameterName =  "@Metrico_Anglosajon", DbType = DbType.Int32, Value = data.metricAnglasajon },
                    new SqlParameter() { ParameterName =  "@CoeficientedeConversion", DbType = DbType.Decimal, Value = valCoeficiente },
                    new SqlParameter() { ParameterName =  "@Descripcion", DbType = DbType.String, Value = data.unitOfMeasurement},
                    new SqlParameter() { ParameterName =  "@Adicion", DbType = DbType.Decimal, Value = valAdicion },
                    new SqlParameter() { ParameterName =  "@Max", DbType = DbType.Int32, Value = data.max },
                    new SqlParameter() { ParameterName =  "@Min", DbType = DbType.Int32, Value = data.min },
                    new SqlParameter() { ParameterName =  "@TieneMaxMin", DbType = DbType.Boolean, Value = data.hasMaxMin }
                };

                DataTable dt = conn.DataInformation("client.SPEDITA_UNIDAD_MEDIDA", Params);


                responseDto.error = false;
                responseDto.message = "Elemento editado";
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
    }
}

