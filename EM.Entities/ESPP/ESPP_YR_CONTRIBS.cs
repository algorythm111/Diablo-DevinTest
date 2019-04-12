using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.ESPP
{
    [Table("ESPP_YR_CONTRIBS")]
    public partial class ESPP_YR_CONTRIBS
    {
        public decimal ESTANNUALCONTRIBSID { get; set; }

        public decimal? ESPPPLANID { get; set; }

        public decimal? COMPANYID { get; set; }

        [Key]
        [Column(Order = 0)]
        public decimal EQUITYHOLDERID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime EFFECTIVEDATE { get; set; }

        public decimal? ESTIMATEDCONTRIBUTIONS { get; set; }

        public DateTime? CORRECTIONENTRYDATE { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(1)]
        public string CORRECTIONFLAG { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string MODIFICATION { get; set; }

        public decimal? OFFERINGPERIODID { get; set; }

        public decimal? PURCHASEPERIODID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ESPP_PLAN ESPP_PLAN { get; set; }
    }
}
