using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.BusinessLogic.CapControls.Common
{
    [Serializable()]
    public class ClientBillingInformation
    {
        public bool? IsBillableClient { get; set; }
        public int ServiceTypeID { get; set; }
        public int CompanyTypeID { get; set; }
        public ClientBillingInformation()
        {
            IsBillableClient = null;
            ServiceTypeID = 0;
            CompanyTypeID = 0;
        }
    }
}