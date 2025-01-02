using EM.Entities.Companies;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Importer
{
    [Table("IMP_RUNLOG")]
    public partial class IMP_RUNLOG
    {
        public IMP_RUNLOG()
        {
            IMP_ERRORLOG = new HashSet<IMP_ERRORLOG>();
        }

        [Key]
        public decimal RUNLOGID { get; set; }

        [StringLength(50)]
        public string FILENAME { get; set; }

        public decimal? CORRECTRECORDS { get; set; }

        public decimal? ERRORRECORDS { get; set; }

        [StringLength(22)]
        public string ERRORTYPES { get; set; }

        public decimal? NOOFERRORS { get; set; }

        public DateTime? STARTTIME { get; set; }

        public DateTime? ENDTIME { get; set; }

        public DateTime? DATECREATED { get; set; }

        public decimal? FILESIZE_KB { get; set; }

        [StringLength(4000)]
        public string ERRORMSG { get; set; }

        public decimal? RECORDSREAD { get; set; }

        [StringLength(1)]
        public string STAGING { get; set; }

        public decimal? RECSINSTAGING { get; set; }

        [StringLength(12)]
        public string SERVICENAME { get; set; }

        [StringLength(60)]
        public string MACHINENAME { get; set; }

        public decimal? COMPANYID { get; set; }

        [StringLength(1)]
        public string FLAG_DELTA { get; set; }

        public decimal? QUEUEID { get; set; }

        [StringLength(50)]
        public string SOURCE { get; set; }

        [StringLength(1)]
        public string HIDDENFLAG { get; set; }

        public decimal? STATEID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<IMP_ERRORLOG> IMP_ERRORLOG { get; set; }

        public virtual IMP_RUNLOGSTATE IMP_RUNLOGSTATE { get; set; }
    }
}
