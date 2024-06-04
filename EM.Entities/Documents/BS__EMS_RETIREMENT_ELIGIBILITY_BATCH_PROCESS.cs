using EM.DTO.Documents.Enums;
using EM.Entities.Plans;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Users;
using System.Numerics;
using EM.Entities.Users;
using EM.Entities.Companies;

namespace EM.Entities.Documents
{
    [Table("BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS")]
    public partial class BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS
    {
        [Key]
        public int BatchNo { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        [Required]
        public int TRIGGEREDBY { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int PlanId { get; set; }

        [MaxLength(4000)]
        public string StatusRemarks { get; set; }

        public int Status { get; set; }

        [ForeignKey("USERID")]
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        [ForeignKey("CompanyId")]
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        [ForeignKey("PlanId")]
        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }
    }
}
