using AutoMapper;
using EM.BusinessLogic.Lookup;
using EM.DTO.Lookup;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Lookup
{
    /// <summary>
    /// <see cref="LookupValueDTO"/> to <see cref="LookupValueDTO"/>
    /// </summary>
    public class FromLookupValueDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LookupValueDTO, LookupValueDomain>().IgnoreAllNonExisting();
        }
    }
}