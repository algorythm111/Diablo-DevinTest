using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;

namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// <see cref="ManagementCarveOutSecurity"/> to <see cref="ManagementCarveOutSecurityDTO"/>
    /// </summary>
    public class ToManagementCarveOutSecurityDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ManagementCarveOutSecurity, ManagementCarveOutSecurityDTO>();
        }
    }
}