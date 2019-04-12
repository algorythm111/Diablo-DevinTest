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
    /// DEVestingScheduleDetails to DEVestingScheduleDetailsDTO
    /// </summary>
    public class ToDEVestingScheduleDetailsDTOProfile : Profile
    {
        /// <summary>
        /// Auto mapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<DEUVestingScheduleDetails, DEUVestingScheduleDetailsDTO>();
        }
    }
}