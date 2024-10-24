using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using EM.Services.Mappings.FromDTO.Plans;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Securities
{
    /// <summary>
    /// StockSplitDTO to StockSplit
    /// </summary>
    public class FromStockSplitDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<StockSplitDTO, StockSplit>()
                .ForMember(dest => dest.StockPriceRounding, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapRoundingRule(x.StockPriceRounding)))
                .ForMember(dest => dest.FractionalShareRounding, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapRoundingRule(x.FractionalShareRounding)))
                .ForMember(dest => dest.SplitType, src => src.ResolveUsing(x => ReverseSecurityEnumMapping.MapSplitType(x.SplitType)))
                .IgnoreAllNonExisting();
        }
    }
}