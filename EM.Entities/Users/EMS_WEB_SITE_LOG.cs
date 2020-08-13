using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Users
{
    [Table("EMS_WEB_SITE_LOG")]
    public partial class EMS_WEB_SITE_LOG
    {
        public decimal? COMPANYID { get; set; }

        [Key]
        [Column(Order = 0)]
        public decimal SESSIONID { get; set; }

        public decimal? USERID { get; set; }

        public decimal? ROLEID { get; set; }

        [StringLength(4000)]
        public string URL { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime TIMESTAMP { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(1)]
        public string LOGGEDINFLAG { get; set; }

        public decimal? PARENTROLEID { get; set; }

        public decimal? SECURITYLEVEL { get; set; }

        public decimal? WEBSITELAYOUTID { get; set; }

        [StringLength(25)]
        public string REPORTCODE { get; set; }

        [StringLength(100)]
        public string REMOTEIPADDRESS { get; set; }

        [StringLength(1000)]
        public string BROWSERINFO { get; set; }

        [Key]
        [Column(Order = 3)]
        public decimal ID { get; set; }

        [StringLength(32)]
        public string SUID { get; set; }

        [StringLength(50)]
        public string APP { get; set; }

        [StringLength(20)]
        public string CATEGORY { get; set; }

        [StringLength(20)]
        public string SUBCATEGORY { get; set; }

        [StringLength(200)]
        public string CODE { get; set; }

        [StringLength(4000)]
        public string KEYWORDS { get; set; }

        [StringLength(200)]
        public string GEO { get; set; }

        [StringLength(20)]
        public string STATUS { get; set; }

        [StringLength(20)]
        public string MIMETYPE { get; set; }

        public string DATA { get; set; }

        [StringLength(4000)]
        public string DESCRIPTION { get; set; }
    }
}
