using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Brokers
{
    [Table("EMS_COMPANY_BROKER_INTERFACE")]
    public partial class EMS_COMPANY_BROKER_INTERFACE
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal BROKERID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string AUTOAPPROVEFLAG { get; set; }

        [StringLength(1)]
        public string USEBOOMIINTERFACEFLAG { get; set; }

        public decimal? IMPORTSCHEDULEID { get; set; }

        public decimal? EXPORTSCHEDULEID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_BROKER_INTERFACE_LIST EMS_BROKER_INTERFACE_LIST { get; set; }
    }
}
