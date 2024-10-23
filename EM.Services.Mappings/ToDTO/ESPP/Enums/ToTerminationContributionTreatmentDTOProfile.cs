using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{
    /// <summary>
    /// TerminationContributionTreatment to string
    /// </summary>
    public class ToTerminationContributionTreatmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationContributionTreatment, string>().ConvertUsing(x => x.GetDescription());
        }
    }
}