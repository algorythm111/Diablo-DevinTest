using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    /// <summary>
    /// ExchangeClosedRule to string
    /// </summary>
    public class ToExchangeClosedRuleEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ExchangeClosedRule, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}