using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// AwardFairValueOverrideDTO to AwardFairValueOverride
    /// </summary>
    public class FromAwardFairValueOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<AwardFairValueOverrideDTO, AwardFairValueOverride>();
        }
    }
}