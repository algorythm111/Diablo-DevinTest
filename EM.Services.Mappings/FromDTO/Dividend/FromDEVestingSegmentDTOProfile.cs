using AutoMapper;
using EM.BusinessLogic.Dividends;
using EM.DTO.Dividend;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Dividend
{
    /// <summary>
    /// DEVestingSegmentDTO to DEVestingSegment
    /// </summary>
    public class FromDEVestingSegmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DEVestingSegmentDTO, DEVestingSegment>();
        }
    }
}