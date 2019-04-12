using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// ForfeitureRateOverride to ForfeitureRateOverrideDTO
    /// </summary>
    public class ToForfeitureRateOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ForfeitureRateOverride, ForfeitureRateOverrideDTO>();
        }
    }
}