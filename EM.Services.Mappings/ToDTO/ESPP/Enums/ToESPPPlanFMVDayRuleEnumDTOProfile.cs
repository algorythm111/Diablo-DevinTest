using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{    /// <summary>
     /// ESPPPlanFMVDay to string
     /// </summary>
    public class ToESPPPlanFMVDayRuleEnumDTOProfile :Profile
    {       
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPlanFMVDayRule, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}