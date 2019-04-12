using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Vendors
{
    public class Vendor
    {
        public int CompanyID { get; set; }
        public string CompanyApiKey { get; set; }
        public string CompanyVendorStatus { get; set; }

        public int ServiceVendorID { get; set; }
        public string ServiceName { get; set; }
        public string ServiceEndPointUrl { get; set; }
        public string ServiceStatus { get; set; }
        public string ServiceType { get; set; }
    }
}
