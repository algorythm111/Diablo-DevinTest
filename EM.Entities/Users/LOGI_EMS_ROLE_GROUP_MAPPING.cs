using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Users
{
    [Table("LOGI_EMS_ROLE_GROUP_MAPPING")]
    public partial class LOGI_EMS_ROLE_GROUP_MAPPING
    {
        public long Id { get; set; }

        public decimal RoleId { get; set; }

        public Guid LogiGroupId { get; set; }

        public string LogiGroupName { get; set; }

        public decimal SecurityLevel { get; set; }

        public DateTime? LastModDateTime { get; set; }

        public decimal? LastModUserId { get; set; }
        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
    }
}
