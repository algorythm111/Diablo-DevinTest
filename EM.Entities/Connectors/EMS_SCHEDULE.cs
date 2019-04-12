using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.Brokers;

namespace EM.Entities.Connectors
{
    [Table("EMS_SCHEDULE")]
    public partial class EMS_SCHEDULE
    {
        public EMS_SCHEDULE()
        {
            EMS_AUTOEX_COMPANY_LIST = new HashSet<EMS_AUTOEX_COMPANY_LIST>();
        }

        [Key]
        public decimal SCHEDULEID { get; set; }

        [Required]
        [StringLength(200)]
        public string SCHEDULENAME { get; set; }

        public decimal? COMPANYID { get; set; }

        [Required]
        [StringLength(25)]
        public string SCHEDULECODE { get; set; }

        [StringLength(100)]
        public string SCHEDULESUBCODE { get; set; }

        [StringLength(25)]
        public string REPEATVALUECODE { get; set; }

        public DateTime STARTDATETIME { get; set; }

        public decimal? YTDSUPPCOMPLOOKBACKDAYS { get; set; }

        public DateTime? ENDDATETIME { get; set; }

        [StringLength(250)]
        public string DESCRIPTION { get; set; }

        [StringLength(10)]
        public string EXCLUDEHOLIDAYSFLAG { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<EMS_AUTOEX_COMPANY_LIST> EMS_AUTOEX_COMPANY_LIST { get; set; }
    }
}
