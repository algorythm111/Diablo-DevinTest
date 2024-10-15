using AutoMapper;
using EM.Utilities.Extensions;
using EM.DTO.ESPPProvider;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPPProvider
{
    /// <summary>
    /// From ESPPProviderDTO to ESPPProvider
    /// </summary>
    public class FromESPPProviderDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPProviderDTO, BusinessLogic.ESPPProvider.ESPPProvider>()
                .ForMember(dest => dest.CompanyId,
                    opt => opt.MapFrom(src => src.CompanyId.ToDecimal()))
                .ForMember(dest => dest.ConnectorId,
                    opt => opt.MapFrom(src => src.ConnectorId.ToDecimal()))
                .IgnoreAllNonExisting();
        }
    }
}
