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

        public decimal COMPANYID { get; set; }

        public decimal CARVEOUTID { get; set; }

        public decimal STARTVALUE { get; set; }

        public decimal? ENDVALUE { get; set; }

        public decimal WITHINVALUERANGE { get; set; }

        public virtual EMS_CARVE_OUT EMS_CARVE_OUT { get; set; }
    }
}
