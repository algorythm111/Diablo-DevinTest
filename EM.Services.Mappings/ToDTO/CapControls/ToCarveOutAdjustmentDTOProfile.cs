using AutoMapper;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;
using static EM.BusinessLogic.CapControls.OutcomeAnalysis.OutcomeScenarioReportResult;
using static EM.DTO.CapControls.OutcomeScenarioReportResultDTO;

namespace EM.Services.Mappings.ToDTO.CapControls
{
    public class ToCarveOutAdjustmentDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CarveOutAdjustment, CarveOutAdjustmentDTO>()
                .IgnoreAllNonExisting();
        }
    }
}
