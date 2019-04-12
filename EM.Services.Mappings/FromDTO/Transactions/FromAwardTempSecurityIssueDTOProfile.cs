using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<AwardTempSecurityIssueDTO, AwardTempSecurityIssue>();
        }
    }
}