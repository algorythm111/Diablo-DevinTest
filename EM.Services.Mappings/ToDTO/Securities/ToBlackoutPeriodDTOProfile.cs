using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// BlackoutPeriodDTO to BlackoutPeriod
    /// </summary>
    public class ToBlackoutPeriodDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<BlackoutPeriod, BlackoutPeriodDTO>()
                        .IgnoreAllNonExisting();
        }
    }
}