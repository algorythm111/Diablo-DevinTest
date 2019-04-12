using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Users
{
    [Table("EMS_SSO_COMMUNITY_USER")]
    public partial class EMS_SSO_COMMUNITY_USER
    {
        [Key]
        public decimal USERID { get; set; }

        public decimal COMPANYID { get; set; }

        public DateTime DATECREATED { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
    }
}
