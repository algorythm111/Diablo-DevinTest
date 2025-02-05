using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.BulkAccountingUpdate.Override
{
    public class CreateServicePeriodDTO: ServicePeriodDTO
    {
        public long GrantId { get; set; }
        public string AwardType { get; set; } 
    }
}
