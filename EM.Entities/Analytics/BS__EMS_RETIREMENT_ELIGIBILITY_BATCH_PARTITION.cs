using EM.Entities.Companies;
using EM.Entities.Plans;
using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Analytics
{
    [Table("BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PARTITION")]
    public partial class BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PARTITION
    {
        [Key]
        public int ID { get; set; }
        public int BATCHNO { get; set; }

        [Required]
        public int TOTALGRANTS { get; set; }

        public int PROCESSEDGRANTS { get; set; }

        public int PARTITIONSIZE{ get; set; } = 100;

        public DateTime COMPLETEDTIME { get; set; }
        
        [ForeignKey("BATCHNO")]
        public virtual BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS { get; set; }
    }
}
