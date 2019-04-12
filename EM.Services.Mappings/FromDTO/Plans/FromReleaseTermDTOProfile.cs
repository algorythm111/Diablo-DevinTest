using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ReleaseTermDTO, ReleaseTerm>()
                .ForMember(dest => dest.ReleaseTermType, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapReleaseTermType(x.ReleaseTermType)));
        }
    }
}