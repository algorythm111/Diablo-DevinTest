using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces
{
    public interface IPartnerAPIClientFactory
    {
        IPartnerAPIClient GetPartnerAPIClient(Dictionary<string, string> partnerDictionary);
    }
}
