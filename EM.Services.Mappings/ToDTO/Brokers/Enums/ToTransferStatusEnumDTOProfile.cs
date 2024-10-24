using AutoMapper;
using EM.BusinessLogic.Connectors.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Brokers.Enums
{
    /// <summary>
    /// TransferStatus to string
    /// </summary>
    public class ToTransferStatusEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransferStatus, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}