using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// ProfitInterestVestingType to string
    /// </summary>
    public class ToProfitInterestVestingTypeDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ProfitInterestVestingType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}