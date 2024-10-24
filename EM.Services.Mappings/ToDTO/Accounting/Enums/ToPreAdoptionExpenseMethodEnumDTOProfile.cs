using AutoMapper;
using EM.BusinessLogic.Accounting.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Accounting.Enums
{
    /// <summary>
    /// PreAdoptionExpenseMethod to string
    /// </summary>
    public class ToPreAdoptionExpenseMethodEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PreAdoptionExpenseMethod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}