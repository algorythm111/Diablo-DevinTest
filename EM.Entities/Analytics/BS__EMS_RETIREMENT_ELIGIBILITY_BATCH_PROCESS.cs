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

namespace EM.Entities.Analytics
{
    [Table("BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS")]
    public partial class BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS
    {
        //public BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS()
        //{
        //    BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PARTITION = new HashSet<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PARTITION>();
        //    //BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT = new HashSet<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT>();
        //    //BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS = new HashSet<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS>();
        //}
        [Key]
        public int BATCHNO { get; set; }

        public DateTime STARTTIME { get; set; }

        public DateTime ENDTIME { get; set; }

        [Required]
        public decimal TRIGGEREDBY { get; set; }

        [Required]
        public decimal COMPANYID { get; set; }

        [Required]
        public decimal PLANID { get; set; }

        [MaxLength(4000)]
        public string STATUSREMARKS { get; set; }

        public int STATUS { get; set; }

        [ForeignKey("TRIGGEREDBY")]
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        [ForeignKey("COMPANYID")]
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        [ForeignKey("PLANID")]
        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
        public virtual ICollection<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PARTITION> BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PARTITION { get; set; }
        public virtual ICollection<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT> BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT { get; set; }
        public virtual ICollection<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS> BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS { get; set; }

    }
}
