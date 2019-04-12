using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// AwardTempSecurityIssue to AwardTempRsuDeferralDTO
    /// </summary>
    public class ToAwardTempRsuDeferralDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<AwardTempRsuDeferral, AwardTempRsuDeferralDTO>();
        }
    }
}