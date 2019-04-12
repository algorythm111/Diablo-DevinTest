using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Integrations
{
    [Table("EMS_INTG")]
    public partial class EMS_INTG
    {
        public EMS_INTG()
        {
            EMS_INTG_DATASET = new HashSet<EMS_INTG_DATASET>();
            EMS_INTG_EVENT_LOG = new HashSet<EMS_INTG_EVENT_LOG>();
            EMS_INTG_VALIDATION_ERRORS = new HashSet<EMS_INTG_VALIDATION_ERRORS>();
        }

        [Key]
        public decimal INTGID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(100)]
        public string INTGNAME { get; set; }

        public decimal? PROVIDERID { get; set; }

        public decimal? INTGTYPEID { get; set; }

        public decimal? CONNECTIONID { get; set; }

        public decimal? SCHEDULEID { get; set; }

        [StringLength(1)]
        public string ENABLED { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? INTGTARGETTYPEID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<EMS_INTG_DATASET> EMS_INTG_DATASET { get; set; }

        public virtual ICollection<EMS_INTG_EVENT_LOG> EMS_INTG_EVENT_LOG { get; set; }

        public virtual EMS_INTG_PROVIDER EMS_INTG_PROVIDER { get; set; }

        public virtual EMS_INTG_TYPE EMS_INTG_TYPE { get; set; }

        public virtual EMS_INTG_TARGET_TYPE EMS_INTG_TARGET_TYPE { get; set; }

        public virtual ICollection<EMS_INTG_VALIDATION_ERRORS> EMS_INTG_VALIDATION_ERRORS { get; set; }
    }
}
