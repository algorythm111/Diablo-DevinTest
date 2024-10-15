using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// CSAR to CSARDTO
    /// </summary>
    public class ToCSARDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CSAR, CSARDTO>();
        }
    }
}