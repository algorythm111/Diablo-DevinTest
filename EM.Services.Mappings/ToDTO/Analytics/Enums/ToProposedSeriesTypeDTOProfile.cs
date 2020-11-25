using AutoMapper;
using EM.BusinessLogic.Analytics.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Analytics.Enums
{
    /// <summary>
    /// <see cref="ProposedSeriesType"/> to <see cref="string"/>
    /// </summary>
    public class ToProposedSeriesTypeDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ProposedSeriesType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}