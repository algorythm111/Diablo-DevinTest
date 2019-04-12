using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// GrantStatus to string
    /// </summary>
    public class ToGrantStatusEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<GrantStatus, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}