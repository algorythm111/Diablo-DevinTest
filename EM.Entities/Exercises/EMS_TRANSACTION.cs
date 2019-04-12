using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Awards;
using EM.Entities.Companies;

namespace EM.Entities.Exercises
{
    [Table("EMS_TRANSACTION")]
    public partial class EMS_TRANSACTION
    {
        [Key]
        public decimal EMSTRANSACTIONID { get; set; }

        public decimal? EMSAWARDID { get; set; }

        public decimal? COMPANYID { get; set; }

        public DateTime? EMSTRANSACTIONDATE { get; set; }

        public decimal? NUMBEROFSHARES { get; set; }

        public decimal? FMVATTRANSACTION { get; set; }

        public decimal? TAXABLEGAIN { get; set; }

        public decimal? SETTLEMENTPRICE { get; set; }

        public decimal? SHARESWITHHELDFORTAXES { get; set; }

        public decimal? CASHTAKEN { get; set; }

        public decimal? SHARESTAKEN { get; set; }

        public decimal? PERFORMANCEFACTOR { get; set; }

        public decimal? CASHSPLITPCT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_AWARD EMS_AWARD { get; set; }
    }
}
