using AutoMapper;
using EM.BusinessLogic.CapControls.OutcomeAnalysis;
using EM.DTO.CapControls;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.CapControls
{
    public class ToOutcomeScenarioReportResultDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<OutcomeScenarioReportResult, OutcomeScenarioReportResultDTO>()
                .IgnoreAllNonExisting();
        }
    }
}
