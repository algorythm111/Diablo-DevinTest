using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// AwardProcessingDefault to AwardProcessingDefaultDTO
    /// </summary>
    public class ToAwardProcessingDefaultDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AwardProcessingDefault, AwardProcessingDefaultDTO>();
        }
    }
}