using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// GrantActionStatus to string
    /// </summary>
    public class ToGrantActionStatusEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<GrantActionStatus, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}