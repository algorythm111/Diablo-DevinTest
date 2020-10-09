using EM.Entities.Companies;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Analytics
{
    [Table("EMS_CARVE_OUT_VALUE_DETAIL")]
    public class EMS_CARVE_OUT_VALUE_DETAIL
    {
        [Key]
        public decimal CARVEOUTVALUEDETAILID { get; set; }

        [ForeignKey(nameof(BS__EMS_COMPANY))]
        public decimal COMPANYID { get; set; }

        [ForeignKey(nameof(EMS_CARVE_OUT))]
        public decimal CARVEOUTID { get; set; }

        public decimal STARTVALUE { get; set; }

        public decimal? ENDVALUE { get; set; }

        public decimal WITHINVALUERANGE { get; set; }

        public DateTime CREATEDATETIME { get; set; }

        public int? LASTMODUSERID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public virtual EMS_CARVE_OUT EMS_CARVE_OUT { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
