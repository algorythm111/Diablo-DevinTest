using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// SpecialInstructions to string
    /// </summary>
    public class ToSpecialInstructionsEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SpecialInstructions, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}