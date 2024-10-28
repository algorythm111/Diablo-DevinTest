using AutoMapper;
using EM.BusinessLogic.Lookup;
using EM.DTO.Lookup;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Lookup
{
    /// <summary>
    /// Lookup Value DTO Profile
    /// </summary>
    public class FromLookupCategoryValueDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LookupCategoryValueDTO, LookupCategoryValueDomain>().IgnoreAllNonExisting();
        }
    }

    /// <summary>
    /// exchange rate change set dto to bo object
    /// </summary>
    public class FromLookupExchangeRateChangesChangesetDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LookupExchangeRateChangesChangesetDTO, LookupExchangeRateChangesChangeset>().IgnoreAllNonExisting();
        }
    }

    /// <summary>
    /// exchange rate changes dto to bo object
    /// </summary>
    public class FromLookupExchangeRateChangesDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LookupExchangeRateChangesDTO, LookupExchangeRateChanges>().IgnoreAllNonExisting();
        }
    }
}