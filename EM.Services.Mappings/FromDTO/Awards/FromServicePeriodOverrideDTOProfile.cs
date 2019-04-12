using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// ServicePeriodOverrideDTO to ServicePeriodOverride
    /// </summary>
    public class FromServicePeriodOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ServicePeriodOverrideDTO, ServicePeriodOverride>();
        }
    }
}