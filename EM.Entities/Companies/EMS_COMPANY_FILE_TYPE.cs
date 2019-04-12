using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_COMPANY_FILE_TYPE")]
    public partial class EMS_COMPANY_FILE_TYPE
    {
        public EMS_COMPANY_FILE_TYPE()
        {
            EMS_COMPANY_FILE = new HashSet<EMS_COMPANY_FILE>();
        }

        [Key]
        public decimal TYPEID { get; set; }

        [Required]
        [StringLength(50)]
        public string TYPE { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public virtual ICollection<EMS_COMPANY_FILE> EMS_COMPANY_FILE { get; set; }
    }
}
