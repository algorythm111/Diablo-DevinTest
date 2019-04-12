using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_SORT_BUCKETS")]
    public partial class EMS_SORT_BUCKETS
    {
        [Key]
        public decimal BUCKETID { get; set; }

        [StringLength(50)]
        public string BUCKETNAME { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal? BUCKETPOSITION { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
