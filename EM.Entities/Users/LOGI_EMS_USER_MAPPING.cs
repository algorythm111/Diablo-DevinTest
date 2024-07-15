using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Users
{
    [Table("LOGI_EMS_ROLE_GROUP_MAPPING")]
    public partial class LOGI_EMS_USER_MAPPING
    {
        public int Id { get; set; }

        public decimal UserId { get; set; }

        public Guid LogiAccountId { get; set; }

        public string LogiAccountName { get; set; }

        public DateTime? LastModDateTime { get; set; }

        public decimal? LastModUserId { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER_USERID { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER_LASTMODUSERID{ get; set; }
    }
}
