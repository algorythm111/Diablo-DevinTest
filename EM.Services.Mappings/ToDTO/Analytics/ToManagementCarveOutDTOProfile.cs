using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;

namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// ManagementCarveOut to ManagementCarveOut DTO
    /// </summary>
    public class ToManagementCarveOutDTOProfile : Profile
    {   
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ManagementCarveOut, ManagementCarveOutDTO>();
        }
    }
}