using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// From ForfeiturePercentageDTO to ForfeiturePercentage
    /// </summary>
    public class FromForfeiturePercentageDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ForfeiturePercentageDTO, ForfeiturePercentage>()
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapNullableAwardType(x.AwardType)))
                .ForMember(dest => dest.ForfeitureMethod, src =>
                {
                    src.PreCondition(c => !string.IsNullOrWhiteSpace(c.ForfeitureMethod));
                    src.ResolveUsing(x => ReverseAccountingEnumMapping.MapForfeitureMethod(x.ForfeitureMethod));
                })
                .IgnoreAllNonExisting();
        }
    }
}