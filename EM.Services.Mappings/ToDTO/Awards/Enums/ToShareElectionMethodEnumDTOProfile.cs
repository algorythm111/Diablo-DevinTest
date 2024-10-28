using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// ShareElectionMethod to string
    /// </summary>
    public class ToShareElectionMethodEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ShareElectionMethod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}