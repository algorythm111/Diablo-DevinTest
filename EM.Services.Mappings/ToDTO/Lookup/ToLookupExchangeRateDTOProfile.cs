using AutoMapper;
using EM.DTO.Lookup;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Lookup
{
    /// <summary>
    /// Lookup DTO Profile for Exchage rate
    /// </summary>
    public class ToLookupExchangeRateDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<BusinessLogic.Lookup.LookupExchangeRate, LookupExchangeRateDTO>()
                .IgnoreAllNonExisting();
        }
    }
}