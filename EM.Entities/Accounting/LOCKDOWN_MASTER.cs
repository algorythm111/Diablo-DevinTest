using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Accounting
{
    [Table("LOCKDOWN_MASTER")]
    public class LOCKDOWN_MASTER
    {
        public LOCKDOWN_MASTER()
        {
            PecMasters = new HashSet<PEC_MASTER>();
        }

        [Key]
        public int LOCKDOWNID { get; set; }

        [Required]
        public DateTime ASOFDATE { get; set; }

        [Required]
        [StringLength(100)]
        public string NAME { get; set; }

        public int COMPANYID { get; set; }

        [Required] 
        public DateTime CREATEDDATETIME { get; set; } = DateTime.Now;

        public decimal CREATEDBYUSERID { get; set; } // Foreign key to BS__EMS_USER
        public virtual BS__EMS_USER CREATEDBYUSER { get; set; }// Navigation property to BS__EMS_USER

        public virtual ICollection<PEC_MASTER> PecMasters { get; set; } // Navigation property to collection of PEC_MASTER



    }
}
