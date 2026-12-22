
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
    public class TableOfTableService : ITableOfTableService
    {
        private static TableOfTableService instance;
        private GetToken token = new GetToken();
        private Connector conn = new Connector("");

        private TableOfTableService()
        {
        }

        public static TableOfTableService Instance
        {
            get
            {
                if (TableOfTableService.instance == null)
                    TableOfTableService.instance = new TableOfTableService();
                return TableOfTableService.instance;
            }
        }

        public ResponseDTO<List<TableNameDTO>> IdTables()
        {

            ResponseDTO<List<TableNameDTO>> responseDto = new ResponseDTO<List<TableNameDTO>>();
            List<TableNameDTO> ids = new List<TableNameDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    var listIds = bravumEntities.SPLISTA_TIPO_ID_TABLA_DE_TABLA().ToList();

                    foreach(var item in listIds)
                    {
                        ids.Add(new TableNameDTO
                        {
                            idTable = item.Codigo.ToString(),
                            nameTable = item.DescripcionCorta
                        });;
                    }

                    responseDto.error = false;
                    responseDto.message = "Elemento creado";
                    responseDto.token = this.token.Token();
                    responseDto.details = ids;
                }
                    
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<TableOfTableDTO> CreateTableOfTable(
          TableOfTableDTO data)
        {
            ResponseDTO<TableOfTableDTO> responseDto = new ResponseDTO<TableOfTableDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SPCREA_TABLA_TABLA(new int?(data.idTable), data.idLenguage, data.code, data.shortDescription, data.longDescription,
                        data.value1, data.value2);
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

        public ResponseDTO<CTableOfTableDTO> DeleteTableOfTable(int id)
        {
            ResponseDTO<CTableOfTableDTO> responseDto = new ResponseDTO<CTableOfTableDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SPELIMINAR_ELEMENTO_TABLA_DE_TABLA(new int?(id));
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

        public ResponseDTO<List<CTableOfTableDTO>> GetTableOfTable()
        {
            ResponseDTO<List<CTableOfTableDTO>> responseDto = new ResponseDTO<List<CTableOfTableDTO>>();
            List<CTableOfTableDTO> ctableOfTableDtoList1 = new List<CTableOfTableDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    foreach (SPLISTA_TABLA_TABLA_Result tablaTablaResult in bravumEntities.SPLISTA_TABLA_TABLA().ToList<SPLISTA_TABLA_TABLA_Result>())
                    {
                        List<CTableOfTableDTO> ctableOfTableDtoList2 = ctableOfTableDtoList1;
                        CTableOfTableDTO ctableOfTableDto = new CTableOfTableDTO();
                        ctableOfTableDto.id = tablaTablaResult.IdRegistro;
                        ctableOfTableDto.idTable = tablaTablaResult.IdTabla;
                        ctableOfTableDto.idLenguage = tablaTablaResult.IdIdioma;
                        ctableOfTableDto.code = tablaTablaResult.Codigo;
                        ctableOfTableDto.shortDescription = tablaTablaResult.DescripcionCorta;
                        ctableOfTableDto.longDescription = tablaTablaResult.DescripcionLarga;
                        ctableOfTableDto.value1 = tablaTablaResult.Valor1;
                        ctableOfTableDto.value2 = tablaTablaResult.Valor2;
                        ctableOfTableDtoList2.Add(ctableOfTableDto);
                    }
                }
                responseDto.error = false;
                responseDto.message = "Listado correcto";
                responseDto.token = this.token.Token();
                responseDto.details = ctableOfTableDtoList1;
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<List<CTableOfTableDTO>> GetTableOfTable(int id)
        {
            ResponseDTO<List<CTableOfTableDTO>> responseDto = new ResponseDTO<List<CTableOfTableDTO>>();
            List<CTableOfTableDTO> ctableOfTableDtoList1 = new List<CTableOfTableDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    foreach (SPLISTA_TABLA_TABLA_POR_ID_Result tablaPorIdResult in bravumEntities.SPLISTA_TABLA_TABLA_POR_ID(new int?(id)).ToList<SPLISTA_TABLA_TABLA_POR_ID_Result>())
                    {
                        List<CTableOfTableDTO> ctableOfTableDtoList2 = ctableOfTableDtoList1;
                        CTableOfTableDTO ctableOfTableDto = new CTableOfTableDTO();
                        ctableOfTableDto.id = tablaPorIdResult.IdRegistro;
                        ctableOfTableDto.idTable = tablaPorIdResult.IdTabla;
                        ctableOfTableDto.idLenguage = tablaPorIdResult.IdIdioma;
                        ctableOfTableDto.code = tablaPorIdResult.Codigo;
                        ctableOfTableDto.shortDescription = tablaPorIdResult.DescripcionCorta;
                        ctableOfTableDto.longDescription = tablaPorIdResult.DescripcionLarga;
                        ctableOfTableDto.value1 = tablaPorIdResult.Valor1;
                        ctableOfTableDto.value2 = tablaPorIdResult.Valor2;
                        ctableOfTableDtoList2.Add(ctableOfTableDto);
                    }
                }
                responseDto.error = false;
                responseDto.message = "Listado correcto";
                responseDto.token = this.token.Token();
                responseDto.details = ctableOfTableDtoList1;
            }
            catch (Exception ex)
            {
                responseDto.error = true;
                responseDto.message = ex.Message;
                responseDto.token = this.token.Token();
            }
            return responseDto;
        }

        public ResponseDTO<CTableOfTableDTO> UpdateTableOfTable(
          CTableOfTableDTO data)
        {
            ResponseDTO<CTableOfTableDTO> responseDto = new ResponseDTO<CTableOfTableDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SPACTUALIZA_TABLA_TABLA(new int?(data.id), new int?(data.idTable), data.idLenguage, data.code, data.shortDescription, data.longDescription,
                        data.value1, data.value2);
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

        public bool countElements(int id) 
        {
            bool response = false;
            try
            {
                List<SqlParameter> Params = new List<SqlParameter>()
                {
                    new SqlParameter() { ParameterName =  "@IdTipoUnidad", DbType = DbType.Int32, Value = id }

                };
                DataTable dt = conn.DataInformation("[client].[SPCOUNT_UNIDADES_MEDIDA]", Params);

                int count = (int)dt.Rows[0]["Valor"];

                if(count == 0)
                {
                    response = true;
                }


                return response;
            }
            catch (Exception ex)
            {
                return response;
            }
            return response;
        }
    }
}

