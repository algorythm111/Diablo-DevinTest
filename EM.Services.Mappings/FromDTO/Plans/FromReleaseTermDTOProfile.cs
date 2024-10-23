using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Plans
{
    /// <summary>
    /// ReleaseTermDTO to ReleaseTerm
    /// </summary>
    public class FromReleaseTermDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReleaseTermDTO, ReleaseTerm>()
                .ForMember(dest => dest.ReleaseTermType, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapReleaseTermType(x.ReleaseTermType)));
        }
    }
}