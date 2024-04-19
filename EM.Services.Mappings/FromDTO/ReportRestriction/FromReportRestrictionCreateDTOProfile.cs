using AutoMapper;
using EM.BusinessLogic.ParticipantAttribute;
using EM.BusinessLogic.ReportRestriction;
using EM.DTO.ParticipantAttribute;
using EM.DTO.ReportRestriction;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.ReportRestriction
{
    public class FromReportRestrictionCreateDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReportRestrictonEntitiesDTO, ReportRestrictionToCreate>();
        }
    }
}
