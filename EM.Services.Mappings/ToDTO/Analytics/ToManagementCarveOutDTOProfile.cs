using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;

namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// <see cref="ManagementCarveOut"/> to <see cref="ManagementCarveOutDTO"/>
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