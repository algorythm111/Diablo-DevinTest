using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_SELECTION_SETTINGS")]
    public partial class EMS_REPORT_SELECTION_SETTINGS
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string SELECTIONSETTINGSNAME { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal COMPANYID { get; set; }

        [StringLength(2000)]
        public string SETTINGSXML { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(50)]
        public string REPORTCODE { get; set; }

        public string SELECTIONSJSON { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
