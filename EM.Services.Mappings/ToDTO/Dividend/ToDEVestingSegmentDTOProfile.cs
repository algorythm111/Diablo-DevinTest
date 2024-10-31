using AutoMapper;
using EM.BusinessLogic.Dividends;
using EM.DTO.Dividend;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Dividend
{
    /// <summary>
    /// DEVestingSegment to DividendEquivalentDTO
    /// </summary>
    public class ToDEVestingSegmentDTOProfile : Profile
    {
        /// <summary>
        /// Auto mapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DEVestingSegment, DEVestingSegmentDTO>();
        }
    }
}