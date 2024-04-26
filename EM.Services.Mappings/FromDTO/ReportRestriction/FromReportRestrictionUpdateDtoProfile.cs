using AutoMapper;
using EM.BusinessLogic.ReportRestriction;
using EM.DTO.ReportRestriction;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.ReportRestriction
{
    public class FromReportRestrictionUpdateDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReportRestrictionUpdateDTO, ReportRestrictionToUpdate>();
        }
    }
}
