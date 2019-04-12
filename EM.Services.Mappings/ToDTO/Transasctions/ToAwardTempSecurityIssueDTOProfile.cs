using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<AwardTempSecurityIssue, AwardTempSecurityIssueDTO>();
        }
    }
}