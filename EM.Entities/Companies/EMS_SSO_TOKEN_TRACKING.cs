using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_SSO_TOKEN_TRACKING")]
    public partial class EMS_SSO_TOKEN_TRACKING
    {
        [Key]
        [StringLength(1100)]
        public string UNIQUETOKEN { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }
    }
}
