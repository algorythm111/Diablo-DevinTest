using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPEnrollmentPeriod to ESPPEnrollmentPeriodDTO
    /// </summary>
    public class ToESPPEnrollmentPeriodDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEnrollmentPeriod, ESPPEnrollmentPeriodsDTO>();
        }
    }
}