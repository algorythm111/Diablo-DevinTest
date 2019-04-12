using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// OptionFairValueOverride to OptionFairValueOverrideDTO
    /// </summary>
    public class ToOptionFairValueOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<OptionFairValueOverride, OptionFairValueOverrideDTO>();
        }
    }
}