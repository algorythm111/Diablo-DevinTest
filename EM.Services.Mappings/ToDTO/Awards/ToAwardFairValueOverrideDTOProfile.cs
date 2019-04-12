using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// AwardFairValueOverride to AwardFairValueOverrideDTO
    /// </summary>
    public class ToAwardFairValueOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<AwardFairValueOverride, AwardFairValueOverrideDTO>();
        }
    }
}