using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// AwardTempSecurityIssue to AwardTempSecurityIssueDTO
    /// </summary>
    public class ToAwardTempSecurityIssueDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AwardTempSecurityIssue, AwardTempSecurityIssueDTO>();
        }
    }
}