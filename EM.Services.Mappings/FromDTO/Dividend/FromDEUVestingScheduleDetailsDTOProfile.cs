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
    /// DEUVestingScheduleDetailsDTO to DEUVestingScheduleDetails
    /// </summary>
    public class FromDEUVestingScheduleDetailsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<DEUVestingScheduleDetailsDTO, DEUVestingScheduleDetails>();
        }
    }
}