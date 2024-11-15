using AutoMapper;
using EM.BusinessLogic.Accounting.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Accounting.Enums
{
    /// <summary>
    /// Pre123RForfeitureMethod to string
    /// </summary>
    public class ToPre123RForfeitureMethodEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<Pre123RForfeitureMethod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}