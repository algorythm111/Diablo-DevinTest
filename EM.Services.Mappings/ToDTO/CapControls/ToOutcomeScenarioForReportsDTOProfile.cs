using AutoMapper;
using EM.BusinessLogic.CapControls.Common;
using EM.DTO.CapControls;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.CapControls
{
    public class ToOutcomeScenarioForReportsDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<OutcomeScenarioForReports, OutcomeScenarioForReportsDTO>()
                .IgnoreAllNonExisting();
        }
    }
}
