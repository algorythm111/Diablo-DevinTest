using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Connectors
{
    /// <summary>
    /// TransferRowError to TransferRowErrorDTO
    /// ColumnMeta to ColumnMetaDTO
    /// ErrorRow to ErrorRowDTO
    /// TransferEdit to TransferEditDTO
    /// </summary>
    public class ToTransferErrorRowsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Config
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransferErrorRows, TransferErrorRowsDTO>().IgnoreAllNonExisting();
            Mapper.CreateMap<ColumnMeta, ColumnMetaDTO>().IgnoreAllNonExisting();
            Mapper.CreateMap<ErrorRow, ErrorRowDTO>().IgnoreAllNonExisting();
            Mapper.CreateMap<TransferEdit, TransferEditDTO>()
                .ForMember(dest => dest.RequestType, opt => opt.MapFrom(src => (int)src.RequestType))
                .IgnoreAllNonExisting();
        }
    }
}