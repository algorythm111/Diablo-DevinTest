using AutoMapper;
using EM.DTO.Lookup;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Lookup
{
    /// <summary>
    /// Lookup DTO Profile for Exchage rate dates
    /// </summary>
    public class ToLookupExchangeRateDateDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<BusinessLogic.Lookup.LookupExchangeRateDate, LookupExchangeRateDateDTO>()
                .IgnoreAllNonExisting();
        }
    }
}