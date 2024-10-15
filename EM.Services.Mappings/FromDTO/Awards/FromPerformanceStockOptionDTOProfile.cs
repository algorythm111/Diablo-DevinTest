using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// PerformanceStockOptionDTO to PerformanceStockOption
    /// </summary>
    public class FromPerformanceStockOptionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceStockOptionDTO, PerformanceStockOption>()
                .ForMember(dest => dest.PerformanceTreatmentType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapPerformanceType(x.PerformanceTreatmentType)))
                .ForMember(dest => dest.PerformanceAwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapPerformanceAwardType(x.PerformanceAwardType)))
                .IncludeBase<StockOptionDTO, StockOption>()
                .IgnoreAllNonExisting();
        }
    }
}