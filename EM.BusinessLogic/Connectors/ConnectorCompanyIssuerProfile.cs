using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Connectors
{
    public class ConnectorCompanyIssuerProfile : ConnectorCompanyProfileBase
    {
        bool EnableExportLookbackAhead { get; set; }
        bool EnableExportLookbackAheadDuration { get; set; }

        public ConnectorCompanyIssuerProfile() : base()
        {
        }
    }
}
