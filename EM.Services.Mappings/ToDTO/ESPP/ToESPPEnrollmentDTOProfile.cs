using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPEnrollment to ESPPEnrollmentDTO
    /// </summary>
    public class ToESPPEnrollmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEnrollment, ESPPEnrollmentDTO>();
        }
    }
}