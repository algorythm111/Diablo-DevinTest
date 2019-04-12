using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Brokers;
using EM.Entities.Brokers.Configurations;

namespace EM.Entities.Management
{
    [Table("EASIMGT_BROKER_REP")]
    public partial class EASIMGT_BROKER_REP
    {
        [Key]
        public decimal BROKERREPID { get; set; }

        public decimal BROKERID { get; set; }

        public decimal COMPANYSALESREPID { get; set; }

        public decimal PCTSHARECOMMISSIONAMOUNT { get; set; }

        public decimal COMMISSIONMONTHDURATION { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual EMS_BROKER EMS_BROKER { get; set; }

        public virtual EASIMGT_COMPANY_SALESREP EASIMGT_COMPANY_SALESREP { get; set; }
    }
}
