using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Equityholders;
using EM.Entities.Users;

namespace EM.Entities.Companies
{
    [Table("EMS_COMPANY_CONTACT")]
    public partial class EMS_COMPANY_CONTACT
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal CONTACTTYPEID { get; set; }

        public decimal CONTACTINFOID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_CONTACT_INFO BS__EMS_CONTACT_INFO { get; set; }

        public virtual ICollection<EQUITYHODLER_COMPANY_CONTACT> EQUITYHODLER_COMPANY_CONTACTS { get; set; }
    }
}
