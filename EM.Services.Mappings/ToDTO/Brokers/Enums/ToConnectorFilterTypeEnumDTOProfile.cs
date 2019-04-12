using AutoMapper;
using EM.BusinessLogic.Connectors.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Brokers.Enums
{
    /// <summary>
    /// ConnectorFilterType to string
    /// </summary>
    public class ToConnectorFilterTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ConnectorFilterType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}