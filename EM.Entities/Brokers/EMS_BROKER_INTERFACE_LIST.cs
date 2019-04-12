using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Brokers
{
    [Table("EMS_BROKER_INTERFACE_LIST")]
    public partial class EMS_BROKER_INTERFACE_LIST
    {
        public EMS_BROKER_INTERFACE_LIST()
        {
            EMS_AUTOEX_COMPANY_LIST = new HashSet<EMS_AUTOEX_COMPANY_LIST>();
            EMS_COMPANY_BROKER_INTERFACE = new HashSet<EMS_COMPANY_BROKER_INTERFACE>();
        }

        [Key]
        public decimal BROKERID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<EMS_AUTOEX_COMPANY_LIST> EMS_AUTOEX_COMPANY_LIST { get; set; }

        public virtual ICollection<EMS_COMPANY_BROKER_INTERFACE> EMS_COMPANY_BROKER_INTERFACE { get; set; }
    }
}
