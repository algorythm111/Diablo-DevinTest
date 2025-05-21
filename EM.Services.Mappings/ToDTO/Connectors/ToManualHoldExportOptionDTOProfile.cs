using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Connectors
{
    /// <summary>
    /// ManualHoldExportOption to ManualHoldExportOptionDTO
    /// </summary>
    public class ToManualHoldExportOptionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Config
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ManualHoldExportOption, ManualHoldExportOptionDTO>().IgnoreAllNonExisting();
        }
    }
}
