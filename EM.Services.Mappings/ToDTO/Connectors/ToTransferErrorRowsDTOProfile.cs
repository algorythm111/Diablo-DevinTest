using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Connectors
{
    /// <summary>
    /// TransferRowError to TransferRowErrorDTO
    /// ColumnMeta to ColumnMetaDTO
    /// ErrorRow to ErrorRowDTO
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
        }
    }
}