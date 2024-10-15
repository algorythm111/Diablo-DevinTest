using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    /// <summary>
    /// RoundingResidualTreatment to string
    /// </summary>
    public class ToRoundingResidualTreatmentEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RoundingResidualTreatment, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}