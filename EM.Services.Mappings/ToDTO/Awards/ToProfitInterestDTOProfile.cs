using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// ProfitInterest to ProfitInterestDTO
    /// </summary>
    public class ToProfitInterestDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ProfitInterest, ProfitInterestDTO>();
        }
    }
}
