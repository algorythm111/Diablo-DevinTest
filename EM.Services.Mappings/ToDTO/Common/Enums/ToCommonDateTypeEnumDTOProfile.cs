using AutoMapper;
using EM.BusinessLogic.Common.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Common.Enums
{
    /// <summary>
    /// CommonDateType to string
    /// </summary>
    public class ToCommonDateTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CommonDateType, string>().ConvertUsing(src => src.GetDescription().ToLower());
        }
    }
}