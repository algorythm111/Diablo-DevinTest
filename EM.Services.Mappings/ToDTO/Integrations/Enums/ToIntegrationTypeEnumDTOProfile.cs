using AutoMapper;
using EM.BusinessLogic.Integrations.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Integrations.Enums
{
    /// <summary>
    /// IntegrationType to string
    /// </summary>
    public class ToIntegrationTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<IntegrationType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}