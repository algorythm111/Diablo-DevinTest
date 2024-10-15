using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{    /// <summary>
     /// ESPP Election status to string
     /// </summary>
    public class ToESPPEnrollmentElectionTypeEnumPTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EnrollmentElectionType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}