using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class ToBatchReportDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<BatchReport, BatchReportDTO>();
        }
    }
}