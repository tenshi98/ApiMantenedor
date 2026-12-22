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
    public class TypeCommercialOfferModel
    {
        private ITypeCommercialOfferService model = (ITypeCommercialOfferService)TypeCommercialOfferService.Instance;

        public ResponseDTO<List<CTypeCommercialOfferDTO>> GetTypeCommercialOffer() => this.model.GetTypeCommercialOffer();

        public ResponseDTO<CTypeCommercialOfferDTO> UpdateTypeCommercialOffer(
          CTypeCommercialOfferDTO data)
        {
            return this.model.UpdateTypeCommercialOffer(data);
        }

        public ResponseDTO<TypeCommercialOfferDTO> CreateTypeCommercialOffer(
          TypeCommercialOfferDTO data)
        {
            return this.model.CreateTypeCommercialOffer(data);
        }

        public ResponseDTO<TypeCommercialOfferDTO> DeleteTypeCommercialOffer(
          int id)
        {
            return this.model.DeleteTypeCommercialOffer(id);
        }

        public ResponseDTO<List<TradeTypeDTO>> GetListTradeType()
        {
            return this.model.GetListTradeType();
        }

        public ResponseDTO<List<CTypeCommercialOfferDTO>> GetTypeCommercialOfferQuarentine()
        {
            return this.model.GetTypeCommercialOfferQuarentine();
        }

        public ResponseDTO<CTypeCommercialOfferDTO> UpdateTypeCommercialOfferQuarentine(
          List<CTypeCommercialOfferDTO> data, int quarentine)
        {
            return this.model.UpdateTypeCommercialOfferQuarentine(data, quarentine);
        }

        public ResponseDTO<CTypeCommercialOfferDTO> CreateFunctionalQualityQuarentine(List<CTypeCommercialOfferDTO> data)
        {
            return this.model.CreateFunctionalQualityQuarentine(data);
        }
    }
}