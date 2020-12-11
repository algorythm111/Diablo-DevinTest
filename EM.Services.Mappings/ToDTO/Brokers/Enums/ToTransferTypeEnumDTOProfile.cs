using AutoMapper;
using EM.BusinessLogic.Connectors.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Brokers.Enums
{
    /// <summary>
    /// TransferType to string
    /// </summary>
    public class ToTransferTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransferType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}