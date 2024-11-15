using AutoMapper;
using EM.BusinessLogic.Reports.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Reports.Enums
{
    /// <summary>
    /// 
    /// </summary>
    public class ToExternalUserFlagEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ExternalUserFlag, string>().ConvertUsing(src => src.GetDescription());
        }
    }

}