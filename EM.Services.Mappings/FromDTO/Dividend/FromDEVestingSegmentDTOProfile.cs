using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Dividends;
using EM.DTO.Dividend;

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
        protected override void Configure()
        {
            Mapper.CreateMap<DEVestingSegmentDTO, DEVestingSegment>();
        }
    }
}