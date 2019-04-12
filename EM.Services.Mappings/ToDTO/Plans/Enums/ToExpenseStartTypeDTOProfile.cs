using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    /// <summary>
    /// PlanFromDateType to string
    /// </summary>
    public class ToExpenseStartTypeDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ExpenseStartType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}