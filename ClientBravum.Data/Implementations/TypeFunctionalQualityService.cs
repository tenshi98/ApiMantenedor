using ClientBravum.CommonUtility;
using ClientBravum.Data.Interfaces;
using ClientBravum.Modelo;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Implementations
{
    public class TypeFunctionalQualityService : ITypeFunctionalQualityService
    {
        private static TypeFunctionalQualityService instance;
        private Connector conn = new Connector("");
        private TypeFunctionalQualityService()
        {
        }

        public static TypeFunctionalQualityService Instance
        {
            get
            {
                if (TypeFunctionalQualityService.instance == null)
                    TypeFunctionalQualityService.instance = new TypeFunctionalQualityService();
                return TypeFunctionalQualityService.instance;
            }
        }

        public ResponseDTO<CTypeFunctionalQuality> CreateTypeFunctionalQuality(
          CTypeFunctionalQuality data)
        {
            ResponseDTO<CTypeFunctionalQuality> responseDto = new ResponseDTO<CTypeFunctionalQuality>();
            try
            {
                int num = object.Equals((object)data.allergen, (object)true) ? 1 : 0;
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SPCREA_TIPO_CUALIDAD(new int?(data.idTypeTrade), data.idLanguage, data.name, new int?(data.searchable), new int?(num), "", new int?(data.idUnitMeasurement));
                responseDto.error = false;
                responseDto.message = "Elemento creado";
                responseDto.token = Guid.NewGuid().ToString();
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.ToString();
                responseDto.token = Guid.NewGuid().ToString();
            }
            return responseDto;
        }

        public ResponseDTO<TypeFunctionalQuality> DeleteTypeFunctionalQuality(
          int id)
        {
            ResponseDTO<TypeFunctionalQuality> responseDto = new ResponseDTO<TypeFunctionalQuality>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SPELIMINA_TIPO_CUALIDAD(new int?(id));
                responseDto.error = false;
                responseDto.message = "Elemento eliminado.";
                responseDto.token = Guid.NewGuid().ToString();
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.ToString();
                responseDto.token = Guid.NewGuid().ToString();
            }
            return responseDto;
        }

        public ResponseDTO<List<TypeFunctionalQuality>> GetTypeFunctionalQuality()
        {
            ResponseDTO<List<TypeFunctionalQuality>> responseDto = new ResponseDTO<List<TypeFunctionalQuality>>();
            List<TypeFunctionalQuality> functionalQualityList1 = new List<TypeFunctionalQuality>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    foreach (SPLISTA_TIPO_CUALIDADES_Result cualidadesResult in bravumEntities.SPLISTA_TIPO_CUALIDADES())
                    {
                        // ISSUE: object of a compiler-generated type is created
                        // ISSUE: variable of a compiler-generated type
                        TypeFunctionalQualityService cDisplayClass60 = new TypeFunctionalQualityService();
                        // ISSUE: reference to a compiler-generated field
                        ParameterExpression parameterExpression1;
                        // ISSUE: reference to a compiler-generated field
                        // ISSUE: method reference
                        TabladeTablas tabladeTablas1 = bravumEntities.TabladeTablas.Where(x => x.IdTabla == 15 && x.Codigo == cualidadesResult.IdTipoUnidaddeMedida.ToString()).FirstOrDefault();
                        ParameterExpression parameterExpression2;
                        // ISSUE: reference to a compiler-generated field
                        // ISSUE: method reference
                        TabladeTablas tabladeTablas2 = bravumEntities.TabladeTablas.Where(x => x.IdTabla == 9 && x.Codigo == cualidadesResult.TipodeComercio.ToString()).FirstOrDefault();
                        // ISSUE: reference to a compiler-generated field
                        bool flag = object.Equals((object)cualidadesResult.Alergeno, (object)1);
                        List<TypeFunctionalQuality> functionalQualityList2 = functionalQualityList1;
                        TypeFunctionalQuality functionalQuality = new TypeFunctionalQuality();
                        // ISSUE: reference to a compiler-generated field
                        functionalQuality.id = cualidadesResult.IdCualidad;
                        functionalQuality.tradeName = Equals(tabladeTablas2, null) ? "" : tabladeTablas2.DescripcionCorta;
                        // ISSUE: reference to a compiler-generated field
                        functionalQuality.idTypeTrade = cualidadesResult.TipodeComercio;
                        // ISSUE: reference to a compiler-generated field
                        functionalQuality.idLanguage = cualidadesResult.IdIdioma;
                        // ISSUE: reference to a compiler-generated field
                        functionalQuality.name = cualidadesResult.Nombre;
                        // ISSUE: reference to a compiler-generated field
                        functionalQuality.searchable = cualidadesResult.Buscable;
                        functionalQuality.allergen = flag;
                        // ISSUE: reference to a compiler-generated field
                        functionalQuality.logo = cualidadesResult.Logo;
                        // ISSUE: reference to a compiler-generated field
                        functionalQuality.idUnitMeasurement = cualidadesResult.Id.Value;
                        functionalQuality.unitMeasurementName = object.Equals((object)tabladeTablas1, (object)null) ? "" : tabladeTablas1.DescripcionCorta;
                        functionalQualityList2.Add(functionalQuality);
                    }
                }
                responseDto.error = false;
                responseDto.message = "Listado correcto";
                responseDto.token = Guid.NewGuid().ToString();
                responseDto.details = functionalQualityList1;
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.ToString();
                responseDto.token = Guid.NewGuid().ToString();
            }
            return responseDto;
        }

        public ResponseDTO<TypeFunctionalQuality> UpdateTypeFunctionalQuality(
          TypeFunctionalQuality data)
        {
            ResponseDTO<TypeFunctionalQuality> responseDto = new ResponseDTO<TypeFunctionalQuality>();
            try
            {
                //List<SqlParameter> Params = new List<SqlParameter>()
                //    {
                //        new SqlParameter() { ParameterName =  "@IdTipoFuncionalidad", DbType = DbType.Int32, Value = data.id },
                //        new SqlParameter() { ParameterName =  "@IdTipoComercio", DbType = DbType.String, Value = data.idTypeTrade  },
                //        new SqlParameter() { ParameterName =  "@IdIdioma", DbType = DbType.String, Value = data.idLanguage  },
                //        new SqlParameter() { ParameterName =  "@Nombre", DbType = DbType.String, Value = data.name  },
                //        new SqlParameter() { ParameterName =  "@Buscable", DbType = DbType.String, Value = data.searchable  },
                //        new SqlParameter() { ParameterName =  "@Alergeno", DbType = DbType.String, Value = data.allergen  },
                //        new SqlParameter() { ParameterName =  "@Logo", DbType = DbType.String, Value = ""  },
                //        new SqlParameter() { ParameterName =  "@IdUnidad", DbType = DbType.String, Value = data.idUnitMeasurement  },
                //    };

                //DataTable dt = conn.DataInformation("SPEDITA_TIPO_CUALIDAD", Params);

                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    int num = object.Equals((object)data.allergen, (object)true) ? 1 : 0;
                    bravumEntities.SPEDITA_TIPO_CUALIDAD(new int?(data.id), new int?(data.idTypeTrade), data.idLanguage, data.name, new int?(data.searchable), new int?(num), "", new int?(data.idUnitMeasurement));
                }
                responseDto.error = false;
                responseDto.message = "Elemento editado.";
                responseDto.token = Guid.NewGuid().ToString();
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.ToString();
                responseDto.token = Guid.NewGuid().ToString();
            }
            return responseDto;
        }


        public ResponseDTO<List<TypeFunctionalQuality>> GetTypeFunctionalQualityQuarentine()
        {
            ResponseDTO<List<TypeFunctionalQuality>> response = new ResponseDTO<List<TypeFunctionalQuality>>();
            List<TypeFunctionalQuality> list = new List<TypeFunctionalQuality>();
            try
            {
                DataTable dt = conn.DataInformation("client.SPLISTA_TIPOCUALIDADES_FUNCIONALES_CUARENTENA");

                foreach (DataRow item in dt.Rows)
                {
                    list.Add(new TypeFunctionalQuality
                    {
                        id = int.Parse(item["IdCualidad"].ToString()),
                        idTypeTrade = int.Parse(item["TipodeComercio"].ToString()),
                        tradeName = item["Comercio"].ToString(),
                        idLanguage = item["IdIdioma"].ToString(),
                        name = item["Nombre"].ToString(),
                        searchable = int.Parse(item["Buscable"].ToString()),
                        allergen = Equals(item["Alergeno"], 1) ? true : false,
                        logo = "",
                        idUnitMeasurement = (int)item["IdTipoUnidaddeMedida"],
                        unitMeasurementName = item["UnidadDeMedida"].ToString()
                    });
                }

                response.error = false;
                response.message = "Listado correcto";
                response.token = Guid.NewGuid().ToString();
                response.details = list;
            }
            catch (Exception ex)
            {
                response.error = true;
                response.message = ex.ToString();
                response.token = Guid.NewGuid().ToString();
            }
            return response;
        }

        public ResponseDTO<CTypeFunctionalQuality> UpdateFunctionalQualityQuarentine(List<TypeFunctionalQuality> data, int quarentine)
        {
            ResponseDTO<CTypeFunctionalQuality> response = new ResponseDTO<CTypeFunctionalQuality>();

            try
            {
                foreach (var item in data)
                {
                    List<SqlParameter> Params = new List<SqlParameter>()
                    {
                        new SqlParameter() { ParameterName =  "@IdTipoCualidad", DbType = DbType.Int32, Value = item.id },
                        new SqlParameter() { ParameterName =  "@Cuarentena", DbType = DbType.String, Value = quarentine  },
                    };

                    DataTable dt = conn.DataInformation("client.SPACTULIZA_CUARENTENA_TIPOCUALIDADES", Params);
                }

            }
            catch (Exception ex)
            {
                response.error = true;
                response.message = ex.ToString();
                response.token = Guid.NewGuid().ToString();
            }

            return response;
        }

        public ResponseDTO<CTypeFunctionalQuality> CreateFunctionalQualityQuarentine(List<TypeFunctionalQuality> data)
        {
            ResponseDTO<CTypeFunctionalQuality> response = new ResponseDTO<CTypeFunctionalQuality>();

            try
            {
                var tam = data.Count;
                var newElement = data[tam - 1];
                data.RemoveAt(tam - 1);

                foreach (var element in data)
                {
                    DeleteTypeFunctionalQuality(element.id);
                }

                //CREA NUEVO REGISTRO
                CTypeFunctionalQuality item = new CTypeFunctionalQuality();
                item.idTypeTrade = newElement.idTypeTrade;
                item.idLanguage = newElement.idLanguage;
                item.name = newElement.name;
                item.searchable = newElement.searchable;
                item.allergen = newElement.allergen;
                item.idUnitMeasurement = newElement.idUnitMeasurement;

                CreateTypeFunctionalQuality(item);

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

