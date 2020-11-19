using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using AutoMapper;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// From TempEnrollments to TempEnrollmentsDTO
    /// </summary>
    public class ToESPPTempEnrollmentsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TempEnrollments, TempEnrollmentsDTO>();
        }
    }
}