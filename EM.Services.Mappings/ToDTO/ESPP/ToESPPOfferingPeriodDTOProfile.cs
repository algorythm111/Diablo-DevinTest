using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPOfferingPeriod to ESPPOfferingPeriodDTO
    /// </summary>
    public class ToESPPOfferingPeriodDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPOfferingPeriod, ESPPOfferingPeriodDTO>();
        }
    }
}