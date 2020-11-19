using AutoMapper;
using EM.BusinessLogic.Dividends;
using EM.DTO.Dividend;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Dividend
{
    /// <summary>
    /// DEUVestingScheduleDetailsDTO to DEUVestingScheduleDetails
    /// </summary>
    public class FromDEUVestingScheduleDetailsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DEUVestingScheduleDetailsDTO, DEUVestingScheduleDetails>();
        }
    }
}