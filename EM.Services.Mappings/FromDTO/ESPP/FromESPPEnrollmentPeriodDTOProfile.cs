using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEnrollmentPeriodsDTO, ESPPEnrollmentPeriod>();
        }
    }
}