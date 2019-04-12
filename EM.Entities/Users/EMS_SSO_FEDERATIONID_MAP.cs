using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Users
{

    [Table("EMS_SSO_FEDERATIONID_MAP")]
    public partial class EMS_SSO_FEDERATIONID_MAP
    {
        [Key]
        [Column(Order = 0)]
        public decimal SSOMAPID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(512)]
        public string FEDERATIONID { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal PROVIDERID { get; set; }

        public decimal? COMPANYID { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(1)]
        public string IDTYPE { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(30)]
        public string TABLENAME { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(30)]
        public string FIELDNAME { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(50)]
        public string FIELDVALUE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_SSO_PROVIDER EMS_SSO_PROVIDER { get; set; }
    }
}
