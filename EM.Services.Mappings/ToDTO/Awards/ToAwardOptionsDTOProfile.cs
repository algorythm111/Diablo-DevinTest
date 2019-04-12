using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// AwardFairValueOverride to AwardFairValueOverrideDTO
    /// </summary>
    public class ToAwardOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<AwardOptions, AwardOptionsDTO>();
        }
    }
}