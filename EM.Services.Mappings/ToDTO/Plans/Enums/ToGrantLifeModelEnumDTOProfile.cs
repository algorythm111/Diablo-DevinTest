using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    /// <summary>
    /// GrantLifeModel to string
    /// </summary>
    public class ToGrantLifeModelEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<GrantLifeModel, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}