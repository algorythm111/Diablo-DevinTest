using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.GrantAttribute
{
    public class GrantAttributeToCreate : GrantAttributeBase
    {
        public int DisplayOrder { get; set; }
        public List<GrantAttributeListValueResult> ListOfValues { get; set; }
    }
}
