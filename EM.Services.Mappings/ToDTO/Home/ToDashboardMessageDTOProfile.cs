using AutoMapper;
using EM.BusinessLogic.Home;
using EM.DTO.Home;
using EM.Utilities.Extensions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<DashboardMessage, DashboardMessageDTO>().IgnoreAllNonExisting();
        }
    }
}