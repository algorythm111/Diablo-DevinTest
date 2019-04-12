using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPOfferingPeriodPurchaseContributionsDTO to ESPPOfferingPeriodPurchaseContributions
    /// </summary>
    public class ToESPPOfferingPeriodPurchaseContributionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPOfferingPeriodPurchaseContributions, ESPPOfferingPeriodPurchaseContributionsDTO>();
        }
    }
}