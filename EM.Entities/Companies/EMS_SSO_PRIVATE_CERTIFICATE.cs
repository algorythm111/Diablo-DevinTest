using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_SSO_PRIVATE_CERTIFICATE")]
    public partial class EMS_SSO_PRIVATE_CERTIFICATE
    {
        public EMS_SSO_PRIVATE_CERTIFICATE()
        {
            EMS_SSO_PROVIDER = new HashSet<EMS_SSO_PROVIDER>();
        }

        [Key]
        public decimal PRIVATECERTID { get; set; }

        [Required]
        [StringLength(20)]
        public string CERTIFICATETYPE { get; set; }

        [Required]
        public byte[] CERTIFICATEDATA { get; set; }

        public DateTime CERTIFICATEEXPIRATIONDATE { get; set; }

        [Required]
        [MaxLength(256)]
        public byte[] PASSWORD { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public virtual ICollection<EMS_SSO_PROVIDER> EMS_SSO_PROVIDER { get; set; }
    }
}
