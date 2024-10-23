using AutoMapper;
using EM.DTO.Lookup;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Lookup
{
    /// <summary>
    /// Lookup DTO Profile for Exchage rate dates
    /// </summary>
    public class ToLookupExchangeRateDateDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BusinessLogic.Lookup.LookupExchangeRateDate, LookupExchangeRateDateDTO>()
                .IgnoreAllNonExisting();
        }
    }
}