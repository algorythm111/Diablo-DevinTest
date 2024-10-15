using AutoMapper;
using EM.BusinessLogic.Integrations.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Integrations.Enums
{
    /// <summary>
    /// IntegrationStatus to string
    /// </summary>
    public class ToIntegrationStatusEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<IntegrationStatus, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}