using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{
    /// <summary>
    /// 
    /// </summary>
    public class ToESPPEligibilityRelationshipToCompanyEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEligibilityRelationshiptoCompany, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}