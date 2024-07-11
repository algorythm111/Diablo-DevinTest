using EM.Entities.Companies;
using EM.Entities.Plans;
using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.BatchStatus
{
    [Table("BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS")]
    public partial class BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS
    {
        [Key]
        public decimal ID { get; set; }

        public decimal BATCHNO { get; set; }

        public int RETRYNUMBER { get; set; }

        public decimal GRANTNO { get; set; }

        [MaxLength(4000)]
        public string ERRORDETAILS { get; set; }

        public DateTime TIMESTAMP { get; set; }

        [ForeignKey("BATCHNO")]
        public virtual BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS { get; set; }

    }
}
