using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Companies
{
    /// <summary>
    /// 
    /// </summary>
    public class FromDashboardSettingsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DashboardSettingsDTO, DashboardSettings>()
                .ForMember(dest => dest.MethodForEstimatedValueColumn, src => src.ResolveUsing(x => ReverseCompaniesEnumMapping.MapEstimatedValue(x.MethodForEstimatedValueColumn)))
                .ForMember(dest => dest.MethodForEstimatedPIUValueColumn, src => src.ResolveUsing(x => ReverseCompaniesEnumMapping.MapEstimatedPIUValue(x.MethodForEstimatedPIUValueColumn)));
        }
    }
}