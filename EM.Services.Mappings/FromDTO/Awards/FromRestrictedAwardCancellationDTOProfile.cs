using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// RestrictedAwardCancellationDTO to RestrictedAwardCancellation
    /// </summary>
    public class FromRestrictedAwardCancellationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RestrictedAwardCancellationDTO, RestrictedAwardCancellation>()
                .ForMember(dest => dest.CancellationReason,
                    src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapCancellationReason(x.CancellationReason)))
                    .IgnoreAllNonExisting()

                .ForMember(dest => dest.ExpenseTreatment,
                    src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapExpenseTreatment(x.ExpenseTreatment)))
                    .IgnoreAllNonExisting();
        }
    }
}