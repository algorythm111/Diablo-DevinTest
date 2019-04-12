using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Dividends;
using EM.DTO.Dividend;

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
        protected override void Configure()
        {
            Mapper.CreateMap<DEVestingSegment, DEVestingSegmentDTO>();
        }
    }
}