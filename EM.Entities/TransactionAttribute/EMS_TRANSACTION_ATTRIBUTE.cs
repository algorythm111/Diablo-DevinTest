using EM.Entities.Companies;
using EM.Entities.Users;
using System;

namespace EM.Entities.TransactionAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_TRANSACTION_ATTRIBUTE entity type.
    /// </summary>
    public partial class EMS_TRANSACTION_ATTRIBUTE
    {
        public EMS_TRANSACTION_ATTRIBUTE()
        {

        }

        public long Id { get; set; }
        public decimal CompanyId { get; set; }
        public string AttributeName { get; set; }
        public string Description { get; set; }
        public int DisplayOrder { get; set; }
        public string Disable { get; set; }
        public string Source { get; set; }
        public byte TransactionAttributeDataTypeId { get; set; }

        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual EMS_TRANSACTION_ATTRIBUTE_DATATYPE EMS_TRANSACTION_ATTRIBUTE_DATATYPE { get; set; }
    }
}
