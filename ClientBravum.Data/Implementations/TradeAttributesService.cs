using ClientBravum.CommonUtility;
using ClientBravum.Data.Interfaces;
using ClientBravum.Modelo;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Implementations
{
    public class TradeAttributesService : ITradeAttributesService
    {
        private GetToken token = new GetToken();
        private static TradeAttributesService instance;

        private TradeAttributesService()
        {
        }

        public static TradeAttributesService Instance
        {
            get
            {
                if (TradeAttributesService.instance == null)
                    TradeAttributesService.instance = new TradeAttributesService();
                return TradeAttributesService.instance;
            }
        }

        public ResponseDTO<List<BranchOfficeDTO>> GetBranches()
        {
            ResponseDTO<List<BranchOfficeDTO>> responseDto = new ResponseDTO<List<BranchOfficeDTO>>();
            List<BranchOfficeDTO> branchOfficeDtoList = new List<BranchOfficeDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    foreach (AtributosComercio atributosComercio in bravumEntities.AtributosComercio.ToList<AtributosComercio>())
                    {
                        AtributosComercio item = atributosComercio;
                        List<BranchHoursDTO> branchHoursDtoList = new List<BranchHoursDTO>();
                        List<Horarios_Sucursal> list = bravumEntities.Horarios_Sucursal.Where(x => x.IdSucursal == item.IdRegistro).ToList<Horarios_Sucursal>();
                        int num = 0;
                        foreach (Horarios_Sucursal horariosSucursal in list)
                        {
                            List<DaysDTO> daysDtoList1 = new List<DaysDTO>();
                            daysDtoList1.Add(new DaysDTO()
                            {
                                day = "L",
                                value = horariosSucursal.Lunes.Value
                            });
                            List<DaysDTO> daysDtoList2 = daysDtoList1;
                            DaysDTO daysDto1 = new DaysDTO();
                            daysDto1.day = "M";
                            bool? nullable1 = horariosSucursal.Martes;
                            daysDto1.value = nullable1.Value;
                            daysDtoList2.Add(daysDto1);
                            List<DaysDTO> daysDtoList3 = daysDtoList1;
                            DaysDTO daysDto2 = new DaysDTO();
                            daysDto2.day = "MI";
                            nullable1 = horariosSucursal.Miercoles;
                            daysDto2.value = nullable1.Value;
                            daysDtoList3.Add(daysDto2);
                            List<DaysDTO> daysDtoList4 = daysDtoList1;
                            DaysDTO daysDto3 = new DaysDTO();
                            daysDto3.day = "J";
                            nullable1 = horariosSucursal.Jueves;
                            daysDto3.value = nullable1.Value;
                            daysDtoList4.Add(daysDto3);
                            List<DaysDTO> daysDtoList5 = daysDtoList1;
                            DaysDTO daysDto4 = new DaysDTO();
                            daysDto4.day = "V";
                            bool? nullable2 = horariosSucursal.Viernes;
                            daysDto4.value = nullable2.Value;
                            daysDtoList5.Add(daysDto4);
                            List<DaysDTO> daysDtoList6 = daysDtoList1;
                            DaysDTO daysDto5 = new DaysDTO();
                            daysDto5.day = "S";
                            nullable2 = horariosSucursal.Sabado;
                            daysDto5.value = nullable2.Value;
                            daysDtoList6.Add(daysDto5);
                            List<DaysDTO> daysDtoList7 = daysDtoList1;
                            DaysDTO daysDto6 = new DaysDTO();
                            daysDto6.day = "D";
                            nullable2 = horariosSucursal.Domingo;
                            daysDto6.value = nullable2.Value;
                            daysDtoList7.Add(daysDto6);
                            branchHoursDtoList.Add(new BranchHoursDTO()
                            {
                                index = num,
                                timeStart = horariosSucursal.HoraInicio,
                                timeEnd = horariosSucursal.HoraFin,
                                days = daysDtoList1
                            });
                            ++num;
                        }
                    }
                }
                responseDto.error = false;
                responseDto.message = "Listado correcto";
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

        public ResponseDTO<BranchOfficeDTO> UpdateBranch(BranchOfficeDTO data)
        {
            ResponseDTO<BranchOfficeDTO> responseDto = new ResponseDTO<BranchOfficeDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                {
                    AtributosComercio entity1 = new AtributosComercio();
                    entity1.IdRegistro = data.idBranch;
                    entity1.IdComercio = data.idCommerce;
                    entity1.NombreSucursal = data.nameBranch;
                    entity1.Aforo = data.capacity;
                    entity1.NumerodeMesas = data.tables;
                    entity1.ReparticionPropina = data.tipRepartition;
                    entity1.EstadoenlaPlataforma = data.stateInPlatform;
                    entity1.Delivery = data.delivery;
                    entity1.TakeAway = data.takeAway;
                    entity1.EstacionamientoPropio = data.ownParking;
                    entity1.Terraza = data.terrace;
                    entity1.PetFriendly = data.petFriendly;
                    entity1.DietasEspeciales = data.specialDiets;
                    entity1.MediosdePago = data.paymentMethodts;
                    entity1.Imagen = data.image;
                    entity1.ImagenxSucursal = data.imagexBranch;
                    bravumEntities.AtributosComercio.Add(entity1);
                    bravumEntities.Entry<AtributosComercio>(entity1).State = EntityState.Modified;
                    bravumEntities.SaveChanges();
                    bravumEntities.SPELIMINA_HORARIOS(new int?(data.idBranch));
                    List<BranchHoursDTO> branchHoursDtoList = new List<BranchHoursDTO>();
                    foreach (BranchHoursDTO hour in data.hours)
                    {
                        Horarios_Sucursal entity2 = new Horarios_Sucursal();
                        entity2.IdSucursal = new int?(data.idBranch);
                        entity2.HoraInicio = hour.timeStart;
                        entity2.HoraFin = hour.timeEnd;
                        entity2.Estatus = new bool?(true);
                        foreach (DaysDTO day in hour.days)
                        {
                            switch (day.day)
                            {
                                case "D":
                                    entity2.Domingo = new bool?(day.value);
                                    continue;
                                case "J":
                                    entity2.Jueves = new bool?(day.value);
                                    continue;
                                case "L":
                                    entity2.Lunes = new bool?(day.value);
                                    continue;
                                case "M":
                                    entity2.Martes = new bool?(day.value);
                                    continue;
                                case "MI":
                                    entity2.Miercoles = new bool?(day.value);
                                    continue;
                                case "S":
                                    entity2.Sabado = new bool?(day.value);
                                    continue;
                                case "V":
                                    entity2.Viernes = new bool?(day.value);
                                    continue;
                                default:
                                    continue;
                            }
                        }
                        bravumEntities.Horarios_Sucursal.Add(entity2);
                        bravumEntities.SaveChanges();
                    }
                }
                responseDto.error = false;
                responseDto.message = "Listado correcto";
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

        public ResponseDTO<BranchOfficeDTO> DeleteBranch(int id)
        {
            ResponseDTO<BranchOfficeDTO> responseDto = new ResponseDTO<BranchOfficeDTO>();
            try
            {
                using (BravumEntities bravumEntities = new BravumEntities())
                    bravumEntities.SPELIMINA_SUCURSAL(new int?(id));
                responseDto.error = false;
                responseDto.message = "Sucursal eliminada";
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
