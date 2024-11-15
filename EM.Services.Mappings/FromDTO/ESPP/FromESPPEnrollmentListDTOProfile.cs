using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// From ESPPEnrollmentListDTO to ESPPEnrollmentList
    /// </summary>
    public class FromESPPEnrollmentListDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEnrollmentListDTO, ESPPEnrollmentList>();
        }
    }
}