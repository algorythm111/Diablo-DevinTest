using EM.Entities.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Accounting
{
    /// <summary>
    /// Period End Close (PEC)
    /// </summary>
    [Table("PEC_MASTER")]
    public class PEC_MASTER
    {
        [Key]
        public int PECMASTERID { get; set; }

        public int LOCKDOWNID { get; set; }
        public virtual LOCKDOWN_MASTER LockdownMaster { get; set; } // Navigation property to BS__EMS_USER


        public int FISCALPERIODID { get; set; }

        public int COMPANYID { get; set; }

        public string NAME { get; set; }


        // Foreign keys
        public int? PRIORID { get; set; }
        public int? NEXTID { get; set; }
        public virtual PEC_MASTER Prior { get; set; }// navigation property
        public virtual PEC_MASTER Next { get; set; }//navigation property


        public DateTime STARTTIME { get; set; }
        public DateTime ENDTIME { get; set; }
        public DateTime RUNTIMESTART { get; set; }
        public DateTime? RUNTIMEEND { get; set; }

        public string ACTIVE { get; set; }
        public string FUTUREPROJECTION { get; set; }
        public string REPORTED { get; set; }
        public string LIFETODATE { get; set; }

        public string ACCOUNTINGSTANDARD { get; set; }
        public string STATUS { get; set; }
        public string ISLIVE { get; set; }
        public short? NUMBEROFFUTUREPROJECTIONS { get; set; }

        public DateTime LASTMODDATETIME { get; set; } = DateTime.Now;

        public decimal LASTMODUSERID { get; set; } // Foreign key to BS__EMS_USER
        public virtual BS__EMS_USER LastModUser { get; set; } // Navigation property to BS__EMS_USER
    }
}
