using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Companies
{
    /// <summary>
    /// 
    /// </summary>
    public class FromFixSettingsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FixSettingsDTO, FixSettings>()
                //.ForMember(dest => dest.FixTickerSymbol, src => src.ResolveUsing(x => ReverseCompaniesEnumMapping.MapFixTickerSymbol(x.FixTickerSymbol)))
                .ForMember(dest=> dest.ParticipantTaxLocation, src => src.ResolveUsing(x => ReverseCompaniesEnumMapping.MapParticipantTaxLocation(x.ParticipantTaxLocation)));
        }
    }
}