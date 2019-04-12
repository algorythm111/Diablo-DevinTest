using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// DividendEquivalentType to string
    /// </summary>
    public class ToDividendEquivalentTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<DividendEquivalentType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}