using AutoMapper;
using EM.BusinessLogic.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Accounting.Enums
{
    /// <summary>
    /// FiscalPeriodFrequency to string
    /// </summary>
    public class ToFiscalPeriodFrequencyEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<FiscalPeriodFrequency, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}