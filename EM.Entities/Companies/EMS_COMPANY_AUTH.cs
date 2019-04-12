using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_COMPANY_AUTH")]
    public partial class EMS_COMPANY_AUTH
    {
        public EMS_COMPANY_AUTH()
        {
            EMS_COMPANY_AUTH_USER = new HashSet<EMS_COMPANY_AUTH_USER>();
        }

        [Key]
        public decimal AUTHORIZATIONID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(300)]
        public string AUTH1LABEL { get; set; }

        [Required]
        [StringLength(20)]
        public string AUTH1DATATYPE { get; set; }

        [StringLength(20)]
        public string AUTH1DATAFORMAT { get; set; }

        [StringLength(300)]
        public string AUTH2LABEL { get; set; }

        [StringLength(20)]
        public string AUTH2DATATYPE { get; set; }

        [StringLength(20)]
        public string AUTH2DATAFORMAT { get; set; }

        [StringLength(300)]
        public string AUTH3LABEL { get; set; }

        [StringLength(20)]
        public string AUTH3DATATYPE { get; set; }

        [StringLength(20)]
        public string AUTH3DATAFORMAT { get; set; }

        [StringLength(300)]
        public string AUTH4LABEL { get; set; }

        [StringLength(20)]
        public string AUTH4DATATYPE { get; set; }

        [StringLength(20)]
        public string AUTH4DATAFORMAT { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<EMS_COMPANY_AUTH_USER> EMS_COMPANY_AUTH_USER { get; set; }
    }
}
