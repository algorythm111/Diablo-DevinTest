using AutoMapper;
using EM.BusinessLogic.Lookup;
using EM.DTO.Lookup;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Lookup
{
    /// <summary>
    /// 
    /// </summary>
    public class ToLookupStateDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LookupState, LookupStateDTO>()
                .IgnoreAllNonExisting();
        }
    }
}