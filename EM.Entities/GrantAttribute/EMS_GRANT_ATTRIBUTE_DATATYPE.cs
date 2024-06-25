using EM.Entities.Users;
using System;

namespace EM.Entities.GrantAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_GRANT_ATTRIBUTE_DATATYPE entity type.
    /// </summary>
    public partial class EMS_GRANT_ATTRIBUTE_DATATYPE
    {
        public decimal Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
    }
}
