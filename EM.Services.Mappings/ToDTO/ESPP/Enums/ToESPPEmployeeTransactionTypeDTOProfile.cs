using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{
    /// <summary>
    /// ESPPEmployeeTransactionType to string
    /// </summary>
    public class ToESPPEmployeeTransactionTypeDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEmployeeTransactionType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}