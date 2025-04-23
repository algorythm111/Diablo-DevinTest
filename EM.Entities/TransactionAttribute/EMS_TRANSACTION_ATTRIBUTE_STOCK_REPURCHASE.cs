using EM.Entities.Awards;
using EM.Entities.Companies;
using EM.Entities.TransactionAttribute;
using EM.Entities.Users;
using System;

namespace EM.Entities.TransactionAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_TRANSACTION_ATTRIBUTE_STOCK_REPURCHASE entity type.
    /// </summary>
    public partial class EMS_TRANSACTION_ATTRIBUTE_STOCK_REPURCHASE
    {
        public EMS_TRANSACTION_ATTRIBUTE_STOCK_REPURCHASE()
        {
        }

        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int RepurchaseId { get; set; }
        public int TransactionAttributeId { get; set; }
        public string TransactionAttributeValue { get; set; }
        public string Source { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int? LastModUserId { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual EMS_TRANSACTION_ATTRIBUTE EMS_TRANSACTION_ATTRIBUTE { get; set; }
        public virtual EMS_STOCK_REPURCHASE EMS_STOCK_REPURCHASE { get; set; }
    }
}
