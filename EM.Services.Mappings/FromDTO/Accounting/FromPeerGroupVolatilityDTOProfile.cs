using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// PeerGroupVolatilityDTO to PeerGroupVolatility
    /// </summary>
    public class FromPeerGroupVolatilityDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PeerGroupVolatilityDTO, PeerGroupVolatility>()
                .ForMember(dest => dest.Frequency, src => src.ResolveUsing(x => ReverseAccountingEnumMapping.MapVolatilityCalculationFrequency(x.Frequency))).IgnoreAllNonExisting();
        }
    }
}