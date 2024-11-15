using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Connectors
{
    /// <summary>
    /// TransferJobDTO to TransferJob
    /// </summary>
    public class FromTransferJobDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransferJobDTO, TransferJob>()
                .ForMember(dest => dest.TransferType, src => src.ResolveUsing(x => ReverseConnectorEnumMapping.MapTransferType(x.TransferType)))
                .ForMember(dest => dest.Status, src => src.ResolveUsing(x => ReverseConnectorEnumMapping.MapTransferStatus(x.Status)))
                .IgnoreAllNonExisting();
        }
    }
}