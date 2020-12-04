using AutoMapper;
using EM.BusinessLogic.Taxes.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Taxes.Enums
{
    /// <summary>
    /// TaxEventType to string
    /// </summary>
    public class ToTaxEventTypeEnumProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TaxEventType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}