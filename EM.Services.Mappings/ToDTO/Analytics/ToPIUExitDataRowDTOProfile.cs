using AutoMapper;
using EM.BusinessLogic.CapControls;
using EM.DTO.Analytics;
using EM.DTO.CapControls;

namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// <see cref="PIUExitDataRow"/> to <see cref="PIUExitDataRowDTO"/>
    /// </summary>
    public class ToPIUExitDataRowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PIUExitDataRow, PIUExitDataRowDTO>();
        }
    }
}