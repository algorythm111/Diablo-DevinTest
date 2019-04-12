using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    /// <summary>
    /// TerminationAction to string
    /// </summary>
    public class ToTerminationActionEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationAction, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}