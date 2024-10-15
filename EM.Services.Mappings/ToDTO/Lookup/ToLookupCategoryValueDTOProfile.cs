using AutoMapper;
using EM.BusinessLogic.Lookup;
using EM.DTO.Lookup;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Lookup
{
    /// <summary>
    /// lookup category value domain
    /// </summary>
    public class ToLookupCategoryValueDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LookupCategoryValueDomain, LookupCategoryValueDTO>().IgnoreAllNonExisting();
        }
    }
}