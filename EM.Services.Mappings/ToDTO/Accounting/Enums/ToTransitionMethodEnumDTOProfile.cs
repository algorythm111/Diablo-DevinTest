using AutoMapper;
using EM.BusinessLogic.Accounting.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Accounting.Enums
{
    /// <summary>
    /// TransitionMethod to string
    /// </summary>
    public class ToTransitionMethodEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransitionMethod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}