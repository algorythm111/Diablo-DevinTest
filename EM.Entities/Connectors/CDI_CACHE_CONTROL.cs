using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("CDI_CACHE_CONTROL")]
    public partial class CDI_CACHE_CONTROL
    {
        [Key]
        public decimal CACHECONTROLID { get; set; }

        [Required]
        [StringLength(30)]
        public string TABLENAME { get; set; }

        [StringLength(10)]
        public string BROKERINTERFACE { get; set; }

        public decimal? BROKERID { get; set; }

        public decimal? COMPANYID { get; set; }

        [Required]
        [StringLength(20)]
        public string STATUSCODE { get; set; }

        public DateTime? BUILDSTARTTIME { get; set; }

        public DateTime? BUILDCOMPLETETIME { get; set; }

        public decimal? NUMBEROFRECORDS { get; set; }

        public decimal CONNECTORID { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_CONNECTOR EMS_CONNECTOR { get; set; }
    }
}
