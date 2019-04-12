using AutoMapper;
using EM.BusinessLogic.Integrations.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Integrations.Enums
{
    /// <summary>
    /// IntegrationStatus to string
    /// </summary>
    public class ToIntegrationStatusEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<IntegrationStatus, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}