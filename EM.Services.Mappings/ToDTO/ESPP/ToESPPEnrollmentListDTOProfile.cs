using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using AutoMapper;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
     /// <summary>
     /// From ESPPEnrollmentList to ESPPEnrollmentListDTO
     /// </summary>
    public class ToESPPEnrollmentListDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEnrollmentList, ESPPEnrollmentListDTO>();
        }
    }
}