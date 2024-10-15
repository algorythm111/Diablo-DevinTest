using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Securities
{
    /// <summary>
    /// BlackoutPeriod to BlackoutPeriodDTO
    /// </summary>
    public class FromBlackoutPeriodDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BlackoutPeriodDTO, BlackoutPeriod>()
                .ForMember(dest =>
                    dest.BlackoutMethods,
                    src => src.ResolveUsing(x => ReverseBlackoutPeriodEnumMapping.MapBlackoutTransactionTypeCollection(x.BlackoutMethods)))
                .IgnoreAllNonExisting();
        }
    }
}