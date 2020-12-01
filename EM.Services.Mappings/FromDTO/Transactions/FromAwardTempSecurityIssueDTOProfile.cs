using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// AwardTempSecurityIssueDTO to AwardTempSecurityIssue
    /// </summary>
    public class FromAwardTempSecurityIssueDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AwardTempSecurityIssueDTO, AwardTempSecurityIssue>();
        }
    }
}