using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.ParticipantAttribute;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeDisplayOrderToUpdate
    {        
            public decimal Id { get; set; }
            public decimal DisplayOrder { get; set; }                   
    }
}
