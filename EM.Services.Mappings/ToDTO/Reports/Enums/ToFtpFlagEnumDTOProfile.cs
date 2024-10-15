using AutoMapper;
using EM.BusinessLogic.Reports.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Reports.Enums
{
    /// <summary>
    /// 
    /// </summary>
    public class ToFtpFlagEnumDTOProfile : Profile
    {
        /// <summary>
        /// automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FtpFlag, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}