using EM.Entities.EquityHolderAttribute;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Companies;

namespace EM.Entities.EquityHolderAttributeMapping
{
    /// <summary>
    /// Defined POCO class for EMS_EQUITYHOLDER_ATTRIBUTE_MAPPING entity type.
    /// </summary>
    public partial class EMS_EQUITYHOLDER_ATTRIBUTE_MAPPING
    {
        public long ID { get; set; }
        public long ENTITYID { get; set; }
        public long ATTRIBUTEID { get; set; }
        public decimal COMPANYID { get; set; }
        public decimal LASTMODUSERID { get; set; }
        public DateTime? LASTMODDATETIME { get; set; }
    }
}
