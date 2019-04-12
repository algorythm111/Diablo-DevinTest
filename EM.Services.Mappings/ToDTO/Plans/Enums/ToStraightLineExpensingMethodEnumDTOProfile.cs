using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    /// <summary>
    /// StraightLineExpensingMethod to string
    /// </summary>
    public class ToStraightLineExpensingMethodEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<StraightLineExpensingMethod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}