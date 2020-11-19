using AutoMapper;
using EM.BusinessLogic.Home;
using EM.DTO.Home;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Home
{
    /// <summary>
    /// 
    /// </summary>
    public class ToDashboardMessageDTOProfile : Profile
    {
        /// <summary>
        /// 
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DashboardMessage, DashboardMessageDTO>().IgnoreAllNonExisting();
        }
    }
}