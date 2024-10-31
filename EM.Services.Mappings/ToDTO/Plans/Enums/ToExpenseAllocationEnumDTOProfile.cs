using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    /// <summary>
    /// ExpenseAllocation to string
    /// </summary>
    public class ToExpenseAllocationEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ExpenseAllocation, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}