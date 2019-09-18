using EM.Entities.TokenStore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Notifications
{
    [Table("NOTIFICATION_TOKEN")]
    public partial class NOTIFICATION_TOKEN
    {
        public NOTIFICATION_TOKEN() { }

        [Key]
        public decimal NOTIFICATIONTOKENID { get; set; }
        public decimal QUEUEID { get; set; }
        public decimal TOKENSTOREID { get; set; }

        public virtual NOTIFICATION_QUEUE NOTIFICATION_QUEUE { get; set; }

        public virtual TOKEN_STORE TOKEN_STORE { get; set; }
    }
}
