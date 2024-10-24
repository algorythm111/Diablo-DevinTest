using AutoMapper;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.ReportRestriction;
using EM.DTO.EquityHolderAttribute;
using EM.DTO.ReportRestriction;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.ReportRestriction
{
    public class ToReportRestrictonEntitiesDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReportRestrictionResult, ReportRestrictonEntitiesDTO>();
        }
    }
}
