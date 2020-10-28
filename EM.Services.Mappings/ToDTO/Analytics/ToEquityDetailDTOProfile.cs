using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;

namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// <see cref="ManagementCarveOutDetail"/> to <see cref="ManagementCarveOutDetailDTO"/>
    /// </summary>
    public class ToEquityDetailDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ManagementCarveOutDetail, ManagementCarveOutDetailDTO>();
        }
    }
}