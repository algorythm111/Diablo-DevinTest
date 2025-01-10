using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Connectors
{
    /// <summary>
    /// TransferEditDTO to TransferEdit
    /// RowBaseDTO to RowBase
    /// </summary>
    public class FromTransferRowsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Config
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RowBaseDTO, RowBase>().IgnoreAllNonExisting();
            Mapper.CreateMap<TransferEditDTO, TransferEdit>().IgnoreAllNonExisting()
                .ForMember(dest => dest.RequestType, src => src.ResolveUsing(x => ReverseConnectorEnumMapping.MapTransferRequestType(x.RequestType)));
        }
    }
}
