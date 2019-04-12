using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.DTO.Accounting.PerformanceFactors;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// PerformanceFlag to PerformanceFlagDTO
    /// </summary>
    public class ToPerformanceFlagDTOProfile : Profile
    {
        /// <summary>
        /// Performance Flag to Performance Flag DTO
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceFlag, PerformanceFlagsDto>();
        }
    }
}