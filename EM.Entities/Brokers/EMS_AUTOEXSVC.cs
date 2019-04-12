using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Brokers
{
    [Table("EMS_AUTOEXSVC")]
    public partial class EMS_AUTOEXSVC
    {
        public EMS_AUTOEXSVC()
        {
            EMS_AUTOEX_UPLOAD_ERROR = new HashSet<EMS_AUTOEX_UPLOAD_ERROR>();
        }

        public decimal ID { get; set; }

        public decimal AUTOEXID { get; set; }

        public DateTime REQUESTDATE { get; set; }

        public decimal? COMPANYID { get; set; }

        [Required]
        [StringLength(100)]
        public string FTPSITE { get; set; }

        [Required]
        [StringLength(25)]
        public string FTPUSERNAME { get; set; }

        [Required]
        [StringLength(25)]
        public string FTPPASSWORD { get; set; }

        [Required]
        [StringLength(1)]
        public string FTPREQUESTTYPE { get; set; }

        [StringLength(1)]
        public string STATUS { get; set; }

        public DateTime? COMPLETIONDATE { get; set; }

        [StringLength(200)]
        public string COMMENTS { get; set; }

        public decimal? ROWSLOADED { get; set; }

        public decimal? ESPPPLANID { get; set; }

        public decimal? OFFERINGPERIODID { get; set; }

        public decimal? PURCHASEPERIODID { get; set; }

        public DateTime? STARTDATE { get; set; }

        public DateTime? FTPDATE { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_AUTOEX_COMPANY_LIST EMS_AUTOEX_COMPANY_LIST { get; set; }

        public virtual ICollection<EMS_AUTOEX_UPLOAD_ERROR> EMS_AUTOEX_UPLOAD_ERROR { get; set; }
    }
}
