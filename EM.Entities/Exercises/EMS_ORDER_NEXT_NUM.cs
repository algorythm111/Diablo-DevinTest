using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Exercises
{
    [Table("EMS_ORDER_NEXT_NUM")]
    public partial class EMS_ORDER_NEXT_NUM
    {
        [Key]
        public decimal COMPANYID { get; set; }

        public decimal NEXTNUMBER { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
