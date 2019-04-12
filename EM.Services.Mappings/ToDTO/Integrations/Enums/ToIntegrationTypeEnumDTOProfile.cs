using AutoMapper;
using EM.BusinessLogic.Integrations.Enums;
using EM.Utilities.Extensions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<IntegrationType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}