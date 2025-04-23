using EM.Entities.Companies;
using EM.Entities.TransactionAttribute;
using EM.Entities.Users;
using System;

namespace EM.Entities.TransactionAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE entity type.
    /// </summary>
    public partial class EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE
    {
        public EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE()
        {
        }

        public long Id { get; set; }
        public decimal CompanyId { get; set; }
        public long ExerciseId { get; set; }
        public long TransactionAttributeId { get; set; }
        public string TransactionAttributeValue { get; set; }
        public string Source { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual EMS_TRANSACTION_ATTRIBUTE EMS_TRANSACTION_ATTRIBUTE { get; set; }
    }
}
