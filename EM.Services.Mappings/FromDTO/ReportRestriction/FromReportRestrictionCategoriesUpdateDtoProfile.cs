using AutoMapper;
using EM.BusinessLogic.ReportRestriction;
using EM.DTO.ReportRestriction;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.ReportRestriction
{
    public class FromReportRestrictionCategoriesUpdateDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReportRestrictionCategoriesUpdateDTO, ReportRestrictionCategoriesToUpdate>();
        }
    }
}
