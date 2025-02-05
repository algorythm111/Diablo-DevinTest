using EM.BusinessLogic.Awards.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.BulkAccountingUpdate.Override
{
    public class CreateServicePeriod: ServicePeriod
    {
        public long GrantId { get; set; }
        public string AwardType { get; set; }
    }
}
