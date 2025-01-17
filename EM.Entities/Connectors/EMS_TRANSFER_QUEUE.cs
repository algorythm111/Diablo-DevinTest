using EM.Entities.Brokers;
using EM.Entities.Connectors;
using EM.Entities.CustomImports;
using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_TRANSFER_QUEUE")]
    public partial class EMS_TRANSFER_QUEUE
    {
        public EMS_TRANSFER_QUEUE()
        {
            EMS_BROKER_VALIDATION_ERROR = new HashSet<EMS_BROKER_VALIDATION_ERROR>();
            EMS_CONNECTOR_VALIDATION_ERROR = new HashSet<EMS_CONNECTOR_VALIDATION_ERROR>();
            EMS_TRANSFER_EVENT_LOG = new HashSet<EMS_TRANSFER_EVENT_LOG>();
        }

        [Key]
        public decimal TRANSFERQUEUEID { get; set; }

        public decimal CONNECTORCOMPANYFILEID { get; set; }

        [StringLength(10)]
        public string TRANSFERTYPECODE { get; set; }

        [StringLength(1)]
        public string MANUALLYQUEUED { get; set; }

        public DateTime? QUEUETIMESTAMP { get; set; }

        [StringLength(50)]
        public string HOSTNAME { get; set; }

        [StringLength(50)]
        public string USERNAME { get; set; }

        [MaxLength(256)]
        public byte[] PASSWORD { get; set; }

        public decimal? RETRYCOUNT { get; set; }

        [StringLength(1)]
        public string SOURCECODE { get; set; }

        [StringLength(1)]
        public string DESTINATIONCODE { get; set; }

        public DateTime? COMPLETIONTIMESTAMP { get; set; }

        [StringLength(4000)]
        public string COMMENTS { get; set; }

        public decimal? RECORDSTRANSFERRED { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? ASOFDATE { get; set; }

        public DateTime? BEGINDATE { get; set; }

        public DateTime? ENDDATE { get; set; }

        public DateTime? PRIORITYTIMESTAMP { get; set; }

        public decimal? RUNID { get; set; }

        public DateTime? CREATEDATETIME { get; set; }

        public decimal QUEUESTATEID { get; set; }

        public decimal? CREATEDBY { get; set; }

        public decimal? RECORDSREAD { get; set; }

        public decimal? CIMPLAYOUTID { get; set; }

        public virtual ICollection<EMS_BROKER_VALIDATION_ERROR> EMS_BROKER_VALIDATION_ERROR { get; set; }

        public virtual ICollection<EMS_TRANSFER_EDIT_QUEUE> EMS_TRANSFER_EDIT_QUEUE { get; set; }

        public virtual EMS_CONNECTOR_COMPANY_FILE EMS_CONNECTOR_COMPANY_FILE { get; set; }

        public virtual ICollection<EMS_TRANSFER_EVENT_LOG> EMS_TRANSFER_EVENT_LOG { get; set; }

        public virtual ICollection<EMS_CONNECTOR_VALIDATION_ERROR> EMS_CONNECTOR_VALIDATION_ERROR { get; set; }

        public virtual EMS_TRANSFER_QUEUE_STATE EMS_TRANSFER_QUEUE_STATE { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER_CREATEDBY { get; set; }

        public virtual EMS_CIMP_LAYOUT EMS_CIMP_LAYOUT { get; set; }
    }
}
