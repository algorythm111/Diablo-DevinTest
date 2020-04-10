using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// ProfitInterestDTO to ProfitInterest
    /// </summary>
    public class FromProfitInterestDTO : Profile
    {
        /// <summary
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ProfitInterestDTO, ProfitInterest>().IncludeBase<RestrictedAwardDTO, RestrictedAward>();
        }
    }
}
