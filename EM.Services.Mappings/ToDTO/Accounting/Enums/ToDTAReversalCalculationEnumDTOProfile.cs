using AutoMapper;
using EM.BusinessLogic.Accounting.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Accounting.Enums
{
    /// <summary>
    /// DTAReversalCalculation to string
    /// </summary>
    public class ToDTAReversalCalculationEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<DTAReversalCalculation, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}