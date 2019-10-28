using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.Management;

namespace EM.Entities.Brokers
{
    [Table("EMS_BROKER")]
    public partial class EMS_BROKER
    {
        public EMS_BROKER()
        {
            EASIMGT_BROKER_REP = new HashSet<EASIMGT_BROKER_REP>();
            EMS_BROKER1 = new HashSet<EMS_BROKER>();
            EMS_BROKER_ONLINE_TEXT = new HashSet<EMS_BROKER_ONLINE_TEXT>();
            EMS_BROKER_SPRTD_TRANS_TYPE = new HashSet<EMS_BROKER_SPRTD_TRANS_TYPE>();
            EMS_BROKER_SPRTD_DIST_METHOD = new HashSet<EMS_BROKER_SPRTD_DIST_METHOD>();
            EMS_BROKER_VALIDATION_ERROR = new HashSet<EMS_BROKER_VALIDATION_ERROR>();
            EMS_COMPANY_BROKER = new HashSet<EMS_COMPANY_BROKER>();
            EMS_BROKER_FIX_TAG = new HashSet<EMS_BROKER_FIX_TAG>();
            EMS_PARTICIPANT_ADVISOR = new HashSet<EMS_PARTICIPANT_ADVISOR>();
            EMS_FIX_BROKER_SESSION = new HashSet<EMS_FIX_BROKER_SESSION>();
        }

        [Key]
        public decimal BROKERID { get; set; }

        public decimal? CORPORATEBROKERAGEID { get; set; }

        [Required]
        [StringLength(1)]
        public string CORPORATEORBRANCHFLAG { get; set; }

        [StringLength(25)]
        public string CENTRALREGISTRATIONDEPOSITNBR { get; set; }

        [StringLength(25)]
        public string MPIDNUMBER { get; set; }

        [StringLength(25)]
        public string DTCNUMBER { get; set; }

        [StringLength(25)]
        public string BRANCHNUMBER { get; set; }

        [StringLength(25)]
        public string FIXPROTOCOL { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public decimal? FIXTRANSACTIONFEEPAIDEASI { get; set; }

        [StringLength(1)]
        public string TRANSACTEDTOSETTLEDFLAG { get; set; }

        [StringLength(1)]
        public string PENDINGTOTRANSACTEDFMVFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string PARTIALFILLSAUTOSPLITFLAG { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<EASIMGT_BROKER_REP> EASIMGT_BROKER_REP { get; set; }

        public virtual ICollection<EMS_BROKER> EMS_BROKER1 { get; set; }

        public virtual EMS_BROKER EMS_BROKER2 { get; set; }

        public virtual EMS_BROKER_SUPPORT EMS_BROKER_SUPPORT { get; set; }

        public virtual ICollection<EMS_BROKER_ONLINE_TEXT> EMS_BROKER_ONLINE_TEXT { get; set; }

        public virtual ICollection<EMS_BROKER_SPRTD_TRANS_TYPE> EMS_BROKER_SPRTD_TRANS_TYPE { get; set; }

        public virtual ICollection<EMS_BROKER_SPRTD_DIST_METHOD> EMS_BROKER_SPRTD_DIST_METHOD { get; set; }

        public virtual ICollection<EMS_BROKER_VALIDATION_ERROR> EMS_BROKER_VALIDATION_ERROR { get; set; }

        public virtual ICollection<EMS_COMPANY_BROKER> EMS_COMPANY_BROKER { get; set; }

        public virtual ICollection<EMS_BROKER_FIX_TAG> EMS_BROKER_FIX_TAG { get; set; }

        public virtual ICollection<EMS_PARTICIPANT_ADVISOR> EMS_PARTICIPANT_ADVISOR { get; set; }

        public virtual ICollection<EMS_FIX_BROKER_SESSION> EMS_FIX_BROKER_SESSION { get; set; }
    }
}
