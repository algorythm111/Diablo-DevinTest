using AutoMapper;
using EM.DTO.ESPPProvider;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPPProvider
{
    /// <summary>
    /// ESPP Provider DTO Profile
    /// </summary>
    public class ToESPPTransferStatusEventDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BusinessLogic.ESPPProvider.ESPPTransferStatusEvent, ESPPTransferStatusEventDTO>()
                .IgnoreAllNonExisting();
        }
    }
}