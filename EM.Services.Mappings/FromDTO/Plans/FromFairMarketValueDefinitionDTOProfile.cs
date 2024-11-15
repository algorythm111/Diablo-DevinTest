using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Plans
{
    /// <summary>
    /// FairMarketValueDefinitionDTO to FairMarketValueDefinition
    /// </summary>
    public class FromFairMarketValueDefinitionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FairMarketValueDefinitionDTO, FairMarketValueDefinition>()
                .ForMember(dest => dest.Basis, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapFMVBasis(x.Basis)))
                .ForMember(dest => dest.PriceDay, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapPriceDay(x.PriceDay)))
                .ForMember(dest => dest.ExchangeClosedRule, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapExchangeClosedRule(x.ExchangeClosedRule)));
        }
    }
}