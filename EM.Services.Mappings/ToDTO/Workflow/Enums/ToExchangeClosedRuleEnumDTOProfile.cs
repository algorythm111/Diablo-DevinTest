using AutoMapper;
using EM.BusinessLogic.Workflow.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Workflow.Enums
{
    /// <summary>
    /// JobPriority to string
    /// </summary>
    public class ToJobPriorityEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<JobPriority, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}