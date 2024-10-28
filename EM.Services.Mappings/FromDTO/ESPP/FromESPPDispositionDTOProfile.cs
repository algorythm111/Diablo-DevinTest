using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPDispositionDTO to ESPPDisposition
    /// </summary>
    public class FromESPPDispositionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPDispositionDTO, ESPPDisposition>()
                .ForMember(dest => dest.DispositionType, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapEsppDispositionType(x.DispositionType)));
        }
    }
}