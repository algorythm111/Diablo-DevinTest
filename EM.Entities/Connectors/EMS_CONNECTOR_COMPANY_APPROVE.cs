using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_COMPANY_APPROVE")]
    public partial class EMS_CONNECTOR_COMPANY_APPROVE
    {
        [Key]
        public decimal CONNECTORCOMPANYAPPROVELOGID { get; set; }

        public decimal BROKERCOMPANYFILEID { get; set; }

        [StringLength(1)]
        public string APPROVEFLAG { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_CONNECTOR_COMPANY_FILE EMS_CONNECTOR_COMPANY_FILE { get; set; }
    }
}
