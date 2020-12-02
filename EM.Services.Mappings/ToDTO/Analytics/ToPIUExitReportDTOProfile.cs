using AutoMapper;
using EM.BusinessLogic.CapControls;
using EM.DTO.Analytics;
using EM.DTO.CapControls;

namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// <see cref="PIUExitReport"/> to <see cref="PIUExitReportDTO"/>
    /// </summary>
    public class ToPIUExitReportDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PIUExitReport, PIUExitReportDTO>();
        }
    }
}