using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Connectors
{
    public class ConnectorCompanyBrokerProfile : ConnectorCompanyProfileBase
    {
        public bool AutomaticApproval { get; set; }
        public int? ReleaseLookbackDays { get; set; }
        public int? ReleaseLookForwardDays { get; set; }
        public string ConnectorClientId { get; set; }
        public string FileNamePrefix { get; set; }
        public string FileNameCompanyIdentifier { get; set; }
        public bool EnableRsReleaseLookbackAheadConfiguration { get; set; }
        public bool EnableRsReleaseLookbackAheadExport { get; set; }
        public bool EnableIncludeSentRecords { get; set; }
        public bool UseBankedSharesModel { get; set; }
        public string BofALEPNumber { get; set; }

        public ConnectorCompanyBrokerProfile() : base()
        {
        }
    }
}
