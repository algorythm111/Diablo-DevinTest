using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// ServicePeriodOverride to ServicePeriodOverrideDTO
    /// </summary>
    public class ToServicePeriodOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ServicePeriodOverride, ServicePeriodOverrideDTO>();
        }
    }
}