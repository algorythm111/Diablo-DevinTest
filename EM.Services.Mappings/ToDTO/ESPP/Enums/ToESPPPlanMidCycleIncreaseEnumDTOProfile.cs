using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{
    /// <summary>
    /// ESPPPlanMidCycleIncrease to string
    /// </summary>
    public class ToESPPPlanMidCycleIncreaseEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPlanMidCycleIncrease, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}