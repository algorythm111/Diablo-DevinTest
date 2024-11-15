using AutoMapper;
using EM.DTO.ESPPProvider;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPPProvider
{
    /// <summary>
    /// ESPP Provider DTO Profile
    /// </summary>
    public class ToESPPProviderDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BusinessLogic.ESPPProvider.ESPPProvider, ESPPProviderDTO>()
                .ForMember(dest => dest.CompanyId,
                    opt => opt.MapFrom(src => src.CompanyId.ToInt()))
                .ForMember(dest => dest.ConnectorId,
                    opt => opt.MapFrom(src => src.ConnectorId.ToInt()))
                .IgnoreAllNonExisting();
        }
    }
}