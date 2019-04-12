using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Users
{
    [Table("EMS_OAUTH_REFRESH_TOKEN")]
    public partial class EMS_OAUTH_REFRESH_TOKEN
    {
        [Key]
        [StringLength(38)]
        public string TOKENID { get; set; }

        public byte[] AUTHENTICATIONTICKET { get; set; }

        public DateTime ISSUED { get; set; }

        public DateTime EXPIRES { get; set; }
    }
}
