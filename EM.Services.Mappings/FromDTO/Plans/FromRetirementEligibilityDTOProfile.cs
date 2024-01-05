using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.Plans
{
    /// <summary>
    /// RetirementEligibilityDTO to RetirementEligibility
    /// </summary>
    public class FromRetirementEligibilityDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RetirementEligibilityDTO, RetirementEligibility>();
        }
    }
}
