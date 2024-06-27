using EM.Entities.Users;
using System;

namespace EM.Entities.GrantAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_GRANT_ATTRIBUTE_LIST_VALUE entity type.
    /// </summary>
    public partial class EMS_GRANT_ATTRIBUTE_LIST_VALUE
    {
        public decimal Id { get; set; }
        public decimal GrantAttributeId { get; set; }
        public string Value { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }
        public virtual EMS_GRANT_ATTRIBUTE EMS_GRANT_ATTRIBUTE { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
    }
}
