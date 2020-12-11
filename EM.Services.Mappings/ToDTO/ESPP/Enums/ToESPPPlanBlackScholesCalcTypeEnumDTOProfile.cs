using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{
    /// <summary>
    /// ESPPBlackScholesCalcType to string
    /// </summary>
    public class ToESPPPlanBlackScholesCalcTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPlanBlackScholesCalcType, string>().ConvertUsing(src => src.GetDescription());
        }


    }
}