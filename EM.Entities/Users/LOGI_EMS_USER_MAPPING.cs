using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Users
{
    [Table("LOGI_EMS_USER_MAPPING")]
    public partial class LOGI_EMS_USER_MAPPING
    {
        public long Id { get; set; }

        public decimal UserId { get; set; }

        public Guid DundasUserId { get; set; }

        public string LogiUserName { get; set; }
        public string ComposerUserId { get; set; }

        public DateTime? LastModDateTime { get; set; }

        public decimal? LastModUserId { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER_USERID { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER_LASTMODUSERID{ get; set; }
    }
}
