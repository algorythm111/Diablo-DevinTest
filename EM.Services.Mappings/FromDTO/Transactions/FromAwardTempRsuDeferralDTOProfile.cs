using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// AwardTempRsuDeferralDTO to AwardTempSecurityIssue
    /// </summary>
    public class FromAwardTempRsuDeferralDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AwardTempRsuDeferralDTO, AwardTempRsuDeferral>();
        }
    }
}