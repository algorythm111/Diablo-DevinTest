using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Management
{
    [Table("EASIMGT_COMPANY_BILLING_EVENT")]
    public partial class EASIMGT_COMPANY_BILLING_EVENT
    {
        [Key]
        public decimal COMPANYBILLINGEVENTID { get; set; }

        public decimal? COMPANYID { get; set; }

        public DateTime? BILLINGDATE { get; set; }

        public decimal? SUBSCRIPTIONFEE { get; set; }

        public decimal? SETUPFEE { get; set; }

        public decimal? PROFSERVICESFEE { get; set; }

        public decimal? PARTICIPANTCOUNT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
