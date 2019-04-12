using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// ForfeitureRateOverrideDTO to ForfeitureRateOverride
    /// </summary>
    public class FromForfeitureRateOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ForfeitureRateOverrideDTO, ForfeitureRateOverride>();
        }
    }
}