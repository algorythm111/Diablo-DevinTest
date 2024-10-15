using AutoMapper;
using EM.BusinessLogic.Home;
using EM.DTO.Home;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Home
{
    /// <summary>
    /// 
    /// </summary>
    public class FromDashboardMessageDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DashboardMessageDTO, DashboardMessage>()
                .ForMember(dest => dest.Widget,
                    src => src.ResolveUsing(x => ReverseWidgetMapping.MapWidgetEnum(x.Widget)));
        }
    }
}