using AutoMapper;
using EM.BusinessLogic.Lookup;
using EM.DTO.Lookup;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Lookup
{
    /// <summary>
    /// Exchange Rate options
    /// </summary>
    public class ToExchangeRateOptionsDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ExchangeRateOptions, ExchangeRateOptionsDTO>()
                .IgnoreAllNonExisting();
        }
    }
}