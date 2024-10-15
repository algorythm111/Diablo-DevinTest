using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPEnrollmentDTO to ESPPEnrollmentPeriod
    /// </summary>
    public class FromESPPEnrollmentPeriodDTOProfile : Profile
    {
        /// <summary>
        /// Mapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEnrollmentPeriodsDTO, ESPPEnrollmentPeriod>();
        }
    }
}