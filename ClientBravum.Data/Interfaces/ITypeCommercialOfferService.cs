using ClientBravum.Object;
using ClientBravum.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientBravum.Data.Interfaces
{
    public interface ITypeCommercialOfferService
    {
        ResponseDTO<List<TradeTypeDTO>> GetListTradeType();
        ResponseDTO<List<CTypeCommercialOfferDTO>> GetTypeCommercialOffer();

        ResponseDTO<CTypeCommercialOfferDTO> UpdateTypeCommercialOffer(
          CTypeCommercialOfferDTO data);

        ResponseDTO<TypeCommercialOfferDTO> CreateTypeCommercialOffer(
          TypeCommercialOfferDTO data);

        ResponseDTO<TypeCommercialOfferDTO> DeleteTypeCommercialOffer(
          int id);

        ResponseDTO<List<CTypeCommercialOfferDTO>> GetTypeCommercialOfferQuarentine();

        ResponseDTO<CTypeCommercialOfferDTO> UpdateTypeCommercialOfferQuarentine(
          List<CTypeCommercialOfferDTO> data, int quarentine);

        ResponseDTO<CTypeCommercialOfferDTO> CreateFunctionalQualityQuarentine(List<CTypeCommercialOfferDTO> data);
    }
}
