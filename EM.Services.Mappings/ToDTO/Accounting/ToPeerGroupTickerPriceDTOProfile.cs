using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// PeerGroupTickerPrice to PeerGroupTickerPriceDTO
    /// </summary>
    public class ToPeerGroupTickerPriceDTOProfile : Profile
    {
        /// <summary>
        /// Configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PeerGroupTickerPrice, PeerGroupTickerPriceDTO>();
        }
    }
}