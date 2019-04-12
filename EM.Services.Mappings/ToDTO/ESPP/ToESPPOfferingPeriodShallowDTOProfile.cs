using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPOfferingPeriodShallow to ESPPOfferingPeriodShallowDTO
    /// </summary>
    public class ToESPPOfferingPeriodShallowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPOfferingPeriodShallow, ESPPOfferingPeriodShallowDTO>();
        }
    }
}