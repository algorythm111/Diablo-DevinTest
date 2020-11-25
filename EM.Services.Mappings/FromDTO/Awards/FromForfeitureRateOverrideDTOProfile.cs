using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;
using NewRelic.Api.Agent;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ForfeitureRateOverrideDTO, ForfeitureRateOverride>();
        }
    }
}